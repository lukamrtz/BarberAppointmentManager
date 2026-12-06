using BarberAppointmentManager.Data;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;

namespace BarberAppointmentManager.Logic;

public enum AppointmentFilter { Upcoming, Today, All }

public record AppointmentRow(int Id, DateTime Start, string Client, string Service, string Status, string Notes);

public record DashboardStats(int TodayCount, int Pending, int CompletedToday, decimal RevenueToday);

/// <summary>Booking rules and appointment queries. Pages never edit appointment lists directly.</summary>
public class AppointmentService
{
    private static readonly string[] ValidStatuses =
    {
        AppointmentStatus.Pending, AppointmentStatus.Confirmed, AppointmentStatus.Completed, AppointmentStatus.Cancelled
    };

    private readonly AppData data;
    public AppointmentService(AppData data) => this.data = data;

    public OperationResult Book(int clientId, int serviceId, DateTime start, string status, string? notes)
    {
        var client = data.Clients.FirstOrDefault(c => c.Id == clientId);
        if (client == null) return OperationResult.Fail("Choose a client.");
        if (data.Services.All(s => s.Id != serviceId)) return OperationResult.Fail("Choose a service.");
        if (!ValidStatuses.Contains(status)) return OperationResult.Fail("Invalid status.");
        if (!ScheduleManager.IsSlotFree(start, data)) return OperationResult.Fail("That time is no longer available.");

        data.Appointments.Add(new Appointment
        {
            Id = AppData.NextId(data.Appointments.Select(a => a.Id)),
            ClientId = clientId,
            ServiceId = serviceId,
            StartDateTime = start,
            Status = status,
            Notes = notes?.Trim() ?? ""
        });
        data.Save();
        return OperationResult.Ok($"Booked {client.Name}: {Fmt.RelativeDate(start)} at {Fmt.Time(start)}");
    }

    /// <summary>Rules: a cancelled appointment is final, and a completed one cannot be cancelled.</summary>
    public OperationResult SetStatus(int id, string status)
    {
        var appointment = data.Appointments.FirstOrDefault(a => a.Id == id);
        if (appointment == null) return OperationResult.Fail("Appointment not found.");
        if (!ValidStatuses.Contains(status)) return OperationResult.Fail("Invalid status.");
        if (appointment.Status == AppointmentStatus.Cancelled) return OperationResult.Fail("A cancelled appointment cannot be changed.");
        if (appointment.Status == AppointmentStatus.Completed && status == AppointmentStatus.Cancelled)
            return OperationResult.Fail("A completed appointment cannot be cancelled.");

        appointment.Status = status;
        data.Save();
        return OperationResult.Ok($"Appointment marked as {status.ToLowerInvariant()}.");
    }

    public List<AppointmentRow> Query(AppointmentFilter filter)
    {
        IEnumerable<Appointment> query = filter switch
        {
            AppointmentFilter.Today => data.Appointments.Where(a => a.StartDateTime.Date == DateTime.Today),
            AppointmentFilter.All => data.Appointments,
            _ => data.Appointments.Where(a => a.StartDateTime >= DateTime.Today && a.Status != AppointmentStatus.Cancelled)
        };
        query = filter == AppointmentFilter.All
            ? query.OrderByDescending(a => a.StartDateTime)
            : query.OrderBy(a => a.StartDateTime);

        return query.Select(a => new AppointmentRow(
            a.Id,
            a.StartDateTime,
            data.Clients.FirstOrDefault(c => c.Id == a.ClientId)?.Name ?? "Unknown",
            data.Services.FirstOrDefault(s => s.Id == a.ServiceId)?.Name ?? "Unknown",
            a.Status,
            a.Notes)).ToList();
    }

    public DashboardStats GetDashboardStats()
    {
        var today = data.Appointments
            .Where(a => a.StartDateTime.Date == DateTime.Today && a.Status != AppointmentStatus.Cancelled).ToList();
        var done = today.Where(a => a.Status == AppointmentStatus.Completed).ToList();
        decimal revenue = done.Sum(a => data.Services.FirstOrDefault(s => s.Id == a.ServiceId)?.Price ?? 0m);
        int pending = data.Appointments.Count(a => a.Status == AppointmentStatus.Pending);
        return new DashboardStats(today.Count, pending, done.Count, revenue);
    }
}
