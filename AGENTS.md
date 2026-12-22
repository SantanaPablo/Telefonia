# Telefonía · Guía de trabajo para Codex

## Decisión de arquitectura del proyecto

**Domain solo contiene entidades con propiedades automáticas. Todas las reglas de negocio viven en Application.** Respetá este criterio en cada caso de uso, incluida una regla que solo afecte a una propiedad. La [matriz de reglas de Application](docs/REGLAS_APPLICATION.md) relaciona decisiones, operaciones, excepciones y pruebas.

- En Domain dejá identificadores, datos y relaciones mediante propiedades. Evitá métodos de negocio, getters calculados, setters con lógica, constructores con decisiones, validadores, servicios, reglas de estado y atributos de EF o de validación. Las configuraciones de persistencia van en Infrastructure.
- En Application mantené las decisiones propias del caso en su handler. Cuando una regla se comparta entre comandos, consultas, importación o lotes, extraela a `Application/Rules/<Modulo>`. Una regla evalúa datos y devuelve una decisión o motivo de rechazo. El handler aplica los cambios y coordina la confirmación.
- La API resuelve sesión, políticas HTTP y contratos. Application verifica los permisos y condiciones de la operación también cuando se la invoca desde otro origen. Infrastructure ejecuta consultas, controles de integridad y transacciones. React presenta las acciones que devuelve Application.
- Antes de agregar un estado, un campo o una restricción, contrastá el análisis y las decisiones pendientes. No conviertas automáticamente una nota de Excel en una validación.

## Antes de tocar código

Respondé en español y mantené los nombres de negocio en español. Identificá el pedido, la etapa y sus criterios de aceptación. Un pedido de análisis permite trabajar en los documentos solicitados. La existencia de este plan por sí sola no autoriza implementar, migrar, publicar ni acceder a datos reales.

Leé estos archivos en orden desde la raíz del paquete o del repositorio.

1. [Análisis funcional](docs/ANALISIS_FUNCIONAL.md) para entender procesos, vocabulario, reglas y decisiones abiertas.
2. [Arquitectura](docs/ARQUITECTURA.md) para ubicar contratos, handlers, transacciones y pruebas.
3. [Historias y plan de entregas](docs/Telefonia_Historias_MVP.md) para seleccionar la etapa solicitada. Incluye el encargo inicial sugerido.
4. [Controllers y contratos](docs/CONTROLADORES_API.md) para identificar ruta, política, mensaje, resultado y criterio de reintento. Revisá el [contraste con Excel](docs/Telefonia_revision_funcional.md) cuando la historia afecte una diferencia del prototipo. Esa revisión describe la demo y no sustituye las decisiones funcionales.
5. [SQL v2](docs/modelo/Telefonia_relaciones_v2.sql) y [mapa](docs/modelo/Telefonia_relaciones_v2.pdf) como borradores de referencia. No ejecutes el script como migración.

La última decisión explícita del responsable del proyecto prevalece sobre un ejemplo. Si aparece una diferencia, documentá el efecto y mantené separadas las partes que sí se pueden desarrollar. Las propuestas de demostración sirven para pruebas con datos ficticios. No conviertas una duda pendiente en una restricción de producción.

## Estructura acordada

Monolito modular con cuatro proyectos de producción en .NET, React con Vite y JSX por separado, MySQL inicialmente. Usá CQRS por caso de uso, Repository Pattern y Unit of Work. La referencia principal es la organización de casos de uso de Base Conocimiento. Esta guía es autosuficiente. No hace falta acceder a los otros proyectos.

| Proyecto | Referencias de proyecto | Contenido |
|---|---|---|
| Telefonia.Domain | Ninguna | Solo entidades con propiedades de datos y navegación. |
| Telefonia.Application | Domain | Todas las reglas de negocio y transiciones, Commands, Queries, handlers, validaciones y contratos. |
| Telefonia.Infrastructure | Application y Domain | EF Core, AppDbContext, configuraciones, repositorios, consultas, unidad de trabajo e integraciones. |
| Telefonia.API | Application e Infrastructure | HTTP, identidad, autorización, composición en Program.cs y traducción de errores. |

## Cómo implementar una historia

- Revisá primero las instrucciones aplicables, la solución existente, una operación parecida y sus pruebas. Si hay diferencias de nombres, respetá las convenciones compatibles que ya estén en uso.
- En `Application/UseCases/<Modulo>/Commands/<Accion>` agrupá Command, Handler, Response y, cuando haga falta, Validator. Para lecturas, usá `Queries/<Consulta>` con Query, Handler y DTO de salida. Implementá solo los casos pedidos. Evitá crear en paralelo otro servicio que repita la coordinación del handler.
- Usá interfaces simples de handler e inyección nativa de .NET. Inyectá el handler del caso de uso en el endpoint. No instales MediatR ni AutoMapper por defecto, ni construyas un mediador propio. Mapeos explícitos y validación del contrato HTTP separada de las reglas de Application.
- En Application, el command handler coordina entidades, valida relaciones vigentes, prepara los movimientos y ordena confirmar la unidad de trabajo. Los query handlers consumen contratos de lectura y devuelven proyecciones. Una consulta o reimpresión nunca guarda cambios.
- Declará repositorios específicos e `IUnitOfWork` en `Application/Interfaces/Persistence`. Inyectá en cada handler solo los contratos necesarios. Definí cada repositorio por las operaciones del negocio. Evitá generar CRUD por tabla. Domain y Application deben compilar sin EF Core, ASP.NET, SQL ni referencias a Infrastructure.
- Un único `AppDbContext` por operación, compartido por inyección entre repositorios y unidad de trabajo. Solo la unidad de trabajo confirma. Propagá `CancellationToken`. No expongas `IQueryable`, `DbSet` ni transacciones del proveedor fuera de Infrastructure.
- El controlador obtiene el operador de la identidad validada, delega una acción y traduce el resultado a HTTP. React centraliza HTTP en `src/utils/api.js` con `VITE_API_URL` y organiza las vistas en `src/pages`. Una acción que deba ser atómica se confirma con una única llamada de negocio.
- En cambios que afectan a varios registros, elegí un único guardado final. Si necesitás bloquear o guardar por pasos, la transacción debe empezar antes de la primera decisión crítica y revertir el conjunto ante un error. Protegé también las escrituras simultáneas de API e importador.
- No copies la implementación de otra solución, agregues dependencias por costumbre ni introduzcas colas, event sourcing, una segunda base o microservicios en el MVP. Mantené una única lógica de negocio al incorporar otro proveedor.

## Controllers por operación

- Creá un archivo por controller en Telefonia.API/Controllers al implementar su primera acción. Usá el mapa de contratos y los permisos de la historia. No generes por anticipado todas las clases del mapa.
- Una acción delega en un handler tipado. Evitá controllers genéricos por tabla, rutas duplicadas, llamadas entre controllers y acceso directo al DbContext o repositorios desde la API. La auditoría de escritura nace en la operación, nunca en otra llamada del cliente.
- Tratá el prototipo como referencia visual. Aplicá F01 a F10. Si hay diferencias entre pantalla, análisis, contrato y SQL, identificá la decisión D que afecta la variante antes de implementarla. No copies un supuesto de la demo como política definitiva.
- Verificá contrato de entrada, proyección por rol, salida HTTP, conflictos, reintentos y reversión por caso. Conservá los campos de origen y las notas de cada operación según F01, también por fila de lote.

## Reglas que no se deben perder

- Una unidad física se identifica por `dispositivoId`. Ambos IMEI son texto en la tabla Dispositivo, el secundario es opcional. Conservá ceros iniciales. Verificá duplicados entre ambas columnas incluso bajo concurrencia.
- Separá estado operativo, condición física, condición de stock, uso permitido y propietario. Un muleto prestado permanece identificable y queda fuera del stock entregable.
- Separá operador, empleado y propietario. Plan, titularidad de la línea, responsabilidad por el equipo y uso de la línea en el equipo tienen vigencias independientes. Un empleado puede usar su propio teléfono sin darlo de alta como activo.
- Conservá la trazabilidad por dispositivo y documento. No reescribas el pasado al corregir datos. No infieras garantías, devoluciones, asignaciones, fechas o bajas por colores o celdas vacías.
- SharePoint sigue siendo oficial e independiente. El importador de Excel es una herramienta aparte. Usá exclusivamente datos simulados durante el desarrollo. Respetá el alcance de cada demostración.

## Cuentas, auditoría e interfaz

- Seguí F08 y F09, RF11 a RF14 y HU40 a HU45. Diferenciá Usuario del sistema y Empleado destinatario. Usá legajo textual, nombre, correo validado, rol y estado. Mantené la referencia estable al autor aun después de desactivar su cuenta.
- Para claves locales, usá el componente de identidad de .NET con hash adaptativo y sal individual. Evitá cifrado reversible, contraseñas predeterminadas, credenciales en respuestas o logs y mecanismos criptográficos propios. Activación y recuperación individuales. En pruebas usá un canal simulado.
- Validá permisos por acción y alcance desde la API. Obtené el actor de la sesión, nunca del formulario. Aplicá cambios de rol y desactivación también a sesiones previas. Protegé al último administrador.
- Una escritura de negocio y su auditoría obligatoria se confirman juntas. Guardá solo cambios permitidos, referencia, autor y fecha. Separá los eventos de acceso y denegación del historial de equipos. No expongas contraseñas, hashes, tokens ni códigos en auditoría, trazas o DTO.
- Usá el [boceto de interfaz](docs/Telefonia_menu.png) y la matriz funcional como referencia. Menú lateral adaptable, acciones según permisos, búsqueda y filtros recuperables, confirmación única y pendientes calculados. Incorporá pantallas al ritmo de las historias.
- Los archivos de modelo v2 son anteriores al módulo de acceso. Revisá la ampliación lógica en Arquitectura antes de diseñar la migración. Documentá alternativas sin modificar los originales.

## Operaciones por lote

- Aplicá F10 y RF15 al desarrollar cada módulo. Conservá la acción individual. Ofrecé selección múltiple o pegado de IMEI, revisión por fila y confirmación con cantidad explícita. Una unidad puede aparecer por cualquiera de sus dos IMEI.
- Usá un comando por acción para el conjunto confirmado, con una única unidad de trabajo. Revisá permisos y conflictos también al escribir. Si falla una fila, revertí el conjunto confirmado y conservá la selección para corregirla. Probá reintentos y conflictos concurrentes.
- Mantené historial individual y auditoría con referencia común. Una caja genera un despacho. Se admiten varias cajas con la misma fecha. Diferenciá imprimir selección de imprimir resultados filtrados.

## Cierre

Compilá y ejecutá las pruebas pertinentes al cambio cuando se solicite una implementación. En React revisá los scripts disponibles. Probá reglas y handlers de Application en aislamiento, y persistencia, reversión y carreras con MySQL aislado. Informá criterios cumplidos por historia, cambios por capa, comandos ejecutados, resultados, supuestos y pruebas pendientes. No marques como verificado un escenario que solo está documentado.
