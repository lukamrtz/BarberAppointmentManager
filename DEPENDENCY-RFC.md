# Dependency RFC

## RFC-001: EF Core provider for SQLite

- **Status:** Accepted for this project under the user's request to satisfy the attached stack requirements; package restore was explicitly authorized.
- **Package:** `Microsoft.EntityFrameworkCore.Sqlite` 8.0.34.
- **Destination:** `BarberAppointmentManager.Infrastructure` only.
- **Purpose:** Required by the capstone specification for Code-First SQLite persistence, EF Core LINQ queries, and parameterized database operations.
- **Alternatives:** JSON (does not satisfy the specification); hand-written P/Invoke SQLite (less maintainable and outside EF Core); SQL Server (unnecessary local service requirement).
- **Source review:** NuGet Gallery lists 8.0.34 as the EF Core SQLite provider and marks it compatible with .NET 8. The package is maintained under Microsoft's reserved package prefix. [NuGet package page](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.Sqlite/8.0.34).
- **Version rule:** Keep EF packages on the same 8.0.34 patch line; do not float versions.
- **Security review:** Check package advisories on NuGet and run `dotnet list BarberAppointmentManager.sln package --vulnerable --include-transitive` after restore, before final acceptance. Record the actual output below.
- **Approval:** User authorization recorded in the task; scan completed before final verification.

### Verification record

- NuGet target framework: .NET 8 (verified on 2026-12-06).
- Vulnerability scan: no vulnerable direct or transitive packages reported by NuGet CLI.
- `dotnet list BarberAppointmentManager.sln package --vulnerable --include-transitive`: no vulnerable packages reported across all five projects on 2026-12-06.
- Build: succeeded on .NET SDK 8.0.428 with 0 warnings and 0 errors.
- Tests: 24 passed, 0 failed, 0 skipped.
