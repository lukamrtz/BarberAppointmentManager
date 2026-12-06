using BarberAppointmentManager.Data;

namespace BarberAppointmentManager.Logic;

/// <summary>Composition root for the business layer; this is what the UI receives.</summary>
public class AppServices
{
    public AppData Data { get; }
    public ClientService Clients { get; }
    public CatalogService Catalog { get; }
    public AppointmentService Appointments { get; }
    public ScheduleService Schedule { get; }

    public AppServices(AppData data)
    {
        Data = data;
        Clients = new ClientService(data);
        Catalog = new CatalogService(data);
        Appointments = new AppointmentService(data);
        Schedule = new ScheduleService(data);
    }
}
