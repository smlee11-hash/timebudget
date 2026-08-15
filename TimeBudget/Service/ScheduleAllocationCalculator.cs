using System;
using System.Collections.Generic;
using System.Linq;

using TimeBudget.Dtos;
using TimeBudget.Models;

namespace TimeBudget.Service
{
    /// <summary>
    /// 일정별 일일 권장량을 먼저 확보하고 남은 가용시간에는 우선순위가 앞선 작업을 추가하는
    /// 일일 권장량 기반 선행 배치 계산기입니다.
    /// 날짜별 최종 목표분량을 정한 뒤 같은 일정을 최대한 연속된 시간으로 배치합니다.
    /// DB 조회와 저장은 수행하지 않습니다.
    /// </summary>
    public sealed class ScheduleAllocationCalculator
    {
        /// <summary>
        /// 계산 입력을 검증하고 일일 권장량 기반 선행 배치를 수행하여 DB 저장 전 미리보기를 만듭니다.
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
            Dictionary<int, Dictionary<DateTime, int>>
                eligibleCapacityMinutesByScheduleId =
                orderedSchedules.ToDictionary(
                    schedule => schedule.ScheduleId,
                    schedule => GetEligibleDateCapacities(
                        schedule,
                        input.Settings,
                        input.RecalculationBoundary,
                        input.ThroughDate,
                        input.ExcludedDates,
                        input.FixedSchedules,
                        input.PreservedAllocations));

            Dictionary<DateTime, Dictionary<int, int>> targetMinutesByDate =
                CreateDailyAllocationTargets(
                    orderedSchedules,
                    unallocatedMinutesByScheduleId,
                    eligibleCapacityMinutesByScheduleId,
                    input.Settings,
                    input.RecalculationBoundary,
                    input.FixedSchedules,
                    input.ExcludedDates,
                    input.PreservedAllocations);
            List<DailyAllocation> generatedAllocations =
                CreateAllocationsFromDailyTargets(
                    orderedSchedules,
                    targetMinutesByDate,
                    input.Settings,
                    input.RecalculationBoundary,
                    input.FixedSchedules,
                    input.ExcludedDates,
                    input.PreservedAllocations);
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
        /// 날짜마다 일정별 권장량과 추가량을 계산해 실제 시각 배치 전 목표분량을 만듭니다.
        /// </summary>
        private static Dictionary<DateTime, Dictionary<int, int>>
            CreateDailyAllocationTargets(
                IReadOnlyList<Schedule> orderedSchedules,
                Dictionary<int, int> unallocatedMinutesByScheduleId,
                IReadOnlyDictionary<int, Dictionary<DateTime, int>>
                    eligibleCapacityMinutesByScheduleId,
                PlannerSettings settings,
                DateTime recalculationBoundary,
                IReadOnlyCollection<FixedSchedule> fixedSchedules,
                IReadOnlyCollection<ExcludedDate> excludedDates,
                IReadOnlyCollection<DailyAllocation> preservedAllocations)
        {
            Dictionary<DateTime, Dictionary<int, int>> targetsByDate = new();
            List<DateTime> calculationDates =
                eligibleCapacityMinutesByScheduleId.Values
                .SelectMany(capacities => capacities.Keys)
                .Distinct()
                .OrderBy(date => date)
                .ToList();
            Dictionary<int, int> remainingUsableCapacityByScheduleId =
                eligibleCapacityMinutesByScheduleId.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value.Values.Sum());

            foreach (DateTime date in calculationDates)
            {
                List<Schedule> candidateSchedules = orderedSchedules
                    .Where(schedule =>
                        eligibleCapacityMinutesByScheduleId[schedule.ScheduleId]
                            .ContainsKey(date.Date))
                    .ToList();
                List<Schedule> recommendationSchedules = candidateSchedules
                    .OrderBy(schedule =>
                        remainingUsableCapacityByScheduleId[schedule.ScheduleId])
                    .ThenBy(schedule => schedule.Deadline.Date)
                    .ThenByDescending(schedule => schedule.Priority)
                    .ThenBy(schedule => schedule.StartDate.Date)
                    .ThenBy(schedule => schedule.CreatedAt)
                    .ThenBy(schedule => schedule.ScheduleId)
                    .ToList();
                Dictionary<int, int> targetsForDate =
                    candidateSchedules.ToDictionary(
                        schedule => schedule.ScheduleId,
                        _ => 0);

                // 권장량 배치: 사용할 수 있는 날짜가 적은 일정을 먼저 보호하고 같은 조건은 공식 순서를 유지합니다.
                foreach (Schedule schedule in recommendationSchedules)
                {
                    int scheduleId = schedule.ScheduleId;
                    int remainingMinutes =
                        unallocatedMinutesByScheduleId[scheduleId];

                    if (remainingMinutes <= 0)
                    {
                        continue;
                    }

                    int currentDateCapacity =
                        eligibleCapacityMinutesByScheduleId[scheduleId][date.Date];
                    int remainingCapacity =
                        remainingUsableCapacityByScheduleId[scheduleId];
                    int recommendedMinutes = GetRecommendedMinutesForDate(
                        remainingMinutes,
                        currentDateCapacity,
                        remainingCapacity,
                        settings.AllocationUnitMinutes);
                    int addedMinutes = AddTargetMinutesWhileAvailable(
                        schedule,
                        recommendedMinutes,
                        date,
                        targetsForDate,
                        orderedSchedules,
                        settings,
                        recalculationBoundary,
                        fixedSchedules,
                        excludedDates,
                        preservedAllocations);

                    unallocatedMinutesByScheduleId[scheduleId] -= addedMinutes;
                }

                // 추가 배치: 해당 날짜의 남은 공간에 공식 일정 순서대로 아직 남은 작업을 당겨 넣습니다.
                foreach (Schedule schedule in candidateSchedules)
                {
                    int scheduleId = schedule.ScheduleId;
                    int remainingMinutes =
                        unallocatedMinutesByScheduleId[scheduleId];

                    if (remainingMinutes <= 0)
                    {
                        continue;
                    }

                    int addedMinutes = AddTargetMinutesWhileAvailable(
                        schedule,
                        remainingMinutes,
                        date,
                        targetsForDate,
                        orderedSchedules,
                        settings,
                        recalculationBoundary,
                        fixedSchedules,
                        excludedDates,
                        preservedAllocations);

                    unallocatedMinutesByScheduleId[scheduleId] -= addedMinutes;
                }

                Dictionary<int, int> nonZeroTargets = targetsForDate
                    .Where(pair => pair.Value > 0)
                    .ToDictionary(pair => pair.Key, pair => pair.Value);

                if (nonZeroTargets.Count > 0)
                {
                    targetsByDate[date.Date] = nonZeroTargets;
                }

                foreach (Schedule schedule in candidateSchedules)
                {
                    int scheduleId = schedule.ScheduleId;
                    remainingUsableCapacityByScheduleId[scheduleId] -=
                        eligibleCapacityMinutesByScheduleId[scheduleId][date.Date];
                }
            }

            return targetsByDate;
        }

        /// <summary>
        /// 남은 실제 가용분 중 오늘의 비율만큼 권장하고 배치 단위로 올립니다.
        /// </summary>
        private static int GetRecommendedMinutesForDate(
            int remainingMinutes,
            int currentDateCapacity,
            int remainingCapacity,
            int allocationUnitMinutes)
        {
            if (remainingMinutes <= 0 ||
                currentDateCapacity <= 0 ||
                remainingCapacity <= 0)
            {
                return 0;
            }

            int proportionalMinutes = (int)Math.Min(
                remainingMinutes,
                ((long)remainingMinutes * currentDateCapacity +
                 remainingCapacity - 1) /
                remainingCapacity);
            int roundedMinutes =
                ((proportionalMinutes + allocationUnitMinutes - 1) /
                 allocationUnitMinutes) *
                allocationUnitMinutes;

            return Math.Min(remainingMinutes, roundedMinutes);
        }

        /// <summary>
        /// 요청 분량을 배치 단위별로 목표에 더하고 날짜 전체 목표가 실제로 들어가는 경우만 확정합니다.
        /// </summary>
        private static int AddTargetMinutesWhileAvailable(
            Schedule schedule,
            int requestedMinutes,
            DateTime date,
            Dictionary<int, int> targetsForDate,
            IReadOnlyList<Schedule> orderedSchedules,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            IReadOnlyCollection<DailyAllocation> preservedAllocations)
        {
            int addedMinutes = 0;
            int scheduleId = schedule.ScheduleId;

            while (addedMinutes < requestedMinutes)
            {
                int nextMinutes = GetNextAllocationMinutes(
                    requestedMinutes - addedMinutes,
                    settings.AllocationUnitMinutes);
                targetsForDate[scheduleId] += nextMinutes;

                if (!CanPackDailyTargets(
                    date,
                    targetsForDate,
                    orderedSchedules,
                    settings,
                    recalculationBoundary,
                    fixedSchedules,
                    excludedDates,
                    preservedAllocations))
                {
                    targetsForDate[scheduleId] -= nextMinutes;

                    int remainingRequestMinutes = requestedMinutes - addedMinutes;
                    int finalRemainderMinutes =
                        remainingRequestMinutes % settings.AllocationUnitMinutes;

                    // 완전한 배치 단위가 들어가지 않아도 마지막 짧은 잔여시간은 독립적으로 들어갈 수 있습니다.
                    if (nextMinutes == settings.AllocationUnitMinutes &&
                        finalRemainderMinutes > 0)
                    {
                        targetsForDate[scheduleId] += finalRemainderMinutes;

                        if (CanPackDailyTargets(
                            date,
                            targetsForDate,
                            orderedSchedules,
                            settings,
                            recalculationBoundary,
                            fixedSchedules,
                            excludedDates,
                            preservedAllocations))
                        {
                            addedMinutes += finalRemainderMinutes;
                            continue;
                        }

                        targetsForDate[scheduleId] -= finalRemainderMinutes;
                    }

                    break;
                }

                addedMinutes += nextMinutes;
            }

            return addedMinutes;
        }

        /// <summary>
        /// 날짜별 전체 목표를 복사본에 공식 일정 순서로 배치해 실제 수용 가능 여부를 검사합니다.
        /// </summary>
        private static bool CanPackDailyTargets(
            DateTime date,
            IReadOnlyDictionary<int, int> targetsForDate,
            IReadOnlyList<Schedule> orderedSchedules,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            IReadOnlyCollection<DailyAllocation> preservedAllocations)
        {
            List<DailyAllocation> simulatedOccupied =
                preservedAllocations.ToList();
            List<DailyAllocation> simulatedGenerated = new();

            return TryAllocateDailyTargets(
                date,
                targetsForDate,
                orderedSchedules,
                settings,
                recalculationBoundary,
                fixedSchedules,
                excludedDates,
                simulatedOccupied,
                simulatedGenerated);
        }

        /// <summary>
        /// 날짜별 목표에서 완전한 배치 단위를 먼저 놓고 배치 단위보다 짧은 최종 잔여시간을 뒤에 놓습니다.
        /// 각 단계 안에서는 공식 일정 순서를 그대로 유지합니다.
        /// </summary>
        private static bool TryAllocateDailyTargets(
            DateTime date,
            IReadOnlyDictionary<int, int> targetsForDate,
            IReadOnlyList<Schedule> orderedSchedules,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            List<DailyAllocation> occupiedAllocations,
            List<DailyAllocation> generatedAllocations)
        {
            if (!TryAllocateDailyTargetPhase(
                date,
                targetsForDate,
                orderedSchedules,
                settings,
                recalculationBoundary,
                fixedSchedules,
                excludedDates,
                occupiedAllocations,
                generatedAllocations,
                allocateFullUnits: true))
            {
                return false;
            }

            return TryAllocateDailyTargetPhase(
                date,
                targetsForDate,
                orderedSchedules,
                settings,
                recalculationBoundary,
                fixedSchedules,
                excludedDates,
                occupiedAllocations,
                generatedAllocations,
                allocateFullUnits: false);
        }

        /// <summary>
        /// 한 날짜의 목표분량에서 완전한 배치 단위 또는 마지막 잔여시간 중 한 단계만 실제 시간에 배치합니다.
        /// </summary>
        private static bool TryAllocateDailyTargetPhase(
            DateTime date,
            IReadOnlyDictionary<int, int> targetsForDate,
            IReadOnlyList<Schedule> orderedSchedules,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            List<DailyAllocation> occupiedAllocations,
            List<DailyAllocation> generatedAllocations,
            bool allocateFullUnits)
        {
            int allocationUnitMinutes = settings.AllocationUnitMinutes;

            if (!allocateFullUnits)
            {
                return TryAllocateDailyRemainders(
                    date,
                    targetsForDate,
                    orderedSchedules,
                    settings,
                    recalculationBoundary,
                    fixedSchedules,
                    excludedDates,
                    occupiedAllocations,
                    generatedAllocations);
            }

            foreach (Schedule schedule in orderedSchedules)
            {
                if (!targetsForDate.TryGetValue(
                        schedule.ScheduleId,
                        out int targetMinutes) ||
                    targetMinutes <= 0)
                {
                    continue;
                }

                int fullUnitMinutes =
                    (targetMinutes / allocationUnitMinutes) *
                    allocationUnitMinutes;
                int phaseMinutes = allocateFullUnits
                    ? fullUnitMinutes
                    : targetMinutes - fullUnitMinutes;

                if (phaseMinutes <= 0)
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
                    phaseMinutes);

                if (allocatedMinutes != phaseMinutes)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 한 날짜의 배치 단위보다 짧은 잔여 작업을 큰 작업부터 시험 배치합니다.
        /// 막힌 경우 직전 선택을 되돌려 실제로 가능한 조합을 놓치지 않습니다.
        /// </summary>
        private static bool TryAllocateDailyRemainders(
            DateTime date,
            IReadOnlyDictionary<int, int> targetsForDate,
            IReadOnlyList<Schedule> orderedSchedules,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            List<DailyAllocation> occupiedAllocations,
            List<DailyAllocation> generatedAllocations)
        {
            int allocationUnitMinutes = settings.AllocationUnitMinutes;
            List<(Schedule Schedule, int Minutes, int Order)> requests =
                orderedSchedules
                    .Select((schedule, order) =>
                    {
                        targetsForDate.TryGetValue(
                            schedule.ScheduleId,
                            out int targetMinutes);

                        return (
                            Schedule: schedule,
                            Minutes: targetMinutes % allocationUnitMinutes,
                            Order: order);
                    })
                    .Where(request => request.Minutes > 0)
                    .OrderByDescending(request => request.Minutes)
                    .ThenBy(request => request.Order)
                    .ToList();

            return TryPlaceDailyRemainder(
                requestIndex: 0,
                requests,
                date,
                settings,
                recalculationBoundary,
                fixedSchedules,
                excludedDates,
                occupiedAllocations,
                generatedAllocations,
                failedStates: new HashSet<string>());
        }

        /// <summary>잔여 작업 한 건씩 모든 빈 구간을 시험하고 실패한 선택은 되돌립니다.</summary>
        private static bool TryPlaceDailyRemainder(
            int requestIndex,
            IReadOnlyList<(Schedule Schedule, int Minutes, int Order)> requests,
            DateTime date,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            List<DailyAllocation> occupiedAllocations,
            List<DailyAllocation> generatedAllocations,
            HashSet<string> failedStates)
        {
            if (requestIndex >= requests.Count)
            {
                return true;
            }

            (Schedule schedule, int minutes, _) = requests[requestIndex];

            if (!TryGetEffectiveAvailableWindow(
                    schedule,
                    settings,
                    date,
                    recalculationBoundary,
                    excludedDates,
                    out TimeSpan availableStartTime,
                    out TimeSpan availableEndTime))
            {
                return false;
            }

            string stateKey = CreateRemainderPackingStateKey(
                requestIndex,
                date,
                availableStartTime,
                availableEndTime,
                fixedSchedules,
                occupiedAllocations);

            if (failedStates.Contains(stateKey))
            {
                return false;
            }

            foreach (TimeSpan slotStartTime in GetAvailableSlotStarts(
                         date,
                         availableStartTime,
                         availableEndTime,
                         fixedSchedules,
                         occupiedAllocations,
                         minutes))
            {
                DailyAllocation allocation = CreateAllocation(
                    schedule.ScheduleId,
                    date,
                    slotStartTime,
                    minutes);
                occupiedAllocations.Add(allocation);
                generatedAllocations.Add(allocation);

                if (TryPlaceDailyRemainder(
                    requestIndex + 1,
                    requests,
                    date,
                    settings,
                    recalculationBoundary,
                    fixedSchedules,
                    excludedDates,
                    occupiedAllocations,
                    generatedAllocations,
                    failedStates))
                {
                    return true;
                }

                generatedAllocations.RemoveAt(generatedAllocations.Count - 1);
                occupiedAllocations.RemoveAt(occupiedAllocations.Count - 1);
            }

            failedStates.Add(stateKey);
            return false;
        }

        /// <summary>
        /// 같은 요청 단계와 동일한 빈 구간 길이 조합을 하나의 상태로 묶어
        /// 동일 크기 빈칸의 순열을 반복 탐색하지 않습니다.
        /// </summary>
        private static string CreateRemainderPackingStateKey(
            int requestIndex,
            DateTime date,
            TimeSpan availableStartTime,
            TimeSpan availableEndTime,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<DailyAllocation> occupiedAllocations)
        {
            List<(TimeSpan StartTime, TimeSpan EndTime)> occupiedIntervals =
                GetMergedOccupiedIntervals(
                    date,
                    availableStartTime,
                    availableEndTime,
                    fixedSchedules,
                    occupiedAllocations);
            List<int> freeMinutes = new();
            TimeSpan currentStartTime = availableStartTime;

            foreach ((TimeSpan StartTime, TimeSpan EndTime) interval
                     in occupiedIntervals)
            {
                if (currentStartTime < interval.StartTime)
                {
                    freeMinutes.Add((int)(interval.StartTime - currentStartTime)
                        .TotalMinutes);
                }

                if (interval.EndTime > currentStartTime)
                {
                    currentStartTime = interval.EndTime;
                }
            }

            if (currentStartTime < availableEndTime)
            {
                freeMinutes.Add((int)(availableEndTime - currentStartTime)
                    .TotalMinutes);
            }

            freeMinutes.Sort();
            return $"{requestIndex}:{string.Join(',', freeMinutes)}";
        }

        /// <summary>
        /// 확정된 날짜별 목표분량을 실제 빈 시간에 일정별로 배치해 가능한 한 연속 구간을 만듭니다.
        /// </summary>
        private static List<DailyAllocation> CreateAllocationsFromDailyTargets(
            IReadOnlyList<Schedule> orderedSchedules,
            IReadOnlyDictionary<DateTime, Dictionary<int, int>> targetsByDate,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            IReadOnlyCollection<DailyAllocation> preservedAllocations)
        {
            List<DailyAllocation> occupiedAllocations =
                preservedAllocations.ToList();
            List<DailyAllocation> generatedAllocations = new();

            foreach (KeyValuePair<DateTime, Dictionary<int, int>> dateTargets
                     in targetsByDate.OrderBy(pair => pair.Key))
            {
                bool allTargetsAllocated = TryAllocateDailyTargets(
                    dateTargets.Key,
                    dateTargets.Value,
                    orderedSchedules,
                    settings,
                    recalculationBoundary,
                    fixedSchedules,
                    excludedDates,
                    occupiedAllocations,
                    generatedAllocations);

                if (!allTargetsAllocated)
                {
                    throw new InvalidOperationException(
                        "검증한 날짜별 자동배치 목표분량을 실제 시간표에 모두 배치하지 못했습니다.");
                }
            }

            return generatedAllocations;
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
        /// 시작일·계산 범위·요일·제외일·기존 점유를 반영해 날짜별 실제 가용분을 반환합니다.
        /// </summary>
        private static Dictionary<DateTime, int> GetEligibleDateCapacities(
            Schedule schedule,
            PlannerSettings settings,
            DateTime recalculationBoundary,
            DateTime throughDate,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<DailyAllocation> preservedAllocations)
        {
            DateTime firstDate = schedule.StartDate.Date >
                                 recalculationBoundary.Date
                ? schedule.StartDate.Date
                : recalculationBoundary.Date;
            DateTime lastDate = GetLastAllocationDate(
                schedule,
                throughDate);
            Dictionary<DateTime, int> capacities = new();

            for (DateTime date = firstDate;
                 date <= lastDate;
                 date = date.AddDays(1))
            {
                int usableMinutes = GetUsableMinutesOnDate(
                    schedule,
                    settings,
                    date,
                    recalculationBoundary,
                    excludedDates,
                    fixedSchedules,
                    preservedAllocations);

                if (usableMinutes > 0)
                {
                    capacities[date.Date] = usableMinutes;
                }
            }

            return capacities;
        }

        /// <summary>기존 점유 구간을 제외한 날짜별 실제 가용분을 계산합니다.</summary>
        private static int GetUsableMinutesOnDate(
            Schedule schedule,
            PlannerSettings settings,
            DateTime date,
            DateTime recalculationBoundary,
            IReadOnlyCollection<ExcludedDate> excludedDates,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<DailyAllocation> preservedAllocations)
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

            int occupiedMinutes = GetMergedOccupiedIntervals(
                    date,
                    availableStartTime,
                    availableEndTime,
                    fixedSchedules,
                    preservedAllocations)
                .Sum(interval =>
                    (int)(interval.EndTime - interval.StartTime).TotalMinutes);
            int windowMinutes =
                (int)(availableEndTime - availableStartTime).TotalMinutes;

            return Math.Max(0, windowMinutes - occupiedMinutes);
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
                recalculationBoundary);

            return availableStartTime < availableEndTime;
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

        /// <summary>요청한 길이가 들어가는 각 빈 구간의 첫 시작 시각을 반환합니다.</summary>
        private static List<TimeSpan> GetAvailableSlotStarts(
            DateTime date,
            TimeSpan availableStartTime,
            TimeSpan availableEndTime,
            IReadOnlyCollection<FixedSchedule> fixedSchedules,
            IReadOnlyCollection<DailyAllocation> occupiedAllocations,
            int allocationMinutes)
        {
            List<TimeSpan> starts = new();
            TimeSpan allocationDuration = TimeSpan.FromMinutes(allocationMinutes);

            if (allocationMinutes <= 0 || availableStartTime >= availableEndTime)
            {
                return starts;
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
                if (currentStartTime + allocationDuration <= occupiedInterval.StartTime)
                {
                    starts.Add(currentStartTime);
                }

                if (occupiedInterval.EndTime > currentStartTime)
                {
                    currentStartTime = occupiedInterval.EndTime;
                }
            }

            if (currentStartTime + allocationDuration <= availableEndTime)
            {
                starts.Add(currentStartTime);
            }

            return starts;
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
        /// 재계산 기준일에는 이미 지난 시간을 제외하고 다음 온전한 분부터 시작합니다.
        /// </summary>
        private static TimeSpan GetEffectiveAvailableStartTime(
            DateTime date,
            TimeSpan availableStartTime,
            DateTime planningStartDate)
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
