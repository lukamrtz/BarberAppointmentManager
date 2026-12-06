using BarberAppointmentManager.Data;
using BarberAppointmentManager.Logic;
using BarberAppointmentManager.Application.Interfaces;

namespace BarberAppointmentManager.Tests;

/// <summary>Store that keeps nothing on disk, so tests never touch real data.</summary>
public class InMemoryDataStore : BarberAppointmentManager.Application.Interfaces.IDataStore
{
    public List<T> LoadList<T>(string name) => new();

    public T Load<T>(string name, Func<T> createDefault) => createDefault();

    public void Save<T>(string name, T item) { }
}

public static class TestSupport
{
    public static AppServices NewApp() =>
        new(new AppData(new InMemoryDataStore()));

    public static DateTime FutureDate(DayOfWeek day)
    {
        var d = DateTime.Today.AddDays(7);

        while (d.DayOfWeek != day)
            d = d.AddDays(1);

        return d;
    }

    public static (int ClientId, int ServiceId) Seed(AppServices app)
    {
        app.Clients.Add("Carlos Mendoza", "88881234");
        app.Catalog.Add("Haircut", "150");

        return (app.Data.Clients[0].Id, app.Data.Services[0].Id);
    }
}