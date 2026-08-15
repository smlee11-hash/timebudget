using System.Globalization;
using TimeBudget.Dtos;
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

        lblScheduleEmpty.BringToFront();
    }

    /// <summary>
    /// CalendarService가 조회한 오늘 화면 자료를 받아 오늘 이전에 마감된 미완료 일정 안내를 표시합니다.
    /// 전체 Service 연결 전에도 기존 매개변수 없는 생성자는 그대로 사용할 수 있습니다.
    /// </summary>
    public TodayScheduleForm(TodayScheduleViewData viewData)
        : this()
    {
        ShowRecentlyOverdueNotice(viewData);
    }

    /// <summary>
    /// 오늘보다 전에 마감된 미완료 일정이 있으면 기존 하단 안내 Label에 건수와 남은 시간을 표시합니다.
    /// 연체 여부와 합계 계산은 Form이 아니라 CalendarService가 담당합니다.
    /// </summary>
    public void ShowRecentlyOverdueNotice(
        TodayScheduleViewData viewData)
    {
        ArgumentNullException.ThrowIfNull(viewData);

        if (viewData.RecentlyOverdueScheduleCount <= 0)
        {
            lblFooterHint.Text = string.Empty;
            lblFooterHint.ForeColor = UiTheme.Muted;
            return;
        }

        lblFooterHint.Text =
            $"마감일이 지난 미완료 일정 {viewData.RecentlyOverdueScheduleCount}건, " +
            $"남은 작업시간 {viewData.RecentlyOverdueRemainingMinutes}분이 있습니다.";
        lblFooterHint.ForeColor = UiTheme.Warning;
    }
}
