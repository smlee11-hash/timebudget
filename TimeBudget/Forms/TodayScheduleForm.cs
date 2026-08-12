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

        lblScheduleEmpty.BringToFront();
    }
}
