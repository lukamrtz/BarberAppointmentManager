namespace BarberAppointmentManager.UI;

public record TimeOption(TimeSpan Value)
{
    public override string ToString() => Fmt.Time(Value);
}

/// <summary>Drop-down of times in 15-minute steps.</summary>
public class TimeCombo : ModernCombo
{
    public TimeCombo(int fromHour = 5, int toHour = 23)
    {
        var options = new List<object>();
        for (var t = TimeSpan.FromHours(fromHour); t <= TimeSpan.FromHours(toHour); t += TimeSpan.FromMinutes(15))
            options.Add(new TimeOption(t));
        SetItems(options);
    }

    public TimeSpan Value
    {
        get => SelectedItem is TimeOption o ? o.Value : TimeSpan.Zero;
        set
        {
            for (int i = 0; i < Items.Count; i++)
            {
                if (Items[i] is TimeOption o && o.Value == value) { SelectedIndex = i; return; }
            }
        }
    }
}
