namespace TimeBudget.Forms;

public partial class CategoryColorForm : Form
{
    public CategoryColorForm()
    {
        InitializeComponent();
    }

    private void PersonalColorButton_Click(object? sender, EventArgs e)
    {
        ChooseCategoryColor(personalPreviewPanel);
    }

    private void WorkColorButton_Click(object? sender, EventArgs e)
    {
        ChooseCategoryColor(workPreviewPanel);
    }

    private void OtherColorButton_Click(object? sender, EventArgs e)
    {
        ChooseCategoryColor(otherPreviewPanel);
    }

    private void ChooseCategoryColor(Panel previewPanel)
    {
        categoryColorDialog.Color = previewPanel.BackColor;
        if (categoryColorDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        previewPanel.BackColor = categoryColorDialog.Color;
    }
}
