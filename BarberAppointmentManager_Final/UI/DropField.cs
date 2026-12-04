using System.Drawing.Drawing2D;

namespace BarberAppointmentManager.UI;

/// <summary>Base for a rounded field that opens a popup (list, calendar...) below it.</summary>
public abstract class DropField : Control
{
    private ToolStripDropDown? dropDown;
    private DateTime lastClosed = DateTime.MinValue;
    private bool hover, focused;

    protected DropField()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
        Font = Theme.Body;
    }

    protected override Size DefaultSize => Theme.Sz(220, 42);
    protected abstract string DisplayText { get; }
    protected virtual bool ShowAsPlaceholder => false;
    protected abstract Control CreatePopup();

    protected void ClosePopup() => dropDown?.Close();

    protected void TogglePopup()
    {
        if (!Enabled) return;
        if (dropDown != null) { dropDown.Close(); return; }
        if ((DateTime.UtcNow - lastClosed).TotalMilliseconds < 250) return;

        var popup = CreatePopup();
        var host = new ToolStripControlHost(popup)
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            AutoSize = false,
            Size = popup.Size
        };
        var dd = new ToolStripDropDown { Padding = Padding.Empty };
        dd.Items.Add(host);
        dd.Closed += (_, _) =>
        {
            lastClosed = DateTime.UtcNow;
            dropDown = null;
            if (!IsDisposed) Invalidate();
            if (IsHandleCreated) BeginInvoke(new Action(dd.Dispose));
        };
        dropDown = dd;
        Invalidate();
        dd.Show(this, new Point(0, Height + Theme.S(4)));
    }

    protected override void OnClick(EventArgs e) { Focus(); TogglePopup(); base.OnClick(e); }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { focused = true; Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { focused = false; Invalidate(); base.OnLostFocus(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override bool IsInputKey(Keys keyData)
        => keyData == Keys.Up || keyData == Keys.Down || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.F4)
        {
            TogglePopup();
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 8 || Height < 8) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Draw.Background(g, this);

        using var path = Draw.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Theme.S(10));
        using var fill = new SolidBrush(Enabled ? Color.White : Color.FromArgb(244, 244, 245));
        bool highlighted = Enabled && (focused || dropDown != null);
        Color borderColor = highlighted ? Theme.Accent : hover && Enabled ? Color.FromArgb(190, 190, 197) : Theme.Border;
        using var pen = new Pen(borderColor, highlighted ? 1.6f : 1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);

        Color textColor = !Enabled ? Color.FromArgb(161, 161, 170) : ShowAsPlaceholder ? Theme.TextMuted : Theme.Text;
        TextRenderer.DrawText(g, DisplayText, Font,
            new Rectangle(Theme.S(14), 0, Width - Theme.S(48), Height), textColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
            TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

        int cx = Width - Theme.S(22), cy = Height / 2, a = Theme.S(4);
        using var chevron = new Pen(Enabled ? Theme.TextMuted : Color.FromArgb(190, 190, 197), 1.8f)
        { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(chevron, new[] { new Point(cx - a, cy - a / 2), new Point(cx, cy + a / 2), new Point(cx + a, cy - a / 2) });
    }
}
