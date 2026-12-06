namespace BarberAppointmentManager.UI;

/// <summary>Layout helpers that avoid hand-placed coordinates (the cause of overlapping labels).</summary>
public static class Ui
{
    /// <summary>A label stacked above an input, with fixed row heights so nothing can overlap.</summary>
    public static Control Field(string label, Control input, int inputHeight = 42)
    {
        var table = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, Theme.S(16), 0),
            MinimumSize = new Size(0, Theme.S(22 + inputHeight))
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(22)));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(inputHeight)));
        table.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            Font = Theme.SmallBold,
            ForeColor = Theme.TextMuted,
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(Theme.S(2), 0, 0, Theme.S(4))
        }, 0, 0);
        input.Dock = DockStyle.Fill;
        input.Margin = Padding.Empty;
        table.Controls.Add(input, 0, 1);
        return table;
    }

    public static RoundedButton Button(string text, ButtonKind kind = ButtonKind.Primary, int width = 140, int height = 40)
        => new() { Text = text, Kind = kind, Size = Theme.Sz(width, height) };

    public static Label Muted(string text, bool bold = false) => new()
    {
        Text = text,
        Font = bold ? Theme.SmallBold : Theme.Small,
        ForeColor = Theme.TextMuted,
        TextAlign = ContentAlignment.BottomLeft
    };

    /// <summary>Title row for a card, with optional buttons aligned to the right.</summary>
    public static Panel CardHeader(string title, out Label titleLabel, params Control[] rightControls)
    {
        var header = new Panel { Dock = DockStyle.Top, Height = Theme.S(54), Padding = Theme.P(0, 0, 0, 12) };
        titleLabel = new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            Font = Theme.Heading,
            ForeColor = Theme.Text,
            TextAlign = ContentAlignment.MiddleLeft
        };
        header.Controls.Add(titleLabel);
        if (rightControls.Length > 0) header.Controls.Add(CreateHeaderActions(rightControls));
        return header;
    }

    private static Control CreateHeaderActions(Control[] controls)
    {
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight
        };
        foreach (var control in controls)
        {
            control.Margin = new Padding(Theme.S(8), 0, 0, 0);
            flow.Controls.Add(control);
        }
        return flow;
    }

    public static TableLayoutPanel Table(int columns, params RowStyle[] rows)
    {
        var t = new TableLayoutPanel { ColumnCount = columns, RowCount = rows.Length };
        foreach (var r in rows) t.RowStyles.Add(r);
        return t;
    }

    public static RowStyle Row(int px) => new(SizeType.Absolute, Theme.S(px));
    public static RowStyle FillRow() => new(SizeType.Percent, 100);
}
