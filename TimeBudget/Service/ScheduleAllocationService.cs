using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 자동배치에 필요한 DB 자료를 모아 Calculator에 전달하고 미리보기와 저장 흐름을 조정합니다.
/// 실제 날짜별 시간 계산은 ScheduleAllocationCalculator가 담당합니다.
/// </summary>
public sealed class ScheduleAllocationService
{
    private readonly ScheduleRepository _scheduleRepository;
    private readonly DailyAllocationRepository _dailyAllocationRepository;
    private readonly FixedScheduleRepository _fixedScheduleRepository;
    private readonly PlannerSettingsRepository _plannerSettingsRepository;
    private readonly ExcludedDateRepository _excludedDateRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly ScheduleAllocationCalculator _calculator;

    /// <summary>자동배치 조회·저장 Repository와 순수 계산 클래스를 전달받아 보관합니다.</summary>
    public ScheduleAllocationService(
        ScheduleRepository scheduleRepository,
        DailyAllocationRepository dailyAllocationRepository,
        FixedScheduleRepository fixedScheduleRepository,
        PlannerSettingsRepository plannerSettingsRepository,
        ExcludedDateRepository excludedDateRepository,
        CategoryRepository categoryRepository,
        ScheduleAllocationCalculator calculator)
    {
        _scheduleRepository = scheduleRepository;
        _dailyAllocationRepository = dailyAllocationRepository;
        _fixedScheduleRepository = fixedScheduleRepository;
        _plannerSettingsRepository = plannerSettingsRepository;
        _excludedDateRepository = excludedDateRepository;
        _categoryRepository = categoryRepository;
        _calculator = calculator;
    }

    /// <summary>
    /// 재계산 기준 이후의 모든 활성 일정을 가장 늦은 마감일까지 다시 계산합니다.
    /// 계산 결과는 미리보기로만 반환하며 DailyAllocation은 아직 저장하지 않습니다.
    /// </summary>
    /// <param name="recalculationBoundary">기존 예정 결과를 다시 계산하기 시작할 기준 시각입니다.</param>
    /// <returns>화면에서 먼저 확인할 자동배치 미리보기입니다.</returns>
    public async Task<AutoSchedulePreview> PreviewAsync(
        DateTime recalculationBoundary)
    {
        // 새 일정 하나만 보지 않고 현재 사용자의 모든 활성 일정을 다시 배치 대상으로 준비합니다.
        List<Schedule> schedules = (await _scheduleRepository.GetAllAsync())
            .Where(schedule =>
                schedule.Status == ScheduleStatus.Active &&
                schedule.Deadline.Date >= recalculationBoundary.Date)
            .ToList();

        // 활성 일정이 있으면 가장 늦은 마감일까지, 없으면 재계산 기준 날짜까지만 확인합니다.
        DateTime throughDate = schedules.Count > 0
            ? schedules.Max(schedule => schedule.Deadline.Date)
            : recalculationBoundary.Date;
        DateTime fromDate = recalculationBoundary.Date;

        // Calculator는 DB를 직접 조회하지 않으므로 계산에 필요한 자료를 Service에서 모읍니다.
        PlannerSettings settings =
            await _plannerSettingsRepository.GetOrCreateDefaultAsync();
        List<FixedSchedule> fixedSchedules =
            await _fixedScheduleRepository.GetBetweenAsync(
                fromDate,
                throughDate);
        List<ExcludedDate> excludedDates =
            await _excludedDateRepository.GetBetweenAsync(
                fromDate,
                throughDate);
        List<DailyAllocation> existingAllocations =
            await _dailyAllocationRepository.GetBetweenAsync(
                fromDate,
                throughDate);

        // 미래 Planned는 새 계산으로 교체하지만 과거 Planned와 실행 기록은 그대로 보존합니다.
        List<DailyAllocation> preservedAllocations =
            GetPreservedAllocations(
                existingAllocations,
                recalculationBoundary);

        // 조회한 Model들을 Calculator가 요구하는 하나의 입력 DTO로 묶습니다.
        AllocationCalculationInput input = new()
        {
            RecalculationBoundary = recalculationBoundary,
            ThroughDate = throughDate,
            Settings = settings,
            Schedules = schedules,
            FixedSchedules = fixedSchedules,
            ExcludedDates = excludedDates,
            PreservedAllocations = preservedAllocations
        };

        // 이 호출은 계산만 수행하므로 아직 DailyAllocation 저장 결과는 바뀌지 않습니다.
        AutoSchedulePreview preview = _calculator.Calculate(input);

        // Calculator가 채운 CategoryId를 이용해 화면에 표시할 이름과 색상을 덧붙입니다.
        await FillCategoryDisplayInfoAsync(preview.Allocations);

        return preview;
    }

    /// <summary>
    /// 사용자가 확인한 자동배치 미리보기를 DB에 저장합니다.
    /// 구현할 때 미리보기 항목을 DailyAllocation로 변환하고
    /// DailyAllocationRepository.ReplaceFuturePlannedAsync()로 미래 예정 결과를 한 번에 교체합니다.
    /// </summary>
    /// <param name="preview">사용자가 확인한 자동배치 미리보기입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공입니다.</returns>
    public async Task SaveAsync(AutoSchedulePreview preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        ArgumentNullException.ThrowIfNull(preview.Allocations);

        if (preview.ThroughDate.Date < preview.RecalculationBoundary.Date)
        {
            throw new ArgumentException(
                "미리보기 종료일은 재계산 시작일보다 빠를 수 없습니다.",
                nameof(preview));
        }

        // 화면 표시용 DTO를 DB의 daily_allocations 한 행에 대응하는 Model로 변환합니다.
        List<DailyAllocation> newAllocations =
            ConvertToDailyAllocations(preview);

        // PreviewAsync가 모든 활성 일정을 가장 늦은 마감일까지 계산했으므로
        // Repository에서 재계산 기준 이후의 기존 Planned 전체를 새 결과로 교체합니다.
        // 삭제와 추가는 Repository의 하나의 Transaction 안에서 함께 성공하거나 함께 취소됩니다.
        await _dailyAllocationRepository.ReplaceFuturePlannedAsync(
            preview.RecalculationBoundary,
            newAllocations);
    }

    /// <summary>
    /// 새 계산으로 지우면 안 되는 과거 예정 구간과 실행 기록만 골라냅니다.
    /// </summary>
    private static List<DailyAllocation> GetPreservedAllocations(
        IReadOnlyCollection<DailyAllocation> existingAllocations,
        DateTime recalculationBoundary)
    {
        return existingAllocations
            .Where(allocation =>
            {
                DateTime allocationStart =
                    allocation.AllocationDate.Date + allocation.StartTime;

                // Planned가 아니면 완료·부분 완료·미완료 같은 실행 기록이므로 항상 보존합니다.
                // Planned라면 재계산 기준보다 먼저 시작한 구간만 보존합니다.
                return allocation.Status != AllocationStatus.Planned ||
                       allocationStart < recalculationBoundary;
            })
            .OrderBy(allocation => allocation.AllocationDate.Date)
            .ThenBy(allocation => allocation.StartTime)
            .ThenBy(allocation => allocation.AllocationId)
            .ToList();
    }

    /// <summary>
    /// 미리보기의 CategoryId에 해당하는 실제 카테고리 이름과 색상을 채웁니다.
    /// 비활성 카테고리도 기존 일정에 남을 수 있으므로 ID로 직접 조회합니다.
    /// </summary>
    private async Task FillCategoryDisplayInfoAsync(
        IReadOnlyCollection<AllocationPreviewItem> allocations)
    {
        Dictionary<int, Category> categoriesById = new();
        List<int> categoryIds = allocations
            .Select(allocation => allocation.CategoryId)
            .Distinct()
            .OrderBy(categoryId => categoryId)
            .ToList();

        // 같은 카테고리를 여러 배정이 사용해도 ID별로 한 번만 조회합니다.
        foreach (int categoryId in categoryIds)
        {
            Category? category =
                await _categoryRepository.GetByIdAsync(categoryId);

            if (category is null)
            {
                throw new InvalidOperationException(
                    $"카테고리 ID {categoryId}을(를) 찾을 수 없습니다.");
            }

            categoriesById[categoryId] = category;
        }

        foreach (AllocationPreviewItem allocation in allocations)
        {
            Category category = categoriesById[allocation.CategoryId];
            allocation.CategoryName = category.Name;
            allocation.CategoryColorKey = category.ColorKey;
        }
    }

    /// <summary>화면용 미리보기 구간을 새 Planned 배정 Model로 변환합니다.</summary>
    private static List<DailyAllocation> ConvertToDailyAllocations(
        AutoSchedulePreview preview)
    {
        List<DailyAllocation> allocations = new();

        foreach (AllocationPreviewItem item in preview.Allocations)
        {
            DateTime allocationStart =
                item.AllocationDate.Date + item.StartTime;
            TimeSpan duration = item.EndTime - item.StartTime;

            // 미리보기 DTO가 화면 등에서 잘못 바뀐 상태로 저장되는 것을 막습니다.
            bool isInvalid =
                item.ScheduleId <= 0 ||
                item.StartTime < TimeSpan.Zero ||
                item.EndTime > TimeSpan.FromDays(1) ||
                duration <= TimeSpan.Zero ||
                duration.Ticks % TimeSpan.TicksPerMinute != 0 ||
                item.AllocatedMinutes <= 0 ||
                item.AllocatedMinutes != (int)duration.TotalMinutes ||
                allocationStart < preview.RecalculationBoundary ||
                item.AllocationDate.Date > preview.ThroughDate.Date;

            if (isInvalid)
            {
                throw new ArgumentException(
                    "저장할 자동배치 미리보기 구간의 값이 올바르지 않습니다.",
                    nameof(preview));
            }

            allocations.Add(new DailyAllocation
            {
                ScheduleId = item.ScheduleId,
                AllocationDate = item.AllocationDate.Date,
                StartTime = item.StartTime,
                EndTime = item.EndTime,
                AllocatedMinutes = item.AllocatedMinutes,
                CompletedMinutes = 0,
                Status = AllocationStatus.Planned,
                ExecutionMemo = null
            });
        }

        return allocations;
    }
}
