using MySqlConnector;
using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

/// <summary>
/// MainForm에서 선택한 날짜의 고정일정과 자동배치 결과를 보여줍니다.
/// 자동일정은 오늘과 과거 날짜에 한해 완료·부분완료·미완료 결과를 입력할 수 있습니다.
/// </summary>
public partial class SelectedDayScheduleControl : UserControl
{
    private readonly CalendarService? calendarService;
    private readonly DailyAllocationService? dailyAllocationService;

    private DateTime selectedDate = DateTime.Today;
    private bool isBusy;
    private int loadRequestVersion;

    /// <summary>
    /// 완료 상태가 저장되어 MainForm의 달력과 요약을 다시 조회해야 할 때 발생합니다.
    /// </summary>
    public event EventHandler? DataChanged;

    /// <summary>
    /// 고정일정의 수정·취소 화면으로 이동해야 할 때 MainForm에 알립니다.
    /// 실제 수정과 취소는 일정 관리 담당 Control에서 처리합니다.
    /// </summary>
    public event EventHandler? ScheduleManagementRequested;

    /// <summary>
    /// 선택 날짜를 기본값으로 새 일정을 추가해야 할 때 MainForm에 알립니다.
    /// 실제 일정 추가 Form 연결은 다른 조원 화면이 병합된 뒤 MainForm에서 담당합니다.
    /// </summary>
    public event EventHandler? ScheduleAddRequested;

    /// <summary>Windows Forms Designer가 사용하는 기본 생성자입니다.</summary>
    public SelectedDayScheduleControl()
    {
        InitializeComponent();
        ApplyTheme();
        scheduleListPanel.Resize += ScheduleListPanel_Resize;
        ShowEmptyMessage("날짜를 선택해 주세요.");
    }

    /// <summary>날짜 조회와 자동일정 결과 처리에 필요한 Service를 전달받습니다.</summary>
    public SelectedDayScheduleControl(
        CalendarService? calendarService,
        DailyAllocationService? dailyAllocationService)
        : this()
    {
        this.calendarService = calendarService;
        this.dailyAllocationService = dailyAllocationService;
    }

    /// <summary>
    /// 선택한 날짜의 자동일정과 고정일정을 조회해 시간순으로 표시합니다.
    /// </summary>
    public async Task LoadDateAsync(
        DateTime date,
        bool showErrorMessage = true)
    {
        int requestVersion = ++loadRequestVersion;
        selectedDate = date.Date;
        selectedDateLabel.Text =
            $"{selectedDate:yyyy년 M월 d일} ({GetKoreanDayName(selectedDate.DayOfWeek)})";

        if (calendarService is null)
        {
            ShowEmptyMessage("일정 조회 Service가 연결되지 않았습니다.");
            return;
        }

        SetBusyState(true);
        ShowEmptyMessage("일정을 불러오는 중입니다.");

        try
        {
            List<CalendarEntry> entries =
                await calendarService.GetByDateAsync(selectedDate);

            if (requestVersion != loadRequestVersion)
            {
                return;
            }

            if (entries.Count == 0)
            {
                ShowEmptyMessage("이 날짜에는 표시할 일정이 없습니다.");
                return;
            }

            RenderEntries(entries);
        }
        catch (MySqlException exception)
        {
            if (requestVersion != loadRequestVersion)
            {
                return;
            }

            ShowEmptyMessage("DB에서 일정을 불러오지 못했습니다.");
            if (showErrorMessage)
            {
                ShowErrorMessage("일정 조회 실패", exception.Message);
            }
        }
        catch (InvalidOperationException exception)
        {
            if (requestVersion != loadRequestVersion)
            {
                return;
            }

            ShowEmptyMessage("일정을 불러오지 못했습니다.");
            if (showErrorMessage)
            {
                ShowErrorMessage("일정 조회 실패", exception.Message);
            }
        }
        finally
        {
            if (requestVersion == loadRequestVersion)
            {
                SetBusyState(false);
            }
        }
    }

    private void ApplyTheme()
    {
        BackColor = UiTheme.Surface;
        selectedDateLabel.Font = UiTheme.HeadingFont;
        selectedDateLabel.ForeColor = UiTheme.Text;
        dateHintLabel.Font = UiTheme.SmallFont;
        dateHintLabel.ForeColor = UiTheme.Muted;
        UiTheme.StylePrimaryButton(addScheduleButton);
        featuredPanel.BackColor = UiTheme.AutoSoft;
        featuredCaptionLabel.Font = UiTheme.SmallFont;
        featuredCaptionLabel.ForeColor = UiTheme.Muted;
        featuredTitleLabel.Font = UiTheme.HeadingFont;
        featuredTitleLabel.ForeColor = UiTheme.Text;
        featuredMetaLabel.Font = UiTheme.SmallFont;
        featuredMetaLabel.ForeColor = UiTheme.Muted;
        timelineTitleLabel.Font = UiTheme.HeadingFont;
        timelineTitleLabel.ForeColor = UiTheme.Text;
    }

    private void AddScheduleButton_Click(object? sender, EventArgs e)
    {
        ScheduleAddRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ShowEmptyMessage(string message)
    {
        featuredTitleLabel.Text = "등록된 일정이 없습니다";
        featuredMetaLabel.Text = "이 날짜에는 표시할 일정이 없습니다";
        featuredKindLabel.Text = "없음";
        featuredKindLabel.BackColor = UiTheme.Muted;

        scheduleListPanel.Controls.Clear();
        Label emptyLabel = new()
        {
            AutoSize = false,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Muted,
            Height = 70,
            Margin = new Padding(0),
            Name = "emptyScheduleLabel",
            Text = message,
            TextAlign = ContentAlignment.MiddleCenter,
            Width = GetEntryWidth()
        };
        scheduleListPanel.Controls.Add(emptyLabel);
    }

    private void RenderEntries(IReadOnlyList<CalendarEntry> entries)
    {
        scheduleListPanel.SuspendLayout();
        try
        {
            scheduleListPanel.Controls.Clear();
            CalendarEntry featuredEntry = GetFeaturedEntry(entries);
            ShowFeaturedEntry(featuredEntry);

            foreach (CalendarEntry entry in entries)
            {
                scheduleListPanel.Controls.Add(CreateEntryCard(entry));
            }
        }
        finally
        {
            scheduleListPanel.ResumeLayout(true);
        }
    }

    private CalendarEntry GetFeaturedEntry(IReadOnlyList<CalendarEntry> entries)
    {
        if (selectedDate == DateTime.Today)
        {
            TimeSpan currentTime = DateTime.Now.TimeOfDay;
            CalendarEntry? upcomingEntry = entries.FirstOrDefault(
                entry => entry.EndTime > currentTime);

            if (upcomingEntry is not null)
            {
                return upcomingEntry;
            }
        }

        return entries[0];
    }

    private void ShowFeaturedEntry(CalendarEntry entry)
    {
        featuredTitleLabel.Text = entry.Title;
        featuredMetaLabel.Text =
            $"{entry.StartTime:hh\\:mm}~{entry.EndTime:hh\\:mm} · {entry.CategoryName}";
        featuredKindLabel.Text = entry.IsFixedSchedule ? "고정" : "자동";
        featuredKindLabel.BackColor =
            entry.IsFixedSchedule ? UiTheme.Fixed : UiTheme.Auto;
        featuredPanel.BackColor =
            entry.IsFixedSchedule ? UiTheme.FixedSoft : UiTheme.AutoSoft;
    }

    private Control CreateEntryCard(CalendarEntry entry)
    {
        bool isAutomatic = !entry.IsFixedSchedule;
        bool canEnterResult = isAutomatic && entry.Date.Date <= DateTime.Today;
        int cardHeight = isAutomatic ? 184 : 158;
        Color accentColor = GetCategoryColor(
            entry.CategoryColorKey,
            entry.IsFixedSchedule ? UiTheme.Fixed : UiTheme.Auto);

        Panel card = new()
        {
            BackColor = entry.IsFixedSchedule
                ? UiTheme.FixedSoft
                : UiTheme.AutoSoft,
            Height = cardHeight,
            Margin = new Padding(0, 0, 0, 10),
            Name = $"scheduleCard{entry.EntryId}",
            Padding = new Padding(16, 10, 12, 10),
            Tag = entry,
            Width = GetEntryWidth()
        };

        Panel accentBar = new()
        {
            BackColor = accentColor,
            Dock = DockStyle.Left,
            Width = 5
        };

        Label timeLabel = new()
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(17, 13),
            Text = $"{entry.StartTime:hh\\:mm}~{entry.EndTime:hh\\:mm}"
        };

        Label kindLabel = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = true,
            BackColor = entry.IsFixedSchedule ? UiTheme.Fixed : UiTheme.Auto,
            Font = UiTheme.SmallFont,
            ForeColor = Color.White,
            Location = new Point(Math.Max(180, card.Width - 76), 10),
            Padding = new Padding(7, 3, 7, 3),
            Text = entry.IsFixedSchedule ? "고정" : GetStatusText(entry.Status)
        };

        Label titleLabel = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(17, 41),
            Size = new Size(Math.Max(160, card.Width - 34), 27),
            Text = entry.Title
        };

        Label categoryLabel = new()
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = accentColor,
            Location = new Point(17, 71),
            Text = $"● {entry.CategoryName}"
        };

        string memoText = string.IsNullOrWhiteSpace(entry.Memo)
            ? "메모 없음"
            : entry.Memo.Trim();
        Label memoLabel = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(17, 96),
            Size = new Size(Math.Max(160, card.Width - 34), 22),
            Text = memoText
        };

        card.Controls.Add(kindLabel);
        card.Controls.Add(timeLabel);
        card.Controls.Add(titleLabel);
        card.Controls.Add(categoryLabel);
        card.Controls.Add(memoLabel);
        card.Controls.Add(accentBar);

        if (isAutomatic)
        {
            Label progressLabel = new()
            {
                AutoSize = true,
                Font = UiTheme.SmallFont,
                ForeColor = UiTheme.Muted,
                Location = new Point(17, 121),
                Text = GetProgressText(entry)
            };
            card.Controls.Add(progressLabel);

            if (canEnterResult)
            {
                FlowLayoutPanel actionPanel = CreateResultActionPanel(entry);
                actionPanel.Location = new Point(13, 145);
                actionPanel.Width = Math.Max(210, card.Width - 26);
                card.Controls.Add(actionPanel);
            }
            else
            {
                Label futureHintLabel = new()
                {
                    AutoSize = true,
                    Font = UiTheme.SmallFont,
                    ForeColor = UiTheme.Muted,
                    Location = new Point(17, 151),
                    Text = "미래 일정은 결과를 입력할 수 없습니다."
                };
                card.Controls.Add(futureHintLabel);
            }
        }
        else
        {
            Button managementButton = CreateSmallButton(
                "수정·취소",
                primary: false);
            managementButton.Location = new Point(17, 121);
            managementButton.Click += (_, _) =>
                ScheduleManagementRequested?.Invoke(this, EventArgs.Empty);
            card.Controls.Add(managementButton);
        }

        return card;
    }

    private FlowLayoutPanel CreateResultActionPanel(CalendarEntry entry)
    {
        FlowLayoutPanel panel = new()
        {
            AutoSize = false,
            FlowDirection = FlowDirection.LeftToRight,
            Height = 34,
            Margin = new Padding(0),
            WrapContents = false
        };

        Button completeButton = CreateSmallButton("완료", primary: true);
        completeButton.Enabled = entry.Status != AllocationStatus.Completed;
        completeButton.Click += async (_, _) =>
            await UpdateExecutionAsync(entry, ExecutionAction.Complete);

        Button partialButton = CreateSmallButton("부분완료", primary: false);
        partialButton.Enabled =
            entry.Status != AllocationStatus.Partial
            && entry.AllocatedMinutes.GetValueOrDefault() > 1;
        partialButton.Click += async (_, _) =>
            await UpdateExecutionAsync(entry, ExecutionAction.Partial);

        Button incompleteButton = CreateSmallButton("미완료", primary: false);
        incompleteButton.Enabled = entry.Status != AllocationStatus.Incomplete;
        incompleteButton.Click += async (_, _) =>
            await UpdateExecutionAsync(entry, ExecutionAction.Incomplete);

        panel.Controls.Add(completeButton);
        panel.Controls.Add(partialButton);
        panel.Controls.Add(incompleteButton);
        return panel;
    }

    private async Task UpdateExecutionAsync(
        CalendarEntry entry,
        ExecutionAction action)
    {
        if (dailyAllocationService is null || isBusy)
        {
            if (dailyAllocationService is null)
            {
                ShowErrorMessage(
                    "결과 처리 불가",
                    "자동일정 결과 처리 Service가 연결되지 않았습니다.");
            }
            return;
        }

        if (entry.Date.Date > DateTime.Today)
        {
            ShowErrorMessage(
                "결과 처리 불가",
                "미래 날짜에 배정된 자동 일정은 아직 처리할 수 없습니다.");
            return;
        }

        int? partialMinutes = null;
        if (action == ExecutionAction.Partial)
        {
            partialMinutes = ShowPartialCompletionDialog(entry);
            if (!partialMinutes.HasValue)
            {
                return;
            }
        }

        if (action == ExecutionAction.Incomplete)
        {
            DialogResult confirmation = MessageBox.Show(
                this,
                "선택한 자동일정을 미완료로 처리하시겠습니까?",
                "미완료 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }
        }

        SetBusyState(true);
        try
        {
            bool updated = action switch
            {
                ExecutionAction.Complete =>
                    await dailyAllocationService.CompleteAsync(entry.EntryId),
                ExecutionAction.Partial =>
                    await dailyAllocationService.CompletePartiallyAsync(
                        entry.EntryId,
                        partialMinutes!.Value),
                _ =>
                    await dailyAllocationService.MarkIncompleteAsync(entry.EntryId)
            };

            if (!updated)
            {
                ShowErrorMessage(
                    "결과 처리 실패",
                    "처리할 자동일정을 찾지 못했습니다. 화면을 새로 조회해 주세요.");
                return;
            }
        }
        catch (ArgumentException exception)
        {
            ShowErrorMessage("입력값 확인", exception.Message);
            return;
        }
        catch (InvalidOperationException exception)
        {
            ShowErrorMessage("결과 처리 실패", exception.Message);
            return;
        }
        catch (MySqlException exception)
        {
            ShowErrorMessage("DB 저장 실패", exception.Message);
            return;
        }
        finally
        {
            SetBusyState(false);
        }

        await LoadDateAsync(selectedDate);
        DataChanged?.Invoke(this, EventArgs.Empty);
    }

    private int? ShowPartialCompletionDialog(CalendarEntry entry)
    {
        int maximumMinutes = Math.Max(
            1,
            entry.AllocatedMinutes.GetValueOrDefault() - 1);
        int currentMinutes = entry.CompletedMinutes.GetValueOrDefault();
        int initialMinutes = currentMinutes > 0
            ? Math.Min(currentMinutes, maximumMinutes)
            : Math.Min(30, maximumMinutes);

        using Form dialog = new()
        {
            AcceptButton = null,
            AutoScaleMode = AutoScaleMode.Font,
            ClientSize = new Size(360, 165),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.CenterParent,
            Text = "부분완료 시간 입력"
        };

        Label descriptionLabel = new()
        {
            AutoSize = false,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Text,
            Location = new Point(20, 18),
            Size = new Size(320, 42),
            Text =
                $"'{entry.Title}'에서 실제 완료한 시간을 분 단위로 입력하세요.\r\n"
                + $"배정시간: {entry.AllocatedMinutes.GetValueOrDefault()}분"
        };

        NumericUpDown minutesInput = new()
        {
            Font = UiTheme.BodyFont,
            Increment = 30,
            Location = new Point(20, 70),
            Maximum = maximumMinutes,
            Minimum = 1,
            Size = new Size(130, 30),
            TextAlign = HorizontalAlignment.Right,
            Value = initialMinutes
        };

        Label unitLabel = new()
        {
            AutoSize = true,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(158, 75),
            Text = "분"
        };

        Button okButton = new()
        {
            DialogResult = DialogResult.OK,
            Location = new Point(166, 116),
            Size = new Size(82, 34),
            Text = "적용"
        };
        UiTheme.StylePrimaryButton(okButton);

        Button cancelButton = new()
        {
            DialogResult = DialogResult.Cancel,
            Location = new Point(258, 116),
            Size = new Size(82, 34),
            Text = "취소"
        };
        UiTheme.StyleSecondaryButton(cancelButton);

        dialog.AcceptButton = okButton;
        dialog.CancelButton = cancelButton;
        dialog.Controls.Add(descriptionLabel);
        dialog.Controls.Add(minutesInput);
        dialog.Controls.Add(unitLabel);
        dialog.Controls.Add(okButton);
        dialog.Controls.Add(cancelButton);

        return dialog.ShowDialog(this) == DialogResult.OK
            ? Decimal.ToInt32(minutesInput.Value)
            : null;
    }

    private static Button CreateSmallButton(string text, bool primary)
    {
        Button button = new()
        {
            AutoSize = false,
            Height = 30,
            Margin = new Padding(4, 0, 0, 0),
            Text = text,
            UseVisualStyleBackColor = false,
            Width = text.Length > 4 ? 82 : 66
        };

        if (primary)
        {
            UiTheme.StylePrimaryButton(button);
        }
        else
        {
            UiTheme.StyleSecondaryButton(button);
        }

        return button;
    }

    private void ScheduleListPanel_Resize(object? sender, EventArgs e)
    {
        int width = GetEntryWidth();
        foreach (Control control in scheduleListPanel.Controls)
        {
            control.Width = width;
        }
    }

    private int GetEntryWidth()
    {
        int scrollBarWidth = scheduleListPanel.VerticalScroll.Visible
            ? SystemInformation.VerticalScrollBarWidth
            : 0;
        return Math.Max(
            200,
            scheduleListPanel.ClientSize.Width - scrollBarWidth - 2);
    }

    private void SetBusyState(bool busy)
    {
        isBusy = busy;
        UseWaitCursor = busy;
    }

    private static string GetProgressText(CalendarEntry entry)
    {
        int allocatedMinutes = entry.AllocatedMinutes.GetValueOrDefault();
        int completedMinutes = entry.CompletedMinutes.GetValueOrDefault();
        return $"배정 {FormatMinutes(allocatedMinutes)} · 완료 {FormatMinutes(completedMinutes)}";
    }

    private static string GetStatusText(AllocationStatus? status)
    {
        return status switch
        {
            AllocationStatus.Partial => "부분완료",
            AllocationStatus.Completed => "완료",
            AllocationStatus.Incomplete => "미완료",
            _ => "예정"
        };
    }

    private static string FormatMinutes(int minutes)
    {
        int safeMinutes = Math.Max(0, minutes);
        int hours = safeMinutes / 60;
        int remainingMinutes = safeMinutes % 60;

        if (hours == 0)
        {
            return $"{remainingMinutes}분";
        }

        return remainingMinutes == 0
            ? $"{hours}시간"
            : $"{hours}시간 {remainingMinutes}분";
    }

    private static Color GetCategoryColor(string? colorKey, Color fallback)
    {
        if (string.IsNullOrWhiteSpace(colorKey))
        {
            return fallback;
        }

        try
        {
            return ColorTranslator.FromHtml(colorKey);
        }
        catch (Exception)
        {
            return fallback;
        }
    }

    private static string GetKoreanDayName(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Sunday => "일",
            DayOfWeek.Monday => "월",
            DayOfWeek.Tuesday => "화",
            DayOfWeek.Wednesday => "수",
            DayOfWeek.Thursday => "목",
            DayOfWeek.Friday => "금",
            _ => "토"
        };
    }

    private void ShowErrorMessage(string title, string message)
    {
        MessageBox.Show(
            this,
            message,
            title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private enum ExecutionAction
    {
        Complete,
        Partial,
        Incomplete
    }
}
