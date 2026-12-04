using BarberAppointmentManager.Models;

namespace BarberAppointmentManager.Data;

/// <summary>In-memory data context loaded from an <see cref="IDataStore"/>.</summary>
public class AppData
{
    private readonly IDataStore store;

    public List<Client> Clients { get; }
    public List<Service> Services { get; }
    public List<Appointment> Appointments { get; }
    public List<ScheduleException> Exceptions { get; }
    public WorkSchedule Schedule { get; }

    public AppData(IDataStore store)
    {
        this.store = store;
        Clients = store.LoadList<Client>("clients.json");
        Services = store.LoadList<Service>("services.json");
        Appointments = store.LoadList<Appointment>("appointments.json");
        Exceptions = store.LoadList<ScheduleException>("exceptions.json");
        Schedule = store.Load("schedule.json", WorkSchedule.CreateDefault);
    }

    public void Save()
    {
        store.Save("clients.json", Clients);
        store.Save("services.json", Services);
        store.Save("appointments.json", Appointments);
        store.Save("exceptions.json", Exceptions);
        store.Save("schedule.json", Schedule);
    }

    public static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;
}
