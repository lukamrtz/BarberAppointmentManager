using System.Text.Json;
using BarberAppointmentManager.Application.Interfaces;
using BarberAppointmentManager.Domain.Entities;
using BarberAppointmentManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BarberAppointmentManager.Infrastructure.Persistence;

/// <summary>Repository for application data, backed by an EF Core SQLite database.</summary>
public sealed class SqliteDataStore : IDataStore
{
    private readonly string directory;
    private readonly string connectionString;

    public SqliteDataStore(string? directory = null)
    {
        this.directory = directory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BarberAppointmentManager", "Data");
        Directory.CreateDirectory(this.directory);
        connectionString = $"Data Source={Path.Combine(this.directory, "barber-appointments.db")}";
        using var db = CreateContext();
        db.Database.EnsureCreated();
        ImportLegacyJsonOnce(db);
    }

    public List<T> LoadList<T>(string name) => Load(name, () => new List<T>());

    public T Load<T>(string name, Func<T> createDefault)
    {
        using var db = CreateContext();
        object? value = name switch
        {
            "clients.json" => LoadClients(db),
            "services.json" => LoadServices(db),
            "appointments.json" => LoadAppointments(db),
            "exceptions.json" => LoadExceptions(db),
            "schedule.json" => LoadSchedule(db),
            _ => throw UnknownCollection(name)
        };
        return value is T result ? result : createDefault();
    }

    public void Save<T>(string name, T item)
    {
        using var db = CreateContext();
        using var transaction = db.Database.BeginTransaction();
        SaveCollection(db, name, item);
        db.SaveChanges();
        transaction.Commit();
    }

    private BarberDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BarberDbContext>()
            .UseSqlite(connectionString)
            .Options;
        return new BarberDbContext(options);
    }

    private static void SaveCollection<T>(BarberDbContext db, string name, T item)
    {
        switch (name)
        {
            case "clients.json": Replace(db.Clients, Require<List<Client>>(item).Select(MapClient).ToList()); break;
            case "services.json": Replace(db.Services, Require<List<Service>>(item).Select(MapService).ToList()); break;
            case "appointments.json": Replace(db.Appointments, Require<List<Appointment>>(item).Select(MapAppointment).ToList()); break;
            case "exceptions.json": Replace(db.ScheduleExceptions, Require<List<ScheduleException>>(item).Select(MapException).ToList()); break;
            case "schedule.json": ReplaceSchedule(db, MapSchedule(Require<WorkSchedule>(item))); break;
            default: throw UnknownCollection(name);
        }
    }

    private static List<Client> LoadClients(BarberDbContext db) => db.Clients.AsNoTracking()
        .Select(row => new Client { Id = row.Id, Name = row.Name, Phone = row.Phone, CreatedAt = row.CreatedAt })
        .ToList();

    private static List<Service> LoadServices(BarberDbContext db) => db.Services.AsNoTracking()
        .Select(row => new Service { Id = row.Id, Name = row.Name, Price = row.Price })
        .ToList();

    private static List<Appointment> LoadAppointments(BarberDbContext db) => db.Appointments.AsNoTracking()
        .Select(row => new Appointment
        {
            Id = row.Id, ClientId = row.ClientId, ServiceId = row.ServiceId,
            StartDateTime = row.StartDateTime, Status = row.Status, Notes = row.Notes, CreatedAt = row.CreatedAt
        }).ToList();

    private static List<ScheduleException> LoadExceptions(BarberDbContext db) =>
        db.ScheduleExceptions.AsNoTracking().ToList().Select(MapException).ToList();

    private static WorkSchedule? LoadSchedule(BarberDbContext db)
    {
        var record = db.WorkSchedules.AsNoTracking().Include(item => item.Days)
            .SingleOrDefault(item => item.Id == 1);
        return record is null ? null : MapSchedule(record);
    }

    private static void Replace<TEntity>(DbSet<TEntity> set, List<TEntity> records) where TEntity : class
    {
        set.ExecuteDelete();
        set.AddRange(records);
    }

    private static void ReplaceSchedule(BarberDbContext db, WorkScheduleRecord schedule)
    {
        db.WorkSchedules.ExecuteDelete();
        foreach (var day in schedule.Days) day.ScheduleId = 1;
        db.WorkSchedules.Add(schedule);
    }

    private static TItem Require<TItem>(object? value) =>
        value is TItem item ? item : throw new ArgumentException(
            $"The data type does not match the {typeof(TItem).Name} collection.");

    private static ClientRecord MapClient(Client item) =>
        new() { Id = item.Id, Name = item.Name, Phone = item.Phone, CreatedAt = item.CreatedAt };

    private static ServiceRecord MapService(Service item) =>
        new() { Id = item.Id, Name = item.Name, Price = item.Price };

    private static AppointmentRecord MapAppointment(Appointment item) => new()
    {
        Id = item.Id, ClientId = item.ClientId, ServiceId = item.ServiceId,
        StartDateTime = item.StartDateTime, Status = item.Status, Notes = item.Notes, CreatedAt = item.CreatedAt
    };

    private static ScheduleExceptionRecord MapException(ScheduleException item) => new()
    {
        Id = item.Id, Date = item.Date, Kind = (int)item.Kind,
        Start = item.Start, End = item.End, Note = item.Note
    };

    private static ScheduleException MapException(ScheduleExceptionRecord item) => new()
    {
        Id = item.Id, Date = item.Date, Kind = (ExceptionKind)item.Kind,
        Start = item.Start, End = item.End, Note = item.Note
    };

    private static WorkScheduleRecord MapSchedule(WorkSchedule item) => new()
    {
        Id = 1, SlotMinutes = item.SlotMinutes, BreakEnabled = item.BreakEnabled,
        BreakStart = item.BreakStart, BreakEnd = item.BreakEnd,
        Days = item.Days.Select(day => new WorkDayRecord
        {
            ScheduleId = 1, Day = (int)day.Day, IsOpen = day.IsOpen, Start = day.Start, End = day.End
        }).ToList()
    };

    private static WorkSchedule MapSchedule(WorkScheduleRecord item) => new()
    {
        SlotMinutes = item.SlotMinutes, BreakEnabled = item.BreakEnabled,
        BreakStart = item.BreakStart, BreakEnd = item.BreakEnd,
        Days = item.Days.Select(day => new DaySchedule
        {
            Day = (DayOfWeek)day.Day, IsOpen = day.IsOpen, Start = day.Start, End = day.End
        }).ToList()
    };

    private void ImportLegacyJsonOnce(BarberDbContext db)
    {
        if (db.ImportStates.Any(state => state.Id == 1 && state.Completed)) return;
        using var transaction = db.Database.BeginTransaction();
        ImportCollection<ClientRecord>(db, "clients.json", db.Clients);
        ImportCollection<ServiceRecord>(db, "services.json", db.Services);
        ImportCollection<AppointmentRecord>(db, "appointments.json", db.Appointments);
        ImportCollection<ScheduleExceptionRecord>(db, "exceptions.json", db.ScheduleExceptions);
        ImportSchedule(db);
        db.ImportStates.ExecuteDelete();
        db.ImportStates.Add(new ImportState { Id = 1, Completed = true });
        db.SaveChanges();
        transaction.Commit();
    }

    private void ImportCollection<TEntity>(BarberDbContext db, string name, DbSet<TEntity> table)
        where TEntity : class
    {
        var path = Path.Combine(directory, name);
        if (!File.Exists(path) || table.Any()) return;
        var records = JsonSerializer.Deserialize<List<TEntity>>(File.ReadAllText(path))
            ?? throw new InvalidDataException($"Legacy data in {name} is empty or invalid.");
        table.AddRange(records);
    }

    private void ImportSchedule(BarberDbContext db)
    {
        var path = Path.Combine(directory, "schedule.json");
        if (!File.Exists(path) || db.WorkSchedules.Any()) return;
        var schedule = JsonSerializer.Deserialize<WorkScheduleRecord>(File.ReadAllText(path))
            ?? throw new InvalidDataException("Legacy schedule data is empty or invalid.");
        schedule.Id = 1;
        foreach (var day in schedule.Days) day.ScheduleId = 1;
        db.WorkSchedules.Add(schedule);
    }

    private static InvalidOperationException UnknownCollection(string name) =>
        new($"Unsupported application data collection: {name}");
}

/// <summary>Factory for the production persistence adapter.</summary>
public static class DataStoreFactory
{
    public static IDataStore CreateDefault() => new SqliteDataStore();
}
