# E2 · Empleados, líneas y planes

Decisiones del [backend implementado](E2.md). El [plan de historias](Telefonia_Historias_MVP.md) agrupa HU06–11 en el bloque 2. El desglose siguiente organiza la entrega sin asignar títulos individuales que el bloque no especifica.

## Resultado esperado

Buscar a una empleada por legajo y consultar sus líneas, el plan de cada una y el uso informado. Si emplea un teléfono propio, conservar el modelo conocido sin pedir IMEI ni incorporar un activo. Cambiar de plan o titular sin perder la historia ni crear movimientos de equipo ajenos a la operación.

| Historia de trabajo | Criterio de aceptación |
|---|---|
| Registrar y buscar empleados | Legajo textual único con ceros iniciales, nombre, apellido y correo opcional. Buscar por legajo o nombre. Registrar un empleado no crea una cuenta. |
| Desactivar un empleado | Rechazar la baja si conserva alguna línea asignada. Sin líneas vigentes, marcar Activo en falso y conservar la ficha y las relaciones históricas. |
| Consultar y actualizar datos laborales | Mostrar sector y gerencia actuales. El sector se reemplaza sin construir un historial de pertenencia. |
| Registrar y consultar líneas | Número textual único de diez dígitos, por ejemplo 1144445555. Servicio activo, suspendido o de baja. Diferenciar sin titular de baja del servicio. |
| Asignar, transferir o desasignar | Agregar B deja A intacta. Transferir requiere verificar la asignación anterior. Al cerrar la titularidad se resuelve el uso vigente sin trasladarlo por inferencia. |
| Consultar y cambiar planes | Para la demo se puede crear la línea sin plan y asignar el primero más adelante. Cada plan corresponde a un prestador. El cambio conserva titular y equipo. En el instante de cambio solo rige el plan nuevo. |
| Registrar el uso y consultar historial | Distinguir uso personal declarado, uso corporativo identificado y ausencia de información. Mostrar las vigencias independientes. |

## Decisiones confirmadas

- El CECO queda fuera de E2. No se guarda en el empleado ni se deduce del sector o la gerencia.

- Empleado y Usuario son independientes. No hay clave foránea, sincronización ni vinculación automática por legajo. «Mi celu» queda fuera del alcance.
- La baja del empleado es lógica. Se controla la titularidad vigente, independientemente del plan, del estado del servicio y del teléfono utilizado. La baja no desasigna líneas ni cambia el acceso de un Usuario. Se conserva el legajo y se audita el cambio de Activo.
- Claro es el prestador actual. Se admite más de uno. PlanServicio conserva únicamente planId, prestadorId y nombreServicio. El nombre puede incluir la capacidad. No se agregan GB, precio, descripción ni estado del plan.
- El número se guarda como texto de diez dígitos sin prefijo internacional ni separadores. Los estados de servicio son Activa, Suspendida y Baja. La titularidad se obtiene de la asignación vigente.
- El empleado es titular de la línea. Puede tener varias y un mismo equipo puede utilizar varias simultáneamente. Retirar una no afecta a las demás. La cantidad de IMEI no impone un límite.
- El equipo corporativo tiene modeloId en Dispositivo. Para un teléfono personal se indica esEquipoPropio y se admite descripcionEquipoPropio opcional, sin IMEI, modelo de catálogo ni alta de activo.
- Administrador y Operador gestionan empleados, prestadores, planes, líneas y asignaciones. Consulta accede al historial operativo y datos mínimos, sin correo, contexto laboral detallado, CECO ni costos. Auditoría solo para Administrador.

## Modelo implementado

| Entidad | Datos principales |
|---|---|
| Empleado | empleadoId, legajo, nombre, apellido, correo, Activo, cargo, sector, base, gerencia y cabecera. Sector y gerencia son textos actuales. |
| Prestador | prestadorId, nombre |
| PlanServicio | planId, prestadorId, nombreServicio |
| Linea | lineaId, numero, estadoServicio |
| LineaPlan | lineaPlanId, lineaId, planId, desde, hasta |
| AsignacionLinea | asignacionLineaId, lineaId, empleadoId, desde, hasta |
| UsoLineaEquipo | usoId, lineaId, dispositivoId opcional, esEquipoPropio, descripcionEquipoPropio opcional, desde y hasta. Si el uso se desconoce, no se abre una vigencia. |

La actualización de sector sigue auditada como escritura. Las vigencias de plan, titularidad y uso mantienen su historial con inicio incluido y fin excluido. El [mapa HTTP](CONTROLADORES_API.md) incluye edición de empleados y administración de prestadores y planes.

## Supuestos de trabajo pendientes de contraste con el sector

1. **Imputación en E4.** Se propone que el operador ingrese el CECO manualmente en cada reparación o garantía cuando corresponda. Definir en E4 en qué casos aplica y si es obligatorio.
2. **Números sin titular y devoluciones (D02).** Para la demostración admitir líneas sin empleado. Al devolver una línea, cerrar su asignación y resolver su uso, conservar el plan y estado del servicio y dejarla sin titular. Esto no demuestra disponibilidad comercial. Confirmar la práctica real antes de fijar la regla.

3. **Primer plan.** Para la demo se admite alta sin plan. No se crea una fila en LineaPlan hasta conocerlo. Al asignarlo se abre la primera vigencia en su fecha efectiva. Antes de esa fecha el plan está sin informar. En v2 el prestador se obtiene del plan, por lo que también se mostrará sin informar mientras no haya plan. No se supone Claro por defecto.

## Alcance por etapa

- **E2 · F02.** Titularidad, plan, declaración de uso personal e instalación, retiro o traslado de una línea cuando son operaciones independientes. El mapa HTTP asigna estas últimas a CambiarUsoLineaCommand.
- **E3 · F03 y F07.** Entrega del dispositivo al empleado y trazabilidad de esa entrega. El uso informado durante la entrega se confirma en el mismo trámite. PA36 verifica sustituir A por B sin cambiar el equipo y conservar A en la entrega histórica.

## Pendientes que afectan la implementación

- La demo limita el registro de uso a líneas con titular. Sigue pendiente definir el caso de líneas instaladas en stock sin titular y si se necesita informar el prestador antes del primer plan.

## Verificación

- Intentar desactivar con dos líneas vigentes y luego con una sola. Ambos intentos deben devolver 409 y conservar las asignaciones. Al cerrar la última, verificar la baja lógica, la consulta del historial y la auditoría del cambio.
- Probar una asignación concurrente con la baja. No debe quedar un empleado inactivo con una nueva titularidad vigente.
- En E3, consultar desde la ficha de un empleado inactivo qué equipo se le entregó y si consta su devolución. La baja no acredita una devolución ni cierra la responsabilidad. No se agrega un bloqueo por equipo pendiente en E2.

Seguir [F02 y RF04–06](ANALISIS_FUNCIONAL.md), [RN06–10 y RN27–31](REGLAS_APPLICATION.md) y la [revisión del prototipo](Telefonia_revision_funcional.md). PA04 prueba el cambio de plan con teléfono personal, PA35 la desasignación sin instalación y PA45 el límite temporal exacto. Agregar pruebas de permisos, reintentos, transferencia concurrente, solapamiento histórico y reversión de una escritura si falla la auditoría. Adaptar las referencias de auditoría de E1 a las nuevas entidades. Se verificaron estos casos de E2 con datos ficticios y MySQL 8.4 aislado. La validación de la entrega y devolución queda para E3.
