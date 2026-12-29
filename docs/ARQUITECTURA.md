# Telefonía · Arquitectura y decisiones de desarrollo

[E4.1](E4_1.md) conserva el motivo al recibir, vincula cada recambio con su asignación anterior y separa Devolucion, IncidenteDispositivo, TraspasoLinea y TraspasoDispositivo. Los handlers usan las reglas compartidas de Rules/Devoluciones y la unidad de trabajo de E2. Las referencias de cada operación se recuperan por OperacionId. La recepción simultánea forma parte del comando de entrega y los traspasos conjuntos conservan dos documentos con una sola confirmación. La pertenencia de la línea es independiente del estado del servicio. El inventario conserva el nombre del propietario de origen y permite configurar nuevos nombres sin recompilar.

La [guía de E3](E3.md) cubre la migración EntregasE3, entrega por unidad y asignación temporal o permanente. Entrega conserva la línea opcional y las condiciones al salir. AsignacionDispositivo conserva los períodos de responsabilidad. Movimiento y Auditoria referencian el documento por ID. La SD externa es opcional y repetible.

Los handlers tipados de entrega, lote, despacho y recepción comparten la validación de filas y la confirmación de la operación en Application. El repositorio de entregas comparte AppDbContext y la unidad de trabajo de E2. El despacho cambia la disponibilidad. La recepción se confirma en otra transacción, con operador, fecha y reintento propios. Los pendientes se consultan desde los envíos y las asignaciones abiertas, sin crear una segunda bandeja persistida.

La [guía de E2](E2.md) cubre empleados, prestadores, planes y líneas. La migración `PersonasLineasE2` agrega siete entidades y referencias de auditoría a Empleado, Prestador, PlanServicio y Linea. Los borradores v2 quedan como referencia.

Los handlers de escritura de E2 comparten el inicio de la unidad de trabajo, la autorización, el control de reintentos y el guardado con auditoría en `UseCases/Lineas/Escritura.cs`. Cada handler aplica su operación. `Rules/Lineas` concentra las validaciones y proyecciones comunes. La clave de reintento y la huella se guardan como resúmenes en la auditoría principal. El reemplazo comparte la operación con la auditoría de la segunda línea.

La unidad de trabajo de MySQL conserva el bloqueo común de E0 y E1 antes de consultar las vigencias y el empleado. Esto serializa también escrituras independientes. Los índices únicos protegen legajo, número e inicio por línea en cada relación. Para validar intervalos completos se requiere que todos los escritores pasen por Application y la misma unidad de trabajo. Un proveedor futuro deberá implementar el bloqueo dentro de Infrastructure.

La [guía de E1](E1.md) documenta el esquema de inventario, el control cruzado de IMEI, los reintentos y las referencias de auditoría por tipo de entidad. El número interno de la unidad es dispositivoId.

La [implementación de E0](E0.md) usa JWT Bearer, sesiones revocables en servidor y auditoría relacional con cabecera y detalle. El esquema lógico inicial se conserva como antecedente.

**Diseño para el MVP** · 22 de diciembre de 2026 · [Análisis funcional](ANALISIS_FUNCIONAL.md) · [Historias](Telefonia_Historias_MVP.md)

El objetivo técnico es poder probar una entrega completa, desde la disponibilidad hasta el movimiento histórico, en una sola operación. El sistema será un monolito modular de cuatro capas con CQRS, repositorios específicos, una unidad de trabajo por operación y una única base MySQL. React consume la API por HTTP.

## Decisión de capas · 22 de diciembre de 2026

**Domain solo contiene entidades con propiedades. Application es la única capa que define las reglas de negocio.** El criterio se aplica tanto a validar un IMEI como a coordinar una entrega con recambio. Ver la [matriz de decisiones por operación](REGLAS_APPLICATION.md).

| Ejemplo | Domain conserva | Application determina |
|---|---|---|
| Dispositivo | IMEI de texto, modelo, propietario, condición, estado y uso permitido. | Unicidad cruzada, aptitud, modalidades admitidas y transición resultante. |
| Línea | Número e identificadores y fechas de las relaciones. | Si los períodos son compatibles y qué vínculos deben cerrarse o abrirse. |
| Reparación | Referencias, fechas, falla, costos, notas e informe. | Si procede prestar, cerrar un préstamo, convertirlo o devolver al proveedor. |
| Caja | Número, fecha y relaciones con sus detalles. | Si está abierta, si admite la unidad y si se puede despachar. |

Una entidad expone propiedades automáticas de datos y, cuando se necesiten, de navegación. Todos los cálculos de negocio, valores derivados, comprobaciones y cambios de estado se resuelven en Application. Los mapeos de EF Core se definen en Infrastructure mediante configuración externa. Las entidades tampoco se usan como contratos de entrada HTTP.

### Distribución dentro de Application

- **Validator del caso** comprueba los datos de entrada que no requieren acceso a la base. Por ejemplo, longitud del IMEI y posiciones repetidas en un lote. Reutiliza la regla de identidad.
- **Regla compartida** recibe hechos ya cargados, modalidad y fecha efectiva cuando correspondan. Devuelve un resultado con motivos de rechazo o cambios permitidos. Mantenerla independiente de HTTP, SQL y EF. No crear una clase por condición simple.
- **Command handler** verifica actor, carga los datos vigentes por interfaces, evalúa las reglas, aplica el resultado sobre las propiedades, prepara relaciones y auditoría y pide una sola confirmación. El mismo criterio rige una unidad y un lote.
- **Query handler** determina la proyección autorizada y las acciones aplicables. Para listas grandes, Application expresa los criterios de selección e Infrastructure los traduce a la consulta antes de paginar. Probar que el listado y el comando coincidan para los mismos datos.
- **Importador** usa las mismas reglas por interfaces de Application. El origen del archivo, sus conversiones y los rechazos por datos ambiguos quedan en la herramienta de migración.

**Riesgo a controlar.** Como las propiedades son públicas, una asignación directa podría saltarse validaciones. Centralizar las mutaciones en los casos de uso de Application, limitar los repositorios a persistencia y cubrir con pruebas las vías individual, por lote y de importación. Conservar restricciones de integridad y control de concurrencia en la base.

## Decisiones y alcance

| Decisión | Aplicación concreta | Beneficio y límite |
|---|---|---|
| Clean Architecture | Las dependencias de negocio apuntan hacia adentro. Separar módulos por función. | Una regla se prueba sin servidor web ni base de datos. No se crean proyectos por cada módulo. |
| CQRS | Un handler por acción o consulta en Application. | Cambiar los filtros del historial no modifica cómo se confirma una entrega. Lectura y escritura comparten la misma base. |
| Repository Pattern | Repositorios por necesidad de escritura de Application. Consultas específicas de lectura para listas y detalle. | El caso de uso desconoce EF Core. No se crea un repositorio genérico por tabla. |
| Unit of Work | Contrato mínimo de confirmación sobre el contexto compartido. | Garantiza un punto de guardado. La exclusión de escrituras concurrentes requiere una medida adicional. |
| Composición | Inyección nativa de .NET y mapeos manuales. | Se preserva la estructura de handlers sin exigir MediatR, AutoMapper ni un despachador propio. |
| Validación | Application valida el comando y todas las reglas, incluidas las de una sola entidad. | Un validador específico puede usar FluentValidation si se adopta en la solución. Evitar duplicar reglas. |
| Persistencia | EF Core con MySQL e InnoDB. SQL Server queda como segundo proveedor pendiente. | Mismos casos de uso. Separar configuraciones, migraciones y pruebas específicas de cada proveedor. |
| Historia | Movimientos relacionados con documentos y vigencias. | Consultar el pasado sin reconstruir todo el sistema mediante event sourcing. |

## Referencias de diseño

La referencia principal es [Base Conocimiento · Categorías](https://github.com/SantanaPablo/base_conocimiento/tree/76fae6f0e19d3fa63d63a011bb1afe35843e5ff4/BaseConocimiento.Application/UseCases/Categorias). Se conserva la división en Commands, Queries y handlers. En Telefonía los repositorios y la unidad de trabajo se inyectan por separado. Esto permite ver qué usa cada handler y evita que la unidad de trabajo construya repositorios. La guía funciona sin acceso a esos repositorios.

| Referencia revisada | Qué reutilizar como criterio | Qué ajustar para Telefonía |
|---|---|---|
| [MonitorImpresoras · PrinterService](https://github.com/SantanaPablo/MonitorImpresoras/blob/9a60d37dfc09ef2cd67ba770ac38656372d3dbdf/Application/Services/PrinterService.cs) | El servicio vive en Application y coordina repositorios e integraciones por interfaz. | En Telefonía ubicar las reglas compartidas en Application y la coordinación de cada caso en su handler. |
| [MonitorImpresoras · PrinterRepository](https://github.com/SantanaPablo/MonitorImpresoras/blob/9a60d37dfc09ef2cd67ba770ac38656372d3dbdf/Infrastructure/Repositories/PrinterRepository.cs) | Las consultas EF Core y el contexto viven en Infrastructure. | Posponer el guardado de los repositorios hasta completar la operación. |
| [Aerotech · RemitoExtensions](https://github.com/SantanaPablo/aerotech/blob/fc3f94404cdec4f12db9db7405962c7e96342616/Application/Mappings/RemitoExtensions.cs) | Mapeos explícitos y reutilizables mediante métodos de extensión. | Separar datos de entrada de campos calculados y de auditoría. |
| [Aerotech · RemitoService](https://github.com/SantanaPablo/aerotech/blob/fc3f94404cdec4f12db9db7405962c7e96342616/Aerotech.Infrastructure/Services/RemitoService.cs) | Conservar historial y agrupar los cambios relacionados dentro de la transacción, como en la edición. | En el alta revisada, el primer guardado puede persistir antes de terminar la auditoría. En Telefonía la operación debe quedar completa o revertirse. |

La ubicación de una clase por sí sola no demuestra un error. El criterio de diseño es poder cambiar el acceso a datos sin modificar las decisiones del negocio y poder probar cada decisión de forma aislada. El costo es mantener contratos y pruebas de integración. Reservamos esas abstracciones para las operaciones que las necesitan.

## Dependencias permitidas

Las flechas indican referencias de proyecto en el backend. React consume la API por HTTP.

```mermaid
flowchart TD
    R[React] -. HTTP .-> A[Telefonia.API]
    A --> B[Telefonia.Application]
    A --> C[Telefonia.Infrastructure]
    B --> D[Telefonia.Domain]
    C --> D
    C --> B
```

La referencia de API a Infrastructure permite configurar las dependencias al arrancar. Los controladores dependen de contratos de Application. Un handler puede usar un repositorio sin conocer su implementación.

| Proyecto y carpeta | Responsabilidad | Ejemplo |
|---|---|---|
| Domain/Entities | Solo entidades con propiedades automáticas. | Dispositivo conserva EstadoOperativo y UsoPermitido. |
| Application/Rules | Resolver reglas compartidas por módulo. | ReglasDisponibilidad evalúa si la unidad admite una entrega. |
| Application/Common | Definir contratos simples y resultados independientes de HTTP. | ICommandHandler, IQueryHandler y resultado de conflicto. |
| Application/Interfaces/Persistence | Declarar contratos de escritura y confirmación. | IDispositivoRepository, IEntregaRepository e IUnitOfWork. |
| Application/Interfaces/Queries | Declarar lecturas materializadas para una vista. | IHistorialQueries e IDisponiblesQueries. |
| Application/UseCases | Coordinar un caso de uso por handler. | RegistrarEntregaHandler y ConsultarHistorialHandler. |
| Application/DTOs y Mappings | Compartir proyecciones y mapeos explícitos cuando se reutilicen. | ResumenDispositivoDto y extensiones de mapeo. |
| Infrastructure/Data y Configurations | Implementar el contexto, restricciones, transacciones e índices. | AppDbContext y UnitOfWork. |
| Infrastructure/Repositories y Queries | Cargar entidades para cambios y proyectar DTO para consultas. | DispositivoRepository e HistorialQueries. |
| API/Controllers y Program.cs | Resolver identidad, autorización, HTTP y composición. | EntregasController y registro de dependencias por solicitud. |

Los proyectos de pruebas se mantienen aparte. El frontend usa React, Vite y JSX, vistas por módulo en `src/pages` y llamadas centralizadas en `src/utils/api.js` mediante `VITE_API_URL`.

## Contratos y organización

Ejemplo de organización. Crear cada archivo cuando la historia lo necesite.

```text
Telefonia.Application/Rules/
  Dispositivos/ReglasDisponibilidad.cs
  Lineas/ReglasVigencia.cs
Telefonia.Application/UseCases/
  Entregas/Commands/RegistrarEntrega/
    RegistrarEntregaCommand.cs
    RegistrarEntregaHandler.cs
    RegistrarEntregaResponse.cs
    RegistrarEntregaValidator.cs
  Historial/Queries/ConsultarHistorial/
    ConsultarHistorialQuery.cs
    ConsultarHistorialHandler.cs
    ConsultarHistorialResponse.cs
```

| Contrato lógico | Uso |
|---|---|
| `ICommand<TResult>` e `IQuery<TResult>` | Mensajes tipados de escritura y lectura. |
| `ICommandHandler<TCommand, TResult>` | Recibe el comando y el token de cancelación. Devuelve el resultado de la operación. |
| `IQueryHandler<TQuery, TResult>` | Recibe filtros y cancelación. Devuelve el modelo de lectura sin confirmar cambios. |
| `IUnitOfWork.SaveChangesAsync(ct)` | Confirma los cambios preparados en el contexto compartido. |
| Repositorio específico | Carga entidades, incorpora nuevas o prepara cambios. No confirma el contexto. |
| Contrato de lectura | Entrega una proyección materializada y paginada cuando haga falta. Evitar seguimiento de EF para listados. |

El controlador recibe por inyección el handler tipado y llama a `Handle`. La entrada HTTP se mapea explícitamente. Obtener el operador del contexto autenticado. El cliente no decide estados derivados, identidad del operador ni movimientos. Las clases de Infrastructure implementan interfaces de Application. Las integraciones externas quedan en Infrastructure. Los handlers no llaman a otros controladores ni se encadenan para confirmar parcialmente una misma operación.

### Dos caminos en una misma aplicación

```mermaid
flowchart TD
    API[API] --> C[RegistrarEntregaHandler]
    API --> Q[ConsultarHistorialHandler]
    C --> D[Reglas de Application]
    Q --> D
    C --> R[Repositorios de escritura]
    C --> U[Unidad de trabajo]
    R --> EF[Contexto compartido]
    U --> EF
    Q --> P[Consulta proyectada a DTO]
    EF --> DB[(MySQL)]
    P --> DB
```

Las flechas representan colaboraciones en ejecución. Los contratos se resuelven por inyección. El handler de escritura puede consultar las vigencias que necesita para decidir. Las consultas de pantalla no realizan cambios.

## Ejemplo para la primera demostración

Elena usa una línea corporativa en un teléfono propio. Se le entrega en mano un dispositivo de ARSA. El plan y la titularidad de la línea permanecen vigentes. El sistema incorpora el uso de esa línea en el nuevo equipo.

```mermaid
sequenceDiagram
    participant UI as React
    participant API as API
    participant APP as RegistrarEntregaHandler
    participant REG as Reglas de Application
    participant INF as Infrastructure
    UI->>API: Confirmar entrega
    API->>APP: Solicitud validada y operador
    APP->>INF: Consultar equipo y asignaciones por interfaz
    INF-->>APP: Entidades y vigencias
    APP->>REG: Evaluar equipo, uso y vigencias
    REG-->>APP: Decisión y motivos
    alt Equipo disponible y vínculo válido
        APP->>INF: Preparar entrega, asignación, vínculo y movimiento
        APP->>INF: Confirmar con control de concurrencia
        alt Escritura completa
            INF-->>APP: Identificador de entrega
            APP-->>API: Entrega confirmada
            API-->>UI: 201 y detalle
        else Otra solicitud ya tomó el equipo
            INF-->>APP: Conflicto sin cambios parciales
            APP-->>API: Equipo no disponible
            API-->>UI: 409 y actualización del stock
        end
    else Regla incumplida
        APP-->>API: Motivo del rechazo
        API-->>UI: Informar el motivo
    end
```

Los nombres de métodos y las respuestas HTTP son propuestas. Un fallo de infraestructura debe revertir el conjunto y devolver un error técnico sin exponer datos internos. Un conflicto de negocio recibe un mensaje distinto.

### Cómo coordinar el guardado

El command handler conoce la operación completa. La unidad de trabajo es un contrato pequeño sobre el contexto de EF Core compartido. No requiere replicar todo el API de EF ni crear una transacción por repositorio.

- **Camino habitual.** Preparar las entidades relacionadas y sus movimientos y confirmar una vez. Si se usa un solo guardado, aprovechar su transacción y proteger la transición de estado frente a escrituras concurrentes.
- **Varios pasos.** Si la operación necesita bloquear filas antes de decidir o guardar para obtener identificadores, comenzar la transacción antes del primer paso crítico y confirmarla al final. Un fallo intermedio revierte el conjunto.
- **Dos operadores.** Como primera opción para MySQL, evaluar bloquear la fila del dispositivo dentro de la transacción y releer su disponibilidad. Todas las vías de asignación deben seguir el mismo protocolo. En un recambio con dos equipos, adquirir los bloqueos en orden de identificador para reducir interbloqueos. Validar con dos conexiones independientes.
- **Auditoría.** El movimiento cuenta qué ocurrió con el equipo. La auditoría identifica al operador, la acción y cuándo se registró. Si ambos registros son obligatorios, su persistencia comparte la misma confirmación. El empleado receptor y el operador son personas con roles diferentes.

### Controllers y contratos HTTP

El [mapa de controllers](CONTROLADORES_API.md) concentra las rutas propuestas, permisos, mensajes CQRS, resultados y tratamiento de errores. La asignación se hace por operación y módulo. Una misma pantalla puede consultar varios controllers. Al confirmar una acción de negocio usa una única escritura. Implementar solo las rutas que necesita la etapa en curso.

| Pregunta | Ubicación de la decisión |
|---|---|
| ¿Qué identidad, permiso y formato HTTP se admiten? | API. Política por acción, modelo de entrada acotado y traducción común de resultados. |
| ¿Qué entidades y períodos se afectan juntos? | Application. Un handler por caso, contratos de lectura, repositorios específicos y una unidad de trabajo. |
| ¿El estado y uso del equipo permiten esta transición? | Application. La operación individual, la consulta y el lote comparten la regla. |
| ¿Cómo impedir que dos operadores confirmen al mismo tiempo? | Infrastructure. Aplicar la estrategia transaccional definida para cada proveedor y probarla con dos conexiones. |

Para una devolución común usar DevolucionesController. El cierre de un préstamo vinculado a una orden pertenece a ReparacionesController. Una entrega por correo pertenece a EntregasController y el despacho de una caja a CajasScrapController. Reportes solo obtiene el documento. Estas distinciones evitan coordinar varias escrituras desde React.

## Operaciones por lote · RF15 y F10

- Una interacción en React prepara una lista explícita de unidades y datos por fila. La selección por página debe diferenciarse del alcance de los reportes. El usuario revisa el resultado y confirma la acción elegida una vez.
- Usar un comando específico por acción cuando se implemente su módulo, por ejemplo `RegistrarDispositivosCommand`, `RegistrarEntregasCommand` o `AgregarEquiposACajaCommand`. No generar una solicitud por fila. Compartir las mismas reglas que en la operación individual sin invocar handlers que confirmen por separado.
- La validación previa es de solo lectura. Resolver ambos IMEI a un único dispositivo en operaciones sobre inventario. Para altas, verificar ambos IMEI contra todas las filas y el inventario. Comprobar permisos, restricciones de uso y referencias exclusivas dentro del lote y contra el estado actual. Los errores deben señalar la fila original y el motivo sin revelar información restringida.
- Tras la confirmación, revalidar dentro del tramo protegido. Adquirir los recursos en orden estable. Guardar todo el conjunto aceptado con una sola unidad de trabajo. Ante conflicto, devolver el motivo, mantener el formulario y revertir el conjunto completo. Nunca omitir filas automáticamente ni ejecutar guardados parciales.
- Devolver las referencias individuales y una referencia común para la operación. Compartir `operacionId` en auditoría y preservar los movimientos y documentos por unidad. En SCRAP, una caja admite múltiples detalles y un único despacho. Varias cajas pueden compartir fecha.
- Prevenir doble confirmación y duplicados por reintento. Reutilizar una clave por solicitud confirmada y verificarla en servidor. Una repetición idéntica devuelve el resultado conocido. Con contenido diferente se rechaza la reutilización. Definir el soporte persistente con la migración correspondiente, sin pedir campos adicionales al operador.
- En reportes, especificar selección explícita o totalidad filtrada, independientemente de la paginación. Reaplicar permisos en servidor. Esta operación no modifica el inventario.

## Identidad, autorización y auditoría

La referencia de Aerotech se limita a [Usuario y rol](https://github.com/SantanaPablo/aerotech/blob/fc3f94404cdec4f12db9db7405962c7e96342616/Domain/Entidades/Usuario.cs), [auditoría de cabecera y detalle](https://github.com/SantanaPablo/aerotech/blob/fc3f94404cdec4f12db9db7405962c7e96342616/Domain/Audit/Auditoria.cs) y [menú lateral](https://github.com/SantanaPablo/aerotech/blob/fc3f94404cdec4f12db9db7405962c7e96342616/reactremitos/src/components/MenuLateral.jsx). Telefonía agrega el correo de la cuenta, identifica al operador por ID estable y selecciona explícitamente los datos auditables.

### Ampliación lógica propuesta al modelo v2

El SQL v2 y los diagramas que lo acompañan conservan las 17 tablas operativas. El siguiente diagrama es el complemento de diseño para E0. Los nombres y claves son propuestas. Al elegir el proveedor de identidad, mapear sus tablas en lugar de duplicar credenciales, usuarios o roles.

```mermaid
erDiagram
    ROL ||--o{ USUARIO : autoriza
    USUARIO ||--o{ AUDITORIA : realiza
    USUARIO o|--o{ EVENTO_ACCESO : identifica
    ROL {
        bigint rolId PK
        string nombre UK
    }
    USUARIO {
        bigint usuarioId PK
        string legajo UK
        string nombre
        string correoNormalizado UK
        string passwordHash
        bigint rolId FK
        bool activo
    }
    AUDITORIA {
        bigint auditoriaId PK
        bigint usuarioId FK
        string operacionId
        datetime registradoUtc
        string accion
        string entidad
        string entidadId
        string motivo
        json antes
        json despues
    }
    EVENTO_ACCESO {
        bigint eventoId PK
        bigint usuarioId FK
        datetime registradoUtc
        string evento
        string resultado
    }
```

- Usuario es una cuenta. Empleado es una persona con líneas o equipos. E2 los mantiene independientes incluso si coincide el legajo. No se vinculan ni sincronizan. Ver [decisiones de E2](PROPUESTA_E2.md) para las diferencias con el modelo v2.
- El hash representa el dato gestionado por el componente de identidad para cuentas locales activadas. No programar criptografía propia. Si se usa ASP.NET Core Identity, reutilizar sus mecanismos de hashing con sal individual, verificación, restablecimiento y revocación. No devolver entidades de identidad desde los endpoints. Usar DTO de salida con lista explícita de atributos permitidos.
- Auditoria representa cambios confirmados. `operacionId` agrupa cabecera y detalle, por ejemplo una caja y sus unidades. Guardar el ID de la entidad, acción, autor y fecha UTC del servidor. Para una corrección guardar el motivo y los valores modificados permitidos. Una alta puede carecer de valor anterior. Mostrar el instante en la zona horaria del usuario. Conservar separado el momento efectivo del hecho.
- EventoAcceso admite actor desconocido en un ingreso fallido. Los accesos rechazados se conservan de forma independiente. Evitar serializar objetos completos, peticiones, secretos, tokens de sesión y datos personales innecesarios. La aplicación carece de opciones para editar o borrar auditorías. Definir con el responsable el plazo de conservación y permisos de lectura.
- No eliminar en cascada usuarios ni registros auditados. Desactivar cuentas y conservar las referencias. Proteger el último administrador activo también frente a dos bajas concurrentes. No permitir altas públicas de cuentas ni credenciales predeterminadas.

### Responsabilidades por capa

| Capa | Decisión de diseño |
|---|---|
| Domain | Solo propiedades de las entidades de cuenta, empleado, roles y auditoría que correspondan al modelo. |
| Application | Reglas de acceso, último administrador, alcance por rol y contratos de usuario actual e identidad. Handlers para administrar cuentas, cambiar roles y consultar auditoría. Elegir campos auditables y coordinar el registro obligatorio en la misma unidad de trabajo. |
| Infrastructure | Persistencia y componente de identidad mantenido, restricciones de unicidad y auditoría de cambios. Si el componente de identidad guarda internamente, coordinar la misma transacción para evitar altas sin auditoría. |
| API | Identificar la cuenta desde la sesión validada, aplicar políticas por operación y alcance de datos. Denegar por defecto. Responder 401 si falta una sesión válida y 403 si faltan permisos. Revisar permisos efectivos tras cambios de rol o desactivación. |
| React | Componente MenuLateral, rutas y acciones según permisos efectivos. Al salir o vencer la sesión, limpiar datos privados y cachés. La autorización es obligatoria también en la API. |

E0 usa JWT Bearer. El alta y el restablecimiento administrativo reciben la clave directamente por HTTPS. El cambio propio exige la clave anterior. Ver la [configuración local de E0](E0.md).

### Interfaz de trabajo

La estructura de pantallas y permisos se especifica en la sección 2 del análisis. Centralizar la definición de rutas, rótulos, íconos y permisos de navegación. El contador de pendientes consulta las mismas condiciones que el listado. Persistir filtros no sensibles al volver a la lista. Evitar secretos en URL o registros. Para búsquedas por IMEI o legajo evitar registrar los parámetros y usar cuerpo de petición si se requiere excluirlos de la URL. Mostrar las opciones de cada etapa solo cuando existan.

**Referencias de seguridad** · [Almacenamiento de contraseñas](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html) · [Autorización](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html) · [Registro de eventos](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html) · [Recuperación de acceso](https://cheatsheetseries.owasp.org/cheatsheets/Forgot_Password_Cheat_Sheet.html)

### Antes de trabajar con datos reales

Probar una restauración de respaldo en un ambiente aislado. Conciliar una entrega, su asignación, movimiento y auditoría en la misma fecha de corte. Acordar frecuencia, plazo de conservación, responsable y tiempo aceptable de recuperación. Revalidar cuentas desactivadas y sesiones tras la restauración. Estas decisiones operativas no condicionan la demo con mocks.

## Qué falta resolver en el SQL v2

| Riesgo | Situación del borrador | Acción de diseño antes de implementar |
|---|---|---|
| Un IMEI aparece en dos dispositivos | Los índices únicos son independientes entre las dos columnas. | Definir una protección común a API e importador, incluida la concurrencia. Probar un alta que intente usar como secundario el principal de otro equipo. |
| Asignaciones incompatibles | Las validaciones de fechas revisan cada registro por separado. | Definir exclusividades, controlar solapamientos en las operaciones concurrentes y probar también los períodos históricos. |
| Auditoría incompleta | Movimiento contiene fecha y tipo. El borrador no distingue operador y momento de registro. | Aplicar el complemento lógico de identidad y auditoría al diseñar la migración, sin campos manuales de autor. |
| Despacho y recepción | La entrega registra salida y devolución del anterior. La recepción del nuevo es otro hecho. | Confirmar con el sector cuándo se transfiere la responsabilidad y si se necesita registrar recepción. |
| Cambio de proveedor | El script actual está destinado a MySQL. | Separar la configuración específica y verificar el mismo comportamiento en SQL Server antes de declarar compatibilidad. |

El [borrador MySQL](modelo/Telefonia_relaciones_v2.sql) y el [diagrama editable](modelo/Telefonia_relaciones_v2.drawio) se incluyen sin cambios. Antes de la historia afectada, documentar la solución mínima y su prueba. Evitar cualquier modificación automática del esquema a partir de estas observaciones.

| Caso adicional | Límite de v2 y decisión necesaria |
|---|---|
| Aptitud y observaciones | E1 admite uso sin definir únicamente en revisión. El motivo de disponibilidad pertenece al ingreso a stock. La nota de la ficha y las de cada documento se conservan por separado según F01. |
| Versiones y reintentos | Definir dónde se conserva la versión leída, cómo se detectan cambios de contenido y cómo recuperar una confirmación con la misma clave. Probar la carrera entre peticiones iguales. |
| Correcciones y auditoría | Un movimiento de estado no guarda por sí solo el valor previo de cualquier campo. Diseñar el registro de correcciones y del operador antes de aceptar ediciones. |
| Devolución y reparación | `Entrega.fechaDevolucion` se refiere al anterior. Acordar cómo representar una devolución independiente, la resolución de la orden y el retorno a Claro mediante vigencias y movimientos. Evitar reutilizar fechas con otro significado. |
| SCRAP | La unicidad por caja no evita dos cajas simultáneas. Un movimiento puede referenciar el detalle. Conservar las referencias al corregir el contenido y definir cómo fijar el documento de despacho. |
| Fechas heredadas | Las vigencias tienen inicio obligatorio. Separar en el migrador las filas que no permitan establecer una fecha fiable. Registrar la situación inicial en la fecha de corte solo con criterio aprobado. |

### Reglas de implementación verificables

- Para el MVP, serializar las altas y correcciones de IMEI con un mecanismo común a API e importador. Comprobar ambos valores en ambas posiciones dentro del tramo protegido. Bloquear solo la fila existente del equipo no protege números todavía inexistentes. Documentar el mecanismo elegido y su prueba de carrera antes de cerrar inventario.
- Al cambiar vigencias, comprobar los intervalos afectados además del registro vigente. Los períodos son semiabiertos, con fin excluido. Bloquear o controlar versiones de los recursos compartidos en orden estable, incluyendo la línea si se traslada.
- Una transacción explícita, si se necesita, queda encapsulada en Infrastructure detrás de un contrato de Application. Deshacer ante error o cancelación antes de confirmar. Releer en un contexto nuevo al comprobar resultados. No mantener transacciones abiertas mientras se imprime o se espera a sistemas externos.
- Diseñar claves y relaciones para enlazar los documentos y movimientos en la misma unidad de trabajo. El historial de línea se obtiene también de sus vigencias. Nunca se fabrica un movimiento de dispositivo cuando solo cambió el plan.

## Pruebas de la primera demostración completa (E3)

1. **Regla de Application.** Rechazar la entrega de un equipo en reparación sin alterar sus propiedades.
2. **Handler de Application.** Con repositorios simulados, verificar que una entrega correcta conserve el plan y que una rechazada no solicite confirmación.
3. **Integración.** Usar MySQL aislado. Forzar un fallo al registrar el movimiento y verificar con otro contexto que no se guardaron entrega, vínculo ni asignación y que el equipo sigue disponible.
4. **Concurrencia.** Intentar dos entregas simultáneas del mismo IMEI. Debe quedar una sola entrega confirmada con su historial, y la otra solicitud debe recibir un conflicto.
5. **Interfaz.** Completar una entrega en mano con una sola acción. Consultar el resultado por IMEI, empleado y línea.

Estas son pruebas propuestas. La revisión documental no ejecuta ni valida una implementación.
