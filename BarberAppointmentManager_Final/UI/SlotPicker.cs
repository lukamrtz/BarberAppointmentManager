using System.Drawing.Drawing2D;
using BarberAppointmentManager.Logic;

namespace BarberAppointmentManager.UI;

/// <summary>One selectable time chip.</summary>
public class SlotChip : Control
{
    private static readonly Font StrikeFont = new("Segoe UI", 10f, FontStyle.Strikeout);
    private bool hover, selected;

    public Slot Slot { get; }
    public bool Selected { get => selected; set { selected = value; Invalidate(); } }

    public SlotChip(Slot slot)
    {
        Slot = slot;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = Theme.Sz(100, 38);
        Margin = new Padding(0, 0, Theme.S(8), Theme.S(8));
        Cursor = slot.IsFree ? Cursors.Hand : Cursors.Default;
        Font = Theme.Body;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 8 || Height < 8) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Draw.Background(g, this);

        Color bg, fg, border;
        Font font = Font;
        if (!Slot.IsFree)
        {
            bg = Color.FromArgb(244, 244, 245); fg = Color.FromArgb(161, 161, 170); border = bg; font = StrikeFont;
        }
        else if (selected)
        {
            bg = Theme.Accent; fg = Color.White; border = Theme.Accent;
        }
        else
        {
            bg = hover ? Theme.AccentSoft : Color.White; fg = Theme.Text; border = hover ? Theme.Accent : Theme.Border;
        }

        using var path = Draw.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Theme.S(9));
        using var fill = new SolidBrush(bg);
        using var pen = new Pen(border);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
        TextRenderer.DrawText(g, Fmt.Time(Slot.Start), font, ClientRectangle, fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }
}

/// <summary>Grid of time chips for one day. Only free chips can be selected.</summary>
public class SlotPicker : FlowLayoutPanel
{
    private SlotChip? current;

    public DateTime? SelectedStart { get; private set; }
    public event EventHandler? SelectionChanged;

    public SlotPicker()
    {
        AutoScroll = true;
        WrapContents = true;
        FlowDirection = FlowDirection.LeftToRight;
    }

    public void SetSlots(IEnumerable<Slot> slots, string emptyMessage)
    {
        SuspendLayout();
        var old = Controls.Cast<Control>().ToList();
        Controls.Clear();
        foreach (var c in old) c.Dispose();
        current = null;
        SelectedStart = null;

        var list = slots.ToList();
        if (list.Count == 0)
        {
            Controls.Add(new Label
            {
                Text = emptyMessage,
                AutoSize = true,
                Font = Theme.Body,
                ForeColor = Theme.TextMuted,
                Margin = new Padding(0, Theme.S(6), 0, 0)
            });
        }
        foreach (var slot in list)
        {
            var chip = new SlotChip(slot);
            chip.Click += (_, _) => Pick(chip);
            Controls.Add(chip);
        }
        ResumeLayout(true);
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Pick(SlotChip chip)
    {
        if (!chip.Slot.IsFree) return;
        if (current != null) current.Selected = false;
        current = chip;
        chip.Selected = true;
        SelectedStart = chip.Slot.Start;
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }
}
