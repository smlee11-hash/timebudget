#nullable enable

using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class CategoryColorForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label descriptionLabel = null!;
    private TableLayoutPanel categoryTable = null!;
    private Panel personalPreviewPanel = null!;
    private Panel workPreviewPanel = null!;
    private Panel otherPreviewPanel = null!;
    private Button personalColorButton = null!;
    private Button workColorButton = null!;
    private Button otherColorButton = null!;
    private Button closeButton = null!;
    private ColorDialog categoryColorDialog = null!;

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
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        titleLabel = new Label();
        descriptionLabel = new Label();
        categoryTable = new TableLayoutPanel();
        personalPreviewPanel = new Panel();
        workPreviewPanel = new Panel();
        otherPreviewPanel = new Panel();
        personalColorButton = new Button();
        workColorButton = new Button();
        otherColorButton = new Button();
        closeButton = new Button();
        categoryColorDialog = new ColorDialog();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        categoryTable.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.BackColor = UiTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(categoryTable, 0, 1);
        rootLayout.Controls.Add(closeButton, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Padding = new Padding(24);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        //
        // headerPanel
        //
        headerPanel.Controls.Add(descriptionLabel);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Margin = new Padding(0);
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = UiTheme.TitleFont;
        titleLabel.ForeColor = UiTheme.Text;
        titleLabel.Location = new Point(0, 0);
        titleLabel.Text = "카테고리 색상";
        //
        // descriptionLabel
        //
        descriptionLabel.AutoSize = true;
        descriptionLabel.Font = UiTheme.BodyFont;
        descriptionLabel.ForeColor = UiTheme.Muted;
        descriptionLabel.Location = new Point(2, 43);
        descriptionLabel.Text = "선택한 색상은 이 화면의 미리보기에만 반영됩니다.";
        //
        // categoryTable
        //
        categoryTable.BackColor = UiTheme.Surface;
        categoryTable.ColumnCount = 3;
        categoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        categoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
        categoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
        categoryTable.Dock = DockStyle.Fill;
        categoryTable.Margin = new Padding(0, 0, 0, 14);
        categoryTable.Padding = new Padding(18, 12, 18, 12);
        categoryTable.RowCount = 3;
        categoryTable.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
        categoryTable.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
        categoryTable.RowStyles.Add(new RowStyle(SizeType.Percent, 33.334F));
        personalPreviewPanel.BackColor = Color.FromArgb(126, 87, 194);
        workPreviewPanel.BackColor = UiTheme.Auto;
        otherPreviewPanel.BackColor = Color.FromArgb(35, 148, 104);
        AddCategoryRow(categoryTable, "개인", personalPreviewPanel, personalColorButton, 0, PersonalColorButton_Click);
        AddCategoryRow(categoryTable, "업무", workPreviewPanel, workColorButton, 1, WorkColorButton_Click);
        AddCategoryRow(categoryTable, "기타", otherPreviewPanel, otherColorButton, 2, OtherColorButton_Click);
        //
        // closeButton
        //
        closeButton.Anchor = AnchorStyles.Right;
        closeButton.DialogResult = DialogResult.OK;
        closeButton.Margin = new Padding(0);
        closeButton.MinimumSize = new Size(112, 40);
        closeButton.Text = "닫기";
        closeButton.UseVisualStyleBackColor = false;
        UiTheme.StylePrimaryButton(closeButton);
        //
        // categoryColorDialog
        //
        categoryColorDialog.AllowFullOpen = true;
        categoryColorDialog.AnyColor = true;
        categoryColorDialog.FullOpen = true;
        //
        // CategoryColorForm
        //
        AcceptButton = closeButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.Background;
        ClientSize = new Size(520, 390);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CategoryColorForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "카테고리 색상";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        categoryTable.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void AddCategoryRow(
        TableLayoutPanel table,
        string category,
        Panel preview,
        Button changeButton,
        int row,
        EventHandler clickHandler)
    {
        var label = new Label
        {
            Dock = DockStyle.Fill,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(4, 0, 0, 0),
            Text = category,
            TextAlign = ContentAlignment.MiddleLeft
        };
        preview.Anchor = AnchorStyles.None;
        preview.BorderStyle = BorderStyle.FixedSingle;
        preview.Margin = new Padding(8);
        preview.Size = new Size(34, 34);
        changeButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        changeButton.Height = 38;
        changeButton.Margin = new Padding(8, 0, 0, 0);
        changeButton.Text = "색상 선택";
        changeButton.UseVisualStyleBackColor = false;
        UiTheme.StyleSecondaryButton(changeButton);
        changeButton.Click += clickHandler;
        table.Controls.Add(label, 0, row);
        table.Controls.Add(preview, 1, row);
        table.Controls.Add(changeButton, 2, row);
    }
}
