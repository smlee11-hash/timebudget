namespace TimeBudget.Ui;

internal static class CategoryColorPalette
{
    private static readonly Dictionary<string, Color> Colors = new(StringComparer.Ordinal)
    {
        ["개인"] = Color.FromArgb(126, 87, 194),
        ["업무"] = UiTheme.Auto,
        ["기타"] = Color.FromArgb(35, 148, 104)
    };

    public static event EventHandler? ColorsChanged;

    public static Color GetColor(string category)
    {
        return Colors.TryGetValue(category, out var color) ? color : Colors["기타"];
    }

    public static void SetColor(string category, Color color)
    {
        if (!Colors.ContainsKey(category) || Colors[category] == color)
        {
            return;
        }

        Colors[category] = color;
        ColorsChanged?.Invoke(null, EventArgs.Empty);
    }
}
