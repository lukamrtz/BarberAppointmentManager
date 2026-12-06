# Estado del proyecto

## Arquitectura
- App WinForms para un barbero, C# 12 / .NET 8.
- Domain: entidades; Application: reglas, horarios, contexto y contratos; Infrastructure: SQLite; Final: UI; Tests: xUnit.
- Firmas públicas de `Application/Interfaces/IDataStore` preservadas.

## Implementado
- Clientes, servicios, citas, estados, disponibilidad semanal, excepciones y dashboard.
- EF Core Code-First con tablas SQLite y consultas EF/LINQ.
- Importación única de JSON legado; archivos originales conservados.
- Patrones Repository (`SqliteDataStore`) y Factory (`DataStoreFactory`).
- Mensaje genérico para errores no controlados de UI.

## Verificación (2026-12-06)
- Build de `BarberAppointmentManager.sln`: 0 errores, 0 advertencias.
- xUnit: 24 pasaron, 0 fallaron, 0 omitidos.
- `dotnet list package --vulnerable --include-transitive`: ningún paquete vulnerable reportado.
- Revisión estática: sin APIs de SQL crudo encontradas.

## Límites
- App local sin API, login, roles ni contraseñas; SQLite no está cifrado.
- La revisión de seguridad es interna, no una auditoría independiente.
- RFC del proveedor SQLite: `DEPENDENCY-RFC.md`; defensa: `DEFENSA.md`.
