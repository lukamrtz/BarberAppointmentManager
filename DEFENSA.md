# Guion de defensa (5-7 min)

## 1. Qué es (30 s)
Aplicación de escritorio para que un barbero gestione citas, clientes, servicios y
disponibilidad. C#, Windows Forms, .NET 10, datos en JSON.

## 2. Qué problema resuelve (1 min)
- Evita doble reserva: solo se puede agendar en horas libres dentro del horario.
- El barbero define su semana UNA vez y ajusta solo los días que cambian.
- Los servicios no tienen duración fija (varía por cliente), así que no se inventan datos.

## 3. Demo en vivo (3 min) — practícala antes
1. Availability: mostrar horario semanal. Poner un "Day off" para mañana.
2. Appointments: elegir cliente, servicio, fecha de HOY -> aparecen botones de hora;
   reservar una. Intentar la misma hora otra vez: ya aparece tachada.
3. Marcar la cita como Confirmed / Completed; mostrar que Cancelled libera la hora.
4. Dashboard: estadísticas del día, horario de hoy, botón "Change today".
5. Customer Booking: solicitud queda como Pending; confirmarla desde Appointments.

## 4. Arquitectura (1-2 min)  <- lo que más impresiona
Capas: Models -> Data -> Logic -> UI/Pages (las dependencias solo bajan).
- Data: IDataStore + JsonDataStore. La app no sabe de archivos; se podría cambiar a SQLite sin tocar la lógica.
- Logic: servicios con reglas de negocio que devuelven OperationResult. La UI nunca modifica listas directamente.
- ScheduleManager: cálculo puro de ventanas de trabajo y turnos libres.
- Tests xUnit (dotnet test) sobre horario, reservas y reglas, con un store en memoria.

## 5. Decisiones de diseño que puedes defender
- Un turno global en vez de duración por servicio: más simple y realista para este negocio.
- Excepciones por fecha sobre un horario base: evita cargar periodos día por día.
- Escritura atómica y archivo corrupto respaldado: no se pierden datos.
- Controles propios y layouts por tablas con escala DPI: sin textos encimados.

## 6. Limitaciones honestas (si preguntan)
- Una sola persona/barbero, un solo usuario; no hay login.
- JSON en vez de base de datos (justificable por el tamaño; la interfaz IDataStore permite cambiarlo).
- "Customer Booking" es una demo local, no un sitio web público.
- Trabajo futuro: editar clientes/citas, recordatorios por WhatsApp, reportes, varios barberos.

## 7. Sobre el uso de IA
Sé directo: usaste IA como herramienta, pero entiendes y puedes explicar cada capa,
cada regla de negocio y cada decisión. Prepárate para abrir ScheduleManager.cs y
AppointmentService.cs y explicarlos.
