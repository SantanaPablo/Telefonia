# E4.1 · Devoluciones, traspasos, robos y extravíos

Decisiones del [backend de E4.1](E4_1.md) y alcance acordado. Referencias en [F04 y D09](ANALISIS_FUNCIONAL.md), [bloque 5 y HU47](Telefonia_Historias_MVP.md), [RN12–14 y RN29–31](REGLAS_APPLICATION.md), [contratos](CONTROLADORES_API.md) y [decisiones de E3](PROPUESTA_E3.md).

## Historias y aceptación

El bloque 5 agrupa HU14, HU19, HU21, HU22 y HU23. Las filas siguientes organizan el trabajo sin adjudicar títulos individuales a esos identificadores. Los traspasos externos surgen de I1–I3 y todavía carecen de número de historia en el plan.

| Historia de trabajo | Resultado esperado |
|---|---|
| Consultar pendientes y localizar la asignación | Distinguir un envío sin recibir de un equipo por devolver. Localizar por legajo, SD o cualquiera de los IMEI. Admitir empleados inactivos y devoluciones espontáneas aunque no exista un pendiente. |
| Recibir un equipo con o sin recambio | Registrar fecha efectiva, motivo, destino, condición y referencias. Cerrar la asignación correcta y los usos aún abiertos en esa unidad. Conservar titularidad y plan. Si la línea ya pasó al reemplazo, dejarla allí. |
| Resolver el equipo anterior | Admitir recepción posterior y recambio con devolución simultánea. En el segundo caso confirmar el conjunto una sola vez. Si no se sabe qué pasó, conservar el pendiente. |
| Devolver un muleto independiente | Cerrar el préstamo real. Conservar la modalidad histórica. Validar aptitud y uso antes de volver a ofrecerlo. El préstamo asociado a una reparación se resolverá en E4.2 desde su orden. |
| Registrar robo o extravío | Identificar el incidente sin inventar fecha de devolución ni ingreso al stock. Conservar el vínculo al responsable y al recambio si existe. D09 pendiente. |
| Traspasar una línea a un particular | Registrar la salida del servicio corporativo. Distinguirla de un cambio interno de titular, de dejar la línea sin empleado y de una baja del servicio. Conservar períodos y referencias. |
| Traspasar un equipo a un particular | Identificar el bien y la asignación afectada. Conservar la propiedad anterior, entrega, destinatario, fecha, SD y observación. Excluirlo de futuras entregas corporativas. |
| Recibir en lote · HU47 | Revisar por fila con ambos IMEI, detectar duplicados, admitir varios empleados y confirmar cantidad explícita. Ante conflicto revertir el lote completo. Historial individual con operación común. |

## Reglas confirmadas

- La baja del empleado requiere resolver sus líneas empresariales. Puede conservar equipos pendientes y devolverlos después. La baja por sí misma no cierra una responsabilidad.
- Línea y equipo tienen trámites independientes. Conservar fecha, referencia de Service Desk y observación en los traspasos. La SD es opcional, repetible y consultable. La fecha de recepción solo corresponde a una devolución física.
- RN13 admite revisión o disponibilidad si se comprobó aptitud. Conservar condiciones y notas de cada salida sin sobrescribir el historial. Un equipo usado puede destinarse a préstamo según su uso permitido.
- Administrador y Operador gestionan devoluciones. Consulta accede a datos operativos y la auditoría corresponde al Administrador. Mantener autor de sesión, trazabilidad, reintentos y confirmación atómica.

## Decisiones confirmadas

| Tema | Decisión |
|---|---|
| A | Catálogo de motivos administrable. La devolución conserva el nombre registrado en ese momento. |
| B | El operador elige la condición de stock, informa la condición física y puede modificar el uso permitido. Destinos de revisión, disponible apto, reparación o pendiente de SCRAP. |
| C | El registro de robo o extravío cierra responsabilidad y uso sin alterar automáticamente plan, titular o servicio. La recuperación conserva el incidente y vuelve a revisión. Sin campos documentales adicionales. |
| D | Traspasar un número al ámbito particular finaliza períodos corporativos y conserva el estado del servicio. |
| E | Cualquier propietario configurado. Destinatario actual u otra persona. Una línea empresarial puede continuar en un equipo ahora propio por indicación expresa. |
| F | Línea y equipo independientes o juntos con una confirmación atómica. |
| G | Ver [cuadro de acciones por rol](E4_1.md#acciones-por-rol). Administración y Operación pueden registrar los traspasos. Auditoría solo para Administración. |

## Cambios respecto de E3 y v2

Se conserva la entrega original. Cada devolución identifica la asignación correspondiente. El recambio conserva la asignación anterior concreta y permite devolución simultánea. Se separan los documentos de incidente y de traspaso. Un recambio histórico ya no deja pendiente la segunda entrega de la misma unidad. La gestión de pendientes distingue envíos en tránsito de equipos a devolver.

## Verificación

PA09, PA19 para préstamos independientes, PA28, PA38 y PA46. Agregar dos operadores intentando resolver la misma asignación, recambio tras una segunda entrega del mismo equipo, empleado inactivo, devolución con varias líneas, traspasos separados y combinados, reintentos, permisos, recuperación y reversión por falla de auditoría. Mantener E4.2 para reparaciones, garantías, costos, CECO y préstamos vinculados a órdenes. SCRAP corresponde a E5.
