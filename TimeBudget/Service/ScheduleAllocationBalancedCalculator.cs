using System;
using System.Collections.Generic;
using System.Linq;

using TimeBudget.Dtos;
using TimeBudget.Models;

namespace TimeBudget.Service
{
    /// <summary>
    /// 남은 작업을 완전한 배치 단위와 마지막 잔여시간으로 나누고
    /// 실제 수용량 안에서 가능한 날짜에 순환 분배하는 보관용 균등 배치 계산기입니다.
    /// DB 조회와 저장은 수행하지 않습니다.
    /// </summary>
    public sealed class ScheduleAllocationBalancedCalculator
    {
        /// <summary>
        /// 계산 입력을 검증하고 일정별 작업을 날짜에 균등 순환 분배하여 DB 저장 전 미리보기를 만듭니다.
        /// </summary>
        /// <param name="input">계산 범위와 자동배치에 필요한 조회 결과를 묶은 입력 DTO입니다.</param>
        /// <returns>신규 배정, 보존 예정시간, 미배정시간을 포함한 자동배치 미리보기입니다.</returns>
        public AutoSchedulePreview Calculate(AllocationCalculationInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            ArgumentNullException.ThrowIfNull(input.Settings);
            ArgumentNullException.ThrowIfNull(input.Schedules);
            ArgumentNullException.ThrowIfNull(input.FixedSchedules);
            ArgumentNullException.ThrowIfNull(input.ExcludedDates);
            ArgumentNullException.ThrowIfNull(input.PreservedAllocations);

            if (input.Settings.AllocationUnitMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(input.Settings),
                    "배치 단위는 1분 이상이어야 합니다.");
            }

            if (input.ThroughDate.Date < input.RecalculationBoundary.Date)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(input.ThroughDate),
                    "계산 종료일은 재계산 시작일보다 빠를 수 없습니다.");
            }

            List<Schedule> orderedSchedules = input.Schedules
                .Where(schedule => schedule.Status == ScheduleStatus.Active)
                .OrderBy(schedule => schedule.Deadline.Date)
                .ThenByDescending(schedule => schedule.Priority)
                .ThenBy(schedule => schedule.StartDate.Date)
                .ThenBy(schedule => schedule.CreatedAt)
                .ThenBy(schedule => schedule.ScheduleId)
                .ToList();

            List<DailyAllocation> generatedAllocations = new();
            List<DailyAllocation> occupiedAllocations =
                input.PreservedAllocations.ToList();
            Dictionary<int, int> remainingMinutesByScheduleId =
                orderedSchedules.ToDictionary(
                    schedule => schedule.ScheduleId,
                    schedule => Math.Max(
                        0,
                        schedule.EstimatedMinutes - schedule.CompletedMinutes));
            Dictionary<int, int> preservedPlannedMinutesByScheduleId =
                orderedSchedules.ToDictionary(
                    schedule => schedule.ScheduleId,
                    schedule => Math.Min(
                        remainingMinutesByScheduleId[schedule.ScheduleId],
                        input.PreservedAllocations
                            .Where(allocation =>
                                allocation.ScheduleId == schedule.ScheduleId &&
                                allocation.Status == AllocationStatus.Planned &&
                                allocation.AllocationDate.Date + allocation.EndTime >
                                    input.RecalculationBoundary)
                            .Sum(allocation =>
                                Math.Max(0, allocation.AllocatedMinutes))));
            Dictionary<int, int> unallocatedMinutesByScheduleId =
                orderedSchedules.ToDictionary(
                    schedule => schedule.ScheduleId,
                    schedule =>
                        remainingMinutesByScheduleId[schedule.ScheduleId] -
                        preservedPlannedMinutesByScheduleId[schedule.ScheduleId]);
            Dictionary<int, int> remainderMinutesByScheduleId =
                orderedSchedules.ToDictionary(
                    schedule => schedule.ScheduleId,
                    schedule =>
                        unallocatedMinutesByScheduleId[schedule.ScheduleId] %
                        input.Settings.AllocationUnitMinutes);

            // 첫 단계에서는 공식 일정 순서대로 모든 일정의 완전한 배치 단위만 먼저 배치합니다.
            foreach (Schedule schedule in orderedSchedules)
            {
                int remainingMinutes =
                    unallocatedMinutesByScheduleId[schedule.ScheduleId];
                int fullUnitMinutes =
                    remainingMinutes -
                    remainderMinutesByScheduleId[schedule.ScheduleId];

                int allocatedMinutes = AllocateScheduleBalanced(
                    schedule,
                    fullUnitMinutes,
                    input.Settings,
                    input.RecalculationBoundary,
                    input.ThroughDate,
                    input.FixedSchedules,
                    input.ExcludedDates,
                    occupiedAllocations,
                    generatedAllocations);

                unallocatedMinutesByScheduleId[schedule.ScheduleId] =
                    Math.Max(0, remainingMinutes - allocatedMinutes);
            }

            // 두 번째 단계에서는 짧은 최종 잔여시간만 공식 일정 순서대로 남은 빈 구간에 배치합니다.
            foreach (Schedule schedule in orderedSchedules)
            {
                int remainderMinutes =
                    remainderMinutesByScheduleId[schedule.ScheduleId];

                if (remainderMinutes <= 0)
                {
                    continue;
                }

                int allocatedMinutes = AllocateScheduleBalanced(
                    schedule,
                    remainderMinutes,
                    input.Settings,
                    input.RecalculationBoundary,
                    input.ThroughDate,
                    input.FixedSchedules,
                    input.ExcludedDates,
                    occupiedAllocations,
                    generatedAllocations);

                unallocatedMinutesByScheduleId[schedule.ScheduleId] =
                    Math.Max(
                        0,
                        unallocatedMinutesByScheduleId[schedule.ScheduleId] -
                        allocatedMinutes);
            }

            List<DailyAllocation> mergedAllocations =
                MergeAdjacentAllocations(generatedAllocations);
            List<AllocationPreviewItem> previewItems =
                CreatePreviewItems(mergedAllocations, orderedSchedules);
            List<ScheduleAllocationSummary> summaries =
                CreateScheduleSummaries(
                    orderedSchedules,
                    mergedAllocations,
                    preservedPlannedMinutesByScheduleId,
                    unallocatedMinutesByScheduleId);

            int totalRequiredMinutes = summaries.Sum(
                summary => summary.RemainingMinutes);
            int totalPreservedPlannedMinutes = summaries.Sum(
                summary => summary.PreservedPlannedMinutes);
            int totalAllocatedMinutes = summaries.Sum(
                summary => summary.AllocatedMinutes);
            int totalUnallocatedMinutes = summaries.Sum(
                summary => summary.UnallocatedMinutes);

            return new AutoSchedulePreview
            {
                RecalculationBoundary = input.RecalculationBoundary,
                ThroughDate = input.ThroughDate.Date,
                Allocations = previewItems,
                ScheduleSummaries = summaries,
                TotalRequiredMinutes = totalRequiredMinutes,
                TotalPreservedPlannedMinutes = totalPreservedPlannedMinutes,
                TotalAllocatedMinutes = totalAllocatedMinutes,
                TotalUnallocatedMinutes = totalUnallocatedMinutes,
                Message = CreatePreviewMessage(
                    summaries.Count,
                    totalUnallocatedMinutes)
            };
        }

        /// <summary>
        /// 남은 분량과 배치 단위 중 작은 값을 반환하여 마지막 잔여시간을 실제 길이로 유지합니다.
        /// </summary>
        private static int GetNextAllocationMinutes(
            int remainingMinutes,
            int allocationUnitMinutes)
        {
            if (allocationUnitMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(allocationUnitMinutes),
                    "배치 단위는 1분 이상이어야 합니다.");
            }

            if (remainingMinutes <= 0)
                return 0;

            return Math.Min(remainingMinutes, allocationUnitMinutes);
        }

        /// <summary>
        /// 일정 마감일과 미리보기 종료일 중 빠른 날짜를 실제 배치 종료일로 정합니다.
        /// </summary>
        private static DateTime GetLastAllocationDate(
            Schedule schedule,
            DateTime throughDate)
        {
            return schedule.Deadline.Date < throughDate.Date
                ? schedule.Deadline.Date
                : throughDate.Date;
        }

        /// <summary>
        /// 시작일·계산 범위·요일 설정·제외 날짜를 반영한 배치 가능 날짜를 오름차순으로 반환합니다.
        /// </summary>
        private static List<DateTime> GetEligibleDates(
            Schedule schedule,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            DateTime throughDate,
            IReadOnlyCollection<ExcludedDate> excludedDates)
        {
            DateTime firstDate = schedule.StartDate.Date >
                                 recalculationBoundary.Date
                ? schedule.StartDate.Date
                : recalculationBoundary.Date;
            DateTime lastDate = GetLastAllocationDate(
                schedule,
                throughDate);
            List<DateTime> eligibleDates = new();

            for (DateTime date = firstDate;
                 date <= lastDate;
                 date = date.AddDays(1))
            {
                if (TryGetEffectiveAvailableWindow(
                    schedule,
                    settings,
                    date,
                    recalculationBoundary,
                    excludedDates,
                    out _,
                    out _))
                {
                    eligibleDates.Add(date.Date);
                }
            }

            return eligibleDates;
        }

        /// <summary>
        /// 요일별 가용시간에서 제외 날짜와 재계산 기준 시각을 반영한 실제 가용 구간을 구합니다.
        /// </summary>
        private static bool TryGetEffectiveAvailableWindow(
            Schedule schedule,
            PlannerSettings settings,
            DateTime date,
            DateTime recalculationBoundary,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            out TimeSpan availableStartTime,
            out TimeSpan availableEndTime)
        {
            availableStartTime = TimeSpan.Zero;
            availableEndTime = TimeSpan.Zero;

            if (IsExcludedDate(date, excludedDates) ||
                !TryGetAvailableWindow(
                    schedule,
                    settings,
                    date,
                    out availableStartTime,
                    out availableEndTime))
            {
                return false;
            }

            availableStartTime = GetEffectiveAvailableStartTime(
                date,
                availableStartTime,
                recalculationBoundary,
                settings.AllocationUnitMinutes);

            return availableStartTime < availableEndTime;
        }

        /// <summary>
        /// 현재 점유 상태를 복사한 뒤 해당 날짜에 들어가는 완전한 배치 단위 개수를 셉니다.
        /// </summary>
        private static int GetFullUnitCapacityForDate(
            Schedule schedule,
            PlannerSettings settings,
            DateTime date,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            IReadOnlyCollection<DailyAllocation> occupiedAllocations)
        {
            if (!TryGetEffectiveAvailableWindow(
                schedule,
                settings,
                date,
                recalculationBoundary,
                excludedDates,
                out TimeSpan availableStartTime,
                out TimeSpan availableEndTime))
            {
                return 0;
            }

            int allocationUnitMinutes = settings.AllocationUnitMinutes;
            int capacity = 0;
            List<DailyAllocation> simulatedOccupied =
                occupiedAllocations.ToList();

            while (TryFindAvailableSlot(
                date,
                availableStartTime,
                availableEndTime,
                fixedSchedules,
                simulatedOccupied,
                allocationUnitMinutes,
                out TimeSpan slotStartTime))
            {
                simulatedOccupied.Add(
                    CreateAllocation(
                        schedule.ScheduleId,
                        date,
                        slotStartTime,
                        allocationUnitMinutes));
                capacity++;
            }

            return capacity;
        }

        /// <summary>
        /// 완전한 배치 단위를 날짜별 실제 수용량 안에서 한 개씩 순환 분배합니다.
        /// </summary>
        private static Dictionary<DateTime, int> DistributeFullUnits(
            IReadOnlyCollection<DateTime> eligibleDates,
            IReadOnlyDictionary<DateTime, int> capacityByDate,
            int fullUnitCount)
        {
            Dictionary<DateTime, int> unitsByDate =
                eligibleDates.ToDictionary(date => date, _ => 0);
            int remainingUnitCount = fullUnitCount;

            while (remainingUnitCount > 0)
            {
                bool allocatedInRound = false;

                foreach (DateTime date in eligibleDates)
                {
                    if (unitsByDate[date] >= capacityByDate[date])
                    {
                        continue;
                    }

                    unitsByDate[date]++;
                    remainingUnitCount--;
                    allocatedInRound = true;

                    if (remainingUnitCount == 0)
                    {
                        break;
                    }
                }

                if (!allocatedInRound)
                {
                    break;
                }
            }

            return unitsByDate;
        }

        /// <summary>
        /// 실제 목록을 변경하지 않고 한 날짜에 목표분량 전체가 들어가는지 검사합니다.
        /// </summary>
        private static bool CanAllocateMinutesOnDate(
            Schedule schedule,
            PlannerSettings settings,
            DateTime date,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            IReadOnlyCollection<DailyAllocation> occupiedAllocations,
            int targetMinutes)
        {
            List<DailyAllocation> simulatedOccupied =
                occupiedAllocations.ToList();
            List<DailyAllocation> simulatedGenerated = new();

            int allocatedMinutes = AllocateMinutesOnDate(
                schedule,
                settings,
                date,
                recalculationBoundary,
                fixedSchedules,
                excludedDates,
                simulatedOccupied,
                simulatedGenerated,
                targetMinutes);

            return allocatedMinutes == targetMinutes;
        }

        /// <summary>
        /// 일정 한 건의 완전한 배치 단위를 가능 날짜에 순환 분배하고 마지막 잔여시간을 배치합니다.
        /// </summary>
        private static int AllocateScheduleBalanced(
            Schedule schedule,
            int remainingMinutes,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            DateTime throughDate,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            List<DailyAllocation> occupiedAllocations,
            List<DailyAllocation> generatedAllocations)
        {
            if (remainingMinutes <= 0)
            {
                return 0;
            }

            List<DateTime> eligibleDates = GetEligibleDates(
                schedule,
                settings,
                recalculationBoundary,
                throughDate,
                excludedDates);

            if (eligibleDates.Count == 0)
            {
                return 0;
            }

            int allocationUnitMinutes = settings.AllocationUnitMinutes;
            int fullUnitCount = remainingMinutes / allocationUnitMinutes;
            int remainderMinutes = remainingMinutes % allocationUnitMinutes;
            Dictionary<DateTime, int> capacityByDate =
                eligibleDates.ToDictionary(
                    date => date,
                    date => GetFullUnitCapacityForDate(
                        schedule,
                        settings,
                        date,
                        recalculationBoundary,
                        fixedSchedules,
                        excludedDates,
                        occupiedAllocations));
            Dictionary<DateTime, int> unitsByDate =
                DistributeFullUnits(
                    eligibleDates,
                    capacityByDate,
                    fullUnitCount);

            DateTime? remainderReservationDate = null;

            if (remainderMinutes > 0 && fullUnitCount > 0)
            {
                IEnumerable<DateTime> reservationCandidates = unitsByDate
                    .Where(pair => pair.Value > 0)
                    .OrderBy(pair => pair.Value)
                    .ThenBy(pair => pair.Key)
                    .Select(pair => pair.Key);

                foreach (DateTime date in reservationCandidates)
                {
                    int targetMinutes =
                        unitsByDate[date] * allocationUnitMinutes +
                        remainderMinutes;

                    if (CanAllocateMinutesOnDate(
                        schedule,
                        settings,
                        date,
                        recalculationBoundary,
                        fixedSchedules,
                        excludedDates,
                        occupiedAllocations,
                        targetMinutes))
                    {
                        remainderReservationDate = date;
                        break;
                    }
                }
            }

            int totalAllocatedMinutes = 0;
            bool remainderAllocated = false;

            foreach (DateTime date in eligibleDates)
            {
                int targetMinutes =
                    unitsByDate[date] * allocationUnitMinutes;
                bool includesRemainder =
                    remainderReservationDate.HasValue &&
                    remainderReservationDate.Value == date;

                if (includesRemainder)
                {
                    targetMinutes += remainderMinutes;
                }

                if (targetMinutes <= 0)
                {
                    continue;
                }

                int allocatedMinutes = AllocateMinutesOnDate(
                    schedule,
                    settings,
                    date,
                    recalculationBoundary,
                    fixedSchedules,
                    excludedDates,
                    occupiedAllocations,
                    generatedAllocations,
                    targetMinutes);

                totalAllocatedMinutes += allocatedMinutes;

                if (includesRemainder &&
                    allocatedMinutes == targetMinutes)
                {
                    remainderAllocated = true;
                }
            }

            // 잔여시간을 기존 목표와 합치지 못했다면 다른 날짜의 정확한 잔여 구간을 확인합니다.
            if (remainderMinutes > 0 && !remainderAllocated)
            {
                foreach (DateTime date in eligibleDates)
                {
                    int allocatedRemainder = AllocateMinutesOnDate(
                        schedule,
                        settings,
                        date,
                        recalculationBoundary,
                        fixedSchedules,
                        excludedDates,
                        occupiedAllocations,
                        generatedAllocations,
                        remainderMinutes);

                    if (allocatedRemainder == remainderMinutes)
                    {
                        totalAllocatedMinutes += allocatedRemainder;
                        break;
                    }
                }
            }

            return Math.Min(remainingMinutes, totalAllocatedMinutes);
        }

        /// <summary>
        /// 한 날짜의 빈 구간에 목표분량을 배치 단위별로 채우고 실제 배정시간을 반환합니다.
        /// </summary>
        private static int AllocateMinutesOnDate(
            Schedule schedule,
            PlannerSettings settings,
            DateTime date,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            List<DailyAllocation> occupiedAllocations,
            List<DailyAllocation> generatedAllocations,
            int targetMinutes)
        {
            if (targetMinutes <= 0 ||
                !TryGetEffectiveAvailableWindow(
                    schedule,
                    settings,
                    date,
                    recalculationBoundary,
                    excludedDates,
                    out TimeSpan availableStartTime,
                    out TimeSpan availableEndTime))
            {
                return 0;
            }

            int allocatedMinutes = 0;

            while (allocatedMinutes < targetMinutes)
            {
                int allocationMinutes = GetNextAllocationMinutes(
                    targetMinutes - allocatedMinutes,
                    settings.AllocationUnitMinutes);

                if (!TryFindAvailableSlot(
                    date,
                    availableStartTime,
                    availableEndTime,
                    fixedSchedules,
                    occupiedAllocations,
                    allocationMinutes,
                    out TimeSpan slotStartTime))
                {
                    break;
                }

                DailyAllocation allocation = CreateAllocation(
                    schedule.ScheduleId,
                    date,
                    slotStartTime,
                    allocationMinutes);
                generatedAllocations.Add(allocation);
                occupiedAllocations.Add(allocation);
                allocatedMinutes += allocationMinutes;
            }

            return allocatedMinutes;
        }

        /// <summary>
        /// 일정과 설정의 평일·주말 허용 여부를 확인해 해당 날짜의 기본 가용시간을 구합니다.
        /// </summary>
        private static bool TryGetAvailableWindow(
            Schedule schedule,
            PlannerSettings settings,
            DateTime date,
            out TimeSpan startTime,
            out TimeSpan endTime)

        {
            startTime = TimeSpan.Zero;
            endTime = TimeSpan.Zero;

            bool isWeekend =
                date.DayOfWeek == DayOfWeek.Saturday ||
                date.DayOfWeek == DayOfWeek.Sunday;

            if (!isWeekend)
            {
                if (!settings.WeekdayEnabled || !schedule.AllowWeekday)
                {
                    return false;
                }

                startTime = settings.WeekdayStartTime;
                endTime = settings.WeekdayEndTime;
                return true;
            }

            else
            {
                if (!settings.WeekendEnabled || !schedule.AllowWeekend)
                {
                    return false;
                }
                startTime = settings.WeekendStartTime;
                endTime = settings.WeekendEndTime;
                return true;
            }
        }

        /// <summary>
        /// 날짜가 자동배치 제외 목록에 포함됐는지 확인합니다.
        /// </summary>
        private static bool IsExcludedDate(
            DateTime date,
            IReadOnlyCollection<ExcludedDate> excludedDates)
        {
            return excludedDates.Any(
                excludedDate => excludedDate.Date.Date == date.Date);
        }

        /// <summary>
        /// 하루 가용시간 안의 고정 일정·보존 배정·새 자동배정을 시간순으로 합친 점유 구간을 만듭니다.
        /// 가용시간 밖의 부분은 잘라내고 서로 겹치거나 맞닿은 구간은 하나로 합칩니다.
        /// </summary>
        private static List<(TimeSpan StartTime, TimeSpan EndTime)>
            GetMergedOccupiedIntervals(
            DateTime date,
            TimeSpan availableStartTime,
            TimeSpan availableEndTime,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<DailyAllocation> occupiedAllocations)
        {
            List<(TimeSpan StartTime, TimeSpan EndTime)> intervals = new();

            foreach (FixedSchedule fixedSchedule in fixedSchedules)
            {
                if (fixedSchedule.Status != FixedScheduleStatus.Active ||
                    fixedSchedule.FixedDate.Date != date.Date ||
                    fixedSchedule.StartTime >= availableEndTime ||
                    fixedSchedule.EndTime <= availableStartTime)
                {
                    continue;
                }

                TimeSpan startTime = fixedSchedule.StartTime < availableStartTime
                    ? availableStartTime
                    : fixedSchedule.StartTime;
                TimeSpan endTime = fixedSchedule.EndTime > availableEndTime
                    ? availableEndTime
                    : fixedSchedule.EndTime;

                if (startTime < endTime)
                {
                    intervals.Add((startTime, endTime));
                }
            }

            foreach (DailyAllocation allocation in occupiedAllocations)
            {
                if (allocation.AllocationDate.Date != date.Date ||
                    allocation.StartTime >= availableEndTime ||
                    allocation.EndTime <= availableStartTime)
                {
                    continue;
                }

                TimeSpan startTime = allocation.StartTime < availableStartTime
                    ? availableStartTime
                    : allocation.StartTime;
                TimeSpan endTime = allocation.EndTime > availableEndTime
                    ? availableEndTime
                    : allocation.EndTime;

                if (startTime < endTime)
                {
                    intervals.Add((startTime, endTime));
                }
            }

            List<(TimeSpan StartTime, TimeSpan EndTime)> mergedIntervals = new();

            foreach ((TimeSpan StartTime, TimeSpan EndTime) interval in intervals
                .OrderBy(interval => interval.StartTime)
                .ThenBy(interval => interval.EndTime))
            {
                if (mergedIntervals.Count == 0)
                {
                    mergedIntervals.Add(interval);
                    continue;
                }

                (TimeSpan StartTime, TimeSpan EndTime) lastInterval =
                    mergedIntervals[^1];

                if (interval.StartTime <= lastInterval.EndTime)
                {
                    TimeSpan mergedEndTime = interval.EndTime > lastInterval.EndTime
                        ? interval.EndTime
                        : lastInterval.EndTime;
                    mergedIntervals[^1] =
                        (lastInterval.StartTime, mergedEndTime);
                    continue;
                }

                mergedIntervals.Add(interval);
            }

            return mergedIntervals;
        }

        /// <summary>
        /// 합쳐진 점유 구간 사이를 앞에서부터 확인해 요청한 길이가 들어가는 첫 실제 빈 구간을 찾습니다.
        /// </summary>
        private static bool TryFindAvailableSlot(
            DateTime date,
            TimeSpan availableStartTime,
            TimeSpan availableEndTime,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<DailyAllocation> occupiedAllocations,
            int allocationMinutes,
            out TimeSpan slotStartTime)
        {
            slotStartTime = TimeSpan.Zero;

            TimeSpan allocationDuration =
                TimeSpan.FromMinutes(allocationMinutes);

            if (allocationMinutes <= 0 ||
                availableStartTime >= availableEndTime)
            {
                return false;
            }

            List<(TimeSpan StartTime, TimeSpan EndTime)> occupiedIntervals =
                GetMergedOccupiedIntervals(
                    date,
                    availableStartTime,
                    availableEndTime,
                    fixedSchedules,
                    occupiedAllocations);
            TimeSpan currentStartTime = availableStartTime;

            foreach ((TimeSpan StartTime, TimeSpan EndTime) occupiedInterval
                     in occupiedIntervals)
            {
                if (currentStartTime + allocationDuration <=
                    occupiedInterval.StartTime)
                {
                    slotStartTime = currentStartTime;
                    return true;
                }

                if (occupiedInterval.EndTime > currentStartTime)
                {
                    currentStartTime = occupiedInterval.EndTime;
                }
            }

            if (currentStartTime + allocationDuration <= availableEndTime)
            {
                slotStartTime = currentStartTime;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 계산된 빈 구간을 DB 저장 전 Planned 상태의 DailyAllocation 모델로 만듭니다.
        /// </summary>
        private static DailyAllocation CreateAllocation(
            int scheduleId,
            DateTime date,
            TimeSpan startTime,
            int allocationMinutes)
        {
            TimeSpan endTime =
                startTime + TimeSpan.FromMinutes(allocationMinutes);

            return new DailyAllocation
            {
                ScheduleId = scheduleId,

                AllocationDate = date.Date,

                StartTime = startTime,
                EndTime = endTime,
                AllocatedMinutes = allocationMinutes,

                CompletedMinutes = 0,
                Status = AllocationStatus.Planned
            };
        }

        /// <summary>
        /// 재계산 기준일에는 이미 지난 시간을 제외하고 다음 배치 단위 기준점으로 시작 시각을 올립니다.
        /// </summary>
        private static TimeSpan GetEffectiveAvailableStartTime(
            DateTime date,
            TimeSpan availableStartTime,
            DateTime planningStartDate,
            int allocationUnitMinutes)
        {
            if (date.Date != planningStartDate.Date)
            {
                return availableStartTime;
            }

            TimeSpan planningTime = planningStartDate.TimeOfDay;

            if (planningTime <= availableStartTime)
            {
                return availableStartTime;
            }

            int elapsedMinutes = (int)Math.Ceiling(
                (planningTime - availableStartTime).TotalMinutes);

            int remainder = elapsedMinutes % allocationUnitMinutes;

            if (remainder != 0)
            {
                elapsedMinutes += (allocationUnitMinutes - remainder);
            }

            return availableStartTime + TimeSpan.FromMinutes(elapsedMinutes);
        }

        /// <summary>
        /// 같은 일정·날짜에서 맞닿은 배정을 하나의 연속 구간으로 합칩니다.
        /// </summary>
        private static List<DailyAllocation> MergeAdjacentAllocations(
            IReadOnlyCollection<DailyAllocation> allocations)
        {
            List<DailyAllocation> mergedAllocations = new();

            IEnumerable<IGrouping<(int ScheduleId, DateTime Date), DailyAllocation>> groups =
                allocations.GroupBy(
                    allocation => (
                        allocation.ScheduleId,
                        allocation.AllocationDate.Date));

            foreach (IGrouping<(int ScheduleId, DateTime Date), DailyAllocation> group in groups)
            {
                DailyAllocation? currentMerged = null;

                foreach (DailyAllocation allocation in group
                    .OrderBy(item => item.StartTime)
                    .ThenBy(item => item.EndTime))
                {
                    if (currentMerged != null &&
                        currentMerged.EndTime == allocation.StartTime)
                    {
                        currentMerged.EndTime = allocation.EndTime;
                        currentMerged.AllocatedMinutes +=
                            allocation.AllocatedMinutes;
                        continue;
                    }

                    currentMerged = CopyAllocation(allocation);
                    mergedAllocations.Add(currentMerged);
                }
            }

            return mergedAllocations
                .OrderBy(allocation => allocation.AllocationDate.Date)
                .ThenBy(allocation => allocation.StartTime)
                .ThenBy(allocation => allocation.ScheduleId)
                .ToList();
        }

        /// <summary>
        /// 병합 과정에서 원본 결과를 바꾸지 않도록 DailyAllocation을 복사합니다.
        /// </summary>
        private static DailyAllocation CopyAllocation(
            DailyAllocation allocation)
        {
            return new DailyAllocation
            {
                AllocationId = allocation.AllocationId,
                ScheduleId = allocation.ScheduleId,
                AllocationDate = allocation.AllocationDate.Date,
                StartTime = allocation.StartTime,
                EndTime = allocation.EndTime,
                AllocatedMinutes = allocation.AllocatedMinutes,
                CompletedMinutes = allocation.CompletedMinutes,
                Status = allocation.Status,
                ExecutionMemo = allocation.ExecutionMemo,
                CreatedAt = allocation.CreatedAt,
                UpdatedAt = allocation.UpdatedAt
            };
        }

        /// <summary>
        /// 계산용 DailyAllocation을 Form에 전달할 AllocationPreviewItem 미리보기 DTO로 변환합니다.
        /// </summary>
        private static List<AllocationPreviewItem> CreatePreviewItems(
            IReadOnlyCollection<DailyAllocation> allocations,
            IReadOnlyCollection<Schedule> schedules)
        {
            Dictionary<int, Schedule> scheduleById =
                schedules.ToDictionary(schedule => schedule.ScheduleId);

            return allocations
                .Select(allocation =>
                {
                    Schedule schedule =
                        scheduleById[allocation.ScheduleId];

                    return new AllocationPreviewItem
                    {
                        ScheduleId = allocation.ScheduleId,
                        ScheduleTitle = schedule.Title,
                        CategoryId = schedule.CategoryId,
                        AllocationDate = allocation.AllocationDate.Date,
                        StartTime = allocation.StartTime,
                        EndTime = allocation.EndTime,
                        AllocatedMinutes = allocation.AllocatedMinutes
                    };
                })
                .ToList();
        }

        /// <summary>
        /// 일정별 전체 남은 시간, 보존 예정시간, 신규 배정시간과 미배정시간을 요약합니다.
        /// </summary>
        private static List<ScheduleAllocationSummary> CreateScheduleSummaries(
            IReadOnlyCollection<Schedule> schedules,
            IReadOnlyCollection<DailyAllocation> allocations,
            IReadOnlyDictionary<int, int> preservedPlannedMinutesByScheduleId,
            IReadOnlyDictionary<int, int> unallocatedMinutesByScheduleId)
        {
            return schedules
                .Select(schedule =>
                {
                    int remainingMinutes = Math.Max(
                        0,
                        schedule.EstimatedMinutes - schedule.CompletedMinutes);
                    int allocatedMinutes = allocations
                        .Where(allocation =>
                            allocation.ScheduleId == schedule.ScheduleId)
                        .Sum(allocation => allocation.AllocatedMinutes);
                    int unallocatedMinutes =
                        unallocatedMinutesByScheduleId[schedule.ScheduleId];

                    return new ScheduleAllocationSummary
                    {
                        ScheduleId = schedule.ScheduleId,
                        Title = schedule.Title,
                        EstimatedMinutes = schedule.EstimatedMinutes,
                        CompletedMinutes = schedule.CompletedMinutes,
                        RemainingMinutes = remainingMinutes,
                        PreservedPlannedMinutes =
                            preservedPlannedMinutesByScheduleId[schedule.ScheduleId],
                        AllocatedMinutes = allocatedMinutes,
                        UnallocatedMinutes = unallocatedMinutes,
                        RiskLevel = unallocatedMinutes > 0
                            ? ScheduleRiskLevel.Danger
                            : ScheduleRiskLevel.Safe,
                        Message = unallocatedMinutes > 0
                            ? $"{unallocatedMinutes}분을 배치하지 못했습니다."
                            : "남은 작업시간을 모두 배치했습니다."
                    };
                })
                .ToList();
        }

        /// <summary>
        /// 전체 미배정시간을 기준으로 미리보기 상단 안내 문구를 만듭니다.
        /// </summary>
        private static string CreatePreviewMessage(
            int scheduleCount,
            int totalUnallocatedMinutes)
        {
            if (scheduleCount == 0)
            {
                return "자동배치할 일정이 없습니다.";
            }

            return totalUnallocatedMinutes > 0
                ? $"총 {totalUnallocatedMinutes}분을 배치하지 못했습니다."
                : "모든 작업시간을 배치했습니다.";
        }

    }
}
