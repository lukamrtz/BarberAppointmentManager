using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace BarberAppointmentManager.UI;

/// <summary>Text box with a rounded border that highlights on focus.</summary>
public class InputBox : Panel
{
    private bool focused;
    public TextBox Inner { get; } = new();
    public event EventHandler? EnterPressed;

    [AllowNull]
    public override string Text { get => Inner.Text; set => Inner.Text = value ?? ""; }
    public string PlaceholderText { get => Inner.PlaceholderText; set => Inner.PlaceholderText = value; }

    public InputBox()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = Theme.Sz(220, 42);
        Inner.BorderStyle = BorderStyle.None;
        Inner.Font = Theme.Body;
        Inner.BackColor = Color.White;
        Inner.ForeColor = Theme.Text;
        Inner.TextChanged += (_, _) => OnTextChanged(EventArgs.Empty);
        Inner.Enter += (_, _) => { focused = true; Invalidate(); };
        Inner.Leave += (_, _) => { focused = false; Invalidate(); };
        Inner.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            EnterPressed?.Invoke(this, EventArgs.Empty);
        };
        Controls.Add(Inner);
        LayoutInner();
    }

    public void Clear() => Inner.Clear();
    public new void Focus() => Inner.Focus();

    private void LayoutInner()
    {
        Inner.Width = Math.Max(10, Width - Theme.S(28));
        Inner.Location = new Point(Theme.S(14), Math.Max(0, (Height - Inner.Height) / 2));
    }

    protected override void OnResize(EventArgs eventargs) { base.OnResize(eventargs); LayoutInner(); }
    protected override void OnMouseDown(MouseEventArgs e) { Inner.Focus(); base.OnMouseDown(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 4 || Height < 4) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Draw.Background(g, this);
        using var path = Draw.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Theme.S(10));
        using var fill = new SolidBrush(Color.White);
        using var pen = new Pen(focused ? Theme.Accent : Theme.Border, focused ? 1.6f : 1f);
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
    }
}
