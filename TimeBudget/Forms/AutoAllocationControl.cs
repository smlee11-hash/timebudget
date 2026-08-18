using MySqlConnector;
using TimeBudget.Dtos;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

/// <summary>
/// MainForm의 자동 배치 탭에 표시되는 화면입니다.
/// 자동배치 계산과 저장은 이 Control이 아닌 ScheduleAllocationService에 연결합니다.
/// </summary>
public partial class AutoAllocationControl : UserControl
{
    private readonly ScheduleAllocationService? scheduleAllocationService;
    private Button previewButton = null!;
    private Button automaticAllocationButton = null!;
    private DataGridView previewGrid = null!;
    private Label allocatedValueLabel = null!;
    private Label allocatedHintLabel = null!;
    private Label fixedValueLabel = null!;
    private Label fixedHintLabel = null!;
    private Label unallocatedValueLabel = null!;
    private Label unallocatedHintLabel = null!;
    private Label riskValueLabel = null!;
    private Label riskHintLabel = null!;
    private Label previewDescriptionLabel = null!;

    /// <summary>Windows Forms Designer가 화면을 열기 위한 기본 생성자입니다.</summary>
    public AutoAllocationControl()
        : this(scheduleAllocationService: null)
    {
    }

    /// <summary>실제 자동배치 미리보기와 저장에 사용할 Service를 받습니다.</summary>
    public AutoAllocationControl(ScheduleAllocationService? scheduleAllocationService)
    {
        this.scheduleAllocationService = scheduleAllocationService;
        InitializeComponent();
        BuildLayout();
    }

    /// <summary>자동배치 저장이 완료되어 MainForm의 화면 갱신이 필요할 때 발생합니다.</summary>
    public event EventHandler? DataChanged;

    /// <summary>
    /// 자동배치 결과가 DB에 저장된 직후 발생합니다.
    /// 홈 또는 캘린더를 담당하는 쪽은 이 이벤트로 저장된 결과를 전달받아 표시를 갱신할 수 있습니다.
    /// </summary>
    public event Action<AutoSchedulePreview>? AllocationSaved;

    private void BuildLayout()
    {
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

        layout.Controls.Add(BuildHeadingCard(), 0, 0);
        layout.Controls.Add(BuildFlowCard(), 0, 1);
        layout.Controls.Add(CreateSummaryStrip(new[]
        {
            ("배치 완료", "0시간", "배정 데이터 연결 전", UiTheme.Auto),
            ("고정 일정", "0시간", "계산 기간의 고정 일정", UiTheme.Fixed),
            ("미배치 시간", "0시간", "배정 데이터 연결 전", UiTheme.Warning),
            ("마감 위험", "0개", "배정 데이터 연결 전", Color.FromArgb(196, 72, 72))
        }), 0, 2);

        previewGrid = CreateScheduleGrid(
            new[] { "날짜", "시간", "구분", "일정명", "배정 시간", "상태" });
        layout.Controls.Add(
            CreateGridSection(
                "날짜별 배치 결과",
                "배정 데이터가 연결되면 계산 결과가 표시됩니다",
                UiTheme.Brand,
                previewGrid),
            0,
            3);

        Controls.Add(layout);
    }

    private Control BuildHeadingCard()
    {
        var card = CreateCard();
        card.Margin = new Padding(0, 0, 0, 12);
        card.Padding = new Padding(18, 11, 18, 11);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var textPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        textPanel.Controls.Add(new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(0, 0),
            Text = "자동 배치"
        });
        textPanel.Controls.Add(new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 27),
            Text = "고정 일정은 유지하고 자동 일정을 가용시간에 나누어 보여 줍니다"
        });

        previewButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = scheduleAllocationService is not null,
            Margin = new Padding(0, 1, 8, 1),
            Name = "previewButton",
            Text = "미리보기 계산",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(previewButton);
        previewButton.Click += PreviewButton_Click;

        automaticAllocationButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(0, 1, 0, 1),
            Name = "automaticAllocationButton",
            Text = "자동배치 계산",
            UseVisualStyleBackColor = false
        };
        UiTheme.StylePrimaryButton(automaticAllocationButton);

        layout.Controls.Add(textPanel, 0, 0);
        layout.Controls.Add(previewButton, 1, 0);
        layout.Controls.Add(automaticAllocationButton, 2, 0);
        card.Controls.Add(layout);
        return card;
    }

    private static Control BuildFlowCard()
    {
        var card = CreateCard();
        card.Margin = new Padding(0, 0, 0, 12);
        card.Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.Controls.Add(CreateFlowStep("1  가용시간 확인", UiTheme.SurfaceAlt, UiTheme.Text), 0, 0);
        layout.Controls.Add(CreateFlowArrow(), 1, 0);
        layout.Controls.Add(CreateFlowStep("2  고정 일정 제외", UiTheme.FixedSoft, UiTheme.Warning), 2, 0);
        layout.Controls.Add(CreateFlowArrow(), 3, 0);
        layout.Controls.Add(CreateFlowStep("3  자동 일정 배치", UiTheme.AutoSoft, UiTheme.Auto), 4, 0);
        layout.Controls.Add(CreateFlowArrow(), 5, 0);
        layout.Controls.Add(CreateFlowStep("4  결과 미리보기", UiTheme.BrandSoft, UiTheme.Brand), 6, 0);
        card.Controls.Add(layout);
        return card;
    }

    /// <summary>현재 시각을 재계산 기준으로 자동배치 미리보기를 열고, 저장 완료를 MainForm에 알립니다.</summary>
    private async void PreviewButton_Click(object? sender, EventArgs e)
    {
        if (scheduleAllocationService is null)
        {
            MessageBox.Show(
                this,
                "자동배치 서비스를 준비하지 못했습니다.",
                "자동배치",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        previewButton.Enabled = false;

        try
        {
            AutoSchedulePreview preview =
                await scheduleAllocationService.PreviewAsync(DateTime.Now);

            using var form = new AllocationPreviewForm(
                preview,
                scheduleAllocationService);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                ShowSavedResult(preview);
                AllocationSaved?.Invoke(preview);
                DataChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        catch (InvalidOperationException exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                "자동배치 미리보기",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (MySqlException)
        {
            MessageBox.Show(
                this,
                "자동배치 자료를 조회하지 못했습니다. DB 연결과 설정을 확인해 주세요.",
                "자동배치 미리보기 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            previewButton.Enabled = true;
        }
    }

    /// <summary>
    /// DB 저장을 마친 미리보기 결과를 이 Control의 요약 카드와 날짜별 표에 표시합니다.
    /// 고정 일정 목록의 DurationMinutes를 합산해 함께 표시합니다.
    /// </summary>
    private void ShowSavedResult(AutoSchedulePreview preview)
    {
        ArgumentNullException.ThrowIfNull(preview);

        allocatedValueLabel.Text = FormatMinutes(preview.TotalAllocatedMinutes);
        allocatedHintLabel.Text = "이번에 새로 배정됨";
        fixedValueLabel.Text = FormatMinutes(
            preview.FixedSchedules.Sum(fixedSchedule => fixedSchedule.DurationMinutes));
        fixedHintLabel.Text = "계산 기간의 고정 일정";
        unallocatedValueLabel.Text = FormatMinutes(preview.TotalUnallocatedMinutes);
        unallocatedHintLabel.Text = preview.TotalUnallocatedMinutes == 0
            ? "모든 작업을 배정함"
            : "마감일까지 배정하지 못함";

        int dangerCount = preview.ScheduleSummaries.Count(
            summary => summary.RiskLevel == ScheduleRiskLevel.Danger);
        int warningCount = preview.ScheduleSummaries.Count(
            summary => summary.RiskLevel == ScheduleRiskLevel.Warning);
        riskValueLabel.Text = $"{dangerCount + warningCount}개";
        riskHintLabel.Text = dangerCount + warningCount == 0
            ? "위험 또는 주의 없음"
            : $"위험 {dangerCount}건 · 주의 {warningCount}건";

        previewDescriptionLabel.Text =
            $"저장됨 · {preview.RecalculationBoundary:yyyy-MM-dd HH:mm} 기준 · " +
            $"{preview.Allocations.Count}개 배정 구간";

        FillResultGrid(preview);
    }

    /// <summary>
    /// 저장된 자동배치 구간과 배정하지 못한 작업을 날짜별 결과 표에 표시합니다.
    /// </summary>
    private void FillResultGrid(AutoSchedulePreview preview)
    {
        previewGrid.Rows.Clear();

        var summariesByScheduleId = preview.ScheduleSummaries
            .GroupBy(summary => summary.ScheduleId)
            .ToDictionary(group => group.Key, group => group.First());

        foreach (AllocationPreviewItem allocation in preview.Allocations
                     .OrderBy(item => item.AllocationDate.Date)
                     .ThenBy(item => item.StartTime)
                     .ThenBy(item => item.EndTime)
                     .ThenBy(item => item.ScheduleId))
        {
            summariesByScheduleId.TryGetValue(allocation.ScheduleId, out ScheduleAllocationSummary? summary);
            string status = summary is null
                ? "배정 완료"
                : GetResultStatus(summary.RiskLevel);

            int rowIndex = previewGrid.Rows.Add(
                allocation.AllocationDate.ToString("yyyy-MM-dd (ddd)"),
                $"{allocation.StartTime:hh\\:mm} ~ {allocation.EndTime:hh\\:mm}",
                string.IsNullOrWhiteSpace(allocation.CategoryName) ? "자동 일정" : allocation.CategoryName,
                allocation.ScheduleTitle,
                FormatMinutes(allocation.AllocatedMinutes),
                status);

            previewGrid.Rows[rowIndex].Cells[2].Style.ForeColor = ParseCategoryColor(allocation.CategoryColorKey);
        }

        foreach (ScheduleAllocationSummary summary in preview.ScheduleSummaries
                     .Where(item => item.UnallocatedMinutes > 0)
                     .OrderByDescending(item => item.RiskLevel)
                     .ThenBy(item => item.Title))
        {
            int rowIndex = previewGrid.Rows.Add(
                "-",
                "-",
                "자동 일정",
                summary.Title,
                FormatMinutes(summary.UnallocatedMinutes),
                "미배치");
            previewGrid.Rows[rowIndex].Cells[5].Style.ForeColor = Color.FromArgb(196, 72, 72);
        }

        previewGrid.ClearSelection();
    }

    private static string GetResultStatus(ScheduleRiskLevel riskLevel)
    {
        return riskLevel switch
        {
            ScheduleRiskLevel.Safe => "배정 완료",
            ScheduleRiskLevel.Warning => "주의",
            _ => "마감 위험"
        };
    }

    private static string FormatMinutes(long minutes)
    {
        long normalizedMinutes = Math.Max(0, minutes);
        long hours = normalizedMinutes / 60;
        long remainingMinutes = normalizedMinutes % 60;

        return hours == 0
            ? $"{remainingMinutes}분"
            : remainingMinutes == 0
                ? $"{hours}시간"
                : $"{hours}시간 {remainingMinutes}분";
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
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            return UiTheme.Auto;
        }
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

    private TableLayoutPanel CreateSummaryStrip(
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
            var card = CreateSummaryCard(
                item.Caption,
                item.Value,
                item.Hint,
                item.Accent,
                out Label valueLabel,
                out Label hintLabel);

            AssignSummaryLabels(index, valueLabel, hintLabel);
            card.Margin = new Padding(index == 0 ? 0 : 7, 0, index == items.Length - 1 ? 0 : 7, 0);
            strip.Controls.Add(card, index, 0);
        }

        return strip;
    }

    private void AssignSummaryLabels(int index, Label valueLabel, Label hintLabel)
    {
        switch (index)
        {
            case 0:
                allocatedValueLabel = valueLabel;
                allocatedHintLabel = hintLabel;
                break;
            case 1:
                fixedValueLabel = valueLabel;
                fixedHintLabel = hintLabel;
                break;
            case 2:
                unallocatedValueLabel = valueLabel;
                unallocatedHintLabel = hintLabel;
                break;
            case 3:
                riskValueLabel = valueLabel;
                riskHintLabel = hintLabel;
                break;
        }
    }

    private static Panel CreateSummaryCard(
        string caption,
        string value,
        string hint,
        Color accent,
        out Label valueLabel,
        out Label hintLabel)
    {
        var card = CreateCard();
        card.Padding = new Padding(16, 11, 12, 8);

        var accentBar = new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 4 };
        var captionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(26, 10),
            Text = caption
        };
        valueLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(26, 32),
            Text = value
        };
        hintLabel = new Label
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
        Label valueLabelForResize = valueLabel;
        Label hintLabelForResize = hintLabel;
        card.Resize += (_, _) => hintLabelForResize.Left = Math.Max(
            valueLabelForResize.Right + 12,
            card.ClientSize.Width - hintLabelForResize.Width - 12);
        return card;
    }

    private static DataGridView CreateScheduleGrid(string[] columns)
    {
        var grid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0), Name = "previewGrid" };
        UiTheme.StyleGrid(grid);
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 35;

        for (var index = 0; index < columns.Length; index++)
        {
            grid.Columns.Add($"column{index}", columns[index]);
        }

        grid.ClearSelection();
        return grid;
    }

    private Panel CreateGridSection(string title, string description, Color accent, DataGridView grid)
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
        var dotLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = accent,
            Location = new Point(0, 0),
            Text = "●"
        };
        heading.Controls.Add(dotLabel);
        heading.Controls.Add(new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(22, 0),
            Text = title
        });
        previewDescriptionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(23, 24),
            Text = description
        };
        heading.Controls.Add(previewDescriptionLabel);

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
}
