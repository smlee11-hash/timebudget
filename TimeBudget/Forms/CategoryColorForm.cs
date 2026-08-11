using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class CategoryColorForm : Form
{
    public CategoryColorForm()
    {
        InitializeComponent();
        RefreshColorPreviews();
    }

    private void PersonalColorButton_Click(object? sender, EventArgs e)
    {
        ChooseCategoryColor("개인");
    }

    private void WorkColorButton_Click(object? sender, EventArgs e)
    {
        ChooseCategoryColor("업무");
    }

    private void OtherColorButton_Click(object? sender, EventArgs e)
    {
        ChooseCategoryColor("기타");
    }

    private void ChooseCategoryColor(string category)
    {
        categoryColorDialog.Color = CategoryColorPalette.GetColor(category);
        if (categoryColorDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        CategoryColorPalette.SetColor(category, categoryColorDialog.Color);
        RefreshColorPreviews();
    }

    private void RefreshColorPreviews()
    {
        personalPreviewPanel.BackColor = CategoryColorPalette.GetColor("개인");
        workPreviewPanel.BackColor = CategoryColorPalette.GetColor("업무");
        otherPreviewPanel.BackColor = CategoryColorPalette.GetColor("기타");
    }
}
