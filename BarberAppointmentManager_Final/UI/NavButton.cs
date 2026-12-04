using System.Drawing.Drawing2D;

namespace BarberAppointmentManager.UI;

/// <summary>Sidebar navigation entry with an icon glyph.</summary>
public class NavButton : Control
{
    private static readonly Font IconFont = new("Segoe MDL2 Assets", 12f);
    private bool hover, active;

    public string Glyph { get; set; } = "";
    public bool Active { get => active; set { active = value; Invalidate(); } }

    public NavButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = Theme.Sz(208, 46);
        Margin = new Padding(0, 0, 0, Theme.S(4));
        Cursor = Cursors.Hand;
        Font = Theme.Body;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 4 || Height < 4) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.Sidebar);

        if (active || hover)
        {
            using var path = Draw.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Theme.S(10));
            using var fill = new SolidBrush(active ? Theme.SidebarActive : Theme.SidebarHover);
            g.FillPath(fill, path);
        }
        if (active)
        {
            using var bar = new SolidBrush(Theme.Accent);
            g.FillRectangle(bar, 0, Theme.S(12), Theme.S(3), Height - Theme.S(24));
        }

        Color fg = active ? Color.White : Color.FromArgb(161, 161, 170);
        TextRenderer.DrawText(g, Glyph, IconFont, new Rectangle(Theme.S(14), 0, Theme.S(32), Height), fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(Theme.S(54), 0, Width - Theme.S(60), Height), fg,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
    }
}
