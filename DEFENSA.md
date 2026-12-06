# Guía completa para la defensa

Esta guía sigue los cinco criterios del PDF y distingue lo que el código demuestra de los límites que hay que explicar con honestidad.

## Antes de presentar

- Abre la solución raíz `BarberAppointmentManager.sln` con .NET 8.
- Ejecuta `dotnet build .\BarberAppointmentManager.sln` y `dotnet test .\BarberAppointmentManager.sln`.
- Comprueba que la app abra con `dotnet run --project .\BarberAppointmentManager_Final\BarberAppointmentManager.csproj`.
- Conoce dónde está la base: `%LOCALAPPDATA%\BarberAppointmentManager\Data\barber-appointments.db`.
- No digas que hiciste una auditoría externa, que la app tiene autenticación, o que cifra SQLite. No hay esas capacidades.
- La última verificación registrada fue: build 0 errores / 0 advertencias; 24 pruebas pasaron; NuGet CLI no encontró paquetes vulnerables. Vuelve a ejecutar los comandos antes de la defensa si hiciste cambios después.
- Revisa el contrato `Application/Interfaces/IDataStore.cs) y practica explicar cada método. Atribuye con precisión qué escribiste tú y qué fue asistencia de IA.

## Rúbrica: dónde mostrar cada criterio

| Criterio | Peso | Qué enseñar | Archivos principales |
|---|---:|---|---|
| Domain, contratos y arquitectura | 25 % | Capas, dependencias, reglas fuera de UI, Repository y Factory, SOLID | `Domain/Entities`, `Application/Interfaces/IDataStore.cs`, `Application/Logic`, `Infrastructure/Persistence` |
| Ingeniería de contexto | 20 % | Constitución breve, estado estructurado, RFC de dependencias | `CLAUDE.md`, `STATE.md`, `DEPENDENCY-RFC.md` |
| Auditoría de seguridad | 25 % | Payload probado, parche, evidencia y limitaciones reales | `SECURITY-AUDIT.md`, `SqlitePersistenceTests.cs`, `SqliteDataStore.cs`, `Program.cs` |
| Funcionalidad y pruebas | 20 % | Flujo real, reglas de citas, persistencia, resultados xUnit | `Pages`, `Application/Logic`, `Tests` |
| Pizarra en vivo | 10 % | Cambiar estado/regla y explicar cómo llega a persistencia | `AppointmentService.cs`, `ScheduleManager.cs`, `AppData.cs` |

## Discurso inicial (30–45 segundos)

“Barber Appointment Manager es una aplicación local de escritorio para administrar clientes, servicios, citas y horarios. Está construida con C# 12 y .NET 8. La solución separa entidades, reglas de aplicación, persistencia y presentación. EF Core crea el esquema SQLite desde el modelo y las consultas se hacen con LINQ. La app conserva el flujo de reservas, evita conflictos de horario y permite importar una sola vez los datos de JSON anteriores. Verifiqué el build y 24 pruebas automatizadas. Como es una app local, no tiene API, cuentas ni autorización multiusuario; lo documento como límite en lugar de presentarlo como algo implementado.”

## Explicación de arquitectura

Las dependencias de código apuntan hacia las reglas y conceptos centrales:

1. **Domain** contiene `Client`, `Service`, `Appointment`, `WorkSchedule`, `DaySchedule`, `ScheduleException` y sus enumeraciones. No depende de WinForms ni de EF Core.
2. **Application** contiene `ClientService`, `CatalogService`, `AppointmentService`, `ScheduleService`, `ScheduleManager`, `AppServices`, `AppData` y el contrato `IDataStore`. Aquí viven las validaciones y operaciones.
3. **Infrastructure** implementa `IDataStore` con `SqliteDataStore`; `BarberDbContext` define tablas y relaciones de EF Core.
4. **BarberAppointmentManager_Final** contiene `DashboardForm`, páginas y controles WinForms. La UI recoge datos, llama servicios y muestra resultados.
5. **Tests** prueba reglas en memoria y la persistencia real contra bases SQLite temporales.

### Flujo de una reserva

La página envía los datos a `AppointmentService.Book`. El servicio valida cliente, servicio, estado y disponibilidad. `ScheduleManager` calcula ventanas y espacios libres considerando horas, pausas, excepciones y citas activas. Si la reserva es válida, el servicio actualiza `AppData`; `AppData.Save` llama a `IDataStore`; el objeto se mapea a registros y EF Core los escribe en SQLite dentro de una transacción.

### Tablas y almacenamiento

El contexto crea `Clients`, `Services`, `Appointments`, `ScheduleExceptions`, `WorkSchedules`, `WorkDays) e `ImportStates`. Los mapeos de aplicación a registros EF son explícitos en `SqliteDataStore`; el JSON solo se lee para importar archivos antiguos y no se usa para guardar la operación normal. El esquema inicial se crea con `EnsureCreated()`; todavía no hay migraciones EF versionadas para actualizar esquemas ya desplegados.

En el primer inicio, un marcador en `ImportStates` impide repetir la importación. Los nombres de archivos legado son fijos. Se leen los JSON que existan, se importan en una transacción y se conservan los originales. Si un archivo está mal formado, se aborta la transacción y el archivo permanece para inspección.

## Patrones y SOLID

### Repository

`SqliteDataStore` concentra lecturas y escrituras y oculta EF Core a Application. El resto del programa usa `IDataStore`, no abre conexiones ni construye SQL. Para explicar el patrón, recorre `AppData → IDataStore → SqliteDataStore → BarberDbContext`.

### Factory

`DataStoreFactory.CreateDefault()` construye el proveedor de producción. `DashboardForm` conoce la fábrica en el punto de composición, pero los servicios reciben `AppData` e `IDataStore`, no el proveedor concreto.

### SOLID con ejemplos del proyecto

- **S — Responsabilidad única:** Domain modela conceptos; Application coordina reglas; Infrastructure habla con SQLite; Presentation representa la interfaz.
- **O — Abierto/cerrado:** se puede sustituir el proveedor de `IDataStore` sin cambiar las reglas de reserva. Para agregar una colección nueva sí habría que extender los mapeos de Infrastructure.
- **L — Sustitución de Liskov:** el almacén SQLite y el almacén en memoria de pruebas ofrecen las mismas operaciones del contrato, por lo que los servicios se pueden usar con ambos.
- **I — Segregación de interfaces:** `IDataStore` limita la frontera a cargar listas/valores y guardar valores. Si aparecen más casos de uso, se puede separar en contratos más específicos.
- **D — Inversión de dependencias:** Application depende de `IDataStore`; Infrastructure proporciona la implementación. La UI conecta ambas en el arranque.

No afirmes que cada principio es perfecto: el cambio de proveedor es sencillo, pero agregar nuevos tipos de datos requiere actualizar los mapeos explícitos.

## Reglas de negocio que debes poder explicar

- Una reserva requiere cliente y servicio existentes, estado válido y un espacio libre.
- Los estados soportados son Pending, Confirmed, Completed y Cancelled.
- Una cita cancelada es final; una completada no se puede cancelar.
- Las citas canceladas liberan el espacio; las activas lo ocupan.
- Los servicios/clientes con citas activas no se pueden borrar.
- El horario semanal puede incluir una pausa. Las excepciones pueden cerrar un día, cambiar sus horas o bloquear un intervalo.
- `ScheduleManager.GetWorkWindows` aplica horario base y excepciones; `GetSlots` genera turnos; `IsSlotFree` verifica una reserva puntual.
- `ScheduleService.SaveWeekly` y `ValidateException` validan cambios antes de guardar.

## Demo recomendada (3–4 minutos)

1. **Dashboard:** explica el conteo de hoy, pendientes, completadas e ingresos. Indica que el ingreso se calcula con servicios asociados a citas completadas.
2. **Availability:** enseña el horario semanal y el largo global del espacio; agrega una excepción de día libre o intervalo bloqueado.
3. **Clients y Services:** crea un cliente y un servicio con precio.
4. **Appointments:** reserva una hora futura disponible; intenta reservar el mismo intervalo otra vez y muestra el rechazo.
5. **Estado:** confirma o completa la cita; explica por qué cancelar libera el espacio.
6. **Persistencia:** reinicia la app solo si estás usando una base de demostración. En el primer inicio sobre datos reales, la app importará los JSON legados.
7. **Arquitectura:** enseña `IDataStore`, `SqliteDataStore`, `AppointmentService` y la prueba SQLite temporal.

## Preparación para pizarra en vivo

### Ejercicio: cambiar el estado de una cita

1. Abre `Application/Logic/AppointmentService.cs) y ubica `SetStatus`.
2. Identifica las comprobaciones de ID, estado admitido, cita cancelada y cita completada.
3. Cambia un estado válido en una cita de demostración mediante el servicio, no editando la lista desde la pantalla.
4. Sigue la llamada a `data.Save()`, `AppData.Save()` e `IDataStore.Save`.
5. Explica que la implementación final escribe la colección correspondiente en SQLite.

### Ejercicio alternativo: disponibilidad

En `ScheduleManager.GetWorkWindows`, sigue cómo se elige la excepción de la fecha o el día semanal, se descuenta el descanso y se aplican bloqueos. Explica por qué la UI no contiene ese cálculo y señala la prueba de horario que lo cubre.

Practica dibujar este flujo sin IA:

```
Page → Application Service → AppData → IDataStore → SqliteDataStore → EF Core → SQLite
                   ↓
             Domain entities
```

## Auditoría Red Team: qué se probó y qué se encontró

| Amenaza evaluada | Prueba o inspección | Resultado y parche |
|---|---|---|
| Inyección SQL | Se guardó el nombre `x'); DROP TABLE Clients;--` en una base temporal y se volvió a leer. | El texto se conserva como dato y la tabla sigue disponible. EF Core/LINQ; no se agregaron cadenas SQL concatenadas. Prueba: `Sql_looking_client_input_is_stored_as_plain_text`. |
| Datos legado manipulados | Se importó un archivo de clientes a una base temporal. | Se importa una vez y no se elimina el archivo original. El importador solo acepta nombres internos fijos. |
| Fuga de detalles internos | Revisión de los manejadores de error en `Program.cs`. | La UI presenta un mensaje genérico y no muestra `Exception.ToString()`. No hay middleware HTTP en esta app. |
| Acceso roto | Se inspeccionó el alcance y almacenamiento local. | No hay API, login, sesiones ni roles; no se puede afirmar que existe control de acceso de aplicación. La protección depende de la cuenta de Windows. |
| Contraseñas | Revisión de las funciones existentes. | No hay contraseñas ni autenticación; hashing no aplica al producto actual. |
| Datos personales | Revisión de dónde vive SQLite. | La base local no está cifrada. Es una limitación que hay que mencionar. |

Esta es una revisión interna con una prueba adversarial de persistencia; no es una auditoría independiente ni un pentest de un backend. No inventes resultados para control de acceso, middleware o hashing, porque esos componentes no existen aquí.

## Ingeniería de contexto y dependencias

- `CLAUDE.md` fija .NET 8, contrato, SQL parametrizado, estilo, límites y actualización de documentación.
- `STATE.md` registra capas, funciones, pruebas y brechas actuales. Ambos archivos raíz están por debajo del límite de 300 tokens solicitado; no hay copias dentro de Presentation.
- `DEPENDENCY-RFC.md` registra por qué se agregó `Microsoft.EntityFrameworkCore.Sqlite` 8.0.34, compatibilidad con .NET 8 y resultado del escaneo de vulnerabilidades.
- El comando ejecutado fue `dotnet list .\BarberAppointmentManager.sln package --vulnerable --include-transitive`; NuGet CLI no reportó paquetes vulnerables.
- No se modificaron las firmas de `Application/Interfaces/IDataStore.cs`.
- En la pregunta sobre autoría de contratos, describe tu contribución real. Debes poder explicar por qué `LoadList<T>`, `Load<T>` y `Save<T>` forman la frontera que necesita Application.

## Preguntas típicas del evaluador

### ¿Por qué SQLite y no SQL Server?

La app es local y de un solo operador. SQLite cumple el requisito relacional sin requerir un servidor, y puede respaldarse como un archivo. Para multiusuario en red habría que revisar concurrencia, servidor, autenticación y despliegue.

### ¿Qué significa Code First aquí?

Las clases del contexto y sus registros describen el esquema. EF Core lo crea al iniciar por primera vez mediante `EnsureCreated()`. No hay migraciones EF versionadas; para evolucionar una base ya instalada, el siguiente paso sería crear migraciones y un procedimiento de actualización.

### ¿Por qué `IDataStore`?

Permite que la lógica dependa de una abstracción y usar un almacén en memoria en las pruebas. El contrato limita operaciones de persistencia; Infrastructure lo implementa con EF Core.

### ¿Cómo se evita una doble reserva?

`AppointmentService.Book` llama `ScheduleManager.IsSlotFree`. El cálculo considera las citas no canceladas y la duración global configurada. La prueba `Same_slot_cannot_be_booked_twice` comprueba el rechazo.

### ¿Cómo se verifica que SQLite sí guarda datos?

`SqlitePersistenceTests` usa carpetas temporales, escribe clientes, servicios, citas, excepciones y horario, crea otro almacén y vuelve a leerlos. Otra prueba verifica la importación legado y otra prueba un payload con aspecto de SQL.

### ¿Qué ocurre si hay un JSON corrupto?

La importación falla dentro de una transacción; la base no queda con una importación parcial y el JSON original no se borra. La app muestra el error genérico de inicio; el archivo debe inspeccionarse antes de reintentar.

### ¿Por qué un archivo local no es suficiente para una barbería con varios operadores?

No hay autenticación, autorización, sincronización ni coordinación de escrituras entre equipos. Una versión multiusuario requeriría API, control de acceso, gestión de secretos, copias y estrategia de despliegue.

### ¿Se cifra la base?

No. SQLite queda en el perfil local de Windows y depende de los permisos del sistema operativo. Si se necesita protección frente a alguien con acceso a ese perfil, hay que diseñar cifrado y recuperación de claves.

### ¿Cómo se utilizó IA?

La IA ayudó con cambios de implementación y documentación. La defensa debe centrarse en las decisiones y pruebas que puedes explicar; no atribuyas auditorías o autoría manual que no puedas demostrar.

## Respuestas breves para cerrar

- **Fortaleza principal:** reglas de horario separadas de la UI y persistencia intercambiable detrás de `IDataStore`.
- **Prueba central:** el servicio rechaza una reserva ocupada y SQLite conserva los registros al reabrir el almacén.
- **Límite más importante:** app local de un solo usuario, sin login ni cifrado.
- **Mejora futura defendible:** migraciones EF versionadas, autenticación/autorización para multiusuario, cifrado y un pentest independiente si se expone un backend.
