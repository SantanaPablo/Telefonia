# E0 · Acceso, usuarios y auditoría

> Documento histórico previo a la implementación. Consultá [E0 vigente](E0.md) para las decisiones aprobadas, las 18 operaciones y los comandos de ejecución. Se eligió JWT y se incorporaron edición, reactivación y verificación de correo.

Propuesta para revisión previa al desarrollo. Solo backend, Swagger y pruebas con datos ficticios. El encargo de ejemplo de [Historias](Telefonia_Historias_MVP.md) incluye E1 y React. El pedido actual los difiere, junto con HU44 y los criterios de interfaz de HU40 y HU42.

## Solución propuesta

| Proyecto en src/ | Referencias directas | Organización |
|---|---|---|
| Telefonia.Domain | Ninguna | Entidades con propiedades automáticas de datos y navegación. |
| Telefonia.Application | Domain | UseCases por módulo, Commands y Queries por acción, Rules para reglas compartidas, Interfaces/Persistence e interfaces de identidad y sesión. |
| Telefonia.Infrastructure | Application, Domain | Persistence con AppDbContext, Configurations por entidad, Repositories, consultas y UnitOfWork. Adaptadores de identidad y canal simulado. |
| Telefonia.API | Application, Infrastructure | Controllers, contratos HTTP, políticas, sesión, errores, Swagger y registro nativo en Program.cs. |

Propuesta de solución Telefonia.slnx con proyectos de pruebas separados en tests/ para Application e integración. SDK local 10.0.401. Antes de fijar paquetes, validar la combinación de .NET 10, EF Core, proveedor MySQL y motor de prueba. Aislar migraciones, bloqueos y configuración del proveedor en Infrastructure para incorporar SQL Server más adelante.

Cada acción de los [contratos E0](CONTROLADORES_API.md) invoca un handler tipado por inyección directa. AccesoController tiene siete operaciones, UsuariosController seis y AuditoriaController dos. El servidor aporta el actor. Application verifica permisos y proyecciones aun fuera de HTTP. Las consultas no confirman cambios.

Ejemplo de escritura para CambiarRolCommand, según [RN28 y RN29](REGLAS_APPLICATION.md)

1. El handler de UseCases/Usuarios/Commands/CambiarRol obtiene la identidad validada. Solicita a IUnitOfWork iniciar la operación protegida antes de leer las cuentas afectadas.
2. Infrastructure serializa las bajas y cambios que puedan reducir administradores mediante un bloqueo común sobre el rol Administrador. El handler revalida permisos, rol y cantidad de administradores activos usando IUsuarioRepository e IRolRepository.
3. Application aplica el cambio, ordena invalidar sesiones y prepara únicamente los campos auditables mediante IAuditoriaRepository. Un AppDbContext compartido y una sola confirmación incluyen cambio, revocación y auditoría. Una falla revierte el conjunto.
4. Los rechazos se registran por separado mediante IEventoAccesoRepository. Propagar CancellationToken y distinguir sesión inválida (401), permiso insuficiente (403) y conflicto (409).

## Diferencias y decisiones

| Evidencia | Consecuencia y propuesta pendiente |
|---|---|
| [SQL v2](modelo/Telefonia_relaciones_v2.sql) y [mapa](modelo/Telefonia_relaciones_v2.pdf) contienen 17 tablas operativas anteriores a E0. | Usar la ampliación de [Arquitectura](ARQUITECTURA.md). Un Rol admite muchos Usuario. Cada Usuario tiene un rol y puede originar muchas auditorías y eventos. EventoAcceso admite autor desconocido. Diferir el vínculo opcional con Empleado. Preservar originales y evitar ejecutar el SQL. |
| [F08](ANALISIS_FUNCIONAL.md) indica inicio administrativo de recuperación. Los contratos incluyen además la solicitud del titular. | Confirmar ambas vías o solo la administrativa. El titular siempre completa el proceso. Respuesta uniforme 202 para la solicitud pública si se habilita. |
| Se prevén correcciones de legajo y correo, pero faltan rutas de edición y reverificación. | Proponer diferirlas. Conservar ID estable, legajo textual y unicidad de legajo y correo normalizados mediante índices únicos. |
| El modelo distingue activo e inactivo. La activación inicial y la desactivación requieren controles distintos. | Proponer comprobante individual vigente para el alta. Al desactivar, revocar comprobantes y sesiones. Una cuenta sin activar no cuenta como administrador activo. No agregar un tercer estado sin acuerdo. |
| HU43 pide cabecera y detalle. El esquema lógico muestra valores antes y después. F09 menciona módulo y resultado, ausentes como filtros explícitos en algunas rutas. | Proponer Auditoria y AuditoriaDetalle en relación uno a muchos, agrupados por operación. Filtrar cambios por módulo, período, operador, acción y referencia. Filtrar eventos por período, cuenta y resultado. Confirmar alcance. |
| F08 exige un primer administrador controlado. El modelo de auditoría requiere un autor. | Proponer inicialización local única en base ficticia vacía, con activación individual y evento de inicialización identificable sin atribuirlo a un operador inexistente. Acordar cómo representar el autor inicial. |
| D11, D12 y D13 siguen abiertas. | Para la demo, tres roles fijos y administración y auditoría exclusivas del Administrador. Proponer componentes de ASP.NET Core Identity en Infrastructure sin duplicar usuarios ni roles ni confirmar fuera de UnitOfWork. Cookie del mismo origen, revocación en servidor, protección antifalsificación y Swagger UI en desarrollo. Canal simulado separado de respuestas y trazas. |

Antes de implementar, definir vencimientos de prueba, límites de intentos, política de claves y efecto de cambiar la clave propia sobre las sesiones. La propuesta de Idempotency-Key para operaciones de inventario no se extiende automáticamente a credenciales. Para producción quedan pendientes identidad corporativa, canal real, permisos definitivos, conservación, respaldos y correcciones.

## Verificación prevista

| Historia | Evidencia a obtener |
|---|---|
| HU40 | Ingreso válido, inválido e inactivo, límite de intentos, perfil, cierre y vencimiento. |
| HU41 | PA12 y PA20. Ceros iniciales, duplicados normalizados y dos bajas o degradaciones concurrentes en MySQL aislado. |
| HU42 | PA13. Sesión anterior rechazada tras cambio de rol o baja, permisos por acción y campos por perfil. |
| HU43 | Filtros y detalle, autor tras desactivación, denegación independiente y reversión al fallar la auditoría de una cuenta. |
| HU45 | PA16. Activación, clave actual, recuperación, expiración, consumo único incluso simultáneo y revocación tras restablecer. Sin secretos en DTO de salida, logs ni auditoría. |
| Transversal | PA43, referencias entre proyectos, pruebas aisladas de reglas y handlers, integración HTTP y recorrido en Swagger con cuentas ficticias de cada rol y dos administradores para concurrencia. |

La [revisión del prototipo](Telefonia_revision_funcional.md) no acredita estos escenarios. Todos quedan pendientes de ejecución.
