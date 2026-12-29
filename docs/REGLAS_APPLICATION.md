# Telefonía · Reglas de negocio en Application

**Diseño del MVP · 22 de diciembre de 2026**  
[Análisis funcional](ANALISIS_FUNCIONAL.md) · [Arquitectura](ARQUITECTURA.md) · [Controllers](CONTROLADORES_API.md) · [Pruebas de aceptación](Telefonia_Historias_MVP.md)

**Decisión del proyecto.** Domain solo contiene entidades con propiedades. Application interpreta esas propiedades, decide qué operación está permitida y determina los cambios. Las decisiones D01 a D14 siguen abiertas donde se indican. La pantalla de demostración sirve como referencia visual.

## 1. Ejemplo para revisar con el sector

Elena tiene el equipo A y la línea L. Durante una reparación recibe B como muleto. La tabla muestra los hechos que deben poder reconstruirse por separado. Elena sigue siendo titular de L y el plan de la línea permanece vigente durante todo el ejemplo.

| Hecho registrado | Equipo A | Equipo B | Línea L en inventario |
|---|---|---|---|
| Entrega permanente de A | Asignado a Elena | Disponible | Instalada en A |
| Recepción de A para reparar y retiro informado de L | En reparación, sigue a cargo de Elena | Disponible | Sin instalar |
| Préstamo de B e instalación | En reparación, sigue a cargo de Elena | Asignación temporal a Elena | Instalada en B |
| A reparado, aún sin entregar | Pendiente de retorno, fuera del stock | Sigue prestado | Sigue en B |
| Rama 1. A vuelve, se traslada L y Elena devuelve B | Asignado a Elena | En revisión, sin responsable | Instalada en A |
| Rama 2. Desde el préstamo, A es irreparable y se autoriza dejar B | En revisión de destino, sin responsable | Asignación permanente a Elena si es apto | Sigue en B, sin corte artificial |

Las ramas se prueban por separado. D04 debe confirmar el tratamiento de la responsabilidad y la autorización de la permanencia. La entrega del muleto, el diagnóstico y el retorno real pueden suceder en fechas distintas.

## 2. Qué se guarda y qué se calcula

| Concepto | Fuente de la decisión | Cómo lo muestra Application |
|---|---|---|
| Estado operativo | Estado de la unidad y movimientos confirmados. | Disponible, en revisión, asignado, en reparación, pendiente de SCRAP, en caja o despachado. Las excepciones se detallan más abajo. |
| Modalidad | Período vigente de AsignacionDispositivo. | Temporal o permanente. Para una unidad asignada temporalmente mostrar «Prestado». En reparación prevalece la situación operativa y se indica el responsable aparte. |
| Uso permitido | Restricción actual del equipo. | Permanente, solo muleto o ambos. Que admita préstamo no demuestra que esté prestado. |
| Condición | Condición de stock de la unidad y condición capturada al salir. | La primera entrega puede decir «Nuevo» aunque un reingreso posterior sea usado. Evaluar al recibirlo, sin recalcular salidas anteriores. |
| Motivo y observaciones | Nota general, movimiento de ingreso, entrega, orden o detalle de caja. | Mostrar cada texto con su origen. Preservar las advertencias antes de confirmar una salida. |
| Responsable y usuario del sistema | Vigencia del equipo e identidad que ejecutó la acción. | El empleado responde por el equipo. El operador queda registrado en la auditoría. |
| Línea, plan y uso | AsignacionLinea, LineaPlan y UsoLineaEquipo. | Resolver los tres períodos para la fecha consultada. Un equipo sin línea puede seguir asignado. |
| Pendientes | Recambio sin resultado, gestión sin retorno, préstamo abierto o caja sin despacho. | Calcular el contador y la bandeja con los mismos criterios y permisos. |

**Criterio de demo.** «Prestado» deriva de la modalidad temporal. «Pendiente de devolución» deriva del recambio abierto. «Reparado, pendiente de retorno» deriva de la resolución y del retorno faltante. Excluir estos casos del listado entregable. No agregar columnas duplicadas para los rótulos. Robo, extravío, envío pendiente y devolución al proveedor requieren una representación que impida volver al stock por error. D05 y D09 están resueltas. La devolución a proveedor sigue sujeta a D06.

## 3. Cómo se toma una decisión

```mermaid
flowchart TD
    C[Command handler de Application] --> F[Cargar hechos vigentes]
    F --> R[Evaluar reglas de Application]
    R --> P{¿Se permite?}
    P -->|No| X[Devolver motivos sin cambios]
    P -->|Sí| M[Aplicar cambios a las propiedades]
    M --> A[Preparar movimientos y auditoría]
    A --> U[Confirmar unidad de trabajo]
    U -->|Conflicto| V[Revertir el conjunto]
    U -->|Éxito| S[Devolver referencias]
```

**Una regla por criterio reutilizable.** Si el criterio solo se usa en una acción, puede quedar en su handler. Si se repite, extraer una función en Application. Los nombres siguientes son orientativos. Evitar un motor genérico de estados y una clase por fila de tabla.

| Criterio compartido | Datos que recibe | Dónde se reutiliza |
|---|---|---|
| ReglasIdentificacion | Ambos IMEI como texto, coincidencias de inventario y filas del lote. | Alta, corrección, importación y búsqueda exacta. |
| ReglasDisponibilidad | Estado, aptitud, uso solicitado, responsable, orden y salidas incompatibles. | Listado, ficha, entrega, préstamo y revisión de lote. |
| ReglasVigencia | Titularidad, asignaciones, usos, plan e instante efectivo. | Recambio, desasignación, reparación, traslado y devolución. |
| ReglasReparacion | Original, orden, diagnóstico, fechas y préstamo vigente. | Inicio, préstamo, resolución y cierres por separado. |
| ReglasScrap | Motivo, situación de la unidad, detalle y versión de caja. | Preparación, revisión, retiro y despacho. |
| ReglasAcceso | Cuenta activa, permisos y alcance autorizado. | Comandos, consultas, reportes y datos visibles por perfil. |

Los criterios devuelven una decisión y, si hay rechazo, su causa. El handler aplica esa decisión una sola vez. La validación previa sirve al operador, pero la confirmación vuelve a leer el estado vigente y comprueba los recursos dentro del mecanismo de concurrencia. Una consulta calcula y proyecta sin guardar cambios de negocio.

## 4. Transiciones y efectos de las operaciones

Cada fila corresponde a una acción autorizada. Cuando falla una condición se rechaza la acción completa. La identidad del dispositivo permanece estable. La fecha efectiva del hecho y la hora de registro del operador se conservan por separado. Si una variante no está resuelta, se conserva la duda en su decisión D en lugar de asignarle un comportamiento por omisión.

### F01 y F07 · Inventario y ficha

| Regla | Situación y operación | Resultado y rechazo |
|---|---|---|
| RN01 | Alta con modelo conocido, propietario y uno o dos IMEI de 15 dígitos. | Conservar ceros. Rechazar valores iguales, duplicados en otra posición, en otra ficha o dentro del lote. Una unidad, un alta y una ficha. |
| RN02 | Alta evaluada o unidad en revisión. | Apta para el uso confirmado pasa a Disponible. Aptitud dudosa queda En revisión. Solo en revisión se admite uso sin definir. No asumir «Ambos». Ver D03. |
| RN03 | Se consulta si admite entrega o préstamo. | Exigir disponibilidad real, aptitud, uso compatible y ausencia de una relación incompatible. Dar la misma respuesta en la ficha, la lista filtrada y la confirmación para los mismos hechos. Mostrar observaciones completas. |
| RN04 | Se edita una nota o corrige un dato. | Identificar campo, autor, momento, motivo y valores anterior y nuevo. Rechazar versión obsoleta. Una nota no cambia estado ni aptitud. Corrección histórica sujeta a D10 y D13. |
| RN05 | Búsqueda por IMEI o referencia histórica. | Resolver ambos IMEI al mismo ID sin filtrar por disponibilidad. Abrir la operación por su ID. Una SD compartida no identifica por sí sola una entrega. |

### F02 · Empleados y líneas

Implementación del [backend E2](E2.md) en `Rules/Lineas/Fichas.cs` y `Vigencias.cs`. Los handlers de Empleados verifican el legajo y las asignaciones antes de la baja. Los de Lineas verifican fechas, titular anterior, retiros y reemplazos. El historial de la ficha identifica los números que tuvo el empleado, incluso tras la baja. Los períodos abiertos o con cierre futuro se controlan al desactivar para evitar titularidades pendientes sobre un empleado inactivo. Las pruebas se encuentran en `LineasTests.cs` de Application e Integration.

| Regla | Situación y operación | Resultado y rechazo |
|---|---|---|
| RN06 | Empleado identificado por legajo textual. | Admitir línea sin equipo corporativo, incluido el uso de equipo propio. Registrar empleado no crea cuenta ni activo personal. Un dato incompleto no prueba que use teléfono propio. Impedir la baja lógica con titularidad vigente. Revalidar el estado del empleado al asignar o transferir una línea. Conservar las relaciones históricas. |
| RN07 | Agregar un número o transferirlo. | Agregar B deja A intacta. Una transferencia explícita cierra la titularidad anterior y resuelve el uso físico previo. Rechazar períodos incompatibles. |
| RN08 | Retirar una línea, desasignarla o cambiarla. | Retirar cierra el uso físico. Desasignar cierra la titularidad y resuelve cualquier uso vigente. El reemplazo debe estar habilitado para el mismo empleado y libre de conflicto. Si falla, conservar A. El equipo mantiene su responsable. |
| RN09 | Cambio de plan, titularidad o uso. | El plan pertenece al número. Cambiarlo cierra el período anterior y abre el siguiente sin cambiar al empleado. En la demo desasignar conserva el plan. «Sin titular» no significa «disponible para contratar» ni «dada de baja». D02. |
| RN10 | Cambio con fecha efectiva T. | Usar períodos con inicio incluido y fin excluido. Si uno termina en T y otro comienza en T, solo el nuevo está vigente en T. Validar todo el intervalo afectado. Un equipo puede usar varias líneas simultáneamente. Para la demo una línea se usa en un equipo a la vez. No inferir capacidad por cantidad de IMEI. |

### F03 y F04 · Entrega, recambio y devolución

| Regla | Situación y operación | Resultado y rechazo |
|---|---|---|
| RN11 | Entrega en mano desde Disponible. | Aplicar RN03, RN07–10. Conservar condición de stock y condición física conocida, SD opcional, destinatario, receptor, modalidad, fecha, medio y nota. Admitir cero o una línea activa del destinatario con o sin plan. Pasar a Asignado con su modalidad. Rechazar la entrega permanente de un equipo restringido a muleto. |
| RN12 | Se entrega un reemplazo y el anterior aún no volvió. | Validar que sean unidades distintas y que el anterior corresponda al empleado. Dejar el anterior pendiente y fuera del stock. Mover la línea solo si se informa. Vincular ambos a la entrega, con SD si existe. Una entrega adicional no genera un recambio implícito. |
| RN13 | Se recibe el anterior o una unidad sin recambio. | Verificar la asignación abierta. El operador registra fecha real, motivo de catálogo, condición y destino. Puede ajustar el uso permitido. Cerrar asignación y usos vigentes en esa unidad. Admitir revisión, disponibilidad apta, reparación o pendiente de SCRAP. Preservar líneas ya trasladadas. |
| RN14 | Se informa robo o extravío. | Al registrar, cerrar responsabilidad y usos y excluir del stock. Mantener plan, titular y estado de servicio. Sin recepción ficticia. Si se recupera, conservar el incidente y pasar a revisión. |
| RN15 | Salida por correo interno o Jet Paq. | Apartar del stock y conservar datos de expedición. Una guía no prueba recepción. El operador registra manualmente la recepción. La responsabilidad y el uso informado comienzan en ese instante. |

### F05 · Reparaciones y muletos

| Regla | Situación y operación | Resultado y rechazo |
|---|---|---|
| RN16 | Se abre una orden sobre un original asignado, disponible o en revisión por falla confirmada. | Rechazar otra reparación abierta incompatible. En reparación queda fuera del stock. Si tenía responsable se conserva en la demo. Registrar falla, período informado y línea al ingreso. Cerrar uso solo al informar retiro o traslado. |
| RN17 | Se presta un muleto al ingresar o más tarde. | Elegir otra unidad disponible y apta para préstamo. Abrir asignación temporal al empleado. Resolver el traslado de línea únicamente si se produce. Conservar historias separadas y referencia común. |
| RN18 | Se completa la gestión técnica o económica. | Separar cobertura de origen del muleto. Conservar el CECO informado en la gestión. En E4 evaluar la carga manual para reparaciones y garantías, sin inferirlo de la gerencia. Preservar permiso, retiro, costo, facturación, observación e informe. Costo desconocido difiere de cero. Evitar calcular antigüedad desde una Fecha Claro sin validar. D01. |
| RN19 | Se registra diagnóstico reparado. | Si falta devolver el original, mantenerlo fuera de circulación. Cuando vuelve al responsable, recuperar la situación asignada. Si regresa a stock, evaluar aptitud. No cerrar un préstamo ni reinstalar una línea por inferencia. |
| RN20 | Se resuelve como irreparable. | En D04 se propone cerrar la responsabilidad del original y pasar a revisión de destino. Confirmar descarte en otra acción. Un préstamo puede seguir abierto. No despachar automáticamente el original. |
| RN21 | Cierre de préstamo por orden. | Si B vuelve, cerrar la temporal y evaluar B. Si se autoriza su permanencia y la unidad lo permite, cerrar temporal y abrir permanente en el mismo instante. Si L sigue en B, conservar el uso. Rechazar permanencia sin autorización o de un equipo destinado solo a préstamo. |
| RN22 | Se devuelve una unidad a Claro. | Exigir propiedad y salida efectiva identificables. Resolver asignaciones y usos incompatibles. Mantenerla fuera de stock interno y conservar la orden. No fabricar IMEI para un préstamo sin identificar. D06. |

### F06 · SCRAP

| Regla | Situación y operación | Resultado y rechazo |
|---|---|---|
| RN23 | Se decide el descarte desde revisión o disponible. | Exigir motivo y resolver asignaciones, usos y órdenes incompatibles. Pasar a Pendiente de SCRAP sin caja ni fecha de despacho ficticias. |
| RN24 | Preparar caja e incorporar unidades. | Caja con número único y abierta. Admitir solo equipos pendientes de SCRAP. Evitar dos cajas activas para la unidad. Guardar orden y observación por detalle. Usuario desconocido se conserva vacío hasta D07. |
| RN25 | Retirar un detalle antes del despacho. | Volver la unidad a Pendiente de SCRAP. Conservar el rastro de incorporación y retiro. Una caja despachada rechaza cambios ordinarios. |
| RN26 | Despachar caja abierta, revisada y no vacía. | Verificar versión y contenido. Una fecha, un despacho y un movimiento por equipo. Dos cajas pueden compartir fecha. Fijar el documento histórico. Una reimpresión no altera el estado ni vuelve a despachar. D07 y D08. |

### F07 a F10 · Consultas, cuentas, auditoría y lotes

| Regla | Situación y operación | Resultado y rechazo |
|---|---|---|
| RN27 | Consultar, exportar o imprimir. | Aplicar el alcance del rol antes de devolver datos. Distinguir selección de resultados filtrados. Reportar una caja completa usando el contenido fijado. Obtener el detalle operativo desde el ID de origen. |
| RN28 | Administrar cuentas y roles. | Validar legajo, correo y cuenta activa, impedir duplicados y proteger al último administrador incluso bajo concurrencia. Aplicar cambios de rol a sesiones existentes. El proveedor de identidad ejecuta las acciones técnicas de credenciales. D11 y D12. |
| RN29 | Confirmar una escritura operativa. | La misma confirmación incluye documentos, vigencias afectadas, movimientos aplicables y auditoría obligatoria. Si falla, revertir todo. Registrar denegaciones y accesos aparte. No generar movimientos de equipo por un mero cambio de plan. |
| RN30 | Revisar y confirmar varias filas. | Aplicar las mismas reglas individuales y además cruzar IMEI, destinatarios, líneas, anteriores, órdenes y muletos. Permitir destinatarios repetidos compatibles. Conservar notas y errores por fila. Revalidar y confirmar todo el conjunto revisado una sola vez. |
| RN31 | Reintento o edición concurrente. | Comprobar permiso, clave y contenido. Devolver las referencias previas al repetir una confirmación idéntica. Rechazar otra intención con la misma clave. Si el recurso cambió, devolver conflicto y conservar el formulario. |

## 5. Decisiones que siguen abiertas

| Caso | Comportamiento provisional | Qué debe quedar resuelto antes de cerrar la variante |
|---|---|---|
| Línea libre | Cerrar titularidad y conservar plan. | D02. Saber si existe stock sin empleado, con qué plan y si se instala una línea antes de la entrega. |
| Equipo con nota restrictiva | Mostrar la advertencia y aplicar el uso permitido confirmado. | D03. Distinguir aptitud, restricciones por destinatario e instrucciones informales. |
| Envío o incidente | Excluir la unidad del stock. | D05 resuelta con recepción manual. D09 resuelta con cierre al registrar el incidente. |
| Reparación y préstamo | Separar resolución, retorno y cierre del préstamo. | D04 y D06. Autorización para permanencia y devolución al proveedor. |
| SCRAP | Fijar la observación por unidad y despachar una caja por vez. | D07 y D08. Usuario del comprobante, baja formal y formato. |

Las demás decisiones se mantienen en el [registro funcional](ANALISIS_FUNCIONAL.md). Las reglas son criterios de implementación. Su aprobación operativa y su ejecución en la futura API requieren evidencias distintas.
