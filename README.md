# Barber Appointment Manager

Aplicación local de escritorio para que una barbería gestione clientes, servicios, citas y horarios. Hecha con C# 12, .NET 8, WinForms, EF Core y SQLite.

## Ejecutar

```powershell
dotnet run --project .\BarberAppointmentManager_Final\BarberAppointmentManager.csproj
```

## Compilar y probar

```powershell
dotnet build .\BarberAppointmentManager.sln
dotnet test .\BarberAppointmentManager.sln
```

La aplicación guarda la base en `%LOCALAPPDATA%\BarberAppointmentManager\Data\barber-appointments.db`. En el primer inicio importa los archivos JSON legados si están presentes y los conserva.

## Organización

- `BarberAppointmentManager.Domain`: entidades y enumeraciones.
- `BarberAppointmentManager.Application`: reglas, servicios de aplicación, `AppData` y contrato `IDataStore`.
- `BarberAppointmentManager.Infrastructure`: `BarberDbContext`, esquema Code-First y repositorio SQLite.
- `BarberAppointmentManager_Final`: interfaz WinForms y composición de dependencias.
- `BarberAppointmentManager.Tests`: reglas de negocio y persistencia con xUnit.

## Documentación de evaluación

- [Constitución del proyecto](CLAUDE.md)
- [Estado actual](STATE.md)
- [Guía de defensa](DEFENSA.md)
- [RFC de dependencia](DEPENDENCY-RFC.md)
- [Revisión de seguridad](SECURITY-AUDIT.md)
