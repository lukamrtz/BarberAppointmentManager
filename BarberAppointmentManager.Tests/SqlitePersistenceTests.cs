using System.Text.Json;
using BarberAppointmentManager.Infrastructure.Persistence;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using Microsoft.Data.Sqlite;

namespace BarberAppointmentManager.Tests;

public class SqlitePersistenceTests
{
    [Fact]
    public void Sqlite_store_reloads_clients_and_schedule()
    {
        var directory = NewDirectory();
        try
        {
            var store = new SqliteDataStore(directory);
            SeedStore(store);
            var reopened = new SqliteDataStore(directory);
            AssertStoredRecords(reopened);
        }
        finally
        {
            DeleteDirectory(directory);
        }
    }

    private static void SeedStore(SqliteDataStore store)
    {
        store.Save("clients.json", new List<Client> { new() { Id = 7, Name = "Ana", Phone = "555" } });
        store.Save("services.json", new List<Service> { new() { Id = 3, Name = "Cut", Price = 149.95m } });
        store.Save("appointments.json", new List<Appointment> { new() { Id = 9, ClientId = 7, ServiceId = 3, Status = AppointmentStatus.Confirmed } });
        store.Save("exceptions.json", new List<ScheduleException> { new() { Id = 4, Kind = ExceptionKind.BlockRange, Start = TimeSpan.FromHours(12), End = TimeSpan.FromHours(13) } });
        store.Save("schedule.json", WorkSchedule.CreateDefault());
    }

    private static void AssertStoredRecords(SqliteDataStore store)
    {
        Assert.Equal("Ana", Assert.Single(store.LoadList<Client>("clients.json")).Name);
        Assert.Equal(7, Assert.Single(store.LoadList<Client>("clients.json")).Id);
        Assert.Equal(149.95m, Assert.Single(store.LoadList<Service>("services.json")).Price);
        Assert.Equal(AppointmentStatus.Confirmed, Assert.Single(store.LoadList<Appointment>("appointments.json")).Status);
        Assert.Equal(TimeSpan.FromHours(12), Assert.Single(store.LoadList<ScheduleException>("exceptions.json")).Start);
        Assert.Equal(7, store.Load("schedule.json", WorkSchedule.CreateDefault).Days.Count);
    }

    [Fact]
    public void Legacy_json_is_imported_without_being_removed()
    {
        var directory = NewDirectory();
        var path = Path.Combine(directory, "clients.json");
        File.WriteAllText(path, JsonSerializer.Serialize(new List<Client>
        {
            new() { Id = 12, Name = "Legacy Client", Phone = "123" }
        }));
        try
        {
            var store = new SqliteDataStore(directory);
            Assert.Equal("Legacy Client", Assert.Single(store.LoadList<Client>("clients.json")).Name);
            Assert.True(File.Exists(path));
        }
        finally
        {
            DeleteDirectory(directory);
        }
    }

    [Fact]
    public void Sql_looking_client_input_is_stored_as_plain_text()
    {
        var directory = NewDirectory();
        try
        {
            var store = new SqliteDataStore(directory);
            const string input = "x'); DROP TABLE Clients;--";
            store.Save("clients.json", new List<Client> { new() { Id = 1, Name = input, Phone = "555" } });

            Assert.Equal(input, Assert.Single(store.LoadList<Client>("clients.json")).Name);
            Assert.Equal(input, Assert.Single(store.LoadList<Client>("clients.json")).Name);
        }
        finally
        {
            DeleteDirectory(directory);
        }
    }

    private static string NewDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "BarberAppointmentManager.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void DeleteDirectory(string path)
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(path, true);
    }
}
