#nullable enable

using System.ComponentModel;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class AllocationPreviewForm
{
    private IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Label lblTitle = null!;
    private Label lblDateRange = null!;
    private Label lblPreviewBadge = null!;
    private TableLayoutPanel summaryLayout = null!;
    private Panel requiredCard = null!;
    private Label lblRequiredCaption = null!;
    private Label lblRequiredValue = null!;
    private Panel preservedCard = null!;
    private Label lblPreservedCaption = null!;
    private Label lblPreservedValue = null!;
    private Panel allocatedCard = null!;
    private Label lblAllocatedCaption = null!;
    private Label lblAllocatedValue = null!;
    private Panel unallocatedCard = null!;
    private Label lblUnallocatedCaption = null!;
    private Label lblUnallocatedValue = null!;
    private Panel messagePanel = null!;
    private Label lblMessage = null!;
    private TabControl previewTabs = null!;
    private TabPage allocationTab = null!;
    private Panel allocationTabPanel = null!;
    private Label lblAllocationEmpty = null!;
    private DataGridView allocationGrid = null!;
    private TabPage summaryTab = null!;
    private Panel summaryTabPanel = null!;
    private Label lblSummaryEmpty = null!;
    private DataGridView summaryGrid = null!;
    private Panel footerPanel = null!;
    private TableLayoutPanel footerLayout = null!;
    private Label lblSaveHint = null!;
    private FlowLayoutPanel footerButtons = null!;
    private Button btnCancel = null!;
    private Button btnSave = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        lblPreviewBadge = new Label();
        lblDateRange = new Label();
        lblTitle = new Label();
        summaryLayout = new TableLayoutPanel();
        requiredCard = new Panel();
        lblRequiredValue = new Label();
        lblRequiredCaption = new Label();
        preservedCard = new Panel();
        lblPreservedValue = new Label();
        lblPreservedCaption = new Label();
        allocatedCard = new Panel();
        lblAllocatedValue = new Label();
        lblAllocatedCaption = new Label();
        unallocatedCard = new Panel();
        lblUnallocatedValue = new Label();
        lblUnallocatedCaption = new Label();
        messagePanel = new Panel();
        lblMessage = new Label();
        previewTabs = new TabControl();
        allocationTab = new TabPage();
        allocationTabPanel = new Panel();
        lblAllocationEmpty = new Label();
        allocationGrid = new DataGridView();
        summaryTab = new TabPage();
        summaryTabPanel = new Panel();
        lblSummaryEmpty = new Label();
        summaryGrid = new DataGridView();
        footerPanel = new Panel();
        footerLayout = new TableLayoutPanel();
        lblSaveHint = new Label();
        footerButtons = new FlowLayoutPanel();
        btnCancel = new Button();
        btnSave = new Button();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        summaryLayout.SuspendLayout();
        requiredCard.SuspendLayout();
        preservedCard.SuspendLayout();
        allocatedCard.SuspendLayout();
        unallocatedCard.SuspendLayout();
        messagePanel.SuspendLayout();
        previewTabs.SuspendLayout();
        allocationTab.SuspendLayout();
        allocationTabPanel.SuspendLayout();
        ((ISupportInitialize)allocationGrid).BeginInit();
        summaryTab.SuspendLayout();
        summaryTabPanel.SuspendLayout();
        ((ISupportInitialize)summaryGrid).BeginInit();
        footerPanel.SuspendLayout();
        footerLayout.SuspendLayout();
        footerButtons.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.BackColor = UiTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(summaryLayout, 0, 1);
        rootLayout.Controls.Add(messagePanel, 0, 2);
        rootLayout.Controls.Add(previewTabs, 0, 3);
        rootLayout.Controls.Add(footerPanel, 0, 4);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        //
        // headerPanel
        //
        headerPanel.BackColor = UiTheme.Surface;
        headerPanel.Controls.Add(lblPreviewBadge);
        headerPanel.Controls.Add(lblDateRange);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Padding = new Padding(28, 16, 28, 12);
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = UiTheme.TitleFont;
        lblTitle.ForeColor = UiTheme.Text;
        lblTitle.Location = new Point(28, 15);
        lblTitle.Text = "자동배치 미리보기";
        //
        // lblDateRange
        //
        lblDateRange.AutoSize = true;
        lblDateRange.Font = UiTheme.BodyFont;
        lblDateRange.ForeColor = UiTheme.Muted;
        lblDateRange.Location = new Point(30, 57);
        lblDateRange.Text = "재계산 기준과 미리보기 종료일";
        //
        // lblPreviewBadge
        //
        lblPreviewBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPreviewBadge.AutoSize = true;
        lblPreviewBadge.BackColor = UiTheme.AutoSoft;
        lblPreviewBadge.Font = UiTheme.HeadingFont;
        lblPreviewBadge.ForeColor = UiTheme.Auto;
        lblPreviewBadge.Location = new Point(914, 28);
        lblPreviewBadge.Padding = new Padding(12, 5, 12, 5);
        lblPreviewBadge.Text = "PREVIEW";
        //
        // summaryLayout
        //
        summaryLayout.BackColor = UiTheme.Background;
        summaryLayout.ColumnCount = 4;
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        summaryLayout.Controls.Add(requiredCard, 0, 0);
        summaryLayout.Controls.Add(preservedCard, 1, 0);
        summaryLayout.Controls.Add(allocatedCard, 2, 0);
        summaryLayout.Controls.Add(unallocatedCard, 3, 0);
        summaryLayout.Dock = DockStyle.Fill;
        summaryLayout.Padding = new Padding(24, 14, 24, 10);
        summaryLayout.RowCount = 1;
        summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // requiredCard
        //
        requiredCard.BackColor = UiTheme.Surface;
        requiredCard.BorderStyle = BorderStyle.FixedSingle;
        requiredCard.Controls.Add(lblRequiredValue);
        requiredCard.Controls.Add(lblRequiredCaption);
        requiredCard.Dock = DockStyle.Fill;
        requiredCard.Margin = new Padding(0, 0, 8, 0);
        //
        // lblRequiredCaption
        //
        lblRequiredCaption.AutoSize = true;
        lblRequiredCaption.Font = UiTheme.SmallFont;
        lblRequiredCaption.ForeColor = UiTheme.Muted;
        lblRequiredCaption.Location = new Point(18, 16);
        lblRequiredCaption.Text = "전체 남은 작업량";
        //
        // lblRequiredValue
        //
        lblRequiredValue.AutoSize = true;
        lblRequiredValue.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
        lblRequiredValue.ForeColor = UiTheme.Text;
        lblRequiredValue.Location = new Point(16, 43);
        lblRequiredValue.Text = "0분";
        //
        // preservedCard
        //
        preservedCard.BackColor = UiTheme.Surface;
        preservedCard.BorderStyle = BorderStyle.FixedSingle;
        preservedCard.Controls.Add(lblPreservedValue);
        preservedCard.Controls.Add(lblPreservedCaption);
        preservedCard.Dock = DockStyle.Fill;
        preservedCard.Margin = new Padding(0, 0, 8, 0);
        //
        // lblPreservedCaption
        //
        lblPreservedCaption.AutoSize = true;
        lblPreservedCaption.Font = UiTheme.SmallFont;
        lblPreservedCaption.ForeColor = UiTheme.Muted;
        lblPreservedCaption.Location = new Point(18, 16);
        lblPreservedCaption.Text = "보존되는 기존 예정";
        //
        // lblPreservedValue
        //
        lblPreservedValue.AutoSize = true;
        lblPreservedValue.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
        lblPreservedValue.ForeColor = UiTheme.Text;
        lblPreservedValue.Location = new Point(16, 43);
        lblPreservedValue.Text = "0분";
        //
        // allocatedCard
        //
        allocatedCard.BackColor = UiTheme.Surface;
        allocatedCard.BorderStyle = BorderStyle.FixedSingle;
        allocatedCard.Controls.Add(lblAllocatedValue);
        allocatedCard.Controls.Add(lblAllocatedCaption);
        allocatedCard.Dock = DockStyle.Fill;
        allocatedCard.Margin = new Padding(0, 0, 8, 0);
        //
        // lblAllocatedCaption
        //
        lblAllocatedCaption.AutoSize = true;
        lblAllocatedCaption.Font = UiTheme.SmallFont;
        lblAllocatedCaption.ForeColor = UiTheme.Muted;
        lblAllocatedCaption.Location = new Point(18, 16);
        lblAllocatedCaption.Text = "이번에 새로 배치";
        //
        // lblAllocatedValue
        //
        lblAllocatedValue.AutoSize = true;
        lblAllocatedValue.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
        lblAllocatedValue.ForeColor = UiTheme.Auto;
        lblAllocatedValue.Location = new Point(16, 43);
        lblAllocatedValue.Text = "0분";
        //
        // unallocatedCard
        //
        unallocatedCard.BackColor = UiTheme.Surface;
        unallocatedCard.BorderStyle = BorderStyle.FixedSingle;
        unallocatedCard.Controls.Add(lblUnallocatedValue);
        unallocatedCard.Controls.Add(lblUnallocatedCaption);
        unallocatedCard.Dock = DockStyle.Fill;
        unallocatedCard.Margin = new Padding(0);
        //
        // lblUnallocatedCaption
        //
        lblUnallocatedCaption.AutoSize = true;
        lblUnallocatedCaption.Font = UiTheme.SmallFont;
        lblUnallocatedCaption.ForeColor = UiTheme.Muted;
        lblUnallocatedCaption.Location = new Point(18, 16);
        lblUnallocatedCaption.Text = "마감일까지 미배치";
        //
        // lblUnallocatedValue
        //
        lblUnallocatedValue.AutoSize = true;
        lblUnallocatedValue.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
        lblUnallocatedValue.ForeColor = UiTheme.Success;
        lblUnallocatedValue.Location = new Point(16, 43);
        lblUnallocatedValue.Text = "0분";
        //
        // messagePanel
        //
        messagePanel.BackColor = UiTheme.AutoSoft;
        messagePanel.Controls.Add(lblMessage);
        messagePanel.Dock = DockStyle.Fill;
        messagePanel.Margin = new Padding(24, 0, 24, 10);
        messagePanel.Padding = new Padding(16, 9, 16, 9);
        //
        // lblMessage
        //
        lblMessage.Dock = DockStyle.Fill;
        lblMessage.Font = UiTheme.BodyFont;
        lblMessage.ForeColor = UiTheme.Text;
        lblMessage.Text = "미리보기 안내";
        lblMessage.TextAlign = ContentAlignment.MiddleLeft;
        //
        // previewTabs
        //
        previewTabs.Controls.Add(allocationTab);
        previewTabs.Controls.Add(summaryTab);
        previewTabs.Dock = DockStyle.Fill;
        previewTabs.Font = UiTheme.HeadingFont;
        previewTabs.Location = new Point(24, 274);
        previewTabs.Margin = new Padding(24, 0, 24, 12);
        previewTabs.SelectedIndex = 0;
        //
        // allocationTab
        //
        allocationTab.BackColor = UiTheme.Surface;
        allocationTab.Controls.Add(allocationTabPanel);
        allocationTab.Padding = new Padding(12);
        allocationTab.Text = "날짜별 배치";
        //
        // allocationTabPanel
        //
        allocationTabPanel.Controls.Add(lblAllocationEmpty);
        allocationTabPanel.Controls.Add(allocationGrid);
        allocationTabPanel.Dock = DockStyle.Fill;
        //
        // lblAllocationEmpty
        //
        lblAllocationEmpty.BackColor = UiTheme.Surface;
        lblAllocationEmpty.Dock = DockStyle.Fill;
        lblAllocationEmpty.Font = UiTheme.BodyFont;
        lblAllocationEmpty.ForeColor = UiTheme.Muted;
        lblAllocationEmpty.Text = "새로 배치된 자동일정이 없습니다.";
        lblAllocationEmpty.TextAlign = ContentAlignment.MiddleCenter;
        //
        // allocationGrid
        //
        allocationGrid.ColumnHeadersHeight = 38;
        allocationGrid.Columns.Add("Color", string.Empty);
        allocationGrid.Columns.Add("Date", "날짜");
        allocationGrid.Columns.Add("Time", "시간");
        allocationGrid.Columns.Add("Title", "일정 이름");
        allocationGrid.Columns.Add("Category", "카테고리");
        allocationGrid.Columns.Add("Minutes", "배정량");
        allocationGrid.Dock = DockStyle.Fill;
        allocationGrid.Font = UiTheme.BodyFont;
        allocationGrid.Columns[0].FillWeight = 8F;
        allocationGrid.Columns[1].FillWeight = 25F;
        allocationGrid.Columns[2].FillWeight = 24F;
        allocationGrid.Columns[3].FillWeight = 43F;
        allocationGrid.Columns[4].FillWeight = 25F;
        allocationGrid.Columns[5].FillWeight = 18F;
        //
        // summaryTab
        //
        summaryTab.BackColor = UiTheme.Surface;
        summaryTab.Controls.Add(summaryTabPanel);
        summaryTab.Padding = new Padding(12);
        summaryTab.Text = "일정별 결과";
        //
        // summaryTabPanel
        //
        summaryTabPanel.Controls.Add(lblSummaryEmpty);
        summaryTabPanel.Controls.Add(summaryGrid);
        summaryTabPanel.Dock = DockStyle.Fill;
        //
        // lblSummaryEmpty
        //
        lblSummaryEmpty.BackColor = UiTheme.Surface;
        lblSummaryEmpty.Dock = DockStyle.Fill;
        lblSummaryEmpty.Font = UiTheme.BodyFont;
        lblSummaryEmpty.ForeColor = UiTheme.Muted;
        lblSummaryEmpty.Text = "표시할 일정별 배치 결과가 없습니다.";
        lblSummaryEmpty.TextAlign = ContentAlignment.MiddleCenter;
        //
        // summaryGrid
        //
        summaryGrid.ColumnHeadersHeight = 38;
        summaryGrid.Columns.Add("Title", "일정 이름");
        summaryGrid.Columns.Add("Remaining", "남은 작업");
        summaryGrid.Columns.Add("Preserved", "기존 예정");
        summaryGrid.Columns.Add("Allocated", "새 배정");
        summaryGrid.Columns.Add("Unallocated", "미배치");
        summaryGrid.Columns.Add("Risk", "상태");
        summaryGrid.Columns.Add("Message", "안내");
        summaryGrid.Dock = DockStyle.Fill;
        summaryGrid.Font = UiTheme.BodyFont;
        summaryGrid.Columns[0].FillWeight = 35F;
        summaryGrid.Columns[1].FillWeight = 19F;
        summaryGrid.Columns[2].FillWeight = 19F;
        summaryGrid.Columns[3].FillWeight = 19F;
        summaryGrid.Columns[4].FillWeight = 19F;
        summaryGrid.Columns[5].FillWeight = 14F;
        summaryGrid.Columns[6].FillWeight = 48F;
        //
        // footerPanel
        //
        footerPanel.BackColor = UiTheme.Surface;
        footerPanel.Controls.Add(footerLayout);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Padding = new Padding(24, 14, 24, 12);
        //
        // footerLayout
        //
        footerLayout.ColumnCount = 2;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footerLayout.Controls.Add(lblSaveHint, 0, 0);
        footerLayout.Controls.Add(footerButtons, 1, 0);
        footerLayout.Dock = DockStyle.Fill;
        footerLayout.RowCount = 1;
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // lblSaveHint
        //
        lblSaveHint.Anchor = AnchorStyles.Left;
        lblSaveHint.AutoSize = true;
        lblSaveHint.Font = UiTheme.SmallFont;
        lblSaveHint.ForeColor = UiTheme.Muted;
        lblSaveHint.Text = "저장 안내";
        //
        // footerButtons
        //
        footerButtons.Anchor = AnchorStyles.Right;
        footerButtons.AutoSize = true;
        footerButtons.Controls.Add(btnCancel);
        footerButtons.Controls.Add(btnSave);
        footerButtons.FlowDirection = FlowDirection.LeftToRight;
        footerButtons.WrapContents = false;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0, 0, 8, 0);
        btnCancel.Size = new Size(100, 38);
        btnCancel.Text = "취소";
        btnCancel.UseVisualStyleBackColor = false;
        //
        // btnSave
        //
        btnSave.Size = new Size(142, 38);
        btnSave.Text = "이 배치로 저장";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += SaveButton_Click;
        //
        // AllocationPreviewForm
        //
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(1100, 760);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(920, 650);
        Name = "AllocationPreviewForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "자동배치 미리보기";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        summaryLayout.ResumeLayout(false);
        requiredCard.ResumeLayout(false);
        requiredCard.PerformLayout();
        preservedCard.ResumeLayout(false);
        preservedCard.PerformLayout();
        allocatedCard.ResumeLayout(false);
        allocatedCard.PerformLayout();
        unallocatedCard.ResumeLayout(false);
        unallocatedCard.PerformLayout();
        messagePanel.ResumeLayout(false);
        previewTabs.ResumeLayout(false);
        allocationTab.ResumeLayout(false);
        allocationTabPanel.ResumeLayout(false);
        ((ISupportInitialize)allocationGrid).EndInit();
        summaryTab.ResumeLayout(false);
        summaryTabPanel.ResumeLayout(false);
        ((ISupportInitialize)summaryGrid).EndInit();
        footerPanel.ResumeLayout(false);
        footerLayout.ResumeLayout(false);
        footerLayout.PerformLayout();
        footerButtons.ResumeLayout(false);
        ResumeLayout(false);
    }
}
