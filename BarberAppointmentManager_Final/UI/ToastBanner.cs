namespace BarberAppointmentManager.UI;

/// <summary>Small message that appears bottom-right and disappears by itself.</summary>
public class ToastBanner : Control
{
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 2800 };
    private bool isError;

    public ToastBanner()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = Theme.Body;
        Visible = false;
        Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        timer.Tick += (_, _) => { timer.Stop(); Visible = false; };
    }

    public void Flash(string message, bool error = false)
    {
        isError = error;
        Text = message;
        var size = TextRenderer.MeasureText(message, Font);
        Size = new Size(size.Width + Theme.S(60), size.Height + Theme.S(26));
        if (Parent != null)
            Location = new Point(Parent.ClientSize.Width - Width - Theme.S(28), Parent.ClientSize.Height - Height - Theme.S(28));
        Visible = true;
        BringToFront();
        Invalidate();
        timer.Stop();
        timer.Start();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Width < 4 || Height < 4) return;
        using var path = Draw.RoundedRect(new Rectangle(0, 0, Width, Height), Theme.S(10));
        Region = new Region(path);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Sidebar);
        using var dot = new SolidBrush(isError ? Color.FromArgb(248, 113, 113) : Color.FromArgb(74, 222, 128));
        int d = Theme.S(10);
        g.FillEllipse(dot, Theme.S(18), (Height - d) / 2, d, d);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(Theme.S(38), 0, Width - Theme.S(44), Height), Color.White,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }
}
