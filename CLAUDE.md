# C# System Constitution

1. Stack: C# 12, .NET 8, WinForms, Clean Architecture.
2. Contract lock: do not change public signatures in `Application/Interfaces/` without an explicit project-owner decision.
3. Persistence: EF Core and SQLite. Use LINQ and EF parameterization; never concatenate SQL from user input.
4. Style: `#nullable enable`; keep method bodies under 30 lines; validate input at application boundaries.
5. Dependencies: use only packages with a project RFC in `DEPENDENCY-RFC.md`; check NuGet advisories and `dotnet list package --vulnerable` before approval.
6. Security: do not expose exception details in UI; report unsupported web security requirements honestly because this is a local desktop app.
7. Keep domain rules outside WinForms event handlers. Preserve existing workflows and add focused xUnit coverage for changes.
8. Update `STATE.md`, `DEFENSA.md`, and `SECURITY-AUDIT.md` when architecture or security status changes.
