using System.Globalization;

namespace BarberAppointmentManager.UI;

/// <summary>Date picker that shows a calendar popup.</summary>
public class DateField : DropField
{
    private DateTime selected = DateTime.Today;

    public event EventHandler? ValueChanged;
    public DateTime MinDate { get; set; } = DateTime.Today;

    public DateTime Value
    {
        get => selected;
        set
        {
            var v = value.Date < MinDate.Date ? MinDate.Date : value.Date;
            if (v == selected) return;
            selected = v;
            Invalidate();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override string DisplayText
        => selected.ToString("ddd, dd MMM yyyy", CultureInfo.InvariantCulture);

    protected override Control CreatePopup()
    {
        var holder = new Panel { BackColor = Color.White, Size = Theme.Sz(262, 202) };
        var cal = new MonthCalendar
        {
            MaxSelectionCount = 1,
            MinDate = MinDate.Date,
            Location = new Point(Theme.S(4), Theme.S(4))
        };
        cal.SetDate(selected < MinDate.Date ? MinDate.Date : selected);
        cal.DateSelected += (_, e) => { Value = e.Start; ClosePopup(); };
        holder.Controls.Add(cal);
        return holder;
    }
}
