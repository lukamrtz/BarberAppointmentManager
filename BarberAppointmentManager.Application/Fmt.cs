using System.Globalization;
using BarberAppointmentManager.Logic;

namespace BarberAppointmentManager;

/// <summary>Display formatting helpers so every screen shows dates and times the same way.</summary>
public static class Fmt
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Time(DateTime d) => d.ToString("h:mm tt", Inv);
    public static string Time(TimeSpan t) => DateTime.Today.Add(t).ToString("h:mm tt", Inv);
    public static string Date(DateTime d) => d.ToString("dd/MM/yyyy", Inv);
    public static string ShortDate(DateTime d) => d.ToString("ddd dd MMM", Inv);
    public static string LongDate(DateTime d) => d.ToString("dddd, MMMM d", Inv);
    public static string Money(decimal v) => $"C$ {v:N2}";
    public static string Range(TimeRange r) => $"{Time(r.Start)} - {Time(r.End)}";

    public static string RelativeDate(DateTime d)
    {
        if (d.Date == DateTime.Today) return "Today";
        if (d.Date == DateTime.Today.AddDays(1)) return "Tomorrow";
        return ShortDate(d);
    }
}
