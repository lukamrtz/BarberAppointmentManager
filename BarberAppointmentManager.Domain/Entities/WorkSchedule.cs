
namespace BarberAppointmentManager.Domain.Entities;

/// <summary>Normal opening hours for one day of the week.</summary>
public class DaySchedule
{
    public DayOfWeek Day { get; set; }
    public bool IsOpen { get; set; }
    public TimeSpan Start { get; set; } = TimeSpan.FromHours(9);
    public TimeSpan End { get; set; } = TimeSpan.FromHours(18);
}

/// <summary>The fixed weekly schedule plus the length of one appointment slot.</summary>
public class WorkSchedule
{
    public int SlotMinutes { get; set; } = 30;
    public bool BreakEnabled { get; set; }
    public TimeSpan BreakStart { get; set; } = TimeSpan.FromHours(12);
    public TimeSpan BreakEnd { get; set; } = TimeSpan.FromHours(13);
    public List<DaySchedule> Days { get; set; } = new();

    public static WorkSchedule CreateDefault()
    {
        var schedule = new WorkSchedule();

        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            schedule.Days.Add(new DaySchedule
            {
                Day = day,
                IsOpen = day != DayOfWeek.Sunday
            });
        }

        return schedule;
    }
}
