# Telefonía · Mapa de controllers y contratos HTTP

**Backend E0–E4.1** · Swagger incluye 74 operaciones, 13 nuevas en [E4.1](E4_1.md). Las etapas posteriores siguen como propuestas. En cada etapa se publica el cuadro de acciones por rol para revisión del cliente.

**E0 implementada** · [Guía de ejecución](E0.md). El ingreso devuelve el JWT en el encabezado Authorization y el perfil en el cuerpo. Se exponen 14 operaciones.

**Propuesta de diseño · 22 de diciembre de 2026**  
[Reglas funcionales](ANALISIS_FUNCIONAL.md) · [Arquitectura](ARQUITECTURA.md) · [Historias y pruebas](Telefonia_Historias_MVP.md)

Este mapa sirve para revisar los límites de la API antes de programar. Las rutas son propuestas. Cada etapa incorpora únicamente los casos de uso de sus historias. Las variantes con una decisión D pendiente se pueden recorrer con datos simulados, sin fijar la política de producción.

## 1. Qué controller recibe cada operación

| Etapa inicial | Controller | Responsabilidad | Límite |
|---|---|---|---|
| E0 | AccesoController | Sesión y credenciales propias. | La administración de otras cuentas se resuelve en Usuarios. |
| E0 | UsuariosController | Cuentas que pueden entrar al sistema, rol y habilitación. | Un empleado destinatario puede carecer de cuenta. |
| E0 | AuditoriaController | Consulta administrativa de cambios y accesos. | El servidor registra los eventos dentro de cada operación. |
| E1 | MarcasController | Consulta, alta y modificación de marcas. | Gestión para escribir. |
| E1 | ModelosController | Consulta, alta y modificación de modelos. | Marca y grupo para el alta. |
| E1 | DispositivosController | Alta, ficha, disponibilidad, revisión y datos propios de la unidad. | Una entrega o un préstamo requiere su gestión de origen. |
| E1 | HistorialController | Ciclo de vida por unidad y búsqueda transversal por referencia. | Solo lectura. Cada documento se abre en su módulo. |
| E2 | EmpleadosController | Destinatarios, búsqueda por legajo y consulta de vínculos actuales. | Sin contraseña ni rol de aplicación. |
| E2 | PrestadoresController | Alta, edición y listado de prestadores. | Sin prestador implícito. |
| E2 | PlanesController | Alta, edición y listado por prestador. | La vigencia de un plan sobre un número corresponde a Lineas. |
| E2 | LineasController | Número, plan, titularidad, desasignación y uso físico independiente. | Durante una entrega o reparación, el propio trámite resuelve el traslado. |
| E3 | EntregasController | Entrega en mano, recambio y variante de envío al empleado. | Un despacho de caja de SCRAP pertenece a CajasScrap. |
| E3 | PendientesController | Bandeja y contador a partir de trámites abiertos. | Se resuelve el trámite de origen. Sin marca manual de completado. |
| E4.1 | DevolucionesController | Recepción individual o conjunta, con o sin recambio. | Los préstamos de reparación corresponden a E4.2. |
| E4.1 | MotivosDevolucionController | Catálogo de motivos. | Conservar el nombre histórico al editar. |
| E4.1 | IncidentesController | Robo, extravío y recuperación. | Sin recepción ficticia. |
| E4.1 | TraspasosController | Salida a un particular de una línea, un dispositivo o ambos. | La transferencia interna sigue en E2. |
| E4 | ReparacionesController | Orden, gestión técnica y económica, préstamo vinculado, resolución y retorno. | Declarar irreparable no despacha una caja. |
| E5 | CajasScrapController | Derivación a descarte, armado, retiro y despacho de una caja. | La impresión se puede repetir sin ejecutar el despacho. |
| E5 | ReportesController | Documentos autorizados por selección, filtro o caja completa. | Lectura sin efectos sobre el inventario. |

**Ubicación.** En `Telefonia.API/Controllers/` crear un archivo por controller cuando se implemente su primera ruta. Agruparlos en las carpetas Acceso, Inventario, Personas, Operaciones y Consultas. Las carpetas no forman parte de la URL. Ubicar los modelos HTTP en `API/Contracts/<Modulo>` y los mensajes en `Application/UseCases/<Modulo>/Commands` o `Queries`.

### Ejemplo de una entrega con línea existente

```mermaid
flowchart TD
  R[React] --> E[EntregasController]
  E --> H[RegistrarEntregaHandler]
  H --> V[Reglas de Application]
  V --> D{¿Es válida?}
  D -->|No| N[Devolver el conflicto]
  D -->|Sí| A[Preparar entrega y asignación]
  A --> U[Registrar uso si corresponde]
  U --> M[Preparar movimiento y auditoría]
  M --> T[Confirmar la unidad de trabajo]
  T -->|Éxito| S[Devolver la entrega]
  T -->|Falla| F[Revertir el conjunto]
```

La pantalla puede consultar empleados, líneas y equipos mientras prepara la entrega. Al confirmar envía **una escritura**. El controlador recibe el contrato HTTP, aplica la política, mapea la entrada, invoca el handler tipado y devuelve la respuesta. El handler obtiene al operador de la sesión mediante un contrato, coordina los repositorios y solicita una sola confirmación. Application valida las transiciones y determina los cambios. Domain contiene únicamente entidades con propiedades. La [matriz de reglas](REGLAS_APPLICATION.md) identifica los criterios reutilizados por cada mensaje. Infrastructure resuelve persistencia y concurrencia. Ningún controller llama a otro ni inyecta repositorios, DbContext o Unit of Work.

## 2. Catálogo por etapa

La columna RN remite a las [reglas de Application](REGLAS_APPLICATION.md). Son referencias de análisis, no códigos que el cliente tenga que enviar. RN27 se aplica a todas las lecturas, RN28 al acceso, RN29 y RN31 a las confirmaciones operativas y RN30 a todos los lotes. Cada revisión previa evalúa las condiciones sin ejecutar los efectos de escritura.

Las rutas se expresan completas. **Lectura** incluye Administrador, Operador y Consulta con campos limitados. **Gestión** incluye Administrador y Operador. **Admin** es exclusivo del Administrador. **Propia** actúa sobre la sesión autenticada. **Acceso** permite iniciar el flujo de identidad correspondiente, con legajo y contraseña. D11 y D12 rigen el ajuste definitivo de permisos e identidad.

Las consultas devuelven 200 salvo indicación expresa. Las listas vacías son válidas. Una consulta de ficha inexistente devuelve 404. Una ruta POST de revisión, búsqueda o reporte ejecuta una Query y no confirma cambios. Las demás escrituras crean con 201 o responden con 200 y un resumen, salvo los flujos de acceso detallados abajo.

**Primer recorrido de inventario.** Con el acceso de prueba resuelto, recorrer Modelos → Dispositivos → Historial. Priorizar el alta, ambos IMEI y la ficha, y después la carga por lote. Las rutas descritas más adelante permiten comprobar los límites entre módulos. No son un pedido de implementar toda la API.

### E0 · F08 y F09 · HU40–43, HU45

| Controller | Método y ruta | Mensaje de Application | Permiso y resultado | Reglas principales |
|---|---|---|---|---|
| Acceso | POST /api/acceso/sesion | IniciarSesionCommand | Acceso · legajo y contraseña. 200 y perfil. | RN28 |
| Acceso | GET /api/acceso/sesion | ConsultarSesionQuery | Propia · identidad y permisos vigentes. | RN28 |
| Acceso | DELETE /api/acceso/sesion | CerrarSesionCommand | Propia · 204. | RN28 |
| Acceso | PUT /api/acceso/clave | CambiarClaveCommand | Propia · verifica la clave actual. 204. | RN28 |
| Usuarios | GET /api/usuarios | ListarUsuariosQuery | Admin · búsqueda y estado. | RN27, RN28 |
| Usuarios | GET /api/usuarios/{id} | ConsultarUsuarioQuery | Admin · ficha sin secretos. | RN27, RN28 |
| Usuarios | POST /api/usuarios | CrearUsuarioCommand | Admin · legajo, nombre, correo, rol y clave. Cuenta activa. 201. | RN28, RN29 |
| Usuarios | PUT /api/usuarios/{id} | EditarUsuarioCommand | Admin · legajo, nombre y correo. 204. | RN28, RN29 |
| Usuarios | POST /api/usuarios/{id}/reactivacion | ReactivarUsuarioCommand | Admin · habilitar con la clave existente. 204. | RN28, RN29 |
| Usuarios | PUT /api/usuarios/{id}/rol | CambiarRolCommand | Admin · actualizar permisos y proteger al último administrador. | RN28, RN29 |
| Usuarios | POST /api/usuarios/{id}/desactivacion | DesactivarUsuarioCommand | Admin · invalidar acceso y preservar autoría. | RN28, RN29 |
| Usuarios | PUT /api/usuarios/{id}/clave | RestablecerClaveUsuarioCommand | Admin · claveNueva para otra cuenta. Revoca sesiones. 204. | RN28, RN29 |
| Auditoria | GET /api/auditoria/cambios | ConsultarAuditoriaQuery | Admin · período, operador, acción, referencia, cabecera y detalle permitido. | RN27, RN29 |
| Auditoria | GET /api/auditoria/accesos | ConsultarEventosAccesoQuery | Admin · período, cuenta y resultado. | RN27, RN29 |

### E1 · F01, F07 y F10 · HU01–05, HU44 y HU46

| Controller | Método y ruta | Mensaje de Application | Permiso y resultado | Reglas principales |
|---|---|---|---|---|
| Marcas | GET /api/marcas | ListarMarcasQuery | Lectura. | RN27 |
| Marcas | POST /api/marcas | CrearMarcaCommand | Gestión · nombre. 201. | RN29 |
| Marcas | PUT /api/marcas/{id} | ModificarMarcaCommand | Gestión · nombre. | RN29 |
| Modelos | GET /api/modelos | ListarModelosQuery | Lectura · id, marca, modelo y grupo. Filtro marcaId. | RN02, RN27 |
| Modelos | POST /api/modelos | CrearModeloCommand | Gestión · marcaId, nombre y grupo. 201. | RN29 |
| Modelos | PUT /api/modelos/{id} | ModificarModeloCommand | Gestión · marcaId, nombre y grupo. | RN29 |
| Dispositivos | GET /api/dispositivos/opciones | ConsultarOpcionesAltaQuery | Lectura · clasificaciones y sugerencias de condición física. | RN02 |
| Dispositivos | POST /api/dispositivos | RegistrarDispositivoCommand | Gestión · 201, ficha, movimiento de alta y referencia de operación. | RN01, RN02 |
| Dispositivos | POST /api/dispositivos/lotes/revision | RevisarAltaDispositivosQuery | Gestión · filas válidas y errores, sin reservar IMEI. | RN01, RN02, RN30 |
| Dispositivos | POST /api/dispositivos/lotes | RegistrarDispositivosCommand | Gestión · 201 con resultado por fila y operación común. | RN01, RN02, RN30 |
| Dispositivos | GET /api/dispositivos | ListarDispositivosQuery | Lectura · inventario completo paginado y filtros. | RN03, RN05 |
| Dispositivos | GET /api/dispositivos/disponibles | ListarDisponiblesQuery | Lectura · aplicar RF03 y filtrar por acción permitida. | RN03 |
| Dispositivos | POST /api/dispositivos/busqueda-imei | ObtenerDispositivoPorImeiQuery | Lectura · buscar ambos IMEI exactos en todo el inventario. | RN01, RN05 |
| Dispositivos | GET /api/dispositivos/{id} | ConsultarDispositivoQuery | Lectura · situación actual, restricciones, observaciones y acciones permitidas. | RN03, RN04, RN05 |
| Dispositivos | POST /api/dispositivos/{id}/habilitacion | HabilitarDispositivoCommand | Gestión · pasar de revisión a disponible tras evaluar la unidad. D03. | RN02, RN03 |
| Dispositivos | PATCH /api/dispositivos/{id}/observaciones | ActualizarObservacionesCommand | Gestión · solo nota, con versión y motivo. | RN04, RN31 |
| Dispositivos | POST /api/dispositivos/{id}/correcciones | CorregirDispositivoCommand | Gestión sujeta a D10 y D13. Diferida. Corrección fundada de un dato histórico específico. | RN01, RN04, RN31 |
| Historial | GET /api/dispositivos/{id}/historial | ConsultarHistorialQuery | Lectura · movimientos por fecha efectiva e ID, con enlaces a la gestión de origen. | RN05, RN27 |
| Historial | POST /api/historial/busqueda | BuscarGestionesQuery | Lectura · entregas por IMEI, línea, legajo y SD. Orden y caja en etapas posteriores. | RN05, RN27 |

El prefijo compartido de ficha e historial no duplica rutas. El cliente abre la misma ficha por ID desde inventario, historial o un documento. Buscar un IMEI exacto por cuerpo evita confundir la búsqueda con filtros de lista. En la búsqueda general, una línea sin equipo devuelve una referencia de línea.

### E2 · F02 · HU06–11

| Controller | Método y ruta | Mensaje de Application | Permiso y resultado | Reglas principales |
|---|---|---|---|---|
| Empleados | POST /api/empleados/busqueda | BuscarEmpleadosQuery | Lectura · legajo textual o nombre. | RN06, RN27 |
| Empleados | POST /api/empleados | RegistrarEmpleadoCommand | Gestión · 201, empleado sin crear acceso. | RN06 |
| Empleados | PUT /api/empleados/{id} | EditarEmpleadoCommand | Gestión · reemplazar datos actuales y auditar cambios. | RN06, RN29 |
| Empleados | POST /api/empleados/{id}/desactivacion | DesactivarEmpleadoCommand | Gestión · 204, baja lógica auditada. 409 si conserva titularidades vigentes. | RN06, RN29 |
| Empleados | GET /api/empleados/{id} | ConsultarEmpleadoQuery | Lectura · ficha e historial de titularidades, con límites por rol. Equipos a cargo en E3. | RN06, RN27 |
| Empleados | GET /api/empleados/{id}/lineas | ConsultarLineasEmpleadoQuery | Lectura · líneas vigentes, plan y equipo en uso si se conoce. | RN06, RN07, RN10 |
| Lineas | GET /api/lineas | ListarLineasQuery | Lectura · todas, con titular o sin asignar. | RN07, RN09 |
| Lineas | GET /api/lineas/{id} | ConsultarLineaQuery | Lectura · número, prestador, plan, titular y uso actual. | RN07, RN09, RN10 |
| Prestadores | GET /api/prestadores | ListarPrestadoresQuery | Lectura · catálogo paginado. | RN09 |
| Prestadores | POST /api/prestadores | RegistrarPrestadorCommand | Gestión · 201. | RN09, RN29 |
| Prestadores | PUT /api/prestadores/{id} | EditarPrestadorCommand | Gestión · actualizar nombre. | RN09, RN29 |
| Planes | GET /api/lineas/planes | ListarPlanesQuery | Lectura · catálogo por prestador. | RN09 |
| Planes | POST /api/planes | RegistrarPlanCommand | Gestión · 201, prestador y nombre de servicio. | RN09, RN29 |
| Planes | PUT /api/planes/{id} | EditarPlanCommand | Gestión · actualizar catálogo. | RN09, RN29 |
| Lineas | PUT /api/lineas/{id}/estado | CambiarEstadoLineaCommand | Gestión · solo estado del servicio. | RN09, RN29 |
| Lineas | POST /api/lineas | RegistrarLineaCommand | Gestión · 201. En la demo, plan inicial y titular opcionales e independientes según D02. | RN06, RN07, RN09 |
| Lineas | POST /api/lineas/{id}/asignaciones | AsignarLineaCommand | Gestión · primera asignación o transferencia explícita con titular anterior verificado. | RN07, RN08, RN10 |
| Lineas | POST /api/lineas/{id}/desasignacion | DesasignarLineaCommand | Gestión · cerrar titularidad y resolver el uso anterior. Mantener el plan en la demo. | RN08, RN09, RN10 |
| Lineas | POST /api/lineas/{id}/cambios-plan | CambiarPlanCommand | Gestión · abrir la primera vigencia o cerrar el plan anterior y abrir el nuevo sin modificar al titular. | RN09, RN10 |
| Lineas | POST /api/lineas/{id}/cambios-uso | CambiarUsoLineaCommand | Gestión · instalación, retiro o traslado independiente de otra gestión. | RN08, RN10 |
| Lineas | GET /api/lineas/{id}/historial | ConsultarHistorialLineaQuery | Lectura · vigencias de titular, plan y uso físico. | RN09, RN10, RN27 |

### E3 y E4 · F03, F04, F07 y F10 · HU12–23, HU36, HU44 y HU47

| Controller | Método y ruta | Mensaje de Application | Permiso y resultado | Reglas principales |
|---|---|---|---|---|
| Entregas | GET /api/entregas | ListarEntregasQuery | Lectura · período, SD, medio y pendientes. | RN05, RN27 |
| Entregas | GET /api/entregas/{id} | ConsultarEntregaQuery | Lectura · datos al salir y resultado del anterior si lo hubo. | RN05, RN11, RN12 |
| Entregas | POST /api/entregas | RegistrarEntregaCommand | Gestión · 201, entrega en mano y vínculos de la misma operación. | RN03, RN11, RN12 |
| Entregas | POST /api/entregas/lotes/revision | RevisarEntregasQuery | Gestión · validar destinatarios, restricciones y líneas por fila. | RN03, RN11, RN12, RN30 |
| Entregas | POST /api/entregas/lotes | RegistrarEntregasCommand | Gestión · 201, una entrega por fila, todas confirmadas juntas. | RN03, RN11, RN12, RN30 |
| Entregas | POST /api/entregas/despachos | RegistrarDespachoCommand | Gestión · 201. Salida en tránsito por correo interno o Jet Paq. | RN15 |
| Entregas | POST /api/entregas/{id}/recepcion | RegistrarRecepcionCommand | Gestión · 200. Carga manual de recepción y comienzo de la responsabilidad. | RN15 |
| Pendientes | GET /api/pendientes | ConsultarPendientesQuery | Lectura · total y filas de la misma consulta con enlace a la gestión. | RN12, RN19, RN21, RN24, RN27 |
| Devoluciones | GET /api/devoluciones/pendientes | ListarDevolucionesPendientesQuery | Lectura · especialización de pendientes de recambio. | RN12, RN13 |
| Devoluciones | POST /api/devoluciones | RegistrarDevolucionCommand | Gestión · 201, recepción real con asignación y recambio opcional. | RN12, RN13 |
| Devoluciones | POST /api/devoluciones/lotes/revision | RevisarDevolucionesQuery | Gestión · revisar asignaciones y destinos por fila. | RN13, RN30 |
| Devoluciones | POST /api/devoluciones/lotes | RegistrarDevolucionesCommand | Gestión · 201, recepción conjunta. | RN13, RN30 |
| Devoluciones | GET /api/devoluciones | ListarDevolucionesQuery | Lectura · documentos históricos. | RN13, RN27 |
| MotivosDevolucion | GET /api/motivos-devolucion | ListarMotivosDevolucionQuery | Lectura · catálogo. | RN13 |
| MotivosDevolucion | POST /api/motivos-devolucion | RegistrarMotivoDevolucionCommand | Gestión · crear. | RN13, RN29 |
| MotivosDevolucion | PUT /api/motivos-devolucion/{id} | EditarMotivoDevolucionCommand | Gestión · editar nombre. | RN13, RN29 |
| Incidentes | GET /api/incidentes | ListarIncidentesQuery | Lectura · incluye recuperaciones. | RN14, RN27 |
| Incidentes | POST /api/incidentes | RegistrarIncidenteCommand | Gestión · robo o extravío en una asignación. | RN14 |
| Incidentes | POST /api/incidentes/{id}/recuperacion | RegistrarRecuperacionCommand | Gestión · pasar a revisión. | RN14 |
| Traspasos | GET /api/traspasos | ListarTraspasosQuery | Lectura · documentos de línea y equipo. | RN27 |
| Traspasos | POST /api/traspasos | RegistrarTraspasoCommand | Gestión · traspaso individual o conjunto. | RN29, RN31 |

Un reemplazo entregado hoy puede dejar al anterior pendiente. Ese mismo día se registra una entrega y su vínculo con el anterior. El día en que efectivamente se recibe el anterior se registra la devolución. Son dos hechos distintos. Si se reciben y entregan en el mismo acto, el comando de entrega incluye el resultado y lo confirma junto con el recambio.

### E4 · F05 y F10 · HU24–30 y HU48

| Controller | Método y ruta | Mensaje de Application | Permiso y resultado | Reglas principales |
|---|---|---|---|---|
| Reparaciones | GET /api/reparaciones | ListarReparacionesQuery | Lectura · período, orden, cobertura y situación de orden y préstamo. | RN16, RN19, RN27 |
| Reparaciones | GET /api/reparaciones/{id} | ConsultarReparacionQuery | Lectura · original, préstamo e información permitida por perfil. | RN16, RN18, RN27 |
| Reparaciones | POST /api/reparaciones | IniciarReparacionCommand | Gestión · 201, orden y préstamo simultáneo opcional. | RN16, RN17 |
| Reparaciones | POST /api/reparaciones/lotes/revision | RevisarReparacionesQuery | Gestión · órdenes, originales y muletos sin colisiones. | RN16, RN17, RN30 |
| Reparaciones | POST /api/reparaciones/lotes | IniciarReparacionesCommand | Gestión · 201, una orden por unidad. | RN16, RN17, RN30 |
| Reparaciones | PATCH /api/reparaciones/{id}/gestion | ActualizarGestionReparacionCommand | Gestión · permiso, retiro, período, costos, FC, CECO, notas e informe. | RN18 |
| Reparaciones | POST /api/reparaciones/{id}/prestamos | RegistrarPrestamoCommand | Gestión · 201, préstamo posterior al ingreso. | RN03, RN17 |
| Reparaciones | POST /api/reparaciones/{id}/resolucion | ResolverReparacionCommand | Gestión · diagnóstico y fecha. Mantener el préstamo pendiente si sigue en uso. | RN19, RN20 |
| Reparaciones | POST /api/reparaciones/{id}/retorno-original | RegistrarRetornoOriginalCommand | Gestión · registrar regreso efectivo si ocurre después del diagnóstico. | RN19 |
| Reparaciones | POST /api/reparaciones/{id}/prestamos/{prestamoId}/cierre | CerrarPrestamoCommand | Gestión · devolución real o conversión autorizada. D04 y D06. | RN10, RN21 |
| Reparaciones | POST /api/reparaciones/{id}/devolucion-proveedor | DevolverAlProveedorCommand | Gestión · entrega efectiva al propietario, sujeta a D06. | RN22 |

### E5 · F06, F07 y F10 · HU31–35, HU37–39 y HU49–50

| Controller | Método y ruta | Mensaje de Application | Permiso y resultado | Reglas principales |
|---|---|---|---|---|
| CajasScrap | POST /api/scrap/derivaciones | DerivarAScrapCommand | Gestión · equipo, fecha y motivo. Queda pendiente de caja. | RN23 |
| CajasScrap | GET /api/scrap/cajas | ListarCajasQuery | Lectura · número, estado, fecha y cantidad. | RN24, RN27 |
| CajasScrap | GET /api/scrap/cajas/{id} | ConsultarCajaQuery | Lectura · cabecera y detalle por unidad. | RN24, RN27 |
| CajasScrap | POST /api/scrap/cajas | CrearCajaCommand | Gestión · 201, caja abierta con número único. | RN24 |
| CajasScrap | POST /api/scrap/cajas/{id}/equipos/revision | RevisarContenidoCajaQuery | Gestión · revisar elegibilidad y duplicados antes de incorporar. | RN24, RN30 |
| CajasScrap | POST /api/scrap/cajas/{id}/equipos | AgregarEquiposACajaCommand | Gestión · 201, una o varias filas con observaciones propias. | RN24, RN30 |
| CajasScrap | POST /api/scrap/cajas/{id}/equipos/{detalleId}/retiro | RetirarEquipoDeCajaCommand | Gestión · solo caja abierta. Conservar evidencia del ingreso y retiro. | RN25 |
| CajasScrap | POST /api/scrap/cajas/{id}/despacho | DespacharCajaCommand | Gestión · una fecha para todo el contenido y cierre indivisible. | RN26, RN31 |
| Reportes | GET /api/reportes/scrap/cajas/{id} | ObtenerListadoCajaQuery | Gestión · borrador si está abierta, copia del detalle fijado si se despachó. | RN26, RN27 |
| Reportes | POST /api/reportes/dispositivos | ObtenerReporteDispositivosQuery | Gestión · selección o filtro completo. D08. | RN27 |
| Reportes | POST /api/reportes/entregas | ObtenerReporteEntregasQuery | Gestión · selección o filtro por fecha de salida. D08. | RN27 |
| Reportes | POST /api/reportes/reparaciones | ObtenerReporteReparacionesQuery | Gestión · selección o filtro por fecha de ingreso. D08. | RN27 |

Los reportes devuelven una vista previa en JSON o un PDF según el formato solicitado y aprobado. Para cajas, la unidad documental es siempre la caja completa. La generación del archivo puede repetirse después de un fallo sin repetir el despacho.

## 3. Contratos que conviene cerrar primero

**Convenciones de entrada.** Los ID de ruta identifican recursos internos. IMEI, legajo, número de línea, SD, orden y caja viajan como texto. Una fecha de calendario conserva su significado local. Para cambios de vigencia, la propuesta es usar instantes con desplazamiento explícito y períodos con fin excluido. El servidor fija el momento del registro. Al migrar, una fecha desconocida se conserva como dato pendiente. Los campos opcionales ausentes en una actualización parcial conservan su valor. Admitir un valor vacío solo cuando esté permitido quitar el dato.

| Operación | Entrada de negocio | Qué controla el handler | Respuesta que usa React |
|---|---|---|---|
| RegistrarDispositivo | Modelo, IMEI principal, propietario, condición y evaluación. Uso opcional solo en revisión. Secundario, Fecha Claro, condición física, motivo y observaciones si se conocen. | Resolver marca y grupo desde el modelo. Verificar ambos IMEI en ambas posiciones. Aplicar F01. | Número interno generado (dispositivoId), ficha, estado resultante, movimiento inicial y operación. |
| ConsultarDispositivo | ID del equipo. | Aplicar alcance del perfil y resolver vínculos vigentes. | Modelo, grupo, IMEI, interno, propietario, Fecha Claro, condición, uso, estado, responsable actual y anterior, línea en uso, observaciones, motivo de disponibilidad vigente y acciones permitidas. |
| ConsultarHistorial | ID, página y tamaño. | Ordenar por fecha efectiva e ID. Relacionar cada movimiento con su propia gestión. | Total y movimientos con estado previo y posterior, responsable, uso de línea, motivo y referencias permitidas. |
| ActualizarObservaciones | Texto nuevo, motivo de corrección si cambia un valor existente y referencia de versión leída. | Controlar edición concurrente. Conservar anterior, nuevo, autor y momento sin generar una entrega o un cambio de estado. | Nota vigente y versión actualizada. El detalle administrativo se consulta por Auditoría. |
| DesasignarLinea | ID de línea, asignación vigente esperada, fecha efectiva y, si está instalada, decisión de retiro o línea de reemplazo. | Cerrar solo esa titularidad. Validar reemplazo del mismo empleado, vigente y sin uso incompatible. Conservar el responsable del equipo y los demás números. | Número liberado, vínculo cerrado, equipo y uso resultante. D02 mantiene abierta la política del plan. |
| RegistrarEntrega | SD opcional y repetible, instante, equipo, empleado, modalidad, receptor por empleado o texto, hasta una línea activa y observaciones. Anterior si es recambio. | Conservar las condiciones de stock y física al salir. Confirmar entrega, asignación, uso cuando corresponda, movimiento y auditoría en conjunto. | ID de entrega, referencias a las unidades, estado de cada una y pendiente del anterior cuando corresponda. |
| RegistrarDevolucion | Asignación vigente, fecha efectiva, motivo, destino y referencia de entrega si aplica. | Cerrar los vínculos físicos correspondientes. Conservar titularidad de la línea salvo acción explícita. Verificar aptitud antes de ofrecer. | Equipo, destino, movimiento y pendiente resuelto. |
| IniciarReparacion | Original, fecha, orden, falla, período informado, cobertura y observaciones si se conocen. Informar retiro de línea y préstamo solo si ocurren. | Conservar la situación al ingreso. Validar que el muleto sea otro equipo y esté disponible. Aplicar F05. | ID y número de orden, situación del original, del préstamo y de la línea. |
| DespacharCaja | ID de caja, fecha efectiva y versión del contenido revisado. | Revalidar caja abierta, contenido no vacío y elegibilidad. Fijar detalle, orden y observaciones. | Caja cerrada, fecha, cantidad y referencia del comprobante. |

La versión leída y la clave de reintento son metadatos técnicos del cliente. El operador no los escribe. Su soporte persistente requiere diseño antes de implementar. El cliente tampoco informa autor, estado resultante, costos calculados ni historial fabricado. El rol efectivo y las acciones autorizadas se evalúan en Application. La API convierte el resultado en HTTP y React lo presenta.

### Ejemplo de alta individual y resultado resumido

Solicitud de ejemplo a `POST /api/dispositivos`. Se presupone un modelo de prueba existente y una unidad cuya aptitud el operador verificó para préstamo. D03 debe confirmar el criterio de aptitud.

```json
{
  "modeloId": 8,
  "imeiPrincipal": "012345678901260",
  "imeiSecundario": "012345678901278",
  "propietario": "ARSA",
  "condicionStock": "Reacondicionado",
  "usoPermitido": "SoloMuleto",
  "evaluacion": "Apto",
  "observaciones": "Entregar con funda"
}
```

Respuesta 201 abreviada. La ficha completa se consulta con el ID y conserva ambas cadenas.

```json
{
  "operacionId": "demo-001",
  "dispositivoId": 41,
  "movimientoId": 90,
  "ficha": {
    "estadoOperativo": "Disponible",
    "responsableActual": null,
    "lineaEnUso": null,
    "observaciones": "Entregar con funda"
  }
}
```

### Ejemplo de cambio de número en el mismo equipo

El empleado ya tiene A y B. A está en el equipo 41. El operador elige desasignar A y dejar B instalada. Envía una solicitud a `POST /api/lineas/17/desasignacion`. La línea 17 es A, la 23 es B y la asignación 51 es la que se revisó en pantalla.

```json
{
  "asignacionId": 51,
  "fechaEfectiva": "2026-12-21T10:00:00-03:00",
  "uso": { "dispositivoId": 41, "accion": "Reemplazar", "lineaNuevaId": 23 }
}
```

Se cierra el uso de A y se abre el de B. Se conserva la titularidad de B, se cierra la de A y el teléfono sigue a cargo del mismo empleado. La entrega original conserva A. Si B pertenece a otro empleado o la asignación 51 ya cambió, responder 409 y conservar todas las relaciones previas. Para retirar A sin reemplazarla, la acción es `Retirar` y se omite `lineaNuevaId`. Cuando no hay uso físico se omite el objeto `uso`.

## 4. Reglas comunes de la API

- **Listados.** Aceptar página y tamaño, ordenar de manera estable y devolver elementos, página, tamaño y total. Combinar filtros del módulo. Para un informe elegir exactamente una fuente, IDs explícitos o filtros completos, sin limitarse a la página actual.
- **Lotes.** Enviar datos comunes y filas con posición original. Cada fila conserva sus observaciones, restricciones y referencias. La revisión devuelve problemas por fila, sin modificar datos. La confirmación recibe el conjunto final y lo valida otra vez. Una colisión invalida todo el conjunto. El resultado enlaza cada fila con su documento y comparte un identificador de operación.
- **Reintentos.** Propuesta para confirmaciones operativas mediante cabecera `Idempotency-Key`. El cliente genera una clave por intención confirmada. El servidor vincula operador, operación, clave y contenido. Repetir la misma solicitud devuelve las mismas referencias tras revalidar acceso. Con otro contenido devuelve 409. Si se perdió la respuesta, reenviar con la misma clave. Una SD puede agrupar varias unidades.
- **Errores.** Traducir el resultado de Application en un único punto de la API. Devolver ProblemDetails con un código estable, detalle entendible y errores por fila cuando proceda. Excluir datos restringidos y excepciones internas.
- **Autorización.** Validar el permiso del endpoint y el alcance de la proyección. Consulta accede a los datos operativos mínimos y no recibe informes técnicos, correos, costos, CECO ni auditorías. La interfaz oculta acciones según los permisos devueltos por el servidor.
- **Cambios relacionados.** Solo las gestiones de origen abren movimientos y cierran vigencias. La API no ofrece escrituras directas sobre Movimiento, Auditoría o una tabla de asignaciones genérica. No hay un endpoint universal de cambio de estado.

| HTTP | Ejemplo | Resultado visible |
|---|---|---|
| 400 | Formato de IMEI inválido o datos obligatorios ausentes. | Señalar campo y fila. |
| 401 | Sesión ausente, vencida o invalidada. | Requerir ingreso y descartar datos privados de la sesión. |
| 403 | Lectura autorizada, escritura prohibida. | Informar falta de permisos sin revelar otros datos. |
| 404 | ID inexistente o IMEI exacto sin coincidencia. | Mostrar que no se encontró el registro. |
| 409 | IMEI ocupado, doble entrega, versión desactualizada o choque de vínculos. | Conservar formulario y selección, refrescar la situación y volver a revisar. |
| 500 | Falla de persistencia durante la confirmación. | Revertir la operación antes de confirmar, devolver referencia técnica y resolver cualquier incertidumbre con la misma clave. |

## 5. Cómo revisar cada controller antes de implementarlo

| Revisión | Prueba propuesta |
|---|---|
| Ruta y separación | Verificar método, ruta, política y un único handler por acción. Ninguna referencia a repositorios o EF en controllers. |
| Contrato | Probar JSON válido e inválido, ceros iniciales y campos restringidos. Comprobar que una petición no pueda decidir el operador o forzar el estado. |
| Lectura | Abrir la ficha desde ambos IMEI y desde una caja sin crear movimientos. Comparar el resultado de Consulta con el de Operador. |
| Escritura | Probar éxito, rechazo de una regla de Application, conflicto de vigencias y fallo de auditoría. Comprobar el estado desde otra conexión en MySQL. |
| Reintento | Simular pérdida de respuesta y repetición idéntica, además del reuso de la clave con otro cuerpo. |
| Historia | Vincular cada prueba a una PA del [plan](Telefonia_Historias_MVP.md) o agregar el caso faltante antes de cerrar la historia. |

**Fuera del alcance actual.** Este documento no crea un proyecto, endpoints, migraciones, conectores de SharePoint ni un importador HTTP. SQL v2 sigue siendo una referencia. Requieren diseño previo la persistencia de auditoría, reintentos, versiones, fechas de resolución, préstamos, devoluciones independientes y contenido histórico de la caja.
