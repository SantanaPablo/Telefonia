# E3 · Entrega en mano, asignación e historial

Decisiones del [backend de E3](E3.md). El [plan](Telefonia_Historias_MVP.md) agrupa las historias por bloque. Referencias en [F03, F07 y F10](ANALISIS_FUNCIONAL.md), [reglas de Application](REGLAS_APPLICATION.md), [contratos HTTP](CONTROLADORES_API.md) y [revisión del Excel](Telefonia_revision_funcional.md).

## Historias del backend

| Grupo | Resultado verificable |
|---|---|
| HU12, HU13, HU18 y HU20 · Preparar | Buscar empleado y equipo por ID o cualquiera de sus IMEI. Mostrar líneas vigentes del empleado a la fecha, uso permitido, condición y observaciones completas. Aplicar RN03 en listado, ficha y confirmación. |
| Mismo bloque · Confirmar en mano | Una entrega por dispositivo con SD opcional, fecha efectiva, medio, destinatario, receptor cuando corresponda, modalidad, condición al salir y nota. Guardar entrega, responsabilidad, uso informado, movimiento y auditoría en una transacción. Pasar a Asignado y excluir de disponibles. Mostrar Prestado si la modalidad es temporal. |
| Mismo bloque · Recambio | Si se informa un anterior, validar que sea distinto y esté a cargo del empleado. Vincularlo a la entrega incluso sin SD y mantenerlo pendiente hasta conocer el resultado. Trasladar una línea no demuestra devolución. No exigir un activo anterior a quien usaba teléfono propio. |
| HU15, HU16, HU17 y HU36 · Trazabilidad | Encontrar el dispositivo aun fuera de stock. Consultar por legajo, línea o SD. Conservar condición, responsable, notas y líneas al salir aunque cambie el uso. Desde la ficha de un empleado incluso inactivo, distinguir equipo a cargo de entrega histórica. |
| HU44 · Consultas | Listar y abrir entregas por ID, período, SD y pendientes. Consultar el total y los pendientes de recepción y devolución por recambio o baja de empleado. Diferir navegación y filtros de pantalla a React. |
| HU47 · Entregas por lote | Revisar selección o IMEI por fila, detectar duplicados cruzados y conflictos. Admitir varios destinatarios, SD compartida y notas individuales. Confirmar cantidad explícita, conservar una operación común y trazabilidad individual. Una falla revierte el conjunto. |

## Decisiones del sector

- **A–C · Línea opcional.** Cada entrega registra cero o una línea mediante `Entrega.LineaId` opcional. Se conserva la referencia original aunque cambie el uso. Solo se eligen líneas activas con titularidad vigente del destinatario, tengan o no plan. Un traslado de uso requiere indicación explícita. Una segunda línea se gestiona por E2 y puede usarse en el mismo dispositivo, en uno propio o quedar sin uso informado. Se mantiene la independencia entre titularidad, responsabilidad y uso.
- **D · Service Desk.** SD es una referencia externa alfanumérica, opcional, repetible y consultable. Service Desk administra su numeración. El campo obligatorio de SQL v2 queda descartado. La identificación interna y los reintentos son independientes de la SD.
- **E · Receptor.** Permitir seleccionar un empleado o indicar en texto libre a otra persona. Distinguir receptor físico, destinatario responsable y operador autenticado.
- **F · Condición.** Conservar en cada entrega la condición de stock y la condición física conocida al salir. Mantener el dato desconocido si no está informado.
- **G · Equipos adicionales.** Un empleado puede tener varios equipos permanentes. G3 permite distinguir entrega adicional y recambio. Solo identificar explícitamente un anterior genera un pendiente. No inferir recambio por la cantidad de equipos ni restringir por cargo.
- **H · Préstamo.** Admitir préstamos independientes y vinculados a reparaciones. El vínculo con la orden corresponde a E4.
- **I · Egreso.** Antes de la baja deben quedar resueltas las líneas empresariales. Distinguir devolución de línea y traspaso fuera de la empresa. En dispositivos, distinguir transferencia de propiedad, cambio de responsable interno y devolución pendiente. Conservar la historia. La baja por sí sola no demuestra ninguno de estos hechos.
- **J · Correo interno y Jet Paq.** Retirar del stock al despachar. La responsabilidad del destinatario comienza en la recepción efectiva. Mantener el envío pendiente de recepción mientras no se confirme.

## Egreso y recepción

- I1–I3 confirmadas. Se puede desactivar al empleado sin líneas corporativas aunque conserve equipos. Cada uno permanece pendiente de devolución hasta resolverlo. Los traspasos definitivos a particulares se admiten para líneas y dispositivos con fecha, SD y observación. Se propone su implementación en E4 con devoluciones. La transferencia interna de E2 no registra la salida del servicio corporativo.
- J1 confirmada. El operador carga manualmente la fecha de recepción y el receptor cuando se conoce. La sesión aporta su identidad.
- No se agrega vencimiento de préstamos. La entrega toma la condición física de la ficha. No se definió su edición dentro del trámite.

## Dependencias y pruebas

- D05 resuelta. PA21 queda sujeta a D13 para la corrección autorizada de guías. D08 deja abiertos comprobantes, firmas y exportaciones.
- Extender los contratos de historial, inventario y empleados existentes. Incorporar EntregasController y la consulta de pendientes según alcance. Reutilizar permisos de gestión y lectura de E2. Solo Administración accede a auditoría.
- El recorrido verifica concurrencia, reversión, reintentos, uso histórico y restricciones en API. PA18 comprueba que se mantiene el operador de la entrega en el documento y en auditoría después de desactivar su cuenta. PA44 completa el escenario de reparación cuando exista ese estado. La primera demo pasa de teléfono propio a corporativo con el mismo número, titular y plan. Repetir la entrega con otra intención debe dar conflicto.
- La migración EntregasE3 conserva los archivos del modelo v2 como referencia.
