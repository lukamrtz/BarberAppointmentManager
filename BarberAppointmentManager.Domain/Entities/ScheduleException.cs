
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Domain.Entities;

/// <summary>
///— A one-off change to the weekly schedule for a specific date.
///</summary>
public class ScheduleException
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public ExceptionKind Kind { get; set; }
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
    public string Note { get; set; } = "";
}
