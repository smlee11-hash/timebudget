using MySqlConnector;
using TimeBudget.Dtos;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

/// <summary>
/// ScheduleAllocationService가 계산한 자동배치 결과를 DB에 저장하기 전에 보여 주는 모달 Form입니다.
/// 이 Form은 자동배치를 직접 계산하지 않고 전달받은 AutoSchedulePreview만 화면에 표시합니다.
/// </summary>
public partial class AllocationPreviewForm : Form
{
    private AutoSchedulePreview? _preview;
    private ScheduleAllocationService? _allocationService;
    private bool _isSaving;

    /// <summary>
    /// Windows Forms Designer가 화면을 열 수 있도록 유지하는 매개변수 없는 생성자입니다.
    /// 실제 실행에서는 미리보기와 Service를 받는 생성자를 사용합니다.
    /// </summary>
    public AllocationPreviewForm()
    {
        InitializeComponent();
        ApplyTheme();
        ShowEmptyPreview();
    }

    /// <summary>
    /// 자동배치 미리보기와 저장에 사용할 Service를 전달받습니다.
    /// </summary>
    public AllocationPreviewForm(
        AutoSchedulePreview preview,
        ScheduleAllocationService allocationService)
        : this()
    {
        ArgumentNullException.ThrowIfNull(allocationService);

        _allocationService = allocationService;
        ShowPreview(preview);
    }

    /// <summary>현재 Form에 표시 중인 미리보기입니다.</summary>
    public AutoSchedulePreview? Preview => _preview;

    /// <summary>
    /// 전달받은 DTO를 상단 요약, 날짜별 배치 표, 일정별 결과 표에 표시합니다.
    /// </summary>
    public void ShowPreview(AutoSchedulePreview preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        ArgumentNullException.ThrowIfNull(preview.Allocations);
        ArgumentNullException.ThrowIfNull(preview.ScheduleSummaries);

        _preview = preview;

        lblDateRange.Text =
            $"재계산 기준 {preview.RecalculationBoundary:yyyy년 M월 d일 HH:mm}  ·  " +
            $"미리보기 종료 {preview.ThroughDate:yyyy년 M월 d일}";
        lblMessage.Text = string.IsNullOrWhiteSpace(preview.Message)
            ? "배치 결과를 확인한 뒤 저장해 주세요. 아직 DB에는 반영되지 않았습니다."
            : preview.Message;

        lblRequiredValue.Text = FormatMinutes(preview.TotalRequiredMinutes);
        lblPreservedValue.Text = FormatMinutes(preview.TotalPreservedPlannedMinutes);
        lblAllocatedValue.Text = FormatMinutes(preview.TotalAllocatedMinutes);
        lblUnallocatedValue.Text = FormatMinutes(preview.TotalUnallocatedMinutes);
        lblUnallocatedValue.ForeColor = preview.TotalUnallocatedMinutes > 0
            ? Color.FromArgb(196, 72, 72)
            : UiTheme.Success;

        FillAllocationGrid(preview.Allocations);
        FillSummaryGrid(preview.ScheduleSummaries);

        btnSave.Enabled = _allocationService is not null;
        lblSaveHint.Text = _allocationService is null
            ? "화면 확인용 상태입니다. 저장하려면 ScheduleAllocationService를 전달해야 합니다."
            : "저장하면 재계산 기준 이후의 예정 배치가 이 결과로 교체됩니다.";
    }

    private void ApplyTheme()
    {
        BackColor = UiTheme.Background;

        UiTheme.StyleGrid(allocationGrid);
        UiTheme.StyleGrid(summaryGrid);
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);

        allocationGrid.RowTemplate.Height = 34;
        summaryGrid.RowTemplate.Height = 38;
    }

    private void ShowEmptyPreview()
    {
        lblDateRange.Text = "자동배치 미리보기를 전달받으면 계산 범위가 표시됩니다.";
        lblMessage.Text = "아직 표시할 자동배치 미리보기가 없습니다.";
        lblRequiredValue.Text = "0분";
        lblPreservedValue.Text = "0분";
        lblAllocatedValue.Text = "0분";
        lblUnallocatedValue.Text = "0분";
        lblSaveHint.Text = "미리보기 화면 확인 상태입니다.";
        lblAllocationEmpty.Visible = true;
        lblSummaryEmpty.Visible = true;
        lblAllocationEmpty.BringToFront();
        lblSummaryEmpty.BringToFront();
        btnSave.Enabled = false;
    }

    private void FillAllocationGrid(
        IEnumerable<AllocationPreviewItem> allocations)
    {
        allocationGrid.Rows.Clear();

        foreach (AllocationPreviewItem allocation in allocations
                     .OrderBy(item => item.AllocationDate.Date)
                     .ThenBy(item => item.StartTime)
                     .ThenBy(item => item.EndTime)
                     .ThenBy(item => item.ScheduleId))
        {
            int rowIndex = allocationGrid.Rows.Add(
                string.Empty,
                allocation.AllocationDate.ToString("yyyy-MM-dd (ddd)"),
                $"{allocation.StartTime:hh\\:mm} ~ {allocation.EndTime:hh\\:mm}",
                allocation.ScheduleTitle,
                allocation.CategoryName,
                FormatMinutes(allocation.AllocatedMinutes));

            DataGridViewRow row = allocationGrid.Rows[rowIndex];
            Color categoryColor = ParseCategoryColor(allocation.CategoryColorKey);
            row.Cells[0].Style.BackColor = categoryColor;
            row.Cells[0].Style.SelectionBackColor = categoryColor;
            row.Cells[0].ToolTipText = allocation.CategoryColorKey;
        }

        lblAllocationEmpty.Visible = allocationGrid.Rows.Count == 0;
        if (lblAllocationEmpty.Visible)
        {
            lblAllocationEmpty.BringToFront();
        }
    }

    private void FillSummaryGrid(
        IEnumerable<ScheduleAllocationSummary> summaries)
    {
        summaryGrid.Rows.Clear();

        foreach (ScheduleAllocationSummary summary in summaries
                     .OrderByDescending(item => item.RiskLevel)
                     .ThenByDescending(item => item.UnallocatedMinutes)
                     .ThenBy(item => item.Title))
        {
            int rowIndex = summaryGrid.Rows.Add(
                summary.Title,
                FormatMinutes(summary.RemainingMinutes),
                FormatMinutes(summary.PreservedPlannedMinutes),
                FormatMinutes(summary.AllocatedMinutes),
                FormatMinutes(summary.UnallocatedMinutes),
                GetRiskText(summary.RiskLevel),
                summary.Message);

            DataGridViewRow row = summaryGrid.Rows[rowIndex];
            Color riskColor = GetRiskColor(summary.RiskLevel);
            row.Cells[5].Style.ForeColor = riskColor;
            row.Cells[5].Style.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            row.Cells[4].Style.ForeColor = summary.UnallocatedMinutes > 0
                ? Color.FromArgb(196, 72, 72)
                : UiTheme.Text;
        }

        lblSummaryEmpty.Visible = summaryGrid.Rows.Count == 0;
        if (lblSummaryEmpty.Visible)
        {
            lblSummaryEmpty.BringToFront();
        }
    }

    private async void SaveButton_Click(object? sender, EventArgs e)
    {
        if (_isSaving || _preview is null || _allocationService is null)
        {
            return;
        }

        _isSaving = true;
        btnSave.Enabled = false;
        btnCancel.Enabled = false;
        btnSave.Text = "저장 중...";

        bool saved = false;

        try
        {
            await _allocationService.SaveAsync(_preview);
            saved = true;
        }
        catch (InvalidOperationException exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                "미리보기를 다시 확인해 주세요",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (ArgumentException exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                "저장할 수 없는 배치 결과",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (MySqlException)
        {
            MessageBox.Show(
                this,
                "DB에 자동배치 결과를 저장하지 못했습니다. DB 연결과 설정을 확인해 주세요.",
                "자동배치 저장 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _isSaving = false;
            btnSave.Text = "이 배치로 저장";
            btnSave.Enabled = _preview is not null && _allocationService is not null;
            btnCancel.Enabled = true;
        }

        if (!saved)
        {
            return;
        }

        MessageBox.Show(
            this,
            "자동배치 결과를 저장했습니다.",
            "저장 완료",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }

    private static string FormatMinutes(long minutes)
    {
        long normalizedMinutes = Math.Max(0, minutes);
        long hours = normalizedMinutes / 60;
        long remainingMinutes = normalizedMinutes % 60;

        if (hours == 0)
        {
            return $"{remainingMinutes}분";
        }

        return remainingMinutes == 0
            ? $"{hours}시간"
            : $"{hours}시간 {remainingMinutes}분";
    }

    private static string GetRiskText(ScheduleRiskLevel riskLevel)
    {
        return riskLevel switch
        {
            ScheduleRiskLevel.Safe => "안전",
            ScheduleRiskLevel.Warning => "주의",
            _ => "위험"
        };
    }

    private static Color GetRiskColor(ScheduleRiskLevel riskLevel)
    {
        return riskLevel switch
        {
            ScheduleRiskLevel.Safe => UiTheme.Success,
            ScheduleRiskLevel.Warning => UiTheme.Warning,
            _ => Color.FromArgb(196, 72, 72)
        };
    }

    private static Color ParseCategoryColor(string? colorKey)
    {
        if (string.IsNullOrWhiteSpace(colorKey))
        {
            return UiTheme.Auto;
        }

        try
        {
            Color color = ColorTranslator.FromHtml(colorKey.Trim());
            return color.A == 0 ? UiTheme.Auto : color;
        }
        catch (Exception exception) when (
            exception is ArgumentException or FormatException)
        {
            return UiTheme.Auto;
        }
    }
}
