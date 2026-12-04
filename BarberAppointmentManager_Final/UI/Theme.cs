using System.Drawing.Drawing2D;

namespace BarberAppointmentManager.UI;

/// <summary>Colors, fonts and DPI-aware sizing shared by the whole app.</summary>
public static class Theme
{
    public static readonly Color Background = Color.FromArgb(244, 245, 248);
    public static readonly Color Surface = Color.White;
    public static readonly Color Sidebar = Color.FromArgb(24, 24, 27);
    public static readonly Color SidebarHover = Color.FromArgb(39, 39, 45);
    public static readonly Color SidebarActive = Color.FromArgb(52, 52, 60);
    public static readonly Color Accent = Color.FromArgb(158, 42, 62);
    public static readonly Color AccentHover = Color.FromArgb(178, 52, 74);
    public static readonly Color AccentPressed = Color.FromArgb(132, 34, 52);
    public static readonly Color AccentSoft = Color.FromArgb(251, 238, 241);
    public static readonly Color Text = Color.FromArgb(24, 24, 27);
    public static readonly Color TextMuted = Color.FromArgb(113, 113, 122);
    public static readonly Color Border = Color.FromArgb(228, 228, 231);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Info = Color.FromArgb(37, 99, 235);

    public static readonly Font Body = new("Segoe UI", 10f);
    public static readonly Font BodyBold = new("Segoe UI", 10f, FontStyle.Bold);
    public static readonly Font Small = new("Segoe UI", 9f);
    public static readonly Font SmallBold = new("Segoe UI", 9f, FontStyle.Bold);
    public static readonly Font Heading = new("Segoe UI Semibold", 13f);
    public static readonly Font Title = new("Segoe UI Semibold", 20f);
    public static readonly Font Display = new("Segoe UI Semibold", 22f);

    private static float? scale;

    /// <summary>Screen scale factor (1.0 = 96 DPI, 1.25 = 125 %, ...).</summary>
    public static float Scale
    {
        get
        {
            if (scale == null)
            {
                using var g = Graphics.FromHwnd(IntPtr.Zero);
                scale = g.DpiX / 96f;
            }
            return scale.Value;
        }
    }

    /// <summary>Converts a pixel value designed for 96 DPI to the current screen.</summary>
    public static int S(int px) => (int)Math.Round(px * Scale);
    public static Size Sz(int w, int h) => new(S(w), S(h));
    public static Padding P(int all) => new(S(all));
    public static Padding P(int left, int top, int right, int bottom) => new(S(left), S(top), S(right), S(bottom));
}

public static class Draw
{
    public static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d < 2) { path.AddRectangle(r); return path; }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <summary>Paints the parent's color so rounded corners blend in.</summary>
    public static void Background(Graphics g, Control c)
    {
        using var brush = new SolidBrush(c.Parent?.BackColor ?? Theme.Background);
        g.FillRectangle(brush, c.ClientRectangle);
    }
}
