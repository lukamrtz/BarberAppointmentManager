using BarberAppointmentManager.Data;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Logic;

/// <summary>Validates and stores the weekly schedule and the one-off changes for single dates.</summary>
public class ScheduleService
{
    private readonly AppData data;
    public ScheduleService(AppData data) => this.data = data;

    public OperationResult SaveWeekly(IEnumerable<DaySchedule> days, bool breakEnabled, TimeSpan breakStart, TimeSpan breakEnd, int slotMinutes)
    {
        var list = days.ToList();
        foreach (var d in list)
            if (d.IsOpen && d.End <= d.Start) return OperationResult.Fail($"Check {d.Day}: it must end after it starts.");
        if (breakEnabled && breakEnd <= breakStart) return OperationResult.Fail("Check the daily break: it must end after it starts.");
        if (slotMinutes < 5 || slotMinutes > 240) return OperationResult.Fail("Choose a valid appointment length.");

        var schedule = data.Schedule;
        schedule.Days.Clear();
        schedule.Days.AddRange(list);
        schedule.BreakEnabled = breakEnabled;
        schedule.BreakStart = breakStart;
        schedule.BreakEnd = breakEnd;
        schedule.SlotMinutes = slotMinutes;
        data.Save();
        return OperationResult.Ok("Weekly hours saved.");
    }

    public OperationResult ValidateException(ScheduleException ex)
    {
        if (ex.Date.Date < DateTime.Today) return OperationResult.Fail("Choose today or a future date.");
        if (ex.Kind != ExceptionKind.DayOff && ex.End <= ex.Start) return OperationResult.Fail("The end time must be after the start time.");
        return OperationResult.Ok();
    }

    public int CountAffected(ScheduleException ex) => ScheduleManager.CountAffected(ex, data);

    /// <summary>A date holds at most one "day off" / "different hours" rule; a new one replaces the old.</summary>
    public OperationResult AddException(ScheduleException ex)
    {
        var check = ValidateException(ex);
        if (!check.Success) return check;

        ex.Date = ex.Date.Date;
        ex.Id = AppData.NextId(data.Exceptions.Select(x => x.Id));
        if (ex.Kind == ExceptionKind.DayOff) { ex.Start = TimeSpan.Zero; ex.End = TimeSpan.Zero; }
        if (ex.Kind != ExceptionKind.BlockRange)
            data.Exceptions.RemoveAll(x => x.Date.Date == ex.Date && x.Kind != ExceptionKind.BlockRange);

        data.Exceptions.Add(ex);
        data.Save();
        return OperationResult.Ok($"Saved for {Fmt.ShortDate(ex.Date)}: {ScheduleManager.DescribeDay(ex.Date, data)}");
    }

    public OperationResult RemoveException(int id)
    {
        if (data.Exceptions.RemoveAll(x => x.Id == id) == 0) return OperationResult.Fail("Change not found.");
        data.Save();
        return OperationResult.Ok("Change removed. Normal hours apply again.");
    }

    public List<ScheduleException> GetUpcomingExceptions()
        => data.Exceptions.Where(x => x.Date.Date >= DateTime.Today).OrderBy(x => x.Date).ThenBy(x => x.Start).ToList();
}
