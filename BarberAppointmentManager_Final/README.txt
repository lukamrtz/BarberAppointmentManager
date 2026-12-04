BARBER APPOINTMENT MANAGER  (v3)
C# / Windows Forms / .NET 10 / JSON persistence / xUnit tests

RUN
  cd BarberAppointmentManager_Final
  dotnet run

TESTS
  cd BarberAppointmentManager.Tests
  dotnet test

ARCHITECTURE (dependencies point downwards only)

  UI/ + Pages/      Presentation. Custom controls and screens. No business rules:
                    pages collect input, call a service, show the OperationResult.
        |
  Logic/            Business layer.
                    ClientService, CatalogService, AppointmentService, ScheduleService
                    -> validation and rules, return OperationResult.
                    ScheduleManager -> pure calculation of working windows and free slots.
                    AppServices -> composition root handed to the UI.
        |
  Data/             Persistence. IDataStore (interface) + JsonDataStore (files),
                    AppData = in-memory data context.
        |
  Models/           Plain data classes (Client, Service, Appointment, WorkSchedule...).

KEY BUSINESS RULES
  - Availability = weekly schedule (+ optional daily break) with one-off changes
    per date: day off, different hours, or a blocked range.
  - Services have no duration; one global slot length is used for the time grid.
  - An appointment can only be booked in a free slot inside working hours.
  - A cancelled appointment is final; a completed one cannot be cancelled.
  - Clients/services with active appointments cannot be deleted.
  - Schedule changes warn when they leave active appointments outside working hours.

DATA
  %LOCALAPPDATA%\BarberAppointmentManager\Data  (JSON, written atomically;
  an unreadable file is renamed *.corrupt-<time> instead of being overwritten).
  Clients, services and appointments from older versions are kept.
