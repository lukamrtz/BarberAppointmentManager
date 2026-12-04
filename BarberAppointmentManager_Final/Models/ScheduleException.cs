namespace BarberAppointmentManager.Models;

public enum ExceptionKind
{
    DayOff = 0,       // closed the whole day
    CustomHours = 1,  // different opening hours for that date
    BlockRange = 2    // normal hours, but one time range is unavailable
}

/// <summary>A one-off change to the weekly schedule for a specific date.</summary>
public class ScheduleException
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public ExceptionKind Kind { get; set; }
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
    public string Note { get; set; } = "";
}
