namespace TimeBudget.Forms;

public partial class CategoryColorForm : Form
{
    private readonly List<CategoryColorItem> _categories = new();

    public CategoryColorForm()
    {
        InitializeComponent();

        categoryScrollPanel.MouseEnter += CategoryScrollControl_MouseEnter;
        categoryScrollPanel.MouseWheel += CategoryScrollControl_MouseWheel;
        AttachScrollEvents(categoryTable);

        SetCategories(new[]
        {
            new CategoryColorItem
            {
                Name = "개인",
                Color = Color.FromArgb(126, 87, 194)
            },
            new CategoryColorItem
            {
                Name = "업무",
                Color = Color.FromArgb(78, 121, 232)
            }
        });
    }

    /// <summary>
    /// 외부에서 전달받은 카테고리 목록으로 화면을 다시 구성합니다.
    /// Repository나 Service는 이 Form에서 직접 호출하지 않습니다.
    /// </summary>
    public void SetCategories(IEnumerable<CategoryColorItem> categories)
    {
        ArgumentNullException.ThrowIfNull(categories);

        _categories.Clear();
        foreach (CategoryColorItem category in categories)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                continue;
            }

            _categories.Add(new CategoryColorItem
            {
                CategoryId = category.CategoryId,
                Name = category.Name.Trim(),
                Color = category.Color
            });
        }

        RebuildCategoryRows();
    }

    /// <summary>
    /// 이 화면에서 미리 선택한 색상 목록을 반환합니다.
    /// 반환만 하며 DB에는 저장하지 않습니다.
    /// </summary>
    public IReadOnlyList<CategoryColorItem> GetPreviewCategories()
    {
        return _categories
            .Select(category => new CategoryColorItem
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Color = category.Color
            })
            .ToList();
    }

    private void RebuildCategoryRows()
    {
        categoryTable.SuspendLayout();
        while (categoryTable.Controls.Count > 0)
        {
            Control control = categoryTable.Controls[0];
            categoryTable.Controls.RemoveAt(0);
            control.Dispose();
        }
        categoryTable.RowStyles.Clear();

        if (_categories.Count == 0)
        {
            categoryTable.RowCount = 1;
            categoryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));

            var emptyLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = Ui.UiTheme.BodyFont,
                ForeColor = Ui.UiTheme.Muted,
                Text = "표시할 카테고리가 없습니다.",
                TextAlign = ContentAlignment.MiddleCenter
            };

            categoryTable.Controls.Add(emptyLabel, 0, 0);
            categoryTable.SetColumnSpan(emptyLabel, 3);
            AttachScrollEvents(emptyLabel);
        }
        else
        {
            categoryTable.RowCount = _categories.Count;
            for (int row = 0; row < _categories.Count; row++)
            {
                categoryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
                AddCategoryRow(_categories[row], row);
            }
        }

        categoryTable.ResumeLayout(true);
        categoryScrollPanel.AutoScrollPosition = Point.Empty;
    }

    private void AddCategoryRow(CategoryColorItem category, int row)
    {
        var nameLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = Ui.UiTheme.HeadingFont,
            ForeColor = Ui.UiTheme.Text,
            Margin = new Padding(4, 0, 0, 0),
            Text = category.Name,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };

        var previewPanel = new Panel
        {
            Anchor = AnchorStyles.None,
            BackColor = category.Color,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(8),
            Size = new Size(34, 34),
            Tag = category
        };

        var colorButton = new Button
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Height = 38,
            Margin = new Padding(8, 0, 0, 0),
            Tag = previewPanel,
            Text = "색상 선택",
            UseVisualStyleBackColor = false
        };
        Ui.UiTheme.StyleSecondaryButton(colorButton);
        colorButton.Click += ColorButton_Click;

        AttachScrollEvents(nameLabel);
        AttachScrollEvents(previewPanel);
        AttachScrollEvents(colorButton);

        categoryTable.Controls.Add(nameLabel, 0, row);
        categoryTable.Controls.Add(previewPanel, 1, row);
        categoryTable.Controls.Add(colorButton, 2, row);
    }

    private void ColorButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: Panel previewPanel }
            || previewPanel.Tag is not CategoryColorItem category)
        {
            return;
        }

        categoryColorDialog.Color = previewPanel.BackColor;
        if (categoryColorDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        previewPanel.BackColor = categoryColorDialog.Color;
        category.Color = categoryColorDialog.Color;
    }

    private void AttachScrollEvents(Control control)
    {
        control.MouseEnter += CategoryScrollControl_MouseEnter;
        control.MouseWheel += CategoryScrollControl_MouseWheel;
    }

    private void CategoryScrollControl_MouseEnter(object? sender, EventArgs e)
    {
        categoryScrollPanel.Focus();
    }

    private void CategoryScrollControl_MouseWheel(object? sender, MouseEventArgs e)
    {
        if (!categoryScrollPanel.VerticalScroll.Visible)
        {
            return;
        }

        int currentPosition = -categoryScrollPanel.AutoScrollPosition.Y;
        int scrollAmount = Math.Max(
            categoryScrollPanel.VerticalScroll.SmallChange * 3,
            30);
        int nextPosition = e.Delta > 0
            ? currentPosition - scrollAmount
            : currentPosition + scrollAmount;

        int maximumPosition = Math.Max(
            categoryScrollPanel.VerticalScroll.Minimum,
            categoryScrollPanel.VerticalScroll.Maximum
                - categoryScrollPanel.VerticalScroll.LargeChange
                + 1);
        nextPosition = Math.Max(
            categoryScrollPanel.VerticalScroll.Minimum,
            Math.Min(nextPosition, maximumPosition));

        categoryScrollPanel.AutoScrollPosition = new Point(0, nextPosition);

        if (e is HandledMouseEventArgs handledMouseEventArgs)
        {
            handledMouseEventArgs.Handled = true;
        }
    }
}

/// <summary>
/// 카테고리 색상 화면에 표시할 한 항목입니다.
/// 저장 기능을 포함하지 않으며 외부에서 화면 목록을 전달할 때 사용합니다.
/// </summary>
public sealed class CategoryColorItem
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Color Color { get; set; }
}
