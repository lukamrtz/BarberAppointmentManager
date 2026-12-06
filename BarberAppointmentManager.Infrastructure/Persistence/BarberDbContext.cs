using Microsoft.EntityFrameworkCore;

namespace BarberAppointmentManager.Infrastructure.Persistence;

public sealed class BarberDbContext(DbContextOptions<BarberDbContext> options) : DbContext(options)
{
    public DbSet<ClientRecord> Clients => Set<ClientRecord>();
    public DbSet<ServiceRecord> Services => Set<ServiceRecord>();
    public DbSet<AppointmentRecord> Appointments => Set<AppointmentRecord>();
    public DbSet<ScheduleExceptionRecord> ScheduleExceptions => Set<ScheduleExceptionRecord>();
    public DbSet<WorkScheduleRecord> WorkSchedules => Set<WorkScheduleRecord>();
    public DbSet<WorkDayRecord> WorkDays => Set<WorkDayRecord>();
    public DbSet<ImportState> ImportStates => Set<ImportState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientRecord>().ToTable("Clients");
        modelBuilder.Entity<ServiceRecord>().ToTable("Services");
        modelBuilder.Entity<AppointmentRecord>().ToTable("Appointments");
        modelBuilder.Entity<ScheduleExceptionRecord>().ToTable("ScheduleExceptions");
        modelBuilder.Entity<WorkScheduleRecord>().ToTable("WorkSchedules");
        modelBuilder.Entity<WorkDayRecord>().ToTable("WorkDays");
        modelBuilder.Entity<ImportState>().ToTable("ImportStates");
        modelBuilder.Entity<WorkDayRecord>().HasIndex(day => new { day.ScheduleId, day.Day }).IsUnique();
        modelBuilder.Entity<WorkScheduleRecord>()
            .HasMany(schedule => schedule.Days)
            .WithOne()
            .HasForeignKey(day => day.ScheduleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ClientRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public sealed class ServiceRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}

public sealed class AppointmentRecord
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int ServiceId { get; set; }
    public DateTime StartDateTime { get; set; }
    public string Status { get; set; } = "Pending";
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public sealed class ScheduleExceptionRecord
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int Kind { get; set; }
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
    public string Note { get; set; } = "";
}

public sealed class WorkScheduleRecord
{
    public int Id { get; set; }
    public int SlotMinutes { get; set; }
    public bool BreakEnabled { get; set; }
    public TimeSpan BreakStart { get; set; }
    public TimeSpan BreakEnd { get; set; }
    public List<WorkDayRecord> Days { get; set; } = [];
}

public sealed class WorkDayRecord
{
    public int Id { get; set; }
    public int ScheduleId { get; set; }
    public int Day { get; set; }
    public bool IsOpen { get; set; }
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
}

public sealed class ImportState
{
    public int Id { get; set; }
    public bool Completed { get; set; }
}
