# Telefonía móvil · Historias para la primera versión

## Estado de E4.1 en el backend

La [guía de devoluciones, incidentes y traspasos](E4_1.md) incluye la matriz de acciones por rol para el cliente y ejemplos de Swagger. El bloque 5 y las devoluciones de HU47 comprenden recepción independiente, recambio, lotes y préstamos independientes. Las decisiones I1–I3 incorporan el traspaso definitivo de línea o equipo, por separado o juntos. Los préstamos asociados a órdenes, reparaciones y garantías corresponden a E4.2.

## Estado de E3 en el backend

La [guía de entregas](E3.md) cubre los bloques 3 y 4, las consultas de HU44 y las entregas de HU47. La API diferencia la salida en mano, el despacho y la recepción manual. En E3 se conserva la responsabilidad al dar de baja al empleado y se calculan los pendientes. Las devoluciones y los traspasos definitivos se resuelven en E4.1. La corrección de guía de PA21 espera D13. La navegación y el estado de pantalla corresponden a React.

## Estado de E2 en el backend

La [guía de empleados, líneas y planes](E2.md) cubre HU06–11 y los supuestos de la demo. PA04, PA35 y PA45 se verificaron por HTTP con MySQL aislado. La responsabilidad de equipos y la conservación de la entrega original en PA36 corresponden a E3.

## Estado de E1 en el backend

La [guía de inventario](E1.md) cubre HU01–05, HU43, HU46 y la consulta del historial inicial. HU44 incorpora búsqueda y filtros en la API. La navegación, el pegado de IMEI en pantalla y la prueba PA17 quedan para React. Los equipos propios sin IMEI se tratan con las líneas en E2.

## Estado de E0 en el backend

Se implementaron HU40, HU41, HU42, HU43 y HU45 para la API de desarrollo. La [guía de E0](E0.md) describe el alcance y la ejecución. Quedan para React el menú, las acciones visibles por rol y el comportamiento del navegador tras cerrar sesión. HU44 y las operaciones de inventario siguen fuera de E0.

La suite de E0 cubre el ingreso directo, permisos, auditoría, baja concurrente y restablecimiento administrativo. Ver [guía vigente](E0.md).

**Objetivo** · Registrar cada gestión una vez y reconstruir por IMEI qué pasó, cuándo y con quién. El sistema reemplazará los cuatro Excel operativos. SharePoint seguirá como registro oficial con su carga independiente.

[Análisis funcional](ANALISIS_FUNCIONAL.md) · [Arquitectura](ARQUITECTURA.md) · [Mapa SQL](modelo/Telefonia_relaciones_v2.pdf) · [Controllers y contratos](CONTROLADORES_API.md) · [Reglas de Application](REGLAS_APPLICATION.md)

## Orden de desarrollo

Cada etapa termina con una demostración verificable. Se conservan los identificadores HU del análisis inicial. Las siglas F, RF y D se consultan en el análisis funcional. Los nombres de los mensajes son propuestas para guiar la implementación.

| Etapa | Historias agrupadas | Resultado de la demostración |
|---|---|---|
| E0 · Preparación y acceso | HU40–43 y HU45 | Crear la base de la solución, validar proveedor de prueba, acceso y roles. Preparar auditoría. Registrar diferencias con v2. |
| E1 · Inventario | Bloque 1, consulta de alta del 4, HU43, HU44 y HU46 | Registrar una unidad sin empleado, encontrarla por ambos IMEI y ver un solo movimiento inicial. Revisar y confirmar altas por lote. |
| E2 · Personas y líneas | Bloque 2 | Consultar al empleado con su línea y plan sin inventariar su teléfono personal. |
| E3 · Entrega e historial | Bloques 3 y 4 | Completar en mano la primera demo. Probar reversión y doble entrega. Despacho y recepción manual según D05. |
| E4.1 · Devoluciones, incidentes y traspasos | Bloque 5, HU47 e I1–I3 | Resolver la asignación, preservar el historial y verificar los pendientes. |
| E4.2 · Reparación y garantía | Bloque 6 y HU48 | Probar las dos ramas del guion funcional, incluidas las fechas de préstamo. |
| E5 · SCRAP y documentación | Bloques 7 y 8 | Preparar una caja, previsualizar, despachar y recuperar el contenido desde el historial. |

El orden E0 a E5 permite entregar una función completa por vez. La importación real y la integración con SharePoint quedan fuera de esta secuencia.

### Alcance del primer desarrollo

E0 incorpora Acceso, Usuarios y Auditoría con datos ficticios. E1 inicia Modelos, Dispositivos e Historial. Para validar el primer recorrido de negocio alcanza con consultar modelos, registrar un equipo, listar disponibles, buscar por IMEI, abrir la ficha y consultar los movimientos. Luego se agrega el lote con revisión. Las operaciones de otras etapas quedan en el mapa para detectar dependencias, sin crear controllers vacíos.

### Primer pedido para copiar en Codex

> Leé AGENTS.md y la documentación de Telefonía. Implementá únicamente E0 y E1 con datos ficticios y una base MySQL aislada de pruebas. Antes de editar, inspeccioná la solución y el modelo v2. Indicá qué diferencias afectan el alta y cómo vas a proteger la unicidad cruzada de IMEI. Conservá las cuatro capas, CQRS mediante inyección nativa, repositorios específicos y Unit of Work. Domain solo contiene entidades con propiedades automáticas. Ubicá todas las reglas en Application según REGLAS_APPLICATION.md. Reutilizá la misma evaluación de disponibilidad e identidad en consultas, alta individual y lote donde corresponda. Aplicá solo las rutas necesarias de E0 y E1 del mapa de controllers. Probá los contratos y las proyecciones de Consulta. Usá las decisiones de demostración de F01 para diferenciar equipos aptos y en revisión. Mantené por separado las observaciones y el motivo de disponibilidad. Entregá el alta manual individual y por lote con pegado de IMEI y revisión por fila según F10, listado de disponibles, búsqueda por ambos IMEI e historial inicial de extremo a extremo, con API y React. Incluí acceso por legajo, correo en la cuenta, contraseña con hash seguro, roles, sesiones y auditoría de cambios según HU40 a HU45. Usá catálogos y cuentas ficticias, con alta activa y restablecimiento administrativo. Prepará el menú lateral de Aerotech limitado a las pantallas operativas de estas etapas y administración autorizada. Incluí pruebas de reglas y handlers de Application, persistencia, reversión y dos altas concurrentes. No ejecutes el SQL de referencia directamente, no uses datos reales, no implementes E2 a E5 ni publiques cambios. Al finalizar, informá cómo levantar la solución, pruebas ejecutadas, resultados y pendientes.

El primer pedido cubre acceso, auditoría, menú, alta, filtros y consulta inicial. Las correcciones históricas y la edición de notas ya registradas quedan pendientes de D10 y D13. Capturar y consultar la nota inicial forma parte de E1. Las pruebas de entrega simultánea pertenecen a E3 y no bloquean E1.

## Acceso y experiencia de uso · HU40 a HU45

Estas historias amplían las 39 referencias operativas originales. El rol y la distribución de permisos corresponden a la propuesta de la sección 2 del análisis. Validar D11 a D14 antes del uso real.

| Historia | Como usuario quiero… | Aceptación | Etapa |
|---|---|---|---|
| HU40 | Ingresar con legajo y contraseña y cerrar mi sesión. | Solo acceden cuentas activas. Se muestra nombre y rol. Al salir o vencer la sesión no se recupera información privada con el botón Atrás. | E0 |
| HU41 | Como administrador, gestionar cuentas por legajo, nombre, correo y rol. | Se rechazan duplicados, se puede desactivar sin borrar historia y siempre queda al menos un administrador activo. Crear un empleado no habilita una cuenta. | E0 |
| HU42 | Ver y ejecutar las acciones que tengo permitidas. | El menú y los botones se adaptan al perfil. La API controla cada petición y limita campos de respuesta. Un cambio de rol invalida permisos anteriores. | E0 y cada módulo |
| HU43 | Como administrador, consultar quién hizo una operación y qué cambió. | Buscar por período, operador, acción y referencia. Conservar cabecera y detalle. El acceso denegado es distinguible de un cambio confirmado. | E0 y E1 |
| HU44 | Encontrar el equipo y resolver el trámite desde la lista. | El menú indica la sección actual. Abrir la ficha y volver conserva la búsqueda. Los pendientes llevan a su trámite y desaparecen al resolverse. | E1 y E3–E5 |
| HU45 | Cambiar mi clave o solicitar al administrador que la restablezca. | El cambio propio exige la clave actual. Solo un administrador restablece la clave de otra cuenta. Se revocan las sesiones. | E0 |

**Casos de uso transversales.** F08 agrupa CrearUsuarioCommand, CambiarRolCommand, DesactivarUsuarioCommand y los flujos del proveedor de identidad. F09 utiliza ConsultarAuditoriaQuery y ConsultarEventosAccesoQuery. El registro de auditoría forma parte del comando que modifica el negocio. El frontend no envía una segunda solicitud para auditar. ConsultarPendientesQuery se incorpora cuando haya gestiones pendientes.

## Selección múltiple y carga por lote · F10 y RF15

El operador puede trabajar sobre varias unidades en una sola acción desde las pantallas existentes. Cada etapa agrega el comportamiento correspondiente. El primer pedido se limita al alta por lote y selección de equipos de E1.

| Historia | Operación | Criterio de aceptación | Etapa |
|---|---|---|---|
| HU46 | Cargar varias unidades del mismo modelo. | Pegar IMEI, revisar duplicados, completar los datos comunes y confirmar las unidades revisadas. Una ficha y un alta por unidad. | E1 |
| HU47 | Entregar varios equipos y registrar devoluciones en grupo. | Conservar destinatario, línea y resultado por unidad. Cada entrega o devolución queda identificada. Probar también destinatarios distintos. | E3 entregas y E4.1 devoluciones |
| HU48 | Iniciar varias gestiones de reparación. | Cada equipo tiene su orden y falla. Los gastos y préstamos se mantienen separados. | E4 |
| HU49 | Incorporar varias unidades a una caja. | Revisar aptitud e IMEI repetidos. Se confirma el contenido antes de despacharlo. El comprobante coincide con el detalle final. | E5 |
| HU50 | Imprimir una selección o todo el listado filtrado. | Se distingue el alcance y se muestra el total. La impresión de la caja despachada contiene todas sus unidades. | E5 |

## Qué pidió el sector y qué proponemos

| Origen | Necesidad identificada | Propuesta para probar |
|---|---|---|
| Correo del sector | Gestionar móviles tradicionales, rugerizados y módems. | Un inventario con filtro por grupo y modelo. |
| Correo del sector | Identificar nuevos, muletos y reacondicionados. | Mantener los tres filtros. Separar la condición del equipo, la aptitud para préstamo y la asignación efectiva. |
| Correo del sector | Un empleado puede pasar de teléfono propio a corporativo. | Registrar primero al titular de la línea. Al entregar el equipo de la empresa, conservar el número y el plan. |
| Correo del sector | Incorporar en el futuro datos de compra de equipos nuevos. | Dejar el pedido registrado para una segunda etapa. Poder dar de alta sin datos de compra. |
| Cuatro Excel operativos | Gestionar stock, entregas, reparaciones y SCRAP. | Mantener las cuatro vistas y completar automáticamente lo que ya se conoce. |
| Ejemplos de SharePoint | Se observan cambios de plan, responsable y equipo. | Conservar los períodos por separado. Cargar a mano en el MVP y evaluar más adelante la integración. |

Las historias son una propuesta de desarrollo. Los bloques operativos conservan las 39 referencias iniciales. HU40 a HU50 se detallan por separado. Cada bloque reúne las acciones que se prueban juntas. Las casillas son criterios de aceptación pendientes de verificar en el desarrollo definitivo.

## Primera demostración · De un número con equipo propio a una entrega corporativa

### 1. Registrar y encontrar un equipo · HU01, HU02, HU03, HU04, HU05

Como operador quiero registrar una unidad y encontrarla por IMEI para saber si puedo entregarla.

- [ ] Puedo cargar dos unidades del mismo modelo y distinguirlas por IMEI. El sistema rechaza un IMEI ya usado como principal o secundario.
- [ ] La ficha conserva número interno, modelo, propietario, Fecha Claro si se conoce, condición, restricciones y observaciones. El modelo aporta marca y grupo.
- [ ] Puedo dar de alta un equipo sin empleado ni línea. El alta aparece en su historial.
- [ ] Puedo filtrar por propietario, grupo, modelo, condición y uso. Una corrección queda registrada sin borrar el valor anterior.
- [ ] Se puede abrir la ficha de una unidad sin observaciones. El usuario ve la sección igualmente. Se distingue la nota general del motivo vigente de disponibilidad.
- [ ] Una unidad en revisión se encuentra por IMEI en todo el inventario y queda fuera de disponibles. El permiso «Solo muleto» admite préstamo una vez habilitada.
- [ ] Una modificación de una nota no altera la fecha del último movimiento. Cuando se habiliten correcciones, quedan registrados autor, momento, motivo y valores anterior y nuevo.

### 2. Asignar una línea a un empleado · HU06, HU07, HU08, HU09, HU10, HU11

Como operador quiero administrar el número de un empleado aunque hoy use su propio teléfono.

- [x] Puedo identificar al empleado por legajo y registrar una línea corporativa sin ingresar el IMEI de su teléfono personal.
- [x] Puedo desactivar al empleado solo cuando ya no tenga líneas asignadas. Conservo su ficha, legajo e historial y no modifico cuentas de acceso ni registro devoluciones implícitas.
- [x] El plan corresponde a la línea. Cambiar el plan conserva el anterior con su vigencia y mantiene al responsable.
- [x] Al cambiar de responsable se cierra la asignación anterior. Un empleado puede tener varias líneas.
- [x] Agregar B no cierra la asignación de A. Al desasignar A se puede retirar o reemplazar por B si está habilitada para el mismo empleado. D02 deja pendiente el tratamiento comercial del número sin titular. La conservación de la entrega original se verifica en E3.

### 3. Entregar y asignar en una sola acción · HU12, HU13, HU18, HU20

Como operador quiero elegir el equipo disponible, el empleado y su línea para registrar la salida sin volver a cargar la asignación.

- [x] El sistema muestra las líneas vigentes del empleado. Si tiene varias, el operador elige la correspondiente.
- [x] Se registran SD opcional y repetible, fecha, modalidad, observaciones y, según corresponda, receptor o guía. Se conservan las condiciones de stock y física al salir. Se admite cero o una línea activa por entrega. Las demás se gestionan de manera independiente.
- [x] En una entrega en mano se generan juntos la entrega, la asignación temporal o permanente, el vínculo con la línea si corresponde y el movimiento. El dispositivo deja de estar disponible.
- [x] Si dos operadores intentan entregar el mismo dispositivo, solo una entrega se confirma. Si falla la operación, no queda una asignación parcial.
- [x] Para correo interno y Jet Paq, distinguir fecha de despacho de recepción. La responsabilidad del destinatario empieza al recibir.
- [ ] Antes de confirmar, veo el uso permitido y las observaciones completas de cada unidad incluso si ingresé por un acceso directo. Si son varias entregas, puedo indicar notas distintas por fila.

### 4. Comprobar la trazabilidad · HU15, HU16, HU17, HU36

Como operador quiero buscar un equipo por cualquiera de sus IMEI y reconstruir su ciclo de vida completo desde una sola ficha.

- [x] El buscador general encuentra el equipo aunque ya no esté disponible. La cabecera muestra la situación actual y la cronología conserva las asignaciones y líneas de cada período conocido.
- [ ] Desde el resultado de una operación por lote puedo abrir el historial individual. Desde cada movimiento puedo consultar la gestión de origen según permisos y volver al mismo equipo.
- [ ] Si hay original y muleto en una reparación, puedo pasar de una ficha a la otra sin mezclar sus movimientos.

- [x] Al buscar el IMEI veo el alta y la entrega en orden cronológico, con fecha, responsable y referencia a la SD.
- [x] Puedo llegar a la misma gestión desde empleado, número de línea y SD. Al incorporar reparaciones también se busca por orden.
- [x] Si el equipo se devuelve, la entrega conserva el usuario y la condición de aquel momento. El último responsable surge del historial.

**Prueba de la primera demostración.** Elena tiene una línea con plan de 10 GB y usa un teléfono propio. Se le entrega un equipo corporativo por una SD ficticia. Buscar el IMEI debe mostrar la entrega y buscar el número debe devolver a Elena con el mismo plan. Intentar entregar ese IMEI por segunda vez debe fallar.

## Segunda demostración · Recambios y reparaciones

### 5. Resolver el equipo anterior · HU14, HU19, HU21, HU22, HU23

Como operador quiero entregar un reemplazo y seguir el equipo anterior hasta conocer su destino.

- [x] Una misma SD permite consultar ambos IMEI. Si se desconoce el resultado, el anterior queda pendiente hasta registrar su devolución, robo o extravío.
- [x] La devolución conserva fecha, motivo y destino. El equipo vuelve al stock únicamente cuando corresponde. Robo o extravío no generan una fecha de devolución ficticia.
- [x] Un equipo recuperado para préstamos se puede consultar como muleto incluso cuando está prestado. Solo se ofrece para entregar si está disponible.

### 6. Reparar sin perder de vista el préstamo · HU24, HU25, HU26, HU27, HU28, HU29, HU30

Como operador quiero consultar desde la misma orden el equipo original y el muleto.

- [ ] La orden conserva falla, permiso, retiro, período de uso informado, modalidad de reparación, costo sin impuestos, cobro en factura, CECO, observaciones e informe técnico. Se distingue el origen del muleto de la cobertura de la reparación.
- [ ] Si la línea pasa al muleto, el original puede seguir asignado al empleado sin línea instalada. El número sigue asignado al empleado y el plan se mantiene en la línea.
- [ ] Se pueden registrar en fechas diferentes el retiro del original, el fin del préstamo y la devolución a Claro.
- [ ] En la variante propuesta de D04, si el original es irreparable se cierra su asignación y se define su destino. Cuando esté autorizado, el préstamo de un equipo apto se cierra antes de abrir una asignación permanente.

## Tercera demostración · SCRAP y documentos

### 7. Preparar y despachar una caja · HU31, HU32, HU33, HU35

Como operador quiero saber en qué caja quedó cada equipo y si ya se despachó.

- [ ] Registro motivo de descarte, número de caja, orden e IMEI. Un dispositivo no puede estar en dos cajas abiertas ni ofrecerse para entrega.
- [ ] Puedo corregir el contenido antes del despacho. Si retiro un equipo, queda pendiente de definir su destino sin borrar el movimiento de ingreso.
- [ ] Al despachar se registra una fecha para la caja. Cada IMEI permite consultar esa salida y se conserva el listado enviado.

### 8. Revisar documentos con el sector · HU34, HU37, HU38, HU39

Como operador quiero obtener la documentación de la gestión sin transcribir los datos.

- [ ] Presentar primero una vista previa del listado de caja con orden, marca, modelo, IMEI, usuario si corresponde y observación.
- [ ] Validar con el sector qué comprobantes de entrega, reparación e historial necesitan imprimir, qué firmas llevan y si requieren exportación a Excel. Desarrollar los formatos acordados.

## Trazabilidad entre historias y casos de uso

Cada Command o Query se resuelve con un handler propio en Application. Los casos complementarios se agregan cuando lo necesita la historia. La siguiente tabla mapea cada bloque a sus mensajes principales.

| Bloque y flujo | Commands | Queries | Reglas y dudas a revisar |
|---|---|---|---|
| 1 · F01 | RegistrarDispositivoCommand, HabilitarDispositivoCommand, ActualizarObservacionesCommand, CorregirDispositivoCommand | ListarDisponiblesQuery, ObtenerDispositivoPorImeiQuery, ConsultarDispositivoQuery | RF01–03, RF07–09. D01, D03, D10. |
| 2 · F02 | RegistrarEmpleadoCommand, DesactivarEmpleadoCommand, RegistrarLineaCommand, AsignarLineaCommand, DesasignarLineaCommand, CambiarUsoLineaCommand, CambiarPlanCommand | ConsultarLineasEmpleadoQuery, ConsultarHistorialLineaQuery | RF04–06. D02. |
| 3 · F03 | RegistrarEntregaCommand, RegistrarDespachoCommand, RegistrarRecepcionCommand | ConsultarEntregaQuery, ListarEntregasQuery | RF03–08. D02, D05. |
| 4 · F07 | Ninguno | ConsultarHistorialQuery, BuscarGestionesQuery | RF07, RF09–10. D10. |
| 5 · F04 | RegistrarDevolucionCommand, RegistrarDevolucionesCommand, RegistrarIncidenteCommand, RegistrarRecuperacionCommand, RegistrarTraspasoCommand | ListarDevolucionesPendientesQuery | RF03, RF05–09. D09. |
| 6 · F05 | IniciarReparacionCommand, ActualizarGestionReparacionCommand, RegistrarPrestamoCommand, ResolverReparacionCommand, CerrarPrestamoCommand | ConsultarReparacionQuery, ListarReparacionesQuery | RF03–08. D01, D04, D06. |
| 7 · F06 | DerivarAScrapCommand, CrearCajaCommand, AgregarEquiposACajaCommand, RetirarEquipoDeCajaCommand, DespacharCajaCommand | ListarCajasQuery, ConsultarCajaQuery | RF03, RF07–10. D07. |
| 8 · F07 | Ninguno para previsualizar o reimprimir | ObtenerListadoCajaQuery | RF10. D07, D08. |

### Pruebas de aceptación prioritarias

Usar los datos de la sección 6 del análisis funcional. Ejecutar cada caso desde su precondición, sin depender del orden de ejecución de las pruebas.

| Prueba | Dado | Cuando | Entonces |
|---|---|---|---|
| PA01 · E1 | A aún no existe | Se registra A y se busca por ambos IMEI | Mismo ID, un alta, ceros iniciales conservados y stock visible. |
| PA02 · E1 | Dos sesiones independientes | Una intenta guardar como secundario el IMEI principal que da de alta la otra | Solo una confirma. No queda una segunda unidad ni un movimiento huérfano. |
| PA03 · E1 | Alta con datos válidos | Falla el movimiento inicial al escribir | Un contexto nuevo no encuentra la unidad ni el movimiento. |
| PA04 · E2 | Elena tiene una línea y teléfono personal | Se cambia el plan | Mismo titular, plan anterior cerrado, nuevo vigente y ninguna unidad corporativa creada. |
| PA05 · E3 | A disponible y dos operadores | Ambos entregan A al mismo tiempo | Una entrega, una asignación vigente, un movimiento de entrega y un conflicto. |
| PA06 · E3 | A disponible y línea vigente | Falla la escritura del movimiento de entrega | A sigue disponible. No hay entrega, asignación ni uso nuevos. La titularidad y el plan no cambian. |
| PA07 · E4 | A se repara y B está prestado | Se ejecuta la rama 5A | La línea vuelve a A. B queda en revisión tras la devolución. |
| PA08 · E4 | Mismo punto inicial que PA07 | Se ejecuta la rama 5B autorizada | B pasa de temporal a permanente sin alterar el plan. A deja de estar asignado. |
| PA09 · E4 | Se entrega un reemplazo | El anterior sigue pendiente o se informa extravío | No se inventa una devolución. Ambos equipos se encuentran por la SD. |
| PA10 · E5 | Caja abierta con dos unidades ficticias de descarte | Falla el movimiento de una de ellas | La caja sigue abierta y ninguna figura despachada. |
| PA11 · E5 | Caja despachada | Se reimprime y se intenta modificar el contenido | Mismo listado, sin movimientos extra y modificación rechazada. |
| PA12 · E0 | Hay un legajo o correo registrado | Se intenta duplicarlo con otra capitalización o espacios laterales | Se rechaza el duplicado normalizado. El legajo conserva sus ceros. |
| PA13 · E0 | Un administrador cambia el rol de una cuenta activa o la desactiva | Se intenta seguir usando la sesión anterior | La API rechaza la sesión. Al reingresar se aplican los permisos vigentes o se deniega la cuenta inactiva. |
| PA14 · E1 | Una cuenta de Consulta tiene sesión | Intenta registrar un equipo mediante la API | Respuesta 403, sin alta ni movimiento, con evento de acceso denegado. |
| PA15 · E1 | Se confirma un alta válida | Falla la auditoría obligatoria | Se revierten alta, movimiento y auditoría de éxito. |
| PA16 · E0 | Una cuenta tiene una sesión | El administrador restablece su clave | La sesión y clave anteriores fallan. La nueva clave permite el ingreso. Sin secretos en respuestas o auditoría. |
| PA17 · E1 | Se filtró el inventario por un IMEI | Se abre la ficha y se vuelve, también con pantalla angosta | La lista mantiene el filtro y la sección activa. El menú se puede usar con teclado. |
| PA18 · E3 | Lucía registra la entrega a Elena | Se consulta el historial y la auditoría con el perfil autorizado | Elena figura como responsable y Lucía como operadora. La cuenta desactivada de Lucía conserva su autoría. |
| PA19 · E4 | Hay un préstamo abierto visible en Pendientes | Se registra su cierre | La fila y el contador se actualizan y la gestión se conserva en el historial. |
| PA20 · E0 | Hay dos administradores activos | Se intenta desactivar a ambos simultáneamente | Se mantiene al menos un administrador activo. |
| PA21 · E3 | Se registra una corrección autorizada de guía con motivo | Un administrador consulta la referencia | Se ve autor, momento, valor anterior y nuevo. El perfil Consulta no accede a la auditoría. |

### Pruebas adicionales de operaciones por lote

| Prueba | Escenario | Resultado esperado |
|---|---|---|
| PA22 · E1 | Alta con dos filas que comparten un IMEI en posiciones distintas. | Se identifican las filas sin escribir. Al corregir y confirmar se registra una unidad por fila. |
| PA23 · E3 | Dos equipos para destinatarios distintos. Otro operador toma uno antes de la confirmación. | Cero entregas de ese lote. Se muestra el conflicto sin perder el resto del formulario. |
| PA24 · E3 | Reintento de una confirmación ya completada. | Mismas referencias, sin duplicar entregas, movimientos ni auditorías de éxito. |
| PA25 · E4 | Iniciar dos reparaciones con diferentes fallas y órdenes. | Cada unidad conserva su gestión. No se copian costos ni préstamos entre ellas. |
| PA26 · E5 | Ejercicio de la caja DEMO-17 del análisis. | Se identifican el prestado y la entrada repetida. El comprobante final incluye las tres unidades aptas confirmadas. |
| PA27 · E5 | Hay 35 resultados filtrados en dos páginas y se seleccionan tres. | El reporte de selección muestra tres y el filtrado muestra 35 independientemente de la página visible. |
| PA28 · E4 | Se devuelven dos equipos y uno ya fue recibido por otra persona. | Se identifica la incompatibilidad sin duplicar el movimiento. Solo se guarda el conjunto revisado y confirmado de nuevo. |
| PA29 · E5 | Completar la rama 6B y buscar ambos IMEI del original desde Disponibles. | Misma ficha, entrega, reparación y despacho. El muleto conserva su historia separada. |
| PA30 · E5 | Consultar una unidad despachada junto con otras dos en DEMO-17. | Un solo despacho de esa unidad en su ciclo de vida. Desde allí se abre el detalle completo de tres equipos y se puede volver sin alterar la historia. |

### Pruebas de aceptación del análisis y los contratos

| Prueba | Escenario y ruta de entrada | Resultado esperado |
|---|---|---|
| PA31 · E1 | Abrir la ficha por ambos IMEI, con y sin observaciones, con perfiles de Operador y Consulta. | Mismo ID, datos visibles permitidos, espacio para la nota y acceso al historial en todos los estados. Consultar no agrega movimientos. |
| PA32 · E1 | Registrar un equipo para préstamo pendiente de evaluación y buscarlo. | Aparece en inventario completo. Tras habilitar, aparece para préstamo y sigue fuera de las entregas permanentes. |
| PA33 · E1 | Registrar por lote dos equipos con notas distintas. | Cada ficha muestra solo su propia observación. La nota general y el motivo de disponibilidad pueden coexistir. |
| PA34 · E1 | Editar la observación general de una ficha. Dos operadores parten de la misma versión. | El segundo recibe 409. La primera modificación conserva antes, después, motivo, instante y autor. No se genera un movimiento físico. Las correcciones históricas siguen diferidas. |
| PA35 · E2 | Desasignar A sin equipo instalado. | Cierra únicamente la titularidad de A. En la demo conserva el plan. Sin movimientos de equipo ni baja de servicio implícita. |
| PA36 · E3 | Mantener el teléfono y sustituir A por B del mismo empleado. Repetir desde la situación inicial con B de otra persona. | Éxito íntegro en el primer caso. Conflicto sin cambios en el segundo. El historial de entrega sigue mostrando A. |
| PA37 · E3 | Abrir entrega desde la fila y desde el lote para un equipo solo apto para préstamo. | Advertencia visible y rechazo de modalidad permanente también en API. |
| PA38 · E4 | Entregar, devolver y volver a entregar tras habilitar, con distintas notas en cada paso. | Cada período conserva su motivo. Se preservan observación general, notas por SD y condición en cada salida. |
| PA39 · E4 | Abrir orden sin retirar línea, registrar período informado, agregar una nota y resolver antes de la devolución del muleto. | El ingreso no cierra el uso por inferencia. Se distinguen falla, nota e informe. Si se prestó un muleto, el préstamo sigue abierto hasta el cierre real. |
| PA40 · E5 | Cerrar caja con dos notas distintas y usuario desconocido. Reimprimir tras cambiar datos corrientes. | El documento reproduce lo despachado sin sustituir el usuario por el último responsable ni alterar las notas de detalle. |
| PA41 · Cada etapa | Inspeccionar rutas, política y tipo de mensaje de cada acción implementada. | Par método y ruta único, un handler por acción y sin llamada a otro controller. El cliente no puede imponer autor ni estado. |
| PA42 · Cada etapa | Cada escritura operativa se reintenta con la clave original y luego con contenido distinto. | La repetición idéntica conserva la respuesta sin nuevas escrituras. El cambio de contenido se rechaza con 409. |

Estas pruebas son criterios propuestos. La [revisión del prototipo](Telefonia_revision_funcional.md) distingue lo observado en la demo de la evidencia pendiente para la API.

### Pruebas de separación de capas y transiciones

| Prueba | Escenario | Resultado esperado |
|---|---|---|
| PA43 · E0–E5 | Inspeccionar las entidades y sus proyectos. | Solo propiedades automáticas en Domain. Los métodos de negocio, setters con lógica, atributos de validación y getters calculados quedan fuera. Sin referencia de Domain a otros proyectos. |
| PA44 · E1 y E3 | Evaluar RN03 con una unidad en reparación desde lista, ficha, comando individual y lote, con los mismos datos. | Se excluye de disponibles, no ofrece entrega y ambas escrituras la rechazan. El handler no pide confirmar cambios ante el rechazo. |
| PA45 · E2 | Aplicar RN09 y RN10 cambiando el plan exactamente en el instante T. | Antes de T se consulta el anterior. En T solo está vigente el nuevo. Se conservan titular y equipo sin movimientos operativos artificiales. |
| PA46 · E4 | Ejecutar RN12 y RN13 trasladando la línea al reemplazo antes de recibir el anterior. | Al recibirlo solo se cierra la responsabilidad del anterior. La línea permanece instalada en el reemplazo y la primera entrega conserva su número original. |
| PA47 · E4 | Probar RN19 con un diagnóstico reparado y retorno físico posterior. | Antes del retorno el original sigue fuera del stock. Registrar la resolución por sí sola no cierra el préstamo ni reinstala una línea. |
| PA48 · E4 | Probar RN20 y RN21 con B solo apto para préstamo. Repetir con B habilitado para ambos usos y autorización confirmada. | En el primer caso sigue temporal. En el segundo se cierra la temporal y se abre la permanente en el mismo instante. Mantener el uso de línea sin corte si continúa en B. |
| PA49 · E5 | Intentar incorporar el mismo IMEI a dos cajas distintas simultáneamente y probar retiro antes de despachar. | Un único detalle vigente. El retiro conserva el ingreso histórico y deja la unidad pendiente de SCRAP, fuera de disponibles. |
| PA50 · Migración futura | Ejecutar con datos ficticios el mismo IMEI duplicado por alta individual, lote y adaptador de migración. | RN01 rechaza la duplicación en todas las entradas. La herramienta identifica la fila y conserva el valor recibido para revisión. |

Estas pruebas complementan PA01–PA42. Los escenarios de migración y las variantes sujetas a D01–D14 se ejecutan al habilitar la función correspondiente. La instalación de una nueva dependencia o el desarrollo anticipado del importador quedan fuera de esta revisión.

### Lista de verificación para cerrar cada historia

- [ ] Se verifican los accesos permitidos y denegados desde la API, la visibilidad del menú, los campos permitidos por perfil y la auditoría sin secretos.
- [ ] La API obtiene la identidad del operador y delega en el handler del Command o Query. React no coordina escrituras separadas para confirmar la misma operación.
- [ ] Domain solo contiene propiedades de las entidades. Application concentra todas las reglas, transiciones, acciones permitidas y coordinación entre entidades. Ambos proyectos compilan sin referencias a EF Core ni a Infrastructure.
- [ ] Los repositorios específicos y la unidad de trabajo de Infrastructure comparten el mismo contexto por operación. Los repositorios no confirman escrituras individuales.
- [ ] Las reglas y el caso de uso tienen pruebas aisladas. Las escrituras relevantes tienen pruebas de integración con MySQL, incluyendo un rechazo y una falla parcial simulada.
- [ ] Cuando existen recursos exclusivos se prueba concurrencia real. En una carrera por entregar el mismo dispositivo queda una sola entrega confirmada.
- [ ] En las operaciones que cambian estado se comprueba qué pasó con el recurso, quién recibió el equipo y qué operador registró la acción. Las consultas e impresiones no alteran el estado.
- [ ] Se identifica cada regla RN aplicable y se documentan los resultados, los supuestos pendientes y la evidencia de cada prueba aplicable. Los mensajes y sus handlers se crean a medida que la historia los requiere.

## Límites de la planificación

Las decisiones D01 a D14 y los criterios de migración se mantienen en el [análisis funcional](ANALISIS_FUNCIONAL.md). No duplicar su definición en cada historia. Una decisión pendiente bloquea solo su variante. Registrar al cierre de cada etapa los casos verificados y los aún abiertos.
