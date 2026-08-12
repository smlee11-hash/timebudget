using TimeBudget.Models;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class ScheduleAddForm : Form
{
    private Color lastChosenCategoryColor = UiTheme.Brand;

    public event EventHandler<CategoryAddRequestedEventArgs>? CategoryAddRequested;

    public event EventHandler<CategoryDeleteRequestedEventArgs>? CategoryDeleteRequested;

    public ScheduleAddForm()
    {
        InitializeComponent();
        UiTheme.EnableDateTimePickerMouseWheel(this);
        ApplyTheme();

        dtpFixedStartTime.Value = DateTime.Today.AddHours(20);
        dtpFixedEndTime.Value = DateTime.Today.AddHours(21);
        rdoAutomatic.Checked = true;
        UpdateScheduleTypeView();
        UpdateCategoryDeleteButton();
    }

    public string ScheduleTitle => txtTitle.Text;

    public string SelectedCategory => GetCategoryName(cboCategory.SelectedItem);

    public int? SelectedCategoryId =>
        (cboCategory.SelectedItem as Category)?.CategoryId;

    public string? SelectedCategoryColorKey =>
        (cboCategory.SelectedItem as Category)?.ColorKey;

    public string NewCategoryName => txtCustomCategory.Text.Trim();

    /// <summary>
    /// 외부 연결 코드가 조회한 활성 카테고리 목록을 화면에 전달할 때 사용합니다.
    /// 이 메서드 자체는 Repository나 Service를 호출하지 않습니다.
    /// </summary>
    public void SetCategories(
        IEnumerable<Category> categories,
        int? selectedCategoryId = null)
    {
        ArgumentNullException.ThrowIfNull(categories);

        int? categoryIdToKeep = selectedCategoryId ?? SelectedCategoryId;

        cboCategory.BeginUpdate();
        try
        {
            cboCategory.Items.Clear();
            cboCategory.DisplayMember = nameof(Category.Name);
            cboCategory.ValueMember = nameof(Category.CategoryId);

            foreach (Category category in categories)
            {
                if (category.IsActive)
                {
                    cboCategory.Items.Add(category);
                }
            }
        }
        finally
        {
            cboCategory.EndUpdate();
        }

        int matchingIndex = -1;
        if (categoryIdToKeep.HasValue)
        {
            for (int index = 0; index < cboCategory.Items.Count; index++)
            {
                if (cboCategory.Items[index] is Category category
                    && category.CategoryId == categoryIdToKeep.Value)
                {
                    matchingIndex = index;
                    break;
                }
            }
        }

        cboCategory.SelectedIndex = matchingIndex >= 0
            ? matchingIndex
            : (cboCategory.Items.Count > 0 ? 0 : -1);

        if (selectedCategoryId.HasValue && matchingIndex >= 0)
        {
            txtCustomCategory.Clear();
        }

        UpdateCategoryDeleteButton();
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
                    GetCategoryName(cboCategory.Items[index]),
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
            return;
        }

        cboCategory.SelectedIndex = -1;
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

    private void CboCategory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateCategoryDeleteButton();
    }

    private void BtnAddCategory_Click(object? sender, EventArgs e)
    {
        string categoryName = txtCustomCategory.Text.Trim();

        if (categoryName.Length == 0)
        {
            MessageBox.Show(
                this,
                "추가할 카테고리 이름을 입력하세요.",
                "카테고리 추가",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            txtCustomCategory.Focus();
            return;
        }

        if (categoryName.Length > 30)
        {
            MessageBox.Show(
                this,
                "카테고리 이름은 30자 이내로 입력하세요.",
                "카테고리 추가",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            txtCustomCategory.Focus();
            return;
        }

        if (IsProtectedCategoryName(categoryName))
        {
            MessageBox.Show(
                this,
                "개인과 업무는 기본 카테고리 이름이므로 추가할 수 없습니다.",
                "카테고리 추가",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            txtCustomCategory.Focus();
            return;
        }

        for (int index = 0; index < cboCategory.Items.Count; index++)
        {
            if (string.Equals(
                    GetCategoryName(cboCategory.Items[index]),
                    categoryName,
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    this,
                    "같은 이름의 카테고리가 이미 있습니다.",
                    "카테고리 추가",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtCustomCategory.Focus();
                return;
            }
        }

        txtCustomCategory.Text = categoryName;

        using ColorDialog colorDialog = new()
        {
            AnyColor = true,
            Color = lastChosenCategoryColor,
            FullOpen = true,
            SolidColorOnly = true
        };

        if (colorDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        lastChosenCategoryColor = colorDialog.Color;
        CategoryAddRequested?.Invoke(
            this,
            new CategoryAddRequestedEventArgs(categoryName, colorDialog.Color));
    }

    private void BtnDeleteCategory_Click(object? sender, EventArgs e)
    {
        if (!CanDeleteSelectedCategory())
        {
            return;
        }

        if (cboCategory.SelectedItem is not Category category)
        {
            return;
        }

        string categoryName = category.Name;
        DialogResult result = MessageBox.Show(
            this,
            $"'{categoryName}' 카테고리를 삭제하시겠습니까?\n\n"
                + "기존 일정은 삭제되지 않으며 새 일정에서 선택할 수 없게 됩니다.",
            "카테고리 삭제",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes)
        {
            return;
        }

        CategoryDeleteRequested?.Invoke(
            this,
            new CategoryDeleteRequestedEventArgs(category.CategoryId, categoryName));
    }

    private void UpdateCategoryDeleteButton()
    {
        btnDeleteCategory.Enabled = CanDeleteSelectedCategory();
    }

    private bool CanDeleteSelectedCategory()
    {
        if (cboCategory.SelectedItem is not Category category)
        {
            return false;
        }

        return category.IsEditable && !IsProtectedCategoryName(category.Name);
    }

    private static bool IsProtectedCategoryName(string categoryName)
    {
        return string.Equals(
                categoryName,
                "개인",
                StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                categoryName,
                "업무",
                StringComparison.OrdinalIgnoreCase);
    }

    private static string GetCategoryName(object? categoryItem)
    {
        return categoryItem switch
        {
            Category category => category.Name,
            null => string.Empty,
            _ => categoryItem.ToString() ?? string.Empty
        };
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
        UiTheme.StyleSecondaryButton(btnAddCategory);
        UiTheme.StyleSecondaryButton(btnDeleteCategory);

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

public sealed class CategoryAddRequestedEventArgs : EventArgs
{
    public CategoryAddRequestedEventArgs(string name, Color color)
    {
        Name = name;
        Color = color;
    }

    public string Name { get; }

    public Color Color { get; }

    public string ColorKey => $"#{Color.R:X2}{Color.G:X2}{Color.B:X2}";
}

public sealed class CategoryDeleteRequestedEventArgs : EventArgs
{
    public CategoryDeleteRequestedEventArgs(int categoryId, string name)
    {
        CategoryId = categoryId;
        Name = name;
    }

    public int CategoryId { get; }

    public string Name { get; }
}
