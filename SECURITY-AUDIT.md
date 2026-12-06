# Revisión de seguridad (Red Team)

## Alcance

Revisión interna del código local del proyecto frente a los riesgos requeridos en la especificación. No se conectó un auditor externo ni existe backend HTTP, por lo que no es una prueba de penetración independiente.

## Persona y pruebas adversariales

Actuar como auditor ofensivo y revisar: (1) inyección SQL desde entradas de usuario; (2) acceso sin autorización a registros; (3) exposición de detalles internos cuando falla el almacenamiento. Se usó un payload en el nombre de cliente contra una base temporal; los demás campos se revisaron mediante el camino común de persistencia EF. No se ejecutó contra datos reales.

| Riesgo | Resultado del análisis | Evidencia / estado |
|---|---|---|
| Inyección SQL | Las lecturas/escrituras pasan por EF Core y LINQ; no hay SQL concatenado con entrada del usuario. | Prueba `Sql_looking_client_input_is_stored_as_plain_text` pasó. Búsqueda estática no encontró APIs de SQL crudo. |
| Acceso roto | No hay API, login, roles ni sesiones. El sistema operativo limita el archivo al perfil local; la app no aporta autorización por usuario. | Fuera del alcance web; limitación documentada. No apto para uso compartido/multiusuario. |
| Fuga de stack trace | WinForms muestra un mensaje genérico en excepciones globales; no presenta `Exception.ToString()` al usuario. | Revisado en `Program.cs`; los manejadores no incluyen datos internos en el mensaje. |
| Datos personales | SQLite local no tiene cifrado a nivel de base; clientes/teléfonos dependen de permisos del perfil de Windows. | Riesgo aceptado para esta entrega local; usar cuenta protegida y copias de seguridad. |
| JSON legado alterado | Nombres de archivos permitidos son fijos. El importador solo lee y no borra JSON; un JSON inválido detiene la importación para evitar pérdida silenciosa. | Prueba `Legacy_json_is_imported_without_being_removed` pasó. |
| Contraseñas / hashing | No hay contraseñas ni autenticación. | No aplicable hasta incorporar usuarios. |

## Resultado

- **Parche aplicado:** persistencia EF Core/SQLite mediante LINQ y mensajes genéricos ante fallos no controlados.
- **Sin SQL crudo:** no se añadieron comandos SQL manuales.
- **Verificación:** build completado con cero advertencias/errores; 24 pruebas pasaron; el análisis de paquetes no reportó vulnerabilidades.
- **Conclusión:** las pruebas revisadas no hallaron inyección SQL ni pérdida del JSON legado. Alcance adecuado para aplicación local de un solo operador; no existe control de acceso web, middleware HTTP, cifrado de base ni auditoría independiente.
