using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Tests;

public class ServiceTests
{
    private static DateTime TenAm(DayOfWeek day) => TestSupport.FutureDate(day).AddHours(10);

    [Fact]
    public void Booking_a_free_slot_succeeds()
    {
        var app = TestSupport.NewApp();
        var (client, service) = TestSupport.Seed(app);
        var result = app.Appointments.Book(client, service, TenAm(DayOfWeek.Monday), AppointmentStatus.Confirmed, "");
        Assert.True(result.Success);
        Assert.Single(app.Data.Appointments);
    }

    [Fact]
    public void Same_slot_cannot_be_booked_twice()
    {
        var app = TestSupport.NewApp();
        var (client, service) = TestSupport.Seed(app);
        var time = TenAm(DayOfWeek.Monday);
        Assert.True(app.Appointments.Book(client, service, time, AppointmentStatus.Confirmed, "").Success);
        Assert.False(app.Appointments.Book(client, service, time, AppointmentStatus.Confirmed, "").Success);
    }

    [Fact]
    public void Cannot_book_outside_working_hours()
    {
        var app = TestSupport.NewApp();
        var (client, service) = TestSupport.Seed(app);
        var result = app.Appointments.Book(client, service, TenAm(DayOfWeek.Sunday), AppointmentStatus.Confirmed, "");
        Assert.False(result.Success);
    }

    [Fact]
    public void Cancelling_frees_the_slot()
    {
        var app = TestSupport.NewApp();
        var (client, service) = TestSupport.Seed(app);
        var time = TenAm(DayOfWeek.Tuesday);
        app.Appointments.Book(client, service, time, AppointmentStatus.Confirmed, "");
        Assert.True(app.Appointments.SetStatus(app.Data.Appointments[0].Id, AppointmentStatus.Cancelled).Success);
        Assert.True(ScheduleManager.IsSlotFree(time, app.Data));
    }

    [Fact]
    public void Cancelled_appointment_cannot_change_and_completed_cannot_be_cancelled()
    {
        var app = TestSupport.NewApp();
        var (client, service) = TestSupport.Seed(app);
        app.Appointments.Book(client, service, TenAm(DayOfWeek.Wednesday), AppointmentStatus.Confirmed, "");
        app.Appointments.Book(client, service, TenAm(DayOfWeek.Thursday), AppointmentStatus.Confirmed, "");
        int first = app.Data.Appointments[0].Id, second = app.Data.Appointments[1].Id;

        app.Appointments.SetStatus(first, AppointmentStatus.Cancelled);
        Assert.False(app.Appointments.SetStatus(first, AppointmentStatus.Confirmed).Success);

        app.Appointments.SetStatus(second, AppointmentStatus.Completed);
        Assert.False(app.Appointments.SetStatus(second, AppointmentStatus.Cancelled).Success);
    }

    [Fact]
    public void Day_off_reports_the_appointments_it_would_affect()
    {
        var app = TestSupport.NewApp();
        var (client, service) = TestSupport.Seed(app);
        var date = TestSupport.FutureDate(DayOfWeek.Friday);
        app.Appointments.Book(client, service, date.AddHours(10), AppointmentStatus.Confirmed, "");
        var dayOff = new ScheduleException { Date = date, Kind = ExceptionKind.DayOff };
        Assert.Equal(1, app.Schedule.CountAffected(dayOff));
    }

    [Fact]
    public void Client_phone_must_be_unique_and_required()
    {
        var app = TestSupport.NewApp();
        Assert.True(app.Clients.Add("Ana", "8888").Success);
        Assert.False(app.Clients.Add("Otra Ana", "8888").Success);
        Assert.False(app.Clients.Add("", "7777").Success);
    }

    [Fact]
    public void Client_with_active_appointment_cannot_be_deleted()
    {
        var app = TestSupport.NewApp();
        var (client, service) = TestSupport.Seed(app);
        app.Appointments.Book(client, service, TenAm(DayOfWeek.Monday), AppointmentStatus.Confirmed, "");
        Assert.False(app.Clients.Delete(client).Success);
    }

    [Theory]
    [InlineData("150", true)]
    [InlineData("99.50", true)]
    [InlineData("-5", false)]
    [InlineData("abc", false)]
    [InlineData("", false)]
    public void Price_parsing(string text, bool valid)
        => Assert.Equal(valid, CatalogService.TryParsePrice(text, out _));
}
