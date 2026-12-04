using System.Drawing.Drawing2D;

namespace BarberAppointmentManager.UI;

public class ToggleSwitch : Control
{
    private bool isChecked;
    public event EventHandler? CheckedChanged;

    public bool Checked
    {
        get => isChecked;
        set
        {
            if (isChecked == value) return;
            isChecked = value;
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public ToggleSwitch()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = Theme.Sz(46, 26);
        Cursor = Cursors.Hand;
    }

    protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 8 || Height < 8) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Draw.Background(g, this);
        using var track = Draw.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Height / 2);
        using var trackBrush = new SolidBrush(isChecked ? Theme.Accent : Color.FromArgb(212, 212, 216));
        g.FillPath(trackBrush, track);
        int d = Height - Theme.S(6);
        int x = isChecked ? Width - d - Theme.S(3) : Theme.S(3);
        g.FillEllipse(Brushes.White, x, Theme.S(3), d, d);
    }
}
