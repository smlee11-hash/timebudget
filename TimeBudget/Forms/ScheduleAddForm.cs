using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class ScheduleAddForm : Form
{
    public ScheduleAddForm()
    {
        InitializeComponent();
        UiTheme.EnableDateTimePickerMouseWheel(this);
        ApplyTheme();

        dtpFixedStartTime.Value = DateTime.Today.AddHours(20);
        dtpFixedEndTime.Value = DateTime.Today.AddHours(21);
        rdoAutomatic.Checked = true;
        UpdateScheduleTypeView();
    }

    public string ScheduleTitle => txtTitle.Text;

    public string SelectedCategory
    {
        get
        {
            string selectedCategory = cboCategory.SelectedItem?.ToString() ?? string.Empty;

            if ((string.Equals(selectedCategory, "기타", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(selectedCategory, "Other", StringComparison.OrdinalIgnoreCase))
                && !string.IsNullOrWhiteSpace(txtCustomCategory.Text))
            {
                return txtCustomCategory.Text;
            }

            return selectedCategory;
        }
    }

    public bool IsFixedSchedule => rdoFixed.Checked;

    public DateTime SelectedDate => IsFixedSchedule
        ? dtpFixedDate.Value.Date
        : dtpAutoStartDate.Value.Date;

    public DateTime? SelectedEndDate => IsFixedSchedule
        ? null
        : dtpAutoDeadline.Value.Date;

    public DateTime? StartTime => IsFixedSchedule
        ? SelectedDate.Add(dtpFixedStartTime.Value.TimeOfDay)
        : null;

    public DateTime? EndTime => IsFixedSchedule
        ? SelectedDate.Add(dtpFixedEndTime.Value.TimeOfDay)
        : null;

    public void PrepareForEdit(
        string title,
        bool isFixed,
        string category,
        DateTime date,
        DateTime? endDate = null,
        DateTime? startTime = null,
        DateTime? endTime = null)
    {
        txtTitle.Text = title ?? string.Empty;
        SelectCategory(category ?? string.Empty);

        if (isFixed)
        {
            dtpFixedDate.Value = ClampToPickerRange(dtpFixedDate, date.Date);

            if (startTime.HasValue)
            {
                dtpFixedStartTime.Value = dtpFixedStartTime.Value.Date
                    .Add(startTime.Value.TimeOfDay);
            }

            if (endTime.HasValue)
            {
                dtpFixedEndTime.Value = dtpFixedEndTime.Value.Date
                    .Add(endTime.Value.TimeOfDay);
            }
        }
        else
        {
            dtpAutoStartDate.Value = ClampToPickerRange(dtpAutoStartDate, date.Date);
            dtpAutoDeadline.Value = ClampToPickerRange(
                dtpAutoDeadline,
                (endDate ?? date).Date);
        }

        rdoFixed.Checked = isFixed;
        rdoAutomatic.Checked = !isFixed;
        UpdateScheduleTypeView();

        Text = "일정 수정";
        lblTitle.Text = "일정 수정";
        btnAdd.Text = "수정 완료";
    }

    private void SelectCategory(string category)
    {
        int matchingIndex = -1;

        for (int index = 0; index < cboCategory.Items.Count; index++)
        {
            if (string.Equals(
                    cboCategory.Items[index]?.ToString(),
                    category,
                    StringComparison.OrdinalIgnoreCase))
            {
                matchingIndex = index;
                break;
            }
        }

        if (matchingIndex >= 0)
        {
            cboCategory.SelectedIndex = matchingIndex;
            txtCustomCategory.Clear();
            return;
        }

        cboCategory.SelectedItem = "기타";
        txtCustomCategory.Text = category;
    }

    private static DateTime ClampToPickerRange(DateTimePicker picker, DateTime value)
    {
        if (value < picker.MinDate)
        {
            return picker.MinDate;
        }

        if (value > picker.MaxDate)
        {
            return picker.MaxDate;
        }

        return value;
    }

    private void ScheduleType_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton radioButton && radioButton.Checked)
        {
            UpdateScheduleTypeView();
        }
    }

    private void UpdateScheduleTypeView()
    {
        bool isAutomatic = rdoAutomatic.Checked;

        pnlAutomaticFields.Visible = isAutomatic;
        pnlFixedFields.Visible = !isAutomatic;

        lblTypeDescription.Text = isAutomatic
            ? "할 일과 조건을 입력하면 이후 자동배치 기능에서 시간을 계산합니다."
            : "날짜와 시간을 직접 지정하는 일정입니다.";
        lblTypeDescription.ForeColor = isAutomatic ? UiTheme.Auto : UiTheme.Warning;

        StyleTypeOption(rdoAutomatic, isAutomatic, UiTheme.Auto, UiTheme.AutoSoft);
        StyleTypeOption(rdoFixed, !isAutomatic, UiTheme.Fixed, UiTheme.FixedSoft);
    }

    private void ApplyTheme()
    {
        BackColor = UiTheme.Background;
        rootLayout.BackColor = UiTheme.Background;
        scrollPanel.BackColor = UiTheme.Background;
        contentLayout.BackColor = UiTheme.Background;
        footerPanel.BackColor = UiTheme.Surface;

        UiTheme.StylePrimaryButton(btnAdd);
        UiTheme.StyleSecondaryButton(btnCancel);

        StyleTextInput(txtTitle);
        StyleTextInput(txtCustomCategory);
        StyleTextInput(txtMemo);
        StyleComboBox(cboCategory);
        StyleComboBox(cboPriority);
    }

    private static void StyleTypeOption(
        RadioButton option,
        bool selected,
        Color accent,
        Color selectedBackground)
    {
        option.BackColor = selected ? selectedBackground : UiTheme.SurfaceAlt;
        option.ForeColor = selected ? accent : UiTheme.Muted;
        option.FlatAppearance.BorderColor = selected ? accent : UiTheme.Line;
        option.FlatAppearance.BorderSize = 1;
    }

    private static void StyleTextInput(TextBox textBox)
    {
        textBox.BackColor = UiTheme.Surface;
        textBox.ForeColor = UiTheme.Text;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = UiTheme.BodyFont;
    }

    private static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.BackColor = UiTheme.Surface;
        comboBox.ForeColor = UiTheme.Text;
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.Font = UiTheme.BodyFont;
    }
}
