using System.Globalization;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class TodayScheduleForm : Form
{
    public TodayScheduleForm()
    {
        InitializeComponent();
        UiTheme.EnableDateTimePickerMouseWheel(this);

        lblCurrentDate.Text = DateTime.Today.ToString(
            "yyyy년 M월 d일 dddd",
            CultureInfo.GetCultureInfo("ko-KR"));

        AddScheduleCard("19:00", "20:00", "자격증 공부", "개인 · 자동 일정", "자동", true);
        AddScheduleCard("20:00", "21:00", "병원 방문", "개인 · 고정 일정", "고정", false);
        AddScheduleCard("21:00", "22:00", "팀 프로젝트", "업무 · 자동 일정", "자동", true);
    }

    private void AddScheduleCard(
        string startTime,
        string endTime,
        string title,
        string detail,
        string badgeText,
        bool isAutomatic)
    {
        Color accent = isAutomatic ? UiTheme.Auto : UiTheme.Fixed;
        Color soft = isAutomatic ? UiTheme.AutoSoft : UiTheme.FixedSoft;

        Panel card = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = soft,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 10),
            MinimumSize = new Size(0, 74),
            Padding = new Padding(0)
        };

        TableLayoutPanel cardLayout = new()
        {
            AutoSize = true,
            BackColor = soft,
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0),
            RowCount = 2
        };
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 6F));
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

        Panel accentBar = new() { BackColor = accent, Dock = DockStyle.Fill, Margin = new Padding(0) };
        Label timeLabel = new()
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(16, 0, 8, 0),
            Text = startTime
        };
        Label endTimeLabel = new()
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(16, 0, 8, 0),
            Text = $"~ {endTime}"
        };
        Label titleLabel = new()
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(4, 0, 4, 0),
            Text = title
        };
        Label detailLabel = new()
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(4, 0, 4, 0),
            Text = detail
        };
        Label badgeLabel = new()
        {
            AutoSize = true,
            Anchor = AnchorStyles.None,
            BackColor = UiTheme.Surface,
            Font = UiTheme.SmallFont,
            ForeColor = accent,
            Padding = new Padding(10, 4, 10, 4),
            Text = badgeText
        };

        cardLayout.Controls.Add(accentBar, 0, 0);
        cardLayout.Controls.Add(timeLabel, 1, 0);
        cardLayout.Controls.Add(endTimeLabel, 1, 1);
        cardLayout.Controls.Add(titleLabel, 2, 0);
        cardLayout.Controls.Add(detailLabel, 2, 1);
        cardLayout.Controls.Add(badgeLabel, 3, 0);
        cardLayout.SetRowSpan(accentBar, 2);
        cardLayout.SetRowSpan(badgeLabel, 2);
        card.Controls.Add(cardLayout);

        int rowIndex = scheduleList.RowCount++;
        scheduleList.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        scheduleList.Controls.Add(card, 0, rowIndex);
    }
}
