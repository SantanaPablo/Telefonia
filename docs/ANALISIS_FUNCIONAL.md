# Telefonía móvil · Análisis funcional del MVP

**Versión de trabajo · 22 de diciembre de 2026**  
Documento para el equipo de Telefonía, analistas y desarrollo.  
[Historias y demostraciones](Telefonia_Historias_MVP.md) · [Decisiones técnicas](ARQUITECTURA.md) · [Mapa de relaciones](modelo/Telefonia_relaciones_v2.pdf) · [Mapa de controllers](CONTROLADORES_API.md) · [Contraste con los Excel](Telefonia_revision_funcional.md)

## 1. Resultado esperado

El operador registra cada gestión una vez. A partir de cualquiera de los IMEI de un equipo puede reconstruir su recorrido, identificar al responsable en cada fecha y abrir la entrega, reparación o caja correspondiente. Desde una línea puede consultar qué empleado la tenía, qué plan estaba vigente y en qué dispositivo se usaba, aun si son tres períodos distintos.

**Prueba central.** Una empleada conserva su línea y su plan al pasar de teléfono personal a corporativo. Más adelante, su equipo entra en reparación y recibe un muleto. El operador debe poder explicar qué equipo sigue a su cargo, cuál usa y dónde quedó la línea, sin buscar en otra planilla.

### Alcance y grado de certeza

| Categoría | Qué abarca |
|---|---|
| Acordado para el proyecto | Reemplazar los cuatro Excel operativos, conservar una única ficha por unidad gestionada y registrar el historial. SharePoint sigue como herramienta oficial de carga independiente. Comenzar con carga manual y ejemplos ficticios. |
| Pedido del sector | Móviles tradicionales, rugerizados y módems. Identificar nuevos, muletos y reacondicionados. Contemplar usuarios con equipo propio y una futura carga de compras. |
| Observado en ejemplos | Los encabezados y algunos valores permiten identificar operaciones. Las planillas de ejemplo no acreditan reglas obligatorias, permisos ni secuencias completas. |
| Propuesta para demostrar | Flujos, filtros, controles y estados descritos a continuación. Validar las decisiones D01 a D14 antes de convertir cada supuesto afectado en una regla obligatoria. |
| Fuera del primer desarrollo | Sincronización con SharePoint, carga de compras, importación real, integración con proveedores, liquidación de costos, formatos definitivos de impresión y compatibilidad certificada con SQL Server. |

El operador de Telefonía registra los hechos. El empleado recibe o tiene a cargo un equipo o una línea. El propietario identifica de quién es el dispositivo administrado. El receptor físico puede ser otra persona. Los permisos de la cuenta se determinan por su rol. El sistema toma la identidad del operador de la sesión.

## 2. Qué verá el operador

El menú lateral de estilo Aerotech reúne las cuatro vistas operativas, los accesos de consulta y las opciones de administración según el perfil. La ficha de cada unidad muestra su situación actual arriba y su historial debajo. Una fila de lista abre la gestión de origen. La búsqueda por empleado o número también funciona si todavía no existe un dispositivo corporativo.

| Vista | Punto de entrada y filtros | Acción principal | Resultado visible |
|---|---|---|---|
| Equipos disponibles | IMEI, grupo, modelo, propietario, condición y uso permitido | Dar de alta o elegir una unidad apta | El equipo sale del listado de disponibles al confirmar una salida. Un filtro de inventario permite consultar también los prestados. |
| Entregas y despachos | SD, legajo, número, IMEI entregado o anterior, medio y fecha | Entregar, registrar salida o resolver el anterior | Ver el destino de ambos equipos, las gestiones pendientes y el medio utilizado. |
| Reparaciones | Orden, IMEI original o de préstamo, empleado y cobertura | Abrir la gestión, prestar, recuperar o resolver | Ver original y muleto en la misma orden, con responsabilidades y fechas diferenciadas. |
| SCRAP | Número de caja, IMEI y despacho pendiente o realizado | Preparar, revisar, previsualizar y despachar | Conocer el contenido y la fecha de salida de cada caja. |
| Búsqueda e historial | IMEI, número, legajo, SD, orden o caja | Abrir una unidad, persona, línea o gestión | Consultar documentos vinculados y la secuencia de hechos. Para búsquedas sin coincidencias, mostrar un resultado vacío sin crear registros. |

Los datos de marca, modelo, empleado, plan vigente y último responsable se completan a partir de las relaciones disponibles. Los colores pueden ayudar a leer una lista. Cada situación debe tener un texto y un filtro propios.

### Ejemplo de pantalla de trabajo

![Vista de Equipos con menú lateral, búsqueda, filtros y acciones](Telefonia_menu.png)

Boceto para la demostración con datos ficticios. Se ve la cuenta de un administrador para incluir todas las opciones. El operador de Telefonía entra directamente en **Equipos → Disponibles** y ve únicamente lo que puede usar.

| Menú lateral | Contenido y acciones |
|---|---|
| Equipos | Disponibles por defecto y acceso al inventario completo. Alta, ficha, historial y entrega desde la misma fila. |
| Entregas y despachos | Salidas, envíos y recambios. Registrar la devolución o el resultado del anterior desde la entrega correspondiente. |
| Reparaciones | Órdenes abiertas y cerradas. Acceso al original, muleto, costos autorizados y resolución. |
| SCRAP | Cajas abiertas y despachadas. Agregar por IMEI, previsualizar e imprimir según permisos. |
| Pendientes | Accesos a devoluciones sin resolver, préstamos por cerrar y cajas abiertas. Cada fila vuelve al trámite de origen. El contador se calcula a partir de los trámites visibles. |
| Empleados y líneas | Buscar por legajo o número, consultar vigencias y operar sobre la línea o su plan. |
| Historial | Buscar por cualquiera de los dos IMEI, línea, legajo, SD, orden o caja. |
| Administración | Submenú de Usuarios y roles y de Auditoría, reservado al perfil autorizado. |
| Pie del menú | Mostrar nombre, rol, acceso a Mi cuenta para cambiar contraseña y acción Cerrar sesión. |

**Reglas de uso de la pantalla**

- Menú lateral fijo en escritorio, plegable en pantallas chicas, opción activa destacada y texto junto a cada ícono. Al imprimir se ocultan el menú, los filtros y las acciones.
- Una búsqueda visible permite pegar un IMEI, número, legajo, SD, orden o caja. Si hay más de un resultado, se distingue el tipo y se deja elegir. Conservar los ceros iniciales. Abrir una ficha y volver mantiene filtros, página y selección.
- Desde una fila disponible, **Entregar** precarga el dispositivo. El operador elige el empleado, la línea vigente si corresponde y completa SD, medio y fecha. Antes de confirmar ve el nombre, el IMEI, el destino, el uso permitido y las observaciones completas de cada equipo. Esto se aplica también al ingreso directo desde una fila y por lote. Presentar los datos originales del formulario ante un error recuperable.
- El operador ve una sola acción principal por tarea. Deshabilitar la confirmación mientras se guarda. Mostrar resultado con referencia a la operación. Si el equipo dejó de estar disponible, explicar el conflicto y actualizar la lista sin generar otra salida.
- Mostrar estados de carga, sin resultados, error y sesión vencida. Permitir uso con teclado, foco visible y etiquetas legibles. Ninguna decisión depende exclusivamente del color.
- **Pendientes** es una vista filtrada. Al resolver el trámite, la fila desaparece del pendiente y continúa visible en el historial. Definir vencimientos antes de llamar a un trámite «atrasado».

### Acceso, roles y auditoría

**Quién ingresa y quién recibe.** En una entrega, Lucía registra la operación con su cuenta y Elena recibe el teléfono. El historial de A muestra a Elena como responsable. La auditoría muestra a Lucía como autora. Dar de baja el acceso de Lucía no afecta la asignación de Elena ni borra gestiones anteriores.

| Dato de la cuenta | Regla propuesta |
|---|---|
| Identificador de usuario | Estable y generado por el sistema. Se usa en auditoría aunque luego se corrija el legajo o el correo. |
| Legajo | Obligatorio, único y de texto. Se usa para iniciar sesión junto con la contraseña. Conservar ceros iniciales. |
| Nombre y correo institucional | Nombre visible y correo obligatorio, validado y único entre cuentas tras normalización. El correo no interviene en el ingreso. |
| Contraseña | El administrador asigna la clave inicial y puede restablecer la de otra cuenta. Se guarda un hash seguro. La ficha nunca muestra la contraseña ni su hash. |
| Rol y estado de acceso | Un rol vigente por cuenta y estado activo o inactivo. Los permisos exactos se validan con el sector. |
| Relación con Empleado | En E2 son independientes aun si coincide el legajo. Registrar una línea o un empleado nunca concede acceso al sistema. |

**Matriz inicial para la demo** · Se proponen tres perfiles con permisos fijos. Mantener el criterio de un rol por usuario de Aerotech. La asignación del rol se administra en la ficha. No se requiere un editor de permisos para la primera versión.

| Acción | Administrador | Operador | Consulta |
|---|:---:|:---:|:---:|
| Consultar inventario, pendientes e historial operativo permitido | Sí | Sí | Sí |
| Ver línea y datos del empleado necesarios para la gestión | Sí | Sí | Limitado |
| Gestionar equipos, empleados, líneas, entregas, devoluciones y reparaciones | Sí | Sí | — |
| Consultar y registrar costos de reparación | Sí | Sí | — |
| Preparar y despachar SCRAP e imprimir documentos autorizados | Sí | Sí | — |
| Crear o desactivar cuentas, asignar rol e iniciar restablecimiento | Sí | — | — |
| Consultar auditoría y eventos de acceso | Sí | — | — |
| Cambiar contraseña propia y cerrar sesión | Sí | Sí | Sí |

Para la prueba del perfil Consulta, mostrar los identificadores operativos necesarios y ocultar correo, contexto laboral detallado, costos, CECO e informes técnicos. Los límites aplican también a búsquedas, detalle, impresión y respuestas de la API. Si una cuenta está inactiva, pierde acceso aunque mantenga una pantalla abierta.

## 3. Cómo interpretar las planillas

Los nombres siguientes corresponden a los ejemplos revisados. La columna central indica el destino propuesto en el modelo v2. Un valor ambiguo se conserva para revisión en la migración.

| Origen y encabezados | Destino o cálculo | Criterio |
|---|---|---|
| Disponibles · Muletos, Para reasignar usados y Equipos nuevos disponibles | Dispositivo, Modelo y Marca | Las hojas son vistas del inventario. Un IMEI repetido no crea otra unidad. |
| NroM, Nro asignado interno, Nro, Equipo, IMEI y Fecha Claro | numeroInterno, modeloId, imeiPrincipal y fechaClaro | Conservar texto y valores conocidos. Verificar qué representa cada numeración y la fecha antes de usarla para cálculos. |
| EX Nombre y apellido, Asignado a, Asignado fecha | Empleado y vigencias de AsignacionDispositivo | El último responsable se calcula. Un nombre suelto no identifica de forma unívoca a un empleado ni acredita un período. |
| Asignación permanente S/N, Por qué está disponible y Observaciones | usoPermitido, modalidad real de la asignación, motivo de movimiento u observaciones | «No, muleto» orienta sobre uso. No basta para concluir que hay un préstamo abierto. |
| Línea o Línea asignada en stock | Linea y eventual UsoLineaEquipo | Un número junto a un equipo nuevo no acredita titularidad ni uso efectivo. Ver D02. |
| Entregas · Nro SD, Nombre, Línea, Equipo entregado, IMEI, primer Estado | Entrega, empleadoId, lineaId, entregadoId y condicionEntrega | El primer Estado describe la condición al salir, por ejemplo nuevo o reacondicionado. Conservar el dato histórico. |
| Equipo anterior, Devuelve Fecha y segundo Estado | anteriorId, fechaDevolucion y resultadoAnterior | El segundo Estado mezcla posibles destinos e incidentes. Distinguir muleto, reacondicionamiento, SCRAP, robo o extravío. Una fecha vacía no confirma pérdida. |
| Fecha entrega y observaciones, Observaciones | fechaSalida, medio, receptor, guia y notas según lo que esté informado | Separar los hechos inequívocos del texto libre. Una guía no demuestra recepción. |
| Reparaciones · Línea, Usuario, Equipo, IMEI, Período de uso, Rotura / Falla, Muleto Claro o ARSA | Reparacion vinculada al original, empleado, línea y posible muleto | Conservar período informado y origen del préstamo. La cobertura se registra aparte si se conoce. |
| Emisión del permiso, Nro de Orden, Costo s/impuestos, Cobrado en FC, CECO, Retiro equipo, Observaciones y Reportes técnicos Claro | permiso, orden, costoSinImp, cobradoFC, ceco, retiro, notas e informe | Preservar el costo de esa gestión y los datos informados. Un costo desconocido se distingue de cero. |
| SCRAP · Caja y Fecha de despacho del encabezado | CajaScrap | Una fecha para el lote. La caja abierta se reconoce por no tener despacho registrado. |
| Orden, Marca, IMEI /datos, Usuario y Observación | DetalleScrap y referencia al dispositivo | Orden es la posición dentro de la caja. El usuario del listado requiere validación. Guardar el texto si no se logra identificar la unidad. |
| SharePoint · Legajo, usuario, email, cargo, sector, base, gerencia, CECO y cabecera | Empleado y datos laborales | E2 excluye el CECO de la ficha laboral. Para E4 se propone ingresarlo manualmente en la reparación o garantía cuando corresponda, sin deducirlo de la gerencia. |
| SharePoint · Nro. Línea, Servicio, Prestador, Equipo, Nro IMEI e IMEI eSim | Linea, PlanServicio, Prestador, LineaPlan, Modelo y Dispositivo | Validar equivalencias. Dos IMEI no prueban dos líneas activas. El estado de SharePoint requiere una equivalencia explícita. |
| SharePoint · ID, información, descripción, comentarios, creado, vista, tipo y ruta | Referencia de origen para una futura conciliación | No trasladar metadatos del listado a formularios operativos ni interpretar la fecha de creación como entrega. |

## 4. Modelo funcional y reglas de trazabilidad

La [matriz de reglas de Application](REGLAS_APPLICATION.md) aplica los requisitos RF01 a RF15 a las operaciones F01 a F10. Cada decisión de negocio se toma en Application. Domain solo conserva las propiedades de las entidades. La matriz agrupa los criterios por operación para contrastarlos con las rutas de la API y los casos de prueba.

### Una unidad y cuatro relaciones temporales

```mermaid
erDiagram
    EMPLEADO ||--o{ ASIGNACION_LINEA : figura_en
    LINEA ||--o{ ASIGNACION_LINEA : tiene
    LINEA ||--o{ LINEA_PLAN : conserva
    PLAN_SERVICIO ||--o{ LINEA_PLAN : define
    EMPLEADO ||--o{ ASIGNACION_DISPOSITIVO : responde_por
    DISPOSITIVO ||--o{ ASIGNACION_DISPOSITIVO : registra
    LINEA ||--o{ USO_LINEA_EQUIPO : se_usa_en
    DISPOSITIVO ||--o{ USO_LINEA_EQUIPO : aloja
    DISPOSITIVO ||--o{ MOVIMIENTO : registra
```

Las cardinalidades muestran toda la historia. Para una fecha concreta se toman los períodos con inicio incluido y fin excluido. Si un vínculo termina a las 10 y el siguiente comienza a las 10, a esa hora solo vale el nuevo. Un fin vacío indica un período abierto.

| Regla | Criterio funcional |
|---|---|
| RF01 · Identidad | Una unidad conserva su identificador interno aunque cambie de responsable. IMEI principal y secundario opcional son texto de 15 dígitos según v2. Admitir ceros iniciales. Rechazar repetidos dentro de la ficha y entre ambas posiciones de otras fichas. |
| RF02 · Clasificación | Grupo y marca provienen del modelo. Distinguir condición de stock, condición física, estado operativo, uso permitido y propietario. Un reacondicionado puede estar habilitado solo para préstamo. |
| RF03 · Disponibilidad | Ofrecer la unidad para una acción solo si su estado y uso lo permiten y no tiene otra salida, asignación incompatible, reparación o descarte activo. El historial continúa visible aunque no sea entregable. |
| RF04 · Línea y plan | La línea tiene número y plan por vigencia. El empleado puede tener varias líneas. Para la demo, una línea tiene como máximo un titular y un plan por instante. Cambiar uno conserva el otro. |
| RF05 · Responsabilidad | Una unidad tiene como máximo un responsable vigente. El empleado puede conservar el original y recibir otro temporalmente. Un dispositivo en stock puede carecer de línea y empleado. |
| RF06 · Uso de línea | El vínculo físico se abre o cierra explícitamente. Para la demo cada línea se usa en un equipo a la vez. Un equipo puede usar varias líneas simultáneamente. Al cambiar de titular, resolver el vínculo anterior sin trasladarlo automáticamente. |
| RF07 · Trazabilidad | Todo hecho que afecta un equipo registra su fecha efectiva, tipo, estado resultante, anterior cuando existe y vínculo a la operación. El historial de plan o titular se obtiene de sus vigencias aun sin equipo. |
| RF08 · Integridad | Una sola confirmación por operación. Ante rechazo o falla, se conserva la situación previa completa. Si dos operadores eligen la misma unidad, uno confirma y el otro recibe un conflicto y puede actualizar la lista. |
| RF09 · Correcciones | Preservar el valor previo, el motivo y la identidad del operador. Separar fecha efectiva de momento de registro. Definir el soporte técnico antes de habilitar correcciones. No completar a mano datos técnicos de auditoría. |
| RF10 · Documentos | La consulta y la impresión no generan movimientos. Una entrega debe conservar la condición informada en su fecha. El contenido despachado debe poder reproducirse sin depender del stock actual. |

### Reglas de acceso y operación

| Regla | Criterio funcional |
|---|---|
| RF11 · Cuentas | Acceso con legajo y contraseña individual. Un empleado puede ser destinatario sin ser usuario del sistema. |
| RF12 · Permisos | Verificar la cuenta y autorización de cada operación en el servidor. Ocultar las acciones no habilitadas y restringir los datos por perfil. |
| RF13 · Auditoría | Registrar cambios confirmados con autor y referencia. Registrar accesos y rechazos por separado. Conservar historial de cuentas desactivadas. |
| RF14 · Usabilidad | Acceso por menú lateral, búsqueda transversal, filtros persistentes al volver y lista de pendientes derivada de gestiones reales. |
| RF15 · Operaciones por lote | Seleccionar varias unidades para una misma acción, revisar datos por fila y confirmar una vez. Conservar la trazabilidad de cada dispositivo y mostrar qué se guardó. |

### Ciclo de vida propuesto para la demostración

El diagrama muestra el circuito habitual. Los estados operativos y las asignaciones se consultan por separado. Para la demo, una unidad asignada temporalmente se muestra como «Prestado». Al pasar a permanente cambia la modalidad mediante el cierre de un período y la apertura del siguiente. La unidad continúa asignada y nunca aparece libre entre ambos hechos.

Cuando ingresa a reparación, el estado visible es «En reparación». La ficha mantiene al responsable si su asignación sigue vigente. Al consultar una unidad reparada todavía pendiente de retorno, Application distingue el diagnóstico del regreso físico. El equipo continúa fuera de disponibles.

```mermaid
stateDiagram-v2
    state "En revisión" as Revision
    state "En reparación" as Reparacion
    state "Pendiente de SCRAP" as Pendiente
    state "En caja" as Caja
    state "SCRAP despachado" as Despachado
    [*] --> Disponible : alta apta
    [*] --> Revision : aptitud pendiente
    Disponible --> Reparacion : falla en stock
    Disponible --> Pendiente : descarte justificado
    Disponible --> Asignado : entrega o préstamo
    Asignado --> Revision : devolución para evaluar
    Asignado --> Disponible : devolución y aptitud confirmada
    Revision --> Disponible : apto para uso
    Asignado --> Reparacion : inicia orden
    Reparacion --> Asignado : vuelve al responsable
    Reparacion --> Revision : irreparable o por evaluar
    Revision --> Reparacion : falla confirmada
    Revision --> Pendiente : se decide descartar
    Pendiente --> Caja : incorporar
    Caja --> Pendiente : retirar antes del despacho
    Caja --> Despachado : despachar caja
```

La habilitación tras una devolución se registra solo si se comprobó la aptitud. Cuando un equipo es irreparable, la decisión de descarte es un hecho posterior. Conservar la causa, la fecha y la referencia a la orden antes de incorporarlo a una caja.

Robo y extravío dejan la unidad fuera de disponibilidad sin devolución física. Un envío pendiente de recepción también queda excluido del stock. Las transiciones de esos casos requieren el criterio de D05 y D09. «Irreparable» describe el diagnóstico. Despachar una caja es un hecho posterior.

## 5. Operaciones y excepciones

### F01 · Alta y disponibilidad

1. Buscar por cualquiera de los IMEI. Si ya existe, abrir la unidad para revisar su historial.
2. Seleccionar modelo y propietario. Registrar los identificadores, condición y uso permitido. Completar los datos opcionales solo si se conocen. La compra queda para otra etapa.
3. Confirmar el alta y el movimiento inicial. Una unidad apta queda visible en disponibles aunque no tenga línea. Si la aptitud es dudosa, mantenerla fuera del stock entregable hasta su revisión.

#### Decisión de disponibilidad · E1

El número interno único es el dispositivoId autogenerado. Los equipos de ARSA y Claro se clasifican como nuevos, usados o reacondicionados. Muleto describe el uso permitido para préstamo. La condición física admite texto libre y sugerencias. Un equipo propio sin IMEI queda fuera del inventario. En E2 se registrará la línea del empleado y el modelo informado del teléfono propio, sin asignarle un activo.

En la pantalla de alta el operador elige confirmar para el uso indicado o dejar la unidad en revisión. La elección expresa la evaluación del equipo. Application calcula la transición aplicable. No hace falta agregar una columna de estado libre al Excel ni una marca de color.

| Situación al registrar o recibir | Resultado | ¿Qué puede hacer el operador? |
|---|---|---|
| Apto para uso permanente | Disponible para entrega permanente. | Entregar y consultar ficha. |
| Apto solo para muleto | Disponible para préstamo. | Prestar y consultar ficha. La entrega permanente se rechaza incluso si se intenta desde una selección múltiple. |
| Apto para ambos usos | Disponible para ambas modalidades. | Elegir la modalidad en la operación. |
| Aptitud pendiente o indicaciones incompatibles | En revisión, visible en inventario completo. | Consultar, evaluar y habilitar con el uso permitido confirmado o derivar a la gestión que corresponda. |
| Ya entregado o prestado | Fuera de disponibles. | Consultar responsable, fecha e historial. Se conserva la restricción de uso del equipo. |
| Dato heredado sin identificación suficiente | Fila observada en el migrador. | Conciliar antes de crear un vínculo o inventar un IMEI. |

E1 admite uso pendiente únicamente en revisión. Si el equipo ya no se puede usar, permanece en revisión hasta definir reparación o baja. «Ambos» habilita elegir entre préstamo y entrega permanente en momentos distintos. No se asigna por defecto.

#### De quién es cada observación

| Dato | Se carga en | Se conserva y se consulta en | Qué pasa con el próximo trámite |
|---|---|---|---|
| Observación general | Alta o edición autorizada de la ficha | Dispositivo.observaciones, inventario y ficha. Mostrar «Sin observaciones» si está vacía. | Sigue en la unidad. Una corrección preserva texto anterior, motivo, autor y momento según RF09. |
| Por qué está disponible | Alta, devolución o habilitación | Motivo del movimiento que abrió el período actual de stock. | Al salir deja de ser motivo vigente. Al volver se registra el nuevo y el anterior sigue en la cronología. |
| Observación de entrega | Confirmación de la salida, una por destinatario y unidad | Entrega.notas y enlace desde el movimiento correspondiente. | Se conserva aunque cambien el receptor o el equipo en una nueva entrega. |
| Observación de gestión | Apertura o seguimiento de la orden | Reparacion.notas, junto a la falla e informe técnico como datos distintos. | Se conserva en su orden. Una nueva reparación tiene notas propias. |
| Observación de SCRAP | Incorporación del equipo a la caja | DetalleScrap.observacion, vista previa y comprobante cerrado. | La reimpresión recupera el texto fijado al despachar. |

**Ejemplo.** Una nota indica que el teléfono carga lento y solo se presta a un área. El operador debe verla antes de confirmar. El permiso «Solo muleto» sí impide una entrega permanente. Una mención de área en texto libre se conserva como advertencia, sin convertirla en una regla automática de autorización. Si hay dudas de aptitud, la unidad se deja en revisión. Cambiar una nota por sí solo no habilita un equipo.

**Rechazo.** Un IMEI repetido indica un conflicto. No sobrescribir la ficha existente ni fusionar equipos automáticamente.

### F02 · Empleado, línea y plan

Ver [decisiones de E2](PROPUESTA_E2.md). La línea tiene un número textual único de diez dígitos como 1144445555 y estado de servicio Activa, Suspendida o Baja. El prestador actual es Claro y se admiten otros. El plan se identifica por prestador y nombre de servicio. En la demo puede asignarse después del alta. El uso personal se declara sin IMEI ni alta de activo y se conserva el modelo informado como descripción opcional.

Identificar al empleado por legajo. Buscar o registrar el número y su plan. Abrir la asignación de la línea al empleado con la fecha efectiva. Si usa un teléfono personal, se puede consultar su línea sin registrar el teléfono en el inventario. La ausencia de dispositivo corporativo por sí sola tampoco demuestra que use uno propio.

La baja de Empleado es lógica mediante Activo. Si conserva al menos una línea asignada, rechazar la baja. Una vez cerradas las asignaciones vigentes, conservar la ficha y el historial al desactivarlo. El estado de Usuario es independiente. En E3, las entregas, asignaciones de dispositivos y devoluciones permitirán comprobar si quedó un equipo pendiente. La baja del empleado no genera una devolución.

Para un cambio de plan, cerrar el período anterior y abrir el nuevo en el mismo instante. Para un cambio de titular, revisar el uso en equipo y los períodos afectados. Rechazar solapamientos y fechas invertidas. Actualizar el sector del empleado directamente, sin mantener períodos de pertenencia. Conservar la auditoría del cambio.

#### Cambio de línea sin cambio de equipo · ejemplo para D02

| Acción | Titular y plan | Equipo | Rastro |
|---|---|---|---|
| Agregar B cuando el empleado ya tiene A | Ambas siguen asignadas. Cada número conserva su plan. | A continúa instalada si estaba en uso. | Nueva vigencia de titularidad de B. |
| Retirar A del equipo | El empleado mantiene A. | Cierra el uso físico de A. | Fecha de retiro en la ficha y en la línea. |
| Desasignar A y colocar B en la misma confirmación | Se cierra la titularidad de A. B debe estar vigente para ese empleado. | Conserva responsable. Termina el uso de A y comienza el de B. | Conservar A en la entrega histórica. Si B no es válida, no aplicar ningún cambio. |
| Desasignar un número que no está instalado | Solo se cierra su asignación. | Sin cambios. | Historial de la línea. No fabricar movimientos de dispositivo. |

En la demo, «Sin asignar» significa sin titular vigente. Una baja del servicio o un cambio de plan son hechos distintos. La disponibilidad comercial del número requiere D02. La evidencia de la fila 27 de Muletos no confirma por sí sola que exista stock de líneas.

### F03 · Entrega en mano y despacho

| Momento | Actuación del operador | Respuesta del sistema |
|---|---|---|
| Preparación | Ingresar empleado, equipo, fecha y medio. Informar SD si existe. Seleccionar una línea si corresponde. | Mostrar las líneas activas con titularidad vigente del empleado y los equipos aptos. Si hay varias líneas, dejar la elección al operador. |
| Recambio opcional | Identificar el anterior si existe y registrar solo el resultado conocido. | Mostrar ambos IMEI. Rechazar que sean el mismo dispositivo. Mantener visible un anterior pendiente. |
| Confirmación en mano | Revisar modalidad temporal o permanente, condición al salir, receptor y notas aplicables. | Revalidar disponibilidad y vínculos. Registrar entrega, asignación, uso de línea cuando corresponda y movimientos de las unidades afectadas. Quitar el nuevo del stock. |
| Envío | Registrar medio y guía cuando corresponda. | Correo interno y Jet Paq se presentan como variantes a validar. Distinguir salida de recepción. No activar automáticamente una responsabilidad incierta. |
| Conflicto | Revisar el aviso y refrescar la lista. | Si otra gestión ya tomó el equipo, no se crea la entrega ni se pierde el vínculo de la línea anterior. |

La primera entrega demostrable es en mano. Según las [decisiones de E3](PROPUESTA_E3.md), se admite entregar sin línea o con una línea activa del destinatario, incluso sin plan. Las demás se gestionan por separado. La SD es una referencia externa opcional, alfanumérica, repetible y consultable. El receptor puede ser un empleado o indicarse en texto libre. Conservar ambas condiciones al salir. No exigir un equipo anterior a alguien que usaba su propio teléfono ni inferir recambio por tener otros dispositivos.

### F04 · Devolución y equipo anterior

Vincular el anterior con la entrega de recambio y con la SD si existe. Puede haberse entregado el nuevo y continuar pendiente el anterior. Al trasladar la línea, finalizar el uso anterior sin deducir una devolución física.

- **Devuelto.** Registrar fecha real, motivo y destino. Cerrar la responsabilidad correspondiente y el uso que siga abierto. Revisar condición y aptitud antes de ofrecerlo.
- **Robado o extraviado.** Al registrar, cerrar responsabilidad y usos físicos. Conservar plan, titular y estado de servicio. Excluir del stock sin fecha de devolución. Ante recuperación, volver a revisión.
- **Sin novedad.** Sostener el pendiente. No duplicar la salida ni ocultar la unidad anterior.
- **Devolución sin recambio.** Localizar la asignación vigente y aplicar el mismo criterio. E4.1 registra la devolución como documento independiente ligado a la asignación.

### F05 · Reparación, muleto y resolución

Abrir la orden con equipo original, falla, cobertura conocida y referencias disponibles. Conservar el período de uso informado incluso cuando falte Fecha Claro. Una nota de seguimiento se registra en la orden y se diferencia del informe técnico. Registrar permiso, retiro, costos e informe cuando ocurran. Si el equipo está en revisión por una falla confirmada, puede iniciarse una orden sin habilitarlo para entrega. La cobertura por garantía o con cargo y el origen del muleto son decisiones distintas. Un préstamo de Claro puede identificarse en el mismo inventario por su propietario.

| Hecho | Original | Muleto | Línea |
|---|---|---|---|
| Entra en reparación | Sale de circulación. Para la demo, conserva responsable. | Puede no haber préstamo. | Mantener titular y plan. Cerrar uso en original solo cuando se informa el retiro de la línea. |
| Se entrega un muleto | Continúa relacionado con la orden. | Validar disponibilidad y que sea otra unidad. Abrir asignación temporal. | Si se traslada, cerrar el uso anterior y abrir el nuevo en la misma operación. |
| Vuelve reparado | Registrar la resolución y el retorno efectivo al responsable cuando ocurra. | El préstamo sigue abierto hasta la devolución real. Evaluar la unidad antes de ofrecerla. | Restaurar el uso en el original solo si se concreta el cambio. |
| Se declara irreparable | Cerrar la asignación original según el criterio propuesto. Derivar a revisión de destino. | Si se autoriza y es apto, cerrar el préstamo y abrir una asignación permanente. En otro caso, mantener el préstamo pendiente de resolución. | Conservar plan y titular. Si permanece en el mismo muleto, no cortar el uso sin motivo. |
| Se devuelve a Claro | Conservar historial de la orden. | Registrar la salida al propietario de forma separada. No ofrecerlo para otra entrega interna. | Verificar que no quede un uso incompatible abierto. |

No crear una unidad con IMEI ficticio para registrar un préstamo sin identificación. No confundir el retiro del equipo reparado, la devolución por el empleado y la devolución al proveedor. En v2 hay un único muleto por orden. Si se requiere sustituirlo varias veces, revisar esa relación antes de desarrollar la variante.

### F06 · SCRAP y despacho de caja

Una caja corresponde a un despacho. Se pueden despachar varias cajas el mismo día. Cada una conserva su número, detalle, fecha y comprobante.

1. Identificar una unidad destinada al descarte y comprobar que se resolvieron los usos y asignaciones incompatibles. Registrar el motivo conocido.
2. Elegir o crear la caja por número. Agregar por IMEI y orden dentro de la caja. Evitar un segundo ingreso simultáneo a otro lote. Marca y modelo provienen de la ficha.
3. Revisar el contenido. Se puede retirar una unidad antes de despachar conservando el rastro de la corrección. La unidad vuelve a pendiente de destino y continúa fuera del stock ofrecido.
4. Previsualizar el listado. Fijar al confirmar la marca y modelo, identificación, orden, usuario si se validó y observación por fila. No completar el usuario por defecto con el último responsable. Confirmar una única fecha de despacho para toda la caja y generar los movimientos de cada unidad en conjunto. Ante una falla, mantener la caja abierta y todos los equipos en la situación previa.
5. Consultar y reimprimir el contenido despachado. Impedir cambios ordinarios y un segundo despacho. Validar por separado qué hecho constituye la baja formal.

### F07 · Buscar el ciclo de vida de un dispositivo

**Acceso.** Buscar por cualquiera de los dos IMEI en el buscador general o elegir **Ver historial** en una fila del inventario, una gestión o el resultado de un lote. El buscador general abarca también equipos asignados, en reparación y despachados a SCRAP, aunque la vista actual muestre solo disponibles. Si se busca por legajo, línea, SD, orden o caja, presentar los equipos relacionados para que el operador elija una unidad.

**Ficha única.** Ambos IMEI conducen al mismo dispositivo por su identificador interno. Arriba se ven marca, modelo, IMEI, estado operativo, condición, responsable y línea en uso actuales. Distinguir «sin asignación vigente» de «sin dato». Debajo aparece **Ciclo de vida**, con todos los hechos registrados desde el alta o desde el primer dato histórico confiable. Si hay períodos previos desconocidos, señalar el límite de la información disponible.

**Historia individual dentro de un lote.** Cada fila corresponde a un hecho de la unidad consultada. Si se despacharon 25 equipos juntos, en cada ficha aparece su propio despacho y un acceso a la caja completa según permisos. Al volver de la caja se conserva la unidad seleccionada. Un préstamo vinculado a una reparación permite abrir la ficha del muleto por separado. La orden compartida no transfiere los movimientos entre ambos equipos.

El recorrido por dispositivo se ordena por fecha efectiva y, en caso de empate, por identificador de movimiento como orden de presentación. Mostrar estado anterior y resultante, responsable según vigencia, número usado cuando se conoce, motivo y enlace a SD, orden o caja. Mostrar «sin dato» si el origen no permite determinarlo. Un cambio exclusivamente de plan se consulta en la línea.

La primera vista imprimible propuesta es el listado de caja con número, fecha, orden, marca, modelo, IMEI, usuario si se valida y observación. Los comprobantes de entrega, reparación e historial quedan sujetos a revisión de formato, firmas y necesidad de exportación.

### F08 · Cuentas y control de acceso

1. Un administrador registra nombre, legajo, correo y rol. Se rechazan duplicados. La primera cuenta administradora se habilita mediante un procedimiento controlado, sin claves compartidas.
2. El administrador asigna una contraseña al crear la cuenta, que queda activa. Inicia sesión por legajo y contraseña. Ante un ingreso inválido, mostrar un mensaje genérico y limitar intentos reiterados.
3. El cambio propio requiere la clave actual. Un administrador puede restablecer directamente la contraseña de otra cuenta. Ambas acciones invalidan las sesiones previas.
4. Al cambiar rol o desactivar una cuenta se invalidan sus sesiones. No permitir dejar el sistema sin un administrador activo. Al cerrar sesión o expirar, retirar datos privados de la interfaz y exigir reingreso sin volver a enviar la operación pendiente.
5. Auditar las acciones administrativas y conservar la autoría anterior. La eliminación física de cuentas con actividad queda fuera del circuito habitual.

### F09 · Consultar auditoría

El administrador filtra por período, operador o legajo, módulo, acción, resultado y referencia. Puede consultar los valores anterior y nuevo permitidos y llegar a la gestión de origen cuando corresponda. La vista es de solo lectura.

| Registro | Qué permite reconstruir | Ejemplo ficticio |
|---|---|---|
| Movimiento operativo | Qué le pasó a la unidad, en qué fecha efectiva y con qué responsable. | Entrega de A a Elena por SD-DEMO-01. |
| Auditoría de cambios | Qué cuenta confirmó o corrigió una acción, cuándo se registró, qué entidad o detalle cambió y por qué. | Lucía corrige la guía. Se conservan el número previo, el nuevo y el motivo. |
| Evento de acceso | Intento de ingreso, cierre de sesión, restablecimiento o denegación de permiso, con fecha y resultado. | Una cuenta de Consulta intenta despachar una caja. La operación se rechaza y se registra el intento. |

**Criterio de integridad.** Una entrega, movimiento y auditoría obligatoria se confirman juntos. Si hay cambios en varios equipos, vincular las entradas mediante una misma referencia de operación. Si falla la confirmación, no se conserva una auditoría de éxito. Un rechazo de acceso se registra aparte sin modificar el inventario. Las credenciales, hashes, códigos de recuperación y tokens quedan excluidos de todos los registros.

### F10 · Operaciones con varios dispositivos

**Objetivo.** Poder cargar, seleccionar y confirmar varios equipos desde la pantalla habitual. Se mantiene la acción individual para una sola unidad. El boceto de Equipos muestra la vista inicial. Al seleccionar filas se propone mostrar una barra con la cantidad, las acciones aplicables y «Limpiar selección».

| Pantalla | Se indica una vez | Se revisa por equipo |
|---|---|---|
| Alta de equipos | Modelo, propietario, condición y uso si todo el grupo los comparte. | IMEI principal, secundario opcional, interno, Fecha Claro, nota propia, motivo y evaluación de aptitud cuando correspondan. |
| Entregas y despachos | Fecha y medio comunes. SD y receptor solo cuando coincidan. | Equipo, destinatario, línea elegida, SD, guía, nota propia y anterior cuando corresponda. Permitir diferentes empleados en un mismo lote. |
| Devoluciones | Fecha de recepción común si se devolvieron juntos. | Asignación que se cierra, motivo, destino y uso de línea a resolver. |
| Reparaciones | Fecha de la gestión y cobertura solo si corresponden al conjunto. | Orden, falla, equipo original, período informado y observaciones de cada gestión. No replicar costos, líneas ni muletos. |
| SCRAP | Una caja abierta de destino. | Elegibilidad, orden dentro de la caja y observación. Incorporar equipos y despachar la caja son dos acciones distintas. |
| Listados | Elegir «Solo seleccionados» o «Todos los resultados del filtro» en los reportes habilitados. | Usar el mismo alcance de datos y permisos que en pantalla. El PDF de una caja despachada conserva su contenido completo. |

**Cómo lo usaría el operador**

1. Marcar filas o pegar una columna de IMEI desde Excel, uno por renglón. En el alta cada renglón representa una unidad nueva. En las otras acciones se busca la unidad por cualquiera de sus IMEI. No se requiere subir una planilla.
2. «Seleccionar página» marca solo las filas visibles. Al paginar se mantiene la selección y se muestra el total. Si se cambian los filtros con una selección activa, avisar antes de limpiarla. Nunca aplicar una escritura masiva a filas ocultas por defecto.
3. Elegir una operación y completar una sola vez los valores comunes. Revisar la grilla por unidad. No asignar automáticamente un mismo número de línea, equipo anterior o muleto a varias filas.
4. Mostrar cantidad de unidades únicas y problemas por fila. Una unidad encontrada por sus dos IMEI cuenta una sola vez. Señalar repetidos, desconocidos, incompatibilidades de estado y datos pendientes. Conservar lo ya ingresado.
5. **Propuesta para el MVP.** Si hay observaciones que impiden operar, corregirlas o quitar explícitamente las filas afectadas. Volver a mostrar la cantidad y confirmar solo el conjunto revisado. Si surge un conflicto al guardar, se revierte todo ese conjunto y se vuelve a revisión. Ninguna fila se descarta en silencio.
6. Mostrar el resultado y las referencias para abrir cada gestión. Una entrega con varios destinatarios genera entregas individuales relacionadas por la operación común. En SCRAP se mantiene una caja con varios detalles. El historial de cada IMEI sigue disponible por separado.

La selección múltiple se incorpora con cada módulo. Para el MVP se excluyen las modificaciones indiscriminadas del estado, los borrados masivos y los cambios colectivos de titularidad. Las acciones sobre varios equipos tienen las mismas validaciones y permisos que las individuales.

## 6. Guion de prueba con datos ficticios

**Preparación.** Lucía Demo, operadora con legajo 0007 y correo lucia@example.invalid, registra las acciones. Elena Prueba, legajo DEMO-01, línea 1100000001, plan Demo 10 GB. Equipo A de ARSA con IMEI 012345678901237 y secundario 012345678901245. Equipo B de ARSA apto para préstamo, IMEI 012345678901252. Ambos disponibles. Las fechas indican orden en un escenario simulado.

| Paso | Hecho | Responsable del equipo | Uso de la línea | Verificación |
|---|---|---|---|---|
| 1 · Día 1 | Elena usa teléfono personal | Ningún corporativo | Sin vínculo a equipo del inventario | Se consulta el número y el plan por legajo. |
| 2 · Día 2 | Entrega en mano de A por SD-DEMO-01 | Elena tiene A | A | Buscar por cualquiera de sus IMEI devuelve la misma entrega. |
| 3 · Día 3 | Se recibe A para reparación OT-DEMO-01 y se retira la línea | Elena mantiene A a cargo | Sin uso registrado en inventario | A figura en reparación y no está disponible. |
| 4 · Día 4 | Se presta B y se coloca la línea | Elena tiene A y B | B | La orden reúne ambas unidades. B figura prestado, fuera del stock disponible. |
| 5A · Día 5 | A vuelve reparado, la línea regresa a A y se devuelve B | Elena conserva A | A | El préstamo de B cierra y B queda en revisión. |
| 5B · Día 5 | Alternativa desde el paso 4. A irreparable y permanencia de B autorizada | Elena conserva B | B | A queda sin asignación. B conserva el tramo temporal cerrado y abre el permanente. |
| 6B · Día 6 | Se decide SCRAP de A y se despacha la caja DEMO-16 | Elena conserva B | B | Desde el IMEI de A se llega a la entrega, la reparación y la caja. |

**Criterio transversal.** Ejecutar 5A y 5B por separado desde la misma situación inicial del paso 4. En ambas ramas Elena sigue siendo titular del mismo número y plan. Repetir la entrega del paso 2 con otro operador debe dejar una única salida. Forzar una falla al guardar un movimiento debe conservar todos los datos previos.

### Ejercicio de prueba para el sector · Reconstruir el ciclo de vida

Después del paso 6B, partir de la pantalla Disponibles y buscar en el buscador general el IMEI secundario de A. El equipo debe encontrarse incluso después del despacho. Repetir con el IMEI principal y comprobar que se abre la misma ficha.

| Qué debería poder explicar el operador | Evidencia en la ficha de A |
|---|---|
| ¿Cuál es su situación actual? | SCRAP despachado, sin responsable ni línea vigentes. |
| ¿Quién lo recibió y con qué línea? | Entrega a Elena por SD-DEMO-01, con la línea 1100000001 en esa fecha. |
| ¿Qué pasó mientras se reparaba? | La orden OT-DEMO-01 muestra el original a cargo de Elena, el retiro de la línea y el enlace al muleto B. |
| ¿Cuándo terminó la responsabilidad de Elena por A? | Día 5, resolución de irreparabilidad y cierre de la asignación en la rama 5B. |
| ¿En qué caja salió? | Día 6, caja DEMO-16. Abrir la caja, localizar A y volver a su ficha. |

Al consultar B se ve su préstamo y posterior asignación permanente. El despacho de A no aparece como salida de B. Abrir las fichas y los documentos no genera nuevos movimientos.

### Ejercicio de prueba para el sector · Preparar una caja

Simular tres equipos destinados a descarte y uno que aún está prestado. Abrir la caja ficticia DEMO-17. Pegar cinco renglones con los tres equipos aptos, el prestado y el IMEI secundario de uno de los aptos.

| Paso | Resultado esperado |
|---|---|
| Revisar la selección | Cinco entradas, cuatro unidades distintas, tres aptas, un equipo prestado y una entrada repetida. La caja todavía está vacía. |
| Quitar las dos entradas observadas | El formulario mantiene las tres unidades aptas y habilita la confirmación para tres equipos. |
| Confirmar la incorporación | La caja queda abierta con tres detalles, sin fecha de despacho. No cambia el equipo prestado. |
| Despachar y abrir el comprobante | Una caja, una fecha y los tres equipos. Desde cada IMEI se encuentra el mismo despacho. Reimprimir no duplica movimientos. |

Durante la demostración observar si pudieron identificar la fila con conflicto, corregirla sin volver a cargar las demás y reconocer qué unidades quedaron guardadas.

## 7. Migración inicial y calidad de datos

La carga manual con datos ficticios permitirá probar las reglas antes del importador. El programa de migración será independiente. Invocará los casos de uso de Application para aplicar identidad, aptitud y vigencias con la misma protección de concurrencia que la API.

1. Leer las hojas en una zona de preparación. Conservar archivo, hoja, fila y valor original fuera de las pantallas operativas.
2. Normalizar espacios y formatos sin perder ceros ni reconstruir dígitos ausentes. Identificar números redondeados por Excel. Mantener fechas desconocidas y observaciones ambiguas para revisión.
3. Cruzar por ambos IMEI, por legajo y por número de línea según corresponda. Una coincidencia por nombre o modelo requiere revisión. Separar repetición de un hecho histórico de una fila duplicada.
4. Simular sin escribir en el inventario. Informar por hoja filas aptas, duplicadas, observadas y rechazadas con motivo. La suma debe coincidir con las filas de datos leídas.
5. Aplicar únicamente el lote autorizado cuando se solicite la migración. Conservar el vínculo entre origen y destino. Reprocesar el mismo lote debe producir cero altas y movimientos duplicados.
6. Conciliar unidades únicas, responsables vigentes, órdenes y contenido de cajas. Validar muestras por IMEI y registrar discrepancias antes de usar la información.

No asignar fechas estimadas a períodos obligatorios. Si solo se conoce la situación a la fecha de corte, diferenciarla de la fecha histórica real y validar su tratamiento antes de importar.

## 8. Decisiones para validar mostrando el prototipo

No es necesario hacer una entrevista previa para la primera demo. Mostrar el caso indicado y registrar el criterio del sector cuando cambie el comportamiento.

| ID | Qué mostrar | Decisión pendiente y tratamiento provisional |
|---|---|---|
| D01 | Fecha Claro | Fecha de entrega del equipo por Claro. Opcional y sin cálculos de garantía ni vencimiento. |
| D02 | Número sin empleado identificado | Para la demo admitir números sin titular y conservar plan y estado al desasignar. Confirmar esta práctica, el alta sin plan y la instalación en stock. Se admiten varias líneas por equipo. No inferir relaciones por el número escrito. |
| D03 | Aptitud y uso | Aplicar F01. Solo muleto, permanente o ambos. El uso sin definir solo se admite en revisión. Sin inferencias por color. |
| D04 | Original en reparación y B prestado | Validar responsabilidad durante la reparación, cierre por irreparable y autorización para dejar B permanente. Probar las alternativas del guion. |
| D05 | Envío con guía y sin acuse | El operador registra manualmente la recepción. La responsabilidad comienza en la fecha efectiva de recepción. Antes permanece en tránsito y fuera del stock disponible. |
| D06 | Muleto de Claro sin IMEI o sustituido durante la orden | Resolver identificación y cantidad de préstamos por gestión. No inventar IMEI ni reemplazar el historial anterior. |
| D07 | Vista previa de caja | Definir qué usuario figura, cuándo ocurre la baja y qué correcciones se permiten. Mantener separado el despacho. |
| D08 | Comprobantes y listados | Confirmar formatos, firmas y exportaciones. Preparar primero la vista previa de caja. |
| D09 | Anterior robado, extraviado o devuelto sin recambio | Resuelta en [E4.1](E4_1.md). Responsabilidad cerrada al registrar el incidente. Sin documentación adicional ni devolución ficticia. |
| D10 | Corrección de IMEI, cambio de fecha o carga histórica incompleta | Definir quién corrige, qué evidencia se guarda y cómo tratar fechas desconocidas. Preservar el dato inicial. |
| D11 | Menú de Administrador, Operador y Consulta | Confirmar roles, quién ve costos, imprime y despacha SCRAP y quién puede ver datos de empleados o la auditoría. |
| D12 | Acceso E0 | Ingreso con legajo y contraseña. Alta activa y restablecimiento por administrador. Sin comprobantes ni correo de acceso. |
| D13 | Auditoría y correcciones | Acordar alcance de consulta, conservación, recuperación desde respaldos y autorización de correcciones. |
| D14 | Inicio en Equipos y lista de pendientes | Validar si prefieren comenzar por pendientes, qué hechos los cierran y si existen plazos para avisos. |

**Egreso de empleados.** Una vez resueltas las líneas empresariales se permite la baja aun si hay equipos a devolver. Se mantiene la responsabilidad abierta y el pendiente. E4.1 permite traspasar a particulares líneas y equipos por separado o juntos, con fecha, SD y observación. La baja y el traspaso interno de una línea no acreditan salida del patrimonio.

**Condición de entrega a desarrollo.** Cada historia debe identificar su operación, reglas y pruebas. Una decisión abierta limita solo la variante afectada. Los escenarios de este documento son criterios para verificar en el futuro. La revisión documental no certifica software implementado.
