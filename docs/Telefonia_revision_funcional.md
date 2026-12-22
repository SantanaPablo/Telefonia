# Telefonía móvil · Revisión funcional del MVP

**21 de diciembre de 2026 · Documento de trabajo para Pablo y desarrollo**

La primera entrega a validar es **registrar un equipo, encontrarlo, consultar sus restricciones y decidir si se puede entregar o prestar**. El prototipo sirve para recorrer ese caso. Todavía permite operaciones sobre las que el sector no confirmó una regla.

Esta revisión compara los cuatro Excel operativos con el análisis funcional, las historias, el SQL v2 y el frontend de prueba (revisión `fcfc7e7`). Se revisaron las seis hojas y sus 59 posiciones de columna, incluidas las repetidas, más la cabecera de caja. SharePoint sigue en paralelo. Los ejemplos permiten identificar situaciones posibles, sin establecer su frecuencia real ni una regla general.

## 1. Qué cambia una decisión de trabajo

| Evidencia de las planillas | Riesgo | Criterio propuesto para el MVP |
|---|---|---|
| Muletos, J4 a J29. Hay observaciones en 24 de 26 filas. Una misma celda combina a quién se presta el equipo y una advertencia de carga lenta. | El operador podría entregar el equipo sin ver una restricción. | Conservar el texto completo, mostrarlo antes de confirmar y distinguir el uso permitido de la falla. Las restricciones de destinatario continúan como texto hasta validarlas. |
| Muletos, filas 21 y 22. Hay usuario y fecha y la asignación permanente dice «No». | Una búsqueda basada en la hoja podría ofrecer un equipo que ya salió. | Separar permiso de préstamo y disponibilidad actual. Ante evidencia contradictoria, revisar el vínculo antes de ofrecerlo. |
| Muletos, B27 con número y G27 sin asignado. En Nuevos, la columna de línea está vacía en las tres filas de ejemplo. | Interpretar un número histórico como línea libre o instalada. | Conservar el valor original sin abrir asignación ni uso físico por inferencia. La existencia de stock de líneas sigue abierta en D02. |
| Usados, J3 a J12. Nueve celdas tienen texto. Algunas explican un recambio y otra indica aptitud. | Confundir el motivo de ingreso con la autorización para entregar. | Preservar el motivo de ese ingreso. Validar aptitud por separado. Un color o comentario aislado no autoriza una entrega. |
| SCRAP, E6 a E14. Las nueve filas tienen observación y la columna Usuario está vacía. | Un comprobante reconstruido desde el último responsable podría mostrar información ajena al despacho. | Conservar la observación de cada detalle. Validar D07 antes de imprimir un nombre como usuario. |

## 2. Mapa de cobertura por hoja

**Lectura.** «Presente» indica que se identificó el recorrido en el frontend. «Parcial» indica una diferencia concreta. «Pendiente» requiere una definición o implementación. La revisión de código no reemplaza una prueba de aceptación con el sector.

### Equipos disponibles dic 25 y 2026.xlsx · F01, F02 y F07 · HU01–11 y HU15–17

M corresponde a Muletos, U a Para reasignar usados y N a Equipos nuevos disponibles.

| Columnas | Destino y alcance | Cobertura y prueba necesaria |
|---|---|---|
| M/U/N A, C, D, E | Número interno de origen, equipo, IMEI y Fecha Claro en la ficha. | Parcial. El prototipo admite estos datos. Confirmar si las tres numeraciones son equivalentes. Fecha Claro vacía debe seguir vacía. D01. |
| M/U/N B | Línea, titularidad y uso físico por períodos separados. | Parcial. Se puede desasignar conservando el plan. La demo exige plan al crear la línea. Falta validar líneas sin plan y números en stock. D02. |
| M/U F | Ex usuario por historial de asignaciones. | Parcial. Un nombre sin legajo o fecha confiable requiere conciliación. No fabricar períodos. |
| M/U G–H, N F–G | Asignado a y fecha efectiva de inicio. | Presente para nuevas entregas. Al devolver, cerrar el período y conservar el responsable anterior. |
| M/U I | Uso permitido y modalidad del movimiento. | Parcial. Verificar préstamo vigente, préstamo finalizado y permiso permanente por separado. D03. |
| M J, N H | Observaciones generales del dispositivo. | Presente en ficha, alta individual, cuarta columna del lote e inventario. Falta asegurar que se vean en una entrega iniciada directamente desde la lista. |
| U J | Motivo del alta o regreso a disponibilidad. | Parcial. Se conserva en la demo. Para SQL v2 vincularlo al movimiento de ingreso. Si solo hay un texto ambiguo, conservarlo para revisión. |

### Entregas y despachos equipos Dic 25 y 2026.xlsx · 2026 · F03 y F04 · HU12–14 y HU18–23

| Columnas | Destino y alcance | Cobertura y prueba necesaria |
|---|---|---|
| A–B, D–F | SD, destinatario, línea, equipo e IMEI. | Presente para entrega en mano. Probar dos entregas bajo la misma SD y abrir el detalle correcto por unidad. |
| C, K | Observaciones de la entrega y texto combinado de fecha, medio, receptor y guía. | Parcial. Conservar ambos textos originales en migración. La demo comparte notas en una entrega por lote. Probar dos destinatarios con instrucciones diferentes. |
| G | Condición del entregado al salir. | Presente. Si el equipo salió nuevo, esa entrega debe seguir diciendo nuevo después de su devolución. |
| H–J | Equipo anterior, fecha real de devolución y resultado. | Parcial. Falta conciliar destinos como «Muleto» con la aptitud posterior. Probar robo sin fecha de devolución. D09. |
| K, variante despacho | Fecha de salida y medio. | Diferencia con F03. La demo asigna al confirmar cualquier medio. Hasta resolver D05, demostrar en mano y tratar el envío sin acuse como variante pendiente. |

### Reparaciones tecnicas.xlsx · 2026 · F05 · HU24–30

| Columnas | Destino y alcance | Cobertura y prueba necesaria |
|---|---|---|
| A–D | Línea y usuario al ingreso, modelo e IMEI del original. | Parcial. La demo retira la línea al abrir la orden. F05 solo cierra el uso si se informa el retiro. Confirmar qué sucede sin muleto. |
| E | Período de uso informado en Reparacion.periodoUso. | Pendiente en pantalla. El ejemplo dice «9 meses». Mantenerlo sin calcularlo desde Fecha Claro. D01. |
| F, N, O | Falla, observaciones de gestión e informe técnico. | Parcial. Se pueden distinguir al cargar. Probar que una nota recibida después del ingreso no sustituya el informe ni la falla. |
| G | Origen del muleto, separado de la cobertura. | Parcial. La demo toma el propietario del muleto identificado. Prever el caso de Claro sin IMEI y la devolución al proveedor. D04 y D06. |
| H–M | Permiso, orden, costo sin impuestos, cobro en factura, CECO y retiro. | Presente para gestión de orden. Verificar costo desconocido frente a cero, campos vacíos y visibilidad por perfil. |

### Listado SCRAP.xlsx · Hoja1 · F06 · HU31–35

| Columnas | Destino y alcance | Cobertura y prueba necesaria |
|---|---|---|
| Filas 2–3, A | Número de caja, fecha del despacho y orden de detalle. | Presente para cajas nuevas. Un despacho por caja. Dos cajas en la misma fecha deben conservar comprobantes independientes. |
| B–C | Marca e IMEI o datos de identificación. | Parcial. La demo usa el modelo completo. Un dato no identificable debe pasar a revisión sin inventar un IMEI. |
| D–E | Usuario y observación del detalle de caja. | Diferencia con el SQL v2. El PDF de prueba deriva el último responsable y el motivo del historial. Falta conservar el dato propio del detalle al cerrar la caja y verificar una reimpresión. D07 y D08. |

## 3. Pruebas antes de entregar la primera historia a desarrollo

Los siguientes casos complementan PA01–PA30. Son propuestas para validar, sin ampliar el alcance de compras ni de integración con SharePoint.

| Caso | Acción con datos ficticios | Resultado comprobable | Evidencia actual |
|---|---|---|---|
| Ficha vacía | Abrir un disponible sin notas, incluido un muleto. | Se ven IMEI, estado, uso, responsable, línea, observaciones y ciclo de vida. Consulta no puede editar. | Prueba de renderizado de las 24 fichas con y sin edición. |
| Edición | Cambiar una observación y el motivo, guardar y recargar. | Se distinguen ambos textos. Se preservan autor, fecha y valores anteriores sin cambiar la fecha del movimiento. | Probado en navegador con equipo usado. El motivo de corrección y el registro de hora permanecen pendientes para RF09. |
| Restricción | Iniciar entrega desde la lista para un muleto que carga lento y solo permite préstamo. | Se ve la advertencia completa antes de confirmar. Se rechaza entrega permanente. | Falta la advertencia en la confirmación directa. |
| Aptitud incierta | Cargar una unidad sin evidencia suficiente para usarla. | Se puede registrar para revisión y no figura como entregable. | El alta actual crea siempre Disponible. Diferencia con F01. |
| Lote | Pegar dos equipos con notas distintas y repetir un IMEI. | El conflicto impide confirmar. Al corregir, cada equipo conserva su propio texto. | Pruebas de notas individuales y rechazo de duplicados. Falta recorrer el caso combinado en pantalla. |
| Reingreso | Entregar, recibir por recambio y volver a entregar. | Cada ingreso conserva su motivo. Consultar la primera entrega mantiene su condición y notas originales. | Pruebas parciales. Falta comprobar el ciclo completo en la misma ficha. |

## 4. Decisión de avance

1. **Cerrar primero F01 y la consulta de F07.** Resolver qué hace apto a un equipo, cómo se ve una restricción antes de entregar y cómo queda registrada una corrección. Verificar los seis casos anteriores. La ficha debe funcionar con datos vacíos y con datos históricos.
2. **Validar por excepción.** Con un muleto identificado, mostrar el préstamo y la devolución. Con una línea sin empleado, comprobar si queda libre y qué ocurre con el plan. Con un despacho sin acuse, identificar quién responde por el equipo. Resolver esas variantes en la demostración, sin pedir al sector que describa todo el circuito.
3. **Usar las mismas reglas en los documentos y las pruebas.** Registrar la decisión una vez en el análisis funcional. Referenciarla en la historia y en la prueba. Si el modelo SQL no puede representar el resultado esperado, revisar el modelo antes de construir el servicio.

**Límite de la evidencia.** Las 18 pruebas automatizadas corresponden al prototipo local. El SQL v2 es una propuesta. No se ejecutó una migración ni se verificaron persistencia en servidor, concurrencia, permisos de API o auditoría de producción.
