using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Tests;

public class ScheduleTests
{
    [Fact]
    public void Open_day_generates_slots_from_weekly_hours()
    {
        var app = TestSupport.NewApp(); // default: 9:00-18:00, 30 min slots
        var slots = ScheduleManager.GetSlots(TestSupport.FutureDate(DayOfWeek.Monday), app.Data);
        Assert.Equal(18, slots.Count);
        Assert.Equal(TimeSpan.FromHours(9), slots[0].Start.TimeOfDay);
        Assert.All(slots, s => Assert.True(s.IsFree));
    }

    [Fact]
    public void Closed_weekday_has_no_slots()
    {
        var app = TestSupport.NewApp(); // Sunday is closed by default
        Assert.Empty(ScheduleManager.GetSlots(TestSupport.FutureDate(DayOfWeek.Sunday), app.Data));
    }

    [Fact]
    public void Daily_break_is_excluded()
    {
        var app = TestSupport.NewApp();
        app.Data.Schedule.BreakEnabled = true; // 12:00-13:00
        var slots = ScheduleManager.GetSlots(TestSupport.FutureDate(DayOfWeek.Tuesday), app.Data);
        Assert.Equal(16, slots.Count);
        Assert.DoesNotContain(slots, s => s.Start.TimeOfDay >= TimeSpan.FromHours(12) && s.Start.TimeOfDay < TimeSpan.FromHours(13));
    }

    [Fact]
    public void Day_off_removes_every_slot()
    {
        var app = TestSupport.NewApp();
        var date = TestSupport.FutureDate(DayOfWeek.Wednesday);
        var result = app.Schedule.AddException(new ScheduleException { Date = date, Kind = ExceptionKind.DayOff });
        Assert.True(result.Success);
        Assert.Empty(ScheduleManager.GetSlots(date, app.Data));
    }

    [Fact]
    public void Custom_hours_replace_the_weekly_hours_for_that_date_only()
    {
        var app = TestSupport.NewApp();
        var date = TestSupport.FutureDate(DayOfWeek.Thursday);
        app.Schedule.AddException(new ScheduleException
        {
            Date = date, Kind = ExceptionKind.CustomHours, Start = TimeSpan.FromHours(10), End = TimeSpan.FromHours(12)
        });
        Assert.Equal(4, ScheduleManager.GetSlots(date, app.Data).Count);
        Assert.Equal(18, ScheduleManager.GetSlots(date.AddDays(7), app.Data).Count);
    }

    [Fact]
    public void Blocked_range_is_unavailable()
    {
        var app = TestSupport.NewApp();
        var date = TestSupport.FutureDate(DayOfWeek.Friday);
        app.Schedule.AddException(new ScheduleException
        {
            Date = date, Kind = ExceptionKind.BlockRange, Start = TimeSpan.FromHours(14), End = TimeSpan.FromHours(16)
        });
        var slots = ScheduleManager.GetSlots(date, app.Data);
        Assert.Equal(14, slots.Count);
        Assert.DoesNotContain(slots, s => s.Start.TimeOfDay >= TimeSpan.FromHours(14) && s.Start.TimeOfDay < TimeSpan.FromHours(16));
    }

    [Fact]
    public void Exception_with_end_before_start_is_rejected()
    {
        var app = TestSupport.NewApp();
        var result = app.Schedule.AddException(new ScheduleException
        {
            Date = TestSupport.FutureDate(DayOfWeek.Monday), Kind = ExceptionKind.BlockRange,
            Start = TimeSpan.FromHours(15), End = TimeSpan.FromHours(14)
        });
        Assert.False(result.Success);
    }

    [Fact]
    public void Weekly_hours_must_end_after_they_start()
    {
        var app = TestSupport.NewApp();
        var days = WorkSchedule.CreateDefault().Days;
        days[1].End = TimeSpan.FromHours(8); // Monday ends before it starts (start 9:00)
        var result = app.Schedule.SaveWeekly(days, false, TimeSpan.FromHours(12), TimeSpan.FromHours(13), 30);
        Assert.False(result.Success);
    }
}
