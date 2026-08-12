using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class MainForm : Form
{
    private Panel homePagePanel = null!;
    private Panel schedulesPagePanel = null!;
    private Panel allocationPagePanel = null!;

    private Label selectedDateLabel = null!;
    private Label featuredTitleLabel = null!;
    private Label featuredMetaLabel = null!;
    private Label featuredKindLabel = null!;
    private Panel dailyTimelinePanel = null!;
    private TableLayoutPanel calendarGrid = null!;
    private Label calendarMonthLabel = null!;
    private ComboBox calendarYearComboBox = null!;
    private ComboBox calendarMonthComboBox = null!;
    private DataGridView automaticSchedulesGrid = null!;
    private DataGridView fixedSchedulesGrid = null!;
    private DataGridView? selectedScheduleGrid;
    private Button editScheduleButton = null!;
    private Button deleteScheduleButton = null!;
    private Button recalculateButton = null!;
    private Button automaticAllocationButton = null!;

    private bool todayScheduleDisplayed;
    private bool updatingCalendarSelectors;
    private DateTime displayedMonth = new(2026, 8, 1);
    private DateTime selectedCalendarDate = new(2026, 8, 11);

    public MainForm()
    {
        InitializeComponent();
        BuildPages();
        CategoryColorPalette.ColorsChanged += CategoryColorPalette_ColorsChanged;
        FormClosed += MainForm_FormClosed;
        ShowPage(homePagePanel, homeTabButton);
        UpdateSelectedDay(selectedCalendarDate);
    }

    private void BuildPages()
    {
        homePagePanel = BuildHomePage();
        schedulesPagePanel = BuildSchedulesPage();
        allocationPagePanel = BuildAllocationPage();

        contentHostPanel.Controls.Add(allocationPagePanel);
        contentHostPanel.Controls.Add(schedulesPagePanel);
        contentHostPanel.Controls.Add(homePagePanel);
    }

    private Panel BuildHomePage()
    {
        var page = CreatePagePanel("homePagePanel");
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var summary = CreateSummaryStrip(new[]
        {
            ("오늘 일정", "3개", "자동 2 · 고정 1", UiTheme.Brand),
            ("이번 주 배정", "17시간", "계획된 집중 시간", UiTheme.Auto),
            ("마감 임박", "2개", "3일 이내 확인 필요", UiTheme.Fixed),
            ("남은 가용시간", "6시간", "이번 주 기준", UiTheme.Success)
        });

        var body = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var calendarCard = BuildCalendarCard();
        calendarCard.Margin = new Padding(0, 0, 10, 0);
        var detailCard = BuildDayDetailCard();
        detailCard.Margin = new Padding(10, 0, 0, 0);
        body.Controls.Add(calendarCard, 0, 0);
        body.Controls.Add(detailCard, 1, 0);

        layout.Controls.Add(summary, 0, 0);
        layout.Controls.Add(body, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private Control BuildCalendarCard()
    {
        var card = CreateCard();
        card.Padding = new Padding(18);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var heading = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        calendarMonthLabel = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Text = "2026년 8월",
            TextAlign = ContentAlignment.MiddleLeft
        };
        var selectorPanel = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0),
            WrapContents = false
        };
        var previousMonthButton = CreateCalendarNavigationButton("‹");
        previousMonthButton.AccessibleName = "이전 달";
        previousMonthButton.Click += PreviousMonthButton_Click;

        calendarYearComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = UiTheme.SmallFont,
            Margin = new Padding(6, 4, 3, 0),
            Width = 76
        };
        for (var year = 2020; year <= 2035; year++)
        {
            calendarYearComboBox.Items.Add(year);
        }
        calendarYearComboBox.SelectedItem = displayedMonth.Year;

        calendarMonthComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = UiTheme.SmallFont,
            Margin = new Padding(3, 4, 6, 0),
            Width = 60
        };
        for (var month = 1; month <= 12; month++)
        {
            calendarMonthComboBox.Items.Add($"{month}월");
        }
        calendarMonthComboBox.SelectedIndex = displayedMonth.Month - 1;

        var nextMonthButton = CreateCalendarNavigationButton("›");
        nextMonthButton.AccessibleName = "다음 달";
        nextMonthButton.Click += NextMonthButton_Click;
        var legendLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(12, 9, 0, 0),
            Text = "● 카테고리 색상"
        };
        selectorPanel.Controls.Add(previousMonthButton);
        selectorPanel.Controls.Add(calendarYearComboBox);
        selectorPanel.Controls.Add(calendarMonthComboBox);
        selectorPanel.Controls.Add(nextMonthButton);
        selectorPanel.Controls.Add(legendLabel);
        calendarYearComboBox.SelectedIndexChanged += CalendarSelector_SelectedIndexChanged;
        calendarMonthComboBox.SelectedIndexChanged += CalendarSelector_SelectedIndexChanged;
        heading.Controls.Add(calendarMonthLabel, 0, 0);
        heading.Controls.Add(selectorPanel, 1, 0);

        var weekHeader = new TableLayoutPanel
        {
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        for (var column = 0; column < 7; column++)
        {
            weekHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
        }

        var weekNames = new[] { "일", "월", "화", "수", "목", "금", "토" };
        for (var column = 0; column < weekNames.Length; column++)
        {
            var dayName = new Label
            {
                Dock = DockStyle.Fill,
                Font = UiTheme.SmallFont,
                ForeColor = column == 0
                    ? Color.FromArgb(196, 72, 72)
                    : column == 6 ? UiTheme.Brand : UiTheme.Muted,
                Text = weekNames[column],
                TextAlign = ContentAlignment.MiddleCenter
            };
            weekHeader.Controls.Add(dayName, column, 0);
        }

        calendarGrid = new TableLayoutPanel
        {
            BackColor = UiTheme.Line,
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 6
        };
        for (var column = 0; column < 7; column++)
        {
            calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
        }

        for (var row = 0; row < 6; row++)
        {
            calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 6F));
        }

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(weekHeader, 0, 1);
        layout.Controls.Add(calendarGrid, 0, 2);
        card.Controls.Add(layout);
        RenderCalendar();
        return card;
    }

    private static Button CreateCalendarNavigationButton(string text)
    {
        var button = new Button
        {
            BackColor = UiTheme.Surface,
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(2),
            Size = new Size(34, 32),
            Text = text,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = UiTheme.Line;
        button.FlatAppearance.BorderSize = 1;
        return button;
    }

    private void RenderCalendar()
    {
        calendarGrid.SuspendLayout();
        var previousDayButtons = calendarGrid.Controls.Cast<Control>().ToArray();
        calendarGrid.Controls.Clear();
        foreach (var previousDayButton in previousDayButtons)
        {
            previousDayButton.Dispose();
        }

        calendarMonthLabel.Text = $"{displayedMonth:yyyy년 M월}";
        SyncCalendarSelectors();

        var firstDay = new DateTime(displayedMonth.Year, displayedMonth.Month, 1);
        var firstVisibleDate = firstDay.AddDays(-(int)firstDay.DayOfWeek);
        for (var index = 0; index < 42; index++)
        {
            var date = firstVisibleDate.AddDays(index);
            var isCurrentMonth = date.Year == displayedMonth.Year && date.Month == displayedMonth.Month;
            calendarGrid.Controls.Add(CreateCalendarDayButton(date, isCurrentMonth), index % 7, index / 7);
        }

        calendarGrid.ResumeLayout();
    }

    private Button CreateCalendarDayButton(DateTime date, bool isCurrentMonth)
    {
        var entries = GetStaticEntries(date)
            .Select(entry => (entry.Title, entry.Category))
            .ToArray();
        var button = new CalendarDayButton(date, isCurrentMonth, entries)
        {
            IsSelected = date.Date == selectedCalendarDate.Date,
            Tag = date
        };

        button.Click += CalendarDayButton_Click;
        button.MouseDown += CalendarDayButton_MouseDown;
        calendarToolTip.SetToolTip(button, GetCalendarToolTip(date));
        return button;
    }

    private void UpdateCalendarSelection()
    {
        foreach (var button in calendarGrid.Controls.OfType<CalendarDayButton>())
        {
            button.IsSelected = button.Date.Date == selectedCalendarDate.Date;
        }
    }

    private void SyncCalendarSelectors()
    {
        updatingCalendarSelectors = true;
        if (!calendarYearComboBox.Items.Contains(displayedMonth.Year))
        {
            calendarYearComboBox.Items.Add(displayedMonth.Year);
        }

        calendarYearComboBox.SelectedItem = displayedMonth.Year;
        calendarMonthComboBox.SelectedIndex = displayedMonth.Month - 1;
        updatingCalendarSelectors = false;
    }

    private void ChangeDisplayedMonth(DateTime month)
    {
        displayedMonth = new DateTime(month.Year, month.Month, 1);
        selectedCalendarDate = displayedMonth;
        UpdateSelectedDay(selectedCalendarDate);
        RenderCalendar();
    }

    private static string GetCalendarToolTip(DateTime date)
    {
        var heading = $"{date:yyyy년 M월 d일} 큰 일정";
        var entries = GetStaticEntries(date);
        return entries.Length == 0
            ? $"{heading}\r\n등록된 큰 일정이 없습니다."
            : $"{heading}\r\n{string.Join("\r\n", entries.Select(entry => $"{entry.Time}  {entry.Title}"))}";
    }

    private Control BuildDayDetailCard()
    {
        var card = CreateCard();
        card.Padding = new Padding(20);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var datePanel = new Panel { Dock = DockStyle.Fill, Height = 60, Margin = new Padding(0) };
        selectedDateLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(0, 0),
            Text = "2026년 8월 11일 (화)"
        };
        var dateHintLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 29),
            Text = "날짜를 더블클릭하면 일정을 추가할 수 있어요"
        };
        datePanel.Controls.Add(dateHintLabel);
        datePanel.Controls.Add(selectedDateLabel);

        var featuredPanel = new Panel
        {
            BackColor = UiTheme.AutoSoft,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(16)
        };
        var featuredCaptionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(16, 13),
            Text = "가장 가까운 큰 일정"
        };
        featuredTitleLabel = new Label
        {
            AutoEllipsis = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(16, 38),
            Size = new Size(235, 27),
            Text = "자격증 공부"
        };
        featuredMetaLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(17, 76),
            Text = "19:00~20:00 · 개인"
        };
        featuredKindLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = true,
            BackColor = UiTheme.Auto,
            Font = UiTheme.SmallFont,
            ForeColor = Color.White,
            Location = new Point(255, 16),
            Padding = new Padding(7, 3, 7, 3),
            Text = "자동"
        };
        featuredPanel.Controls.Add(featuredCaptionLabel);
        featuredPanel.Controls.Add(featuredTitleLabel);
        featuredPanel.Controls.Add(featuredMetaLabel);
        featuredPanel.Controls.Add(featuredKindLabel);
        featuredPanel.Resize += (_, _) =>
        {
            featuredTitleLabel.Width = Math.Max(120, featuredPanel.ClientSize.Width - 32);
            featuredKindLabel.Left = Math.Max(16, featuredPanel.ClientSize.Width - featuredKindLabel.Width - 16);
        };

        var timelineHeading = new Label
        {
            Dock = DockStyle.Fill,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Text = "시간대별 상세 일정",
            TextAlign = ContentAlignment.BottomLeft
        };
        dailyTimelinePanel = new Panel
        {
            AutoScroll = true,
            BackColor = UiTheme.Surface,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 10, 0, 0)
        };

        layout.Controls.Add(datePanel, 0, 0);
        layout.Controls.Add(featuredPanel, 0, 2);
        layout.Controls.Add(timelineHeading, 0, 3);
        layout.Controls.Add(dailyTimelinePanel, 0, 4);
        card.Controls.Add(layout);
        return card;
    }

    private Panel BuildSchedulesPage()
    {
        var page = CreatePagePanel("schedulesPagePanel");
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        var actionCard = CreateCard();
        actionCard.Margin = new Padding(0, 0, 0, 14);
        actionCard.Padding = new Padding(18, 12, 18, 12);
        var actionLayout = new TableLayoutPanel
        {
            ColumnCount = 5,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var headingPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var titleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(0, 0),
            Text = "일정 관리"
        };
        var subtitleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 26),
            Text = "자동 일정과 고정 일정을 한곳에서 확인합니다"
        };
        headingPanel.Controls.Add(titleLabel);
        headingPanel.Controls.Add(subtitleLabel);

        var searchTextBox = new TextBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            BackColor = UiTheme.SurfaceAlt,
            BorderStyle = BorderStyle.FixedSingle,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(8, 0, 12, 0),
            PlaceholderText = "일정 이름 검색",
            Size = new Size(260, 31)
        };
        var addScheduleButton = new Button
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 1, 0, 1),
            Text = "+  일정 추가",
            UseVisualStyleBackColor = false
        };
        UiTheme.StylePrimaryButton(addScheduleButton);
        addScheduleButton.Click += AddScheduleButton_Click;
        editScheduleButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(8, 1, 0, 1),
            Text = "일정 수정",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(editScheduleButton);
        editScheduleButton.Click += EditScheduleButton_Click;
        deleteScheduleButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(8, 1, 0, 1),
            Text = "일정 삭제",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(deleteScheduleButton);
        deleteScheduleButton.ForeColor = Color.FromArgb(184, 57, 57);
        deleteScheduleButton.FlatAppearance.BorderColor = Color.FromArgb(235, 190, 190);
        deleteScheduleButton.Click += DeleteScheduleButton_Click;

        actionLayout.Controls.Add(headingPanel, 0, 0);
        actionLayout.Controls.Add(searchTextBox, 1, 0);
        actionLayout.Controls.Add(addScheduleButton, 2, 0);
        actionLayout.Controls.Add(editScheduleButton, 3, 0);
        actionLayout.Controls.Add(deleteScheduleButton, 4, 0);
        actionCard.Controls.Add(actionLayout);

        automaticSchedulesGrid = CreateScheduleGrid(
            new[] { "일정명", "카테고리", "시작일", "마감일", "예상 시간", "우선순위", "상태" },
            new[]
            {
                new[] { "자격증 공부", "개인", "2026-08-11", "2026-08-21", "6시간", "높음", "진행 중" },
                new[] { "팀 프로젝트", "업무", "2026-08-11", "2026-08-28", "12시간", "높음", "진행 중" },
                new[] { "발표 자료 정리", "업무", "2026-08-17", "2026-08-26", "4시간", "보통", "대기" }
            });
        fixedSchedulesGrid = CreateScheduleGrid(
            new[] { "일정명", "날짜", "시간", "카테고리", "상태" },
            new[]
            {
                new[] { "병원 방문", "2026-08-11", "20:00~21:00", "개인", "예정" },
                new[] { "주간 팀 회의", "2026-08-13", "14:00~15:00", "업무", "예정" },
                new[] { "친구와 저녁", "2026-08-15", "18:30~20:00", "기타", "예정" }
            });
        ConfigureScheduleSelectionGrid(automaticSchedulesGrid);
        ConfigureScheduleSelectionGrid(fixedSchedulesGrid);
        var automaticSection = CreateGridSection(
            "자동 일정",
            "마감일과 예상 작업시간을 기준으로 빈 시간에 배치되는 일정",
            UiTheme.Auto,
            automaticSchedulesGrid);
        automaticSection.Margin = new Padding(0, 0, 0, 7);
        var fixedSection = CreateGridSection(
            "고정 일정",
            "회의나 약속처럼 날짜와 시간이 정해져 이동할 수 없는 일정",
            UiTheme.Fixed,
            fixedSchedulesGrid);
        fixedSection.Margin = new Padding(0, 7, 0, 0);

        layout.Controls.Add(actionCard, 0, 0);
        layout.Controls.Add(automaticSection, 0, 1);
        layout.Controls.Add(fixedSection, 0, 2);
        page.Controls.Add(layout);
        return page;
    }

    private Panel BuildAllocationPage()
    {
        var page = CreatePagePanel("allocationPagePanel");
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var headingCard = CreateCard();
        headingCard.Margin = new Padding(0, 0, 0, 12);
        headingCard.Padding = new Padding(18, 11, 18, 11);
        var headingLayout = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        headingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        var textPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var titleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(0, 0),
            Text = "자동 배치"
        };
        var subtitleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 27),
            Text = "고정 일정은 유지하고 자동 일정을 가용시간에 나누어 보여 줍니다"
        };
        textPanel.Controls.Add(titleLabel);
        textPanel.Controls.Add(subtitleLabel);
        recalculateButton = new Button
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 1, 8, 1),
            Text = "미리보기 계산",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(recalculateButton);
        recalculateButton.Click += RecalculateButton_Click;
        automaticAllocationButton = new Button
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 1, 0, 1),
            Text = "자동배치 계산",
            UseVisualStyleBackColor = false
        };
        UiTheme.StylePrimaryButton(automaticAllocationButton);
        automaticAllocationButton.Click += AutomaticAllocationButton_Click;
        headingLayout.Controls.Add(textPanel, 0, 0);
        headingLayout.Controls.Add(recalculateButton, 1, 0);
        headingLayout.Controls.Add(automaticAllocationButton, 2, 0);
        headingCard.Controls.Add(headingLayout);

        var flowCard = CreateCard();
        flowCard.Margin = new Padding(0, 0, 0, 12);
        flowCard.Padding = new Padding(12);
        var flowLayout = new TableLayoutPanel
        {
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.Controls.Add(CreateFlowStep("1  가용시간 확인", UiTheme.SurfaceAlt, UiTheme.Text), 0, 0);
        flowLayout.Controls.Add(CreateFlowArrow(), 1, 0);
        flowLayout.Controls.Add(CreateFlowStep("2  고정 일정 제외", UiTheme.FixedSoft, UiTheme.Warning), 2, 0);
        flowLayout.Controls.Add(CreateFlowArrow(), 3, 0);
        flowLayout.Controls.Add(CreateFlowStep("3  자동 일정 배치", UiTheme.AutoSoft, UiTheme.Auto), 4, 0);
        flowLayout.Controls.Add(CreateFlowArrow(), 5, 0);
        flowLayout.Controls.Add(CreateFlowStep("4  결과 미리보기", UiTheme.BrandSoft, UiTheme.Brand), 6, 0);
        flowCard.Controls.Add(flowLayout);

        var summary = CreateSummaryStrip(new[]
        {
            ("배치 완료", "21시간", "총 8개 구간", UiTheme.Auto),
            ("고정 일정", "4시간", "총 3개 일정", UiTheme.Fixed),
            ("미배치 시간", "1시간", "마감 전 확인 필요", UiTheme.Warning),
            ("마감 위험", "1개", "주의 단계 포함", Color.FromArgb(196, 72, 72))
        });

        var previewGrid = CreateScheduleGrid(
            new[] { "날짜", "시간", "구분", "일정명", "배정 시간", "상태" },
            new[]
            {
                new[] { "2026-08-11 (화)", "19:00~20:00", "자동", "자격증 공부", "1시간", "배치 완료" },
                new[] { "2026-08-11 (화)", "20:00~21:00", "고정", "병원 방문", "1시간", "유지" },
                new[] { "2026-08-11 (화)", "21:00~22:00", "자동", "팀 프로젝트", "1시간", "배치 완료" },
                new[] { "2026-08-12 (수)", "19:00~21:00", "자동", "팀 프로젝트", "2시간", "배치 완료" },
                new[] { "2026-08-13 (목)", "14:00~15:00", "고정", "주간 팀 회의", "1시간", "유지" }
            });
        for (var row = 0; row < previewGrid.Rows.Count; row++)
        {
            var isFixed = string.Equals(previewGrid.Rows[row].Cells[2].Value?.ToString(), "고정", StringComparison.Ordinal);
            previewGrid.Rows[row].Cells[2].Style.BackColor = isFixed ? UiTheme.FixedSoft : UiTheme.AutoSoft;
            previewGrid.Rows[row].Cells[2].Style.ForeColor = isFixed ? UiTheme.Warning : UiTheme.Auto;
            previewGrid.Rows[row].Cells[2].Style.Font = UiTheme.HeadingFont;
        }

        var previewSection = CreateGridSection(
            "날짜별 배치 결과",
            "현재 화면은 저장 전 형태를 보여 주는 정적 미리보기입니다",
            UiTheme.Brand,
            previewGrid);

        layout.Controls.Add(headingCard, 0, 0);
        layout.Controls.Add(flowCard, 0, 1);
        layout.Controls.Add(summary, 0, 2);
        layout.Controls.Add(previewSection, 0, 3);
        page.Controls.Add(layout);
        return page;
    }

    private static Panel CreatePagePanel(string name)
    {
        return new Panel
        {
            BackColor = UiTheme.Background,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Name = name,
            Visible = false
        };
    }

    private static Panel CreateCard()
    {
        return new Panel
        {
            BackColor = UiTheme.Surface,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
    }

    private static TableLayoutPanel CreateSummaryStrip(
        (string Caption, string Value, string Hint, Color Accent)[] items)
    {
        var strip = new TableLayoutPanel
        {
            BackColor = UiTheme.Background,
            ColumnCount = items.Length,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 14),
            RowCount = 1
        };
        strip.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        for (var index = 0; index < items.Length; index++)
        {
            strip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / items.Length));
            var item = items[index];
            var card = CreateSummaryCard(item.Caption, item.Value, item.Hint, item.Accent);
            card.Margin = new Padding(index == 0 ? 0 : 7, 0, index == items.Length - 1 ? 0 : 7, 0);
            strip.Controls.Add(card, index, 0);
        }

        return strip;
    }

    private static Panel CreateSummaryCard(string caption, string value, string hint, Color accent)
    {
        var card = CreateCard();
        card.Padding = new Padding(16, 11, 12, 8);

        var accentBar = new Panel
        {
            BackColor = accent,
            Dock = DockStyle.Left,
            Width = 4
        };
        var captionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(17, 10),
            Text = caption
        };
        var valueLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(16, 32),
            Text = value
        };
        var hintLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(130, 36),
            Text = hint
        };
        card.Controls.Add(hintLabel);
        card.Controls.Add(valueLabel);
        card.Controls.Add(captionLabel);
        card.Controls.Add(accentBar);
        card.Resize += (_, _) => hintLabel.Left = Math.Max(valueLabel.Right + 12, card.ClientSize.Width - hintLabel.Width - 12);
        return card;
    }

    private static DataGridView CreateScheduleGrid(string[] columns, string[][] rows)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        UiTheme.StyleGrid(grid);
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 35;

        for (var index = 0; index < columns.Length; index++)
        {
            grid.Columns.Add($"column{index}", columns[index]);
        }

        foreach (var row in rows)
        {
            grid.Rows.Add(row);
        }

        grid.ClearSelection();
        return grid;
    }

    private void ConfigureScheduleSelectionGrid(DataGridView grid)
    {
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.CellClick += ScheduleGrid_CellClick;
        grid.CellPainting += ScheduleGrid_CellPainting;
        grid.SelectionChanged += ScheduleGrid_SelectionChanged;
        grid.ClearSelection();
        grid.CurrentCell = null;
    }

    private void ScheduleGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0)
        {
            return;
        }

        selectedScheduleGrid = grid;
        var otherGrid = grid == automaticSchedulesGrid ? fixedSchedulesGrid : automaticSchedulesGrid;
        otherGrid.ClearSelection();
        otherGrid.CurrentCell = null;
        grid.ClearSelection();
        grid.Rows[e.RowIndex].Selected = true;
        grid.CurrentCell = grid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
        UpdateScheduleActionButtons();
        grid.Invalidate();
        otherGrid.Invalidate();
    }

    private void ScheduleGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (sender is not DataGridView grid)
        {
            return;
        }

        if (grid.SelectedRows.Count == 0)
        {
            if (selectedScheduleGrid == grid)
            {
                selectedScheduleGrid = null;
            }

            UpdateScheduleActionButtons();
            return;
        }

        selectedScheduleGrid = grid;
        UpdateScheduleActionButtons();
        grid.Invalidate();
    }

    private static void ScheduleGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0 || !grid.Rows[e.RowIndex].Selected)
        {
            return;
        }

        var graphics = e.Graphics;
        if (graphics is null)
        {
            return;
        }

        e.Paint(e.CellBounds, DataGridViewPaintParts.All);
        using var borderPen = new Pen(UiTheme.Brand, 2F);
        var top = e.CellBounds.Top + 1;
        var bottom = e.CellBounds.Bottom - 2;
        graphics.DrawLine(borderPen, e.CellBounds.Left, top, e.CellBounds.Right, top);
        graphics.DrawLine(borderPen, e.CellBounds.Left, bottom, e.CellBounds.Right, bottom);
        if (e.ColumnIndex == 0)
        {
            graphics.DrawLine(borderPen, e.CellBounds.Left + 1, top, e.CellBounds.Left + 1, bottom);
        }

        if (e.ColumnIndex == grid.ColumnCount - 1)
        {
            graphics.DrawLine(borderPen, e.CellBounds.Right - 2, top, e.CellBounds.Right - 2, bottom);
        }

        e.Handled = true;
    }

    private void UpdateScheduleActionButtons()
    {
        var hasSelection = selectedScheduleGrid is not null && selectedScheduleGrid.SelectedRows.Count == 1;
        editScheduleButton.Enabled = hasSelection;
        deleteScheduleButton.Enabled = hasSelection;
    }

    private static Panel CreateGridSection(
        string title,
        string description,
        Color accent,
        DataGridView grid)
    {
        var card = CreateCard();
        card.Padding = new Padding(18, 12, 18, 16);
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var heading = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var accentDot = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = accent,
            Location = new Point(0, 0),
            Text = "●"
        };
        var titleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(22, 0),
            Text = title
        };
        var descriptionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(23, 25),
            Text = description
        };
        heading.Controls.Add(descriptionLabel);
        heading.Controls.Add(titleLabel);
        heading.Controls.Add(accentDot);
        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private static Label CreateFlowStep(string text, Color background, Color foreground)
    {
        return new Label
        {
            BackColor = background,
            Dock = DockStyle.Fill,
            Font = UiTheme.BodyFont,
            ForeColor = foreground,
            Margin = new Padding(0),
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private static Label CreateFlowArrow()
    {
        return new Label
        {
            Dock = DockStyle.Fill,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(0),
            Text = "→",
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private void UpdateSelectedDay(DateTime date)
    {
        selectedDateLabel.Text = $"{date:yyyy년 M월 d일} ({GetKoreanDayName(date.DayOfWeek)})";
        var entries = GetStaticEntries(date);

        if (entries.Length == 0)
        {
            featuredTitleLabel.Text = "등록된 큰 일정이 없습니다";
            featuredMetaLabel.Text = "새 일정을 추가해 하루를 계획해 보세요";
            featuredKindLabel.Text = "여유";
            featuredKindLabel.BackColor = UiTheme.Success;
            dailyTimelinePanel.Controls.Clear();
            dailyTimelinePanel.Controls.Add(new Label
            {
                Dock = DockStyle.Top,
                Font = UiTheme.BodyFont,
                ForeColor = UiTheme.Muted,
                Height = 70,
                Text = "이 날짜에는 표시할 상세 일정이 없습니다.",
                TextAlign = ContentAlignment.MiddleCenter
            });
            return;
        }

        var featured = entries[0];
        featuredTitleLabel.Text = featured.Title;
        featuredMetaLabel.Text = $"{featured.Time} · {featured.Category}";
        featuredKindLabel.Text = featured.IsFixed ? "고정" : "자동";
        featuredKindLabel.BackColor = featured.IsFixed ? UiTheme.Fixed : UiTheme.Auto;

        dailyTimelinePanel.SuspendLayout();
        dailyTimelinePanel.Controls.Clear();
        for (var index = entries.Length - 1; index >= 0; index--)
        {
            dailyTimelinePanel.Controls.Add(CreateTimelineItem(entries[index]));
        }
        dailyTimelinePanel.ResumeLayout();
    }

    private static (string Time, string Title, string Category, bool IsFixed)[] GetStaticEntries(DateTime date)
    {
        if (date == new DateTime(2026, 8, 11))
        {
            return new[]
            {
                ("19:00~20:00", "자격증 공부", "개인", false),
                ("20:00~21:00", "병원 방문", "개인", true),
                ("21:00~22:00", "팀 프로젝트", "업무", false)
            };
        }

        if (date == new DateTime(2026, 8, 3))
        {
            return new[] { ("19:00~20:00", "주간 계획 정리", "개인", false) };
        }

        if (date == new DateTime(2026, 8, 5))
        {
            return new[] { ("20:00~22:00", "팀 프로젝트 설계", "업무", false) };
        }

        if (date == new DateTime(2026, 8, 17))
        {
            return new[] { ("19:30~21:00", "보고서 작성", "업무", false) };
        }

        if (date == new DateTime(2026, 8, 24))
        {
            return new[] { ("18:30~20:30", "발표 준비", "업무", false) };
        }

        return Array.Empty<(string Time, string Title, string Category, bool IsFixed)>();
    }

    private static Panel CreateTimelineItem((string Time, string Title, string Category, bool IsFixed) entry)
    {
        var panel = new Panel
        {
            BackColor = entry.IsFixed ? UiTheme.FixedSoft : UiTheme.AutoSoft,
            Dock = DockStyle.Top,
            Height = 68,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(12, 8, 8, 8)
        };
        var accent = new Panel
        {
            BackColor = entry.IsFixed ? UiTheme.Fixed : UiTheme.Auto,
            Dock = DockStyle.Left,
            Width = 4
        };
        var timeLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(16, 9),
            Text = entry.Time
        };
        var titleLabel = new Label
        {
            AutoEllipsis = true,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Text,
            Location = new Point(16, 32),
            Size = new Size(210, 24),
            Text = entry.Title
        };
        var kindLabel = new Label
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = entry.IsFixed ? UiTheme.Warning : UiTheme.Auto,
            Location = new Point(240, 9),
            Text = entry.IsFixed ? "고정" : "자동"
        };
        panel.Controls.Add(kindLabel);
        panel.Controls.Add(titleLabel);
        panel.Controls.Add(timeLabel);
        panel.Controls.Add(accent);
        panel.Resize += (_, _) =>
        {
            titleLabel.Width = Math.Max(100, panel.ClientSize.Width - 32);
            kindLabel.Left = Math.Max(16, panel.ClientSize.Width - kindLabel.Width - 12);
        };
        return panel;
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

    private void ShowPage(Panel page, Button selectedButton)
    {
        if (page != allocationPagePanel)
        {
            ResetAllocationButtonTexts();
        }

        homePagePanel.Visible = page == homePagePanel;
        schedulesPagePanel.Visible = page == schedulesPagePanel;
        allocationPagePanel.Visible = page == allocationPagePanel;
        page.BringToFront();

        UiTheme.StyleTabButton(homeTabButton, selectedButton == homeTabButton);
        UiTheme.StyleTabButton(schedulesTabButton, selectedButton == schedulesTabButton);
        UiTheme.StyleTabButton(allocationTabButton, selectedButton == allocationTabButton);
    }

    private void ResetAllocationButtonTexts()
    {
        recalculateButton.Text = "미리보기 계산";
        automaticAllocationButton.Text = "자동배치 계산";
    }

    private void OpenScheduleAddDialog()
    {
        using var form = new ScheduleAddForm();
        form.ShowDialog(this);
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        if (todayScheduleDisplayed)
        {
            return;
        }

        todayScheduleDisplayed = true;
        using var form = new TodayScheduleForm();
        form.ShowDialog(this);
    }

    private void AvailabilityButton_Click(object? sender, EventArgs e)
    {
        using var form = new AvailabilityForm();
        form.ShowDialog(this);
    }

    private void CategoryColorButton_Click(object? sender, EventArgs e)
    {
        using var form = new CategoryColorForm();
        form.ShowDialog(this);
    }

    private void HomeTabButton_Click(object? sender, EventArgs e)
    {
        ShowPage(homePagePanel, homeTabButton);
    }

    private void SchedulesTabButton_Click(object? sender, EventArgs e)
    {
        ShowPage(schedulesPagePanel, schedulesTabButton);
    }

    private void AllocationTabButton_Click(object? sender, EventArgs e)
    {
        ShowPage(allocationPagePanel, allocationTabButton);
    }

    private void CalendarDayButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button { Tag: DateTime date })
        {
            selectedCalendarDate = date.Date;
            UpdateSelectedDay(date);
            UpdateCalendarSelection();
        }
    }

    private void CalendarDayButton_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && e.Clicks >= 2)
        {
            OpenScheduleAddDialog();
        }
    }

    private void AddScheduleButton_Click(object? sender, EventArgs e)
    {
        OpenScheduleAddDialog();
    }

    private void EditScheduleButton_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedSchedule(out var grid, out var row))
        {
            MessageBox.Show(
                this,
                "수정할 일정 행을 먼저 한 번 클릭해 선택해 주세요.",
                "일정 선택 필요",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var isAutomatic = grid == automaticSchedulesGrid;
        var categoryIndex = isAutomatic ? 1 : 3;
        var title = row.Cells[0].Value?.ToString() ?? string.Empty;
        var category = row.Cells[categoryIndex].Value?.ToString() ?? "기타";

        using var form = new ScheduleAddForm();
        DateTime date;
        DateTime? endDate = null;
        DateTime? startTime = null;
        DateTime? endTime = null;
        if (isAutomatic)
        {
            date = ParseDate(row.Cells[2].Value?.ToString(), DateTime.Today);
            endDate = ParseDate(row.Cells[3].Value?.ToString(), date);
        }
        else
        {
            date = ParseDate(row.Cells[1].Value?.ToString(), DateTime.Today);
            ParseFixedTimeRange(row.Cells[2].Value?.ToString(), date, out startTime, out endTime);
        }

        form.PrepareForEdit(title, !isAutomatic, category, date, endDate, startTime, endTime);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var editedTitle = form.ScheduleTitle.Trim();
        var editedCategory = form.SelectedCategory;
        if (!string.IsNullOrWhiteSpace(editedTitle))
        {
            row.Cells[0].Value = editedTitle;
        }

        if (!string.IsNullOrWhiteSpace(editedCategory))
        {
            row.Cells[categoryIndex].Value = editedCategory;
        }

        if (isAutomatic)
        {
            row.Cells[2].Value = form.SelectedDate.ToString("yyyy-MM-dd");
            if (form.SelectedEndDate.HasValue)
            {
                row.Cells[3].Value = form.SelectedEndDate.Value.ToString("yyyy-MM-dd");
            }
        }
        else
        {
            row.Cells[1].Value = form.SelectedDate.ToString("yyyy-MM-dd");
            if (form.StartTime.HasValue && form.EndTime.HasValue)
            {
                row.Cells[2].Value = $"{form.StartTime.Value:HH:mm}~{form.EndTime.Value:HH:mm}";
            }
        }

        grid.Invalidate();
    }

    private void DeleteScheduleButton_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedSchedule(out var grid, out var row))
        {
            MessageBox.Show(
                this,
                "삭제할 일정 행을 먼저 한 번 클릭해 선택해 주세요.",
                "일정 선택 필요",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        var title = row.Cells[0].Value?.ToString() ?? "선택한 일정";
        var answer = MessageBox.Show(
            this,
            $"'{title}' 일정을 화면에서 제거할까요?\r\n\r\n이 동작은 현재 실행 중인 mock 행에만 적용되며 DB나 저장 데이터에는 영향을 주지 않습니다.",
            "Mock 일정 삭제 확인",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        grid.Rows.Remove(row);
        grid.ClearSelection();
        grid.CurrentCell = null;
        selectedScheduleGrid = null;
        UpdateScheduleActionButtons();
    }

    private bool TryGetSelectedSchedule(out DataGridView grid, out DataGridViewRow row)
    {
        if (selectedScheduleGrid is not null && selectedScheduleGrid.SelectedRows.Count == 1)
        {
            grid = selectedScheduleGrid;
            row = selectedScheduleGrid.SelectedRows[0];
            return true;
        }

        grid = null!;
        row = null!;
        return false;
    }

    private static DateTime ParseDate(string? value, DateTime fallback)
    {
        return DateTime.TryParse(value, out var date) ? date.Date : fallback.Date;
    }

    private static void ParseFixedTimeRange(
        string? value,
        DateTime date,
        out DateTime? startTime,
        out DateTime? endTime)
    {
        startTime = null;
        endTime = null;
        var parts = value?.Split('~', StringSplitOptions.TrimEntries);
        if (parts is not { Length: 2 })
        {
            return;
        }

        if (TimeSpan.TryParse(parts[0], out var start))
        {
            startTime = date.Date.Add(start);
        }

        if (TimeSpan.TryParse(parts[1], out var end))
        {
            endTime = date.Date.Add(end);
        }
    }

    private void PreviousMonthButton_Click(object? sender, EventArgs e)
    {
        ChangeDisplayedMonth(displayedMonth.AddMonths(-1));
    }

    private void NextMonthButton_Click(object? sender, EventArgs e)
    {
        ChangeDisplayedMonth(displayedMonth.AddMonths(1));
    }

    private void CalendarSelector_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (updatingCalendarSelectors || calendarYearComboBox.SelectedItem is not int year || calendarMonthComboBox.SelectedIndex < 0)
        {
            return;
        }

        ChangeDisplayedMonth(new DateTime(year, calendarMonthComboBox.SelectedIndex + 1, 1));
    }

    private void CategoryColorPalette_ColorsChanged(object? sender, EventArgs e)
    {
        RenderCalendar();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        CategoryColorPalette.ColorsChanged -= CategoryColorPalette_ColorsChanged;
    }

    private void RecalculateButton_Click(object? sender, EventArgs e)
    {
        recalculateButton.Text = "미리보기 갱신됨";
    }

    private void AutomaticAllocationButton_Click(object? sender, EventArgs e)
    {
        automaticAllocationButton.Text = "자동배치 갱신됨";
    }

    private void NavigationPanel_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(UiTheme.Line);
        e.Graphics.DrawLine(pen, 0, navigationPanel.ClientSize.Height - 1, navigationPanel.ClientSize.Width, navigationPanel.ClientSize.Height - 1);
    }

    private sealed class CalendarDayButton : Button
    {
        private readonly bool isCurrentMonth;
        private readonly (string Title, string Category)[] entries;
        private bool isSelected;

        public CalendarDayButton(
            DateTime date,
            bool isCurrentMonth,
            (string Title, string Category)[] entries)
        {
            Date = date;
            this.isCurrentMonth = isCurrentMonth;
            this.entries = entries;
            DoubleBuffered = true;
            BackColor = isCurrentMonth ? UiTheme.Surface : UiTheme.SurfaceAlt;
            Cursor = Cursors.Hand;
            Dock = DockStyle.Fill;
            FlatStyle = FlatStyle.Flat;
            Font = UiTheme.SmallFont;
            ForeColor = !isCurrentMonth
                ? Color.FromArgb(162, 172, 189)
                : date.DayOfWeek == DayOfWeek.Sunday
                    ? Color.FromArgb(196, 72, 72)
                    : date.DayOfWeek == DayOfWeek.Saturday ? UiTheme.Brand : UiTheme.Text;
            Margin = new Padding(1);
            Padding = new Padding(6, 4, 4, 2);
            Text = isCurrentMonth ? date.Day.ToString() : $"{date.Month}/{date.Day}";
            TextAlign = ContentAlignment.TopLeft;
            UseVisualStyleBackColor = false;
            FlatAppearance.BorderColor = UiTheme.Line;
            FlatAppearance.BorderSize = 1;
            FlatAppearance.MouseDownBackColor = UiTheme.BrandSoft;
            FlatAppearance.MouseOverBackColor = isCurrentMonth
                ? Color.FromArgb(244, 247, 255)
                : UiTheme.SurfaceAlt;
        }

        public DateTime Date { get; }

        public bool IsSelected
        {
            get => isSelected;
            set
            {
                if (isSelected == value)
                {
                    return;
                }

                isSelected = value;
                BackColor = value ? UiTheme.BrandSoft : isCurrentMonth ? UiTheme.Surface : UiTheme.SurfaceAlt;
                FlatAppearance.BorderColor = value ? UiTheme.Brand : UiTheme.Line;
                FlatAppearance.BorderSize = value ? 3 : 1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs paintEvent)
        {
            base.OnPaint(paintEvent);
            var eventTextColor = isCurrentMonth ? UiTheme.Text : Color.FromArgb(162, 172, 189);
            var y = 27;
            foreach (var entry in entries)
            {
                if (y + 15 >= ClientSize.Height)
                {
                    break;
                }

                using var bulletBrush = new SolidBrush(CategoryColorPalette.GetColor(entry.Category));
                paintEvent.Graphics.FillEllipse(bulletBrush, 7, y + 3, 7, 7);
                TextRenderer.DrawText(
                    paintEvent.Graphics,
                    entry.Title,
                    UiTheme.SmallFont,
                    new Rectangle(19, y - 1, Math.Max(0, ClientSize.Width - 24), 17),
                    eventTextColor,
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                y += 18;
            }

            if (!IsSelected)
            {
                return;
            }

            using var selectionPen = new Pen(UiTheme.Brand, 3F);
            paintEvent.Graphics.DrawRectangle(
                selectionPen,
                2,
                2,
                Math.Max(0, ClientSize.Width - 5),
                Math.Max(0, ClientSize.Height - 5));
        }
    }
}
