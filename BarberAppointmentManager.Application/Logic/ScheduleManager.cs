using BarberAppointmentManager.Data;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Logic;

public readonly record struct TimeRange(TimeSpan Start, TimeSpan End);

/// <param name="Start">Slot start time.</param>
/// <param name="IsFree">False when an active appointment already holds this slot.</param>
public record Slot(DateTime Start, bool IsFree);

/// <summary>
/// Works out when the barber can take appointments: weekly hours first,
/// then the one-off changes for the specific date on top of them.
/// </summary>
public static class ScheduleManager
{
    public static List<TimeRange> GetWorkWindows(DateTime date, AppData data)
        => GetWorkWindows(date, data.Schedule, data.Exceptions);

    public static List<TimeRange> GetWorkWindows(DateTime date, WorkSchedule schedule, IEnumerable<ScheduleException> exceptions)
    {
        date = date.Date;
        var today = exceptions.Where(e => e.Date.Date == date).ToList();
        if (today.Any(e => e.Kind == ExceptionKind.DayOff)) return new List<TimeRange>();

        var windows = new List<TimeRange>();
        var custom = today.FirstOrDefault(e => e.Kind == ExceptionKind.CustomHours);
        if (custom != null)
        {
            windows.Add(new TimeRange(custom.Start, custom.End));
        }
        else
        {
            var day = schedule.Days.FirstOrDefault(d => d.Day == date.DayOfWeek);
            if (day == null || !day.IsOpen) return new List<TimeRange>();
            windows.Add(new TimeRange(day.Start, day.End));
            if (schedule.BreakEnabled)
                windows = Subtract(windows, schedule.BreakStart, schedule.BreakEnd);
        }

        foreach (var block in today.Where(e => e.Kind == ExceptionKind.BlockRange))
            windows = Subtract(windows, block.Start, block.End);

        return windows;
    }

    private static List<TimeRange> Subtract(List<TimeRange> windows, TimeSpan blockStart, TimeSpan blockEnd)
    {
        var result = new List<TimeRange>();
        foreach (var w in windows)
        {
            if (blockEnd <= w.Start || blockStart >= w.End) { result.Add(w); continue; }
            if (blockStart > w.Start) result.Add(new TimeRange(w.Start, blockStart));
            if (blockEnd < w.End) result.Add(new TimeRange(blockEnd, w.End));
        }
        return result;
    }

    /// <summary>Every bookable slot of the day that has not already passed.</summary>
    public static List<Slot> GetSlots(DateTime date, AppData data)
    {
        var length = TimeSpan.FromMinutes(Math.Max(5, data.Schedule.SlotMinutes));
        var active = data.Appointments
            .Where(a => a.Status != AppointmentStatus.Cancelled && a.StartDateTime.Date == date.Date)
            .ToList();

        var slots = new List<Slot>();
        foreach (var window in GetWorkWindows(date, data))
        {
            for (var t = window.Start; t + length <= window.End; t += length)
            {
                DateTime start = date.Date + t;
                DateTime end = start + length;
                if (start <= DateTime.Now) continue;
                bool taken = active.Any(a => a.StartDateTime < end && a.StartDateTime + length > start);
                slots.Add(new Slot(start, !taken));
            }
        }
        return slots.OrderBy(s => s.Start).ToList();
    }

    public static bool IsSlotFree(DateTime start, AppData data)
        => GetSlots(start.Date, data).Any(s => s.Start == start && s.IsFree);

    /// <summary>Short text such as "9:00 AM - 6:00 PM" or "Closed".</summary>
    public static string DescribeDay(DateTime date, AppData data)
    {
        var windows = GetWorkWindows(date, data);
        return windows.Count == 0 ? "Closed" : string.Join(", ", windows.Select(Fmt.Range));
    }

    /// <summary>How many active appointments a new schedule change would leave outside working hours.</summary>
    public static int CountAffected(ScheduleException ex, AppData data)
    {
        var length = TimeSpan.FromMinutes(Math.Max(5, data.Schedule.SlotMinutes));
        return data.Appointments.Count(a =>
        {
            if (a.Status == AppointmentStatus.Cancelled || a.StartDateTime.Date != ex.Date.Date) return false;
            TimeSpan s = a.StartDateTime.TimeOfDay, e = s + length;
            return ex.Kind switch
            {
                ExceptionKind.DayOff => true,
                ExceptionKind.CustomHours => s < ex.Start || e > ex.End,
                _ => s < ex.End && e > ex.Start
            };
        });
    }
}
