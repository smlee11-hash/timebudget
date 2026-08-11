using System.Globalization;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class AvailabilityForm : Form
{
    private readonly HashSet<DateTime> excludedDates = new();

    public AvailabilityForm()
    {
        InitializeComponent();
        UiTheme.EnableDateTimePickerMouseWheel(this);

        dtpWeekdayStart.Value = CreateTime(19, 0);
        dtpWeekdayEnd.Value = CreateTime(22, 0);
        dtpWeekendStart.Value = CreateTime(10, 0);
        dtpWeekendEnd.Value = CreateTime(18, 0);

        // 화면 골격을 확인하기 위한 예시 제외 날짜입니다.
        excludedDates.Add(DateTime.Today.AddDays(4).Date);
        excludedDates.Add(DateTime.Today.AddDays(11).Date);
        RefreshExcludedDatesList();
        UpdateAvailabilityControls();
    }

    private static DateTime CreateTime(int hour, int minute)
    {
        return DateTime.Today.AddHours(hour).AddMinutes(minute);
    }

    private void AvailabilityEnabled_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateAvailabilityControls();
    }

    private void UpdateAvailabilityControls()
    {
        dtpWeekdayStart.Enabled = chkWeekdayEnabled.Checked;
        dtpWeekdayEnd.Enabled = chkWeekdayEnabled.Checked;
        lblWeekdayArrow.Enabled = chkWeekdayEnabled.Checked;

        dtpWeekendStart.Enabled = chkWeekendEnabled.Checked;
        dtpWeekendEnd.Enabled = chkWeekendEnabled.Checked;
        lblWeekendArrow.Enabled = chkWeekendEnabled.Checked;
    }

    private void BtnSelectExcludedDates_Click(object? sender, EventArgs e)
    {
        using ExcludedDatesForm dialog = new(excludedDates);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        excludedDates.Clear();
        foreach (DateTime date in dialog.SelectedDates)
        {
            excludedDates.Add(date.Date);
        }

        RefreshExcludedDatesList();
    }

    private void RefreshExcludedDatesList()
    {
        listExcludedDates.BeginUpdate();
        listExcludedDates.Items.Clear();

        CultureInfo culture = CultureInfo.GetCultureInfo("ko-KR");
        foreach (DateTime date in excludedDates.OrderBy(date => date))
        {
            listExcludedDates.Items.Add(date.ToString("yyyy년 M월 d일 (ddd)", culture));
        }

        listExcludedDates.EndUpdate();
        lblExcludedCount.Text = $"선택됨 {excludedDates.Count}일";
        lblExcludedEmpty.Visible = excludedDates.Count == 0;
        if (lblExcludedEmpty.Visible)
        {
            lblExcludedEmpty.BringToFront();
        }
    }
}
