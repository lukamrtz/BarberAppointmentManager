using System.Drawing.Drawing2D;

namespace BarberAppointmentManager.UI;

public enum ButtonKind { Primary, Secondary, Danger, Ghost }

public class RoundedButton : Button
{
    private bool hover, pressed;
    private ButtonKind kind = ButtonKind.Primary;

    public ButtonKind Kind { get => kind; set { kind = value; Invalidate(); } }

    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = Theme.BodyBold;
        Cursor = Cursors.Hand;
        Size = Theme.Sz(140, 40);
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        if (Width < 4 || Height < 4) return;
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Draw.Background(g, this);

        Color bg, fg, border = Color.Transparent;
        switch (kind)
        {
            case ButtonKind.Primary:
                bg = pressed ? Theme.AccentPressed : hover ? Theme.AccentHover : Theme.Accent;
                fg = Color.White;
                break;
            case ButtonKind.Secondary:
                bg = pressed ? Color.FromArgb(228, 228, 231) : hover ? Color.FromArgb(244, 244, 245) : Color.White;
                fg = Theme.Text;
                border = Theme.Border;
                break;
            case ButtonKind.Danger:
                bg = pressed ? Color.FromArgb(254, 226, 226) : hover ? Color.FromArgb(254, 242, 242) : Color.White;
                fg = Theme.Danger;
                border = Color.FromArgb(252, 205, 205);
                break;
            default:
                bg = pressed ? Color.FromArgb(228, 228, 231) : hover ? Color.FromArgb(240, 240, 242) : Color.Transparent;
                fg = Theme.TextMuted;
                break;
        }
        if (!Enabled)
        {
            bg = kind == ButtonKind.Primary ? Color.FromArgb(214, 176, 184) : Color.FromArgb(244, 244, 245);
            fg = Color.FromArgb(161, 161, 170);
        }

        using var path = Draw.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Theme.S(10));
        using (var fill = new SolidBrush(bg)) g.FillPath(fill, path);
        if (border != Color.Transparent)
        {
            using var pen = new Pen(border);
            g.DrawPath(pen, path);
        }
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }
}
