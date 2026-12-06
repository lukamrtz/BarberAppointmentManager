namespace BarberAppointmentManager.UI;

/// <summary>Drop-down list with a modern look (replacement for ComboBox).</summary>
public class ModernCombo : DropField
{
    private int hotIndex = -1;
    private readonly List<object> items = new();
    private int selectedIndex = -1;

    public event EventHandler? SelectedIndexChanged;
    public string Placeholder { get; set; } = "Select...";
    public IReadOnlyList<object> Items => items;
    public object? SelectedItem => selectedIndex >= 0 && selectedIndex < items.Count ? items[selectedIndex] : null;

    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            if (value < -1 || value >= items.Count) value = -1;
            if (value == selectedIndex) return;
            selectedIndex = value;
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Replaces the list and selects an item (the first one by default).</summary>
    public void SetItems(IEnumerable<object> source, int selectIndex = 0)
    {
        items.Clear();
        items.AddRange(source);
        selectedIndex = items.Count == 0 ? -1 : Math.Clamp(selectIndex, -1, items.Count - 1);
        Invalidate();
        SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override string DisplayText
        => SelectedItem?.ToString() ?? (items.Count == 0 ? "Nothing to select yet" : Placeholder);

    protected override bool ShowAsPlaceholder => SelectedItem == null;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Down && selectedIndex < items.Count - 1) { SelectedIndex = selectedIndex + 1; e.Handled = true; }
        else if (e.KeyCode == Keys.Up && selectedIndex > 0) { SelectedIndex = selectedIndex - 1; e.Handled = true; }
        base.OnKeyDown(e);
    }

    protected override Control CreatePopup()
    {
        int itemHeight = Theme.S(36);
        int rows = Math.Max(1, Math.Min(items.Count, 7));
        var list = CreatePopupList(itemHeight, rows);
        list.Items.AddRange(items.ToArray());
        if (selectedIndex >= 0) list.TopIndex = Math.Max(0, selectedIndex - 2);
        list.DrawItem += (_, e) => DrawPopupItem(list, e);
        list.MouseMove += (_, e) => UpdatePopupHover(list, e.Location);
        list.MouseUp += (_, e) => SelectPopupItem(list, e.Location);
        return list;
    }

    private ListBox CreatePopupList(int itemHeight, int rows) => new()
    {
        BorderStyle = BorderStyle.None,
        DrawMode = DrawMode.OwnerDrawFixed,
        ItemHeight = itemHeight,
        IntegralHeight = false,
        BackColor = Color.White,
        Font = Font,
        Size = new Size(Math.Max(Width, Theme.S(120)), rows * itemHeight + Theme.S(2))
    };

    private void DrawPopupItem(ListBox list, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        var background = e.Index == hotIndex ? Color.FromArgb(244, 244, 245) : Color.White;
        using var brush = new SolidBrush(background);
        e.Graphics.FillRectangle(brush, e.Bounds);
        var foreground = e.Index == selectedIndex ? Theme.Accent : Theme.Text;
        TextRenderer.DrawText(e.Graphics, list.Items[e.Index]?.ToString() ?? "", Font,
            PopupItemBounds(e.Bounds), foreground, PopupTextFlags);
    }

    private static Rectangle PopupItemBounds(Rectangle bounds) =>
        new(bounds.X + Theme.S(14), bounds.Y, bounds.Width - Theme.S(28), bounds.Height);

    private static TextFormatFlags PopupTextFlags =>
        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
        TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;

    private void UpdatePopupHover(ListBox list, Point location)
    {
        int index = list.IndexFromPoint(location);
        if (index == hotIndex) return;
        hotIndex = index;
        list.Invalidate();
    }

    private void SelectPopupItem(ListBox list, Point location)
    {
        int index = list.IndexFromPoint(location);
        if (index < 0) return;
        SelectedIndex = index;
        ClosePopup();
    }
}
