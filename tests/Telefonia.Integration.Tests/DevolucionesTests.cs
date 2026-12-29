using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Telefonia.Domain.Entidades;
using Telefonia.Infrastructure.Persistence;
using Xunit;

public partial class ApiTests
{
    private async Task VerificarDevoluciones(IServiceProvider servicios, string admin, string operador, string consulta)
    {
        await using var scope = servicios.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        async Task<JsonElement> Api(string ruta, object? datos = null, int estado = 200, string? token = null,
            string? clave = null, string? metodo = null)
        {
            using var r = await Enviar(metodo ?? (datos == null ? "GET" : "POST"), ruta, datos, token ?? operador, clave);
            var texto = await r.Content.ReadAsStringAsync();
            Assert.True((int)r.StatusCode == estado, $"{ruta} esperaba {estado}, recibió {r.StatusCode} {texto}");
            return estado >= 400 || texto.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(texto);
        }
        async Task<long> Alta(string ruta, object datos) => (await Api(ruta, datos, 201)).GetProperty("id").GetInt64();
        var modeloId = await db.Set<Modelo>().MinAsync(x => x.Id);
        async Task<long> Equipo(int n) => (await Api("dispositivos", new
        {
            modeloId, propietario = "Claro", condicionStock = "Nuevo", usoPermitido = "Ambos", evaluacion = "Apto",
            imeiPrincipal = $"4000000000000{n:D2}", imeiSecundario = $"5000000000000{n:D2}", observaciones = "Original"
        }, 201)).GetProperty("ficha").GetProperty("dispositivoId").GetInt64();
        async Task<long> Entregar(long dispositivoId, long empleadoId, long? anteriorId = null, string modalidad = "Entrega")
        {
            await Api("entregas", new { dispositivoId, empleadoId, fechaSalida = DateTimeOffset.UtcNow, modalidad, anteriorId }, 201);
            return await db.Set<AsignacionDispositivo>().Where(x => x.DispositivoId == dispositivoId && x.Hasta == null)
                .Select(x => x.Id).SingleAsync();
        }
        async Task<string?> Estado(long id) => (await Api($"dispositivos/{id}")).GetProperty("estadoOperativo").GetString();
        var empleadoId = await Alta("empleados", new { legajo = "E401", nombre = "Uno", apellido = "Prueba" });
        var otro = await Alta("empleados", new { legajo = "E402", nombre = "Dos", apellido = "Prueba" });
        var planId = await db.Set<PlanServicio>().MinAsync(x => x.Id);
        async Task<long> Linea(long dispositivoId, string numero) => await Alta("lineas",
            new { empleadoId, planId, estadoServicio = "Activa", numero, uso = new { dispositivoId } });
        async Task<long> Titular(long id) => (await Api($"lineas/{id}")).GetProperty("titular").GetProperty("asignacionId").GetInt64();

        await Api("motivos-devolucion", new { nombre = "Demo" }, 403, consulta);
        var motivoId = await Alta("motivos-devolucion", new { nombre = "Recambio" });
        var datos = new { motivoId, destino = "Disponible", condicionStock = "Usado", usoPermitido = "Ambos",
            condicionFisica = "Buena", sd = "SD401", observaciones = "Nota privada" };
        var a = await Equipo(1);
        var b = await Equipo(2);
        var c = await Equipo(3);
        var asignacionId = await Entregar(a, empleadoId);
        var numero = await Linea(a, "1141111101");
        var usoAnteriorId = (await Api($"lineas/{numero}")).GetProperty("uso").GetProperty("usoId").GetInt64();
        await Api("entregas", new { dispositivoId = b, empleadoId, fechaSalida = DateTimeOffset.UtcNow, modalidad = "Entrega",
            lineaId = numero, usoAnteriorId, anteriorId = a }, 201);
        var devolver = new { dispositivoId = a, asignacionId, fechaDevolucion = DateTimeOffset.UtcNow, datos };
        await Api("devoluciones", devolver, 403, consulta);
        var recibo = await Api("devoluciones", devolver, 201, clave: "dev1");
        Assert.Equal(recibo.ToString(), (await Api("devoluciones", devolver, 201, clave: "dev1")).ToString());
        await Api("devoluciones", devolver with { datos = datos with { sd = "Otra" } }, 409, clave: "dev1");
        await Api("devoluciones", devolver, 409);
        Assert.Equal(b, (await Api($"lineas/{numero}")).GetProperty("uso").GetProperty("dispositivoId").GetInt64());
        Assert.Equal("Disponible", await Estado(a));
        await Api($"motivos-devolucion/{motivoId}", new { nombre = "Fin de préstamo" }, metodo: "PUT");
        var historica = await Api("devoluciones?sd=SD401", token: consulta);
        Assert.Contains("Recambio", historica.ToString());
        Assert.DoesNotContain("Nota privada", historica.ToString());
        var siguiente = await Entregar(a, otro);
        Assert.Equal(0, (await Api($"devoluciones/pendientes?empleadoId={otro}")).GetProperty("total").GetInt32());
        var simultanea = await Api("entregas", new { dispositivoId = c, empleadoId = otro, modalidad = "Entrega",
            anteriorId = a, fechaSalida = DateTimeOffset.UtcNow, devolucionAnterior = datos with { usoPermitido = "SoloMuleto" } }, 201);
        Assert.False(simultanea.GetProperty("filas")[0].GetProperty("anteriorPendiente").GetBoolean());
        Assert.Equal(2, await db.Set<Devolucion>().CountAsync(x => x.DispositivoId == a));
        Assert.True(await db.Set<Devolucion>().AnyAsync(x => x.AsignacionId == siguiente));
        Assert.False((await Api($"dispositivos/{a}")).GetProperty("admiteEntrega").GetBoolean());
        var prestamo = await Entregar(a, otro, modalidad: "Prestamo");
        var asignacionC = await db.Set<AsignacionDispositivo>().Where(x => x.DispositivoId == c).Select(x => x.Id).SingleAsync();
        await Api($"empleados/{otro}/desactivacion", new { }, 204);
        var filas = new[]
        {
            new { asignacionId = prestamo, imei = "500000000000001", fechaDevolucion = DateTimeOffset.UtcNow, datos = datos with { destino = "Reparacion" } },
            new { asignacionId = asignacionC, imei = "400000000000003", fechaDevolucion = DateTimeOffset.UtcNow, datos = datos with { destino = "Scrap" } }
        };
        Assert.True((await Api("devoluciones/lotes/revision", filas)).GetProperty("valido").GetBoolean());
        var duplicadas = new[] { filas[0], filas[0] with { imei = "400000000000001" } };
        Assert.False((await Api("devoluciones/lotes/revision", duplicadas)).GetProperty("valido").GetBoolean());
        await Api("devoluciones/lotes", new { cantidad = 2, filas = duplicadas }, 409);
        await Api("devoluciones/lotes", new { cantidad = 2, filas = new[] { filas[0], filas[1] with { datos = datos with { sd = "FallaAuditoria" } } } }, 500);
        Assert.Equal("Asignado", await Estado(a));
        await Api("devoluciones/lotes", new { cantidad = 2, filas }, 201);
        Assert.Equal("EnReparacion", await Estado(a));
        Assert.Equal("PendienteScrap", await Estado(c));
        Assert.Equal(0, (await Api($"devoluciones/pendientes?empleadoId={otro}")).GetProperty("total").GetInt32());

        var ab = await db.Set<AsignacionDispositivo>().Where(x => x.DispositivoId == b).Select(x => x.Id).SingleAsync();
        var robo = new { dispositivoId = b, asignacionId = ab, tipo = "Robo", sd = "SD402" };
        await Api("incidentes", robo, 403, consulta);
        await Api("incidentes", robo, 201);
        Assert.Equal("Robado", await Estado(b));
        Assert.False(await db.Set<Devolucion>().AnyAsync(x => x.DispositivoId == b));
        Assert.False(await db.Set<AsignacionDispositivo>().AnyAsync(x => x.DispositivoId == b && x.Hasta == null));
        var linea = await Api($"lineas/{numero}");
        Assert.Equal(JsonValueKind.Null, linea.GetProperty("uso").ValueKind);
        Assert.Equal("Activa", linea.GetProperty("estadoServicio").GetString());
        Assert.Equal(planId, linea.GetProperty("plan").GetProperty("plan").GetProperty("planId").GetInt64());
        var incidente = (await Api("incidentes?sd=SD402")).GetProperty("elementos")[0].GetProperty("id").GetInt64();
        var recuperar = new { fecha = DateTimeOffset.UtcNow };
        var recuperado = await Api($"incidentes/{incidente}/recuperacion", recuperar, 201, clave: "recuperar");
        Assert.Equal(recuperado.ToString(), (await Api($"incidentes/{incidente}/recuperacion", recuperar, 201, clave: "recuperar")).ToString());
        Assert.Equal(1, (await Api($"incidentes?operacionId={recuperado.GetProperty("operacionId").GetGuid()}")).GetProperty("total").GetInt32());
        await Api($"incidentes/{incidente}/recuperacion", recuperar, 409);
        Assert.Equal("EnRevision", await Estado(b));

        var d = await Equipo(4);
        var ad = await Entregar(d, empleadoId);
        var numeroD = await Linea(d, "1141111102");
        var elEquipo = new { dispositivoId = d, asignacionId = ad };
        var conjunto = new { equipo = elEquipo, linea = new { lineaId = numeroD, asignacionId = await Titular(numeroD) },
            destinatarioExterno = "Otra persona", fecha = DateTimeOffset.UtcNow, sd = "SD403" };
        await Api("traspasos", conjunto, 403, consulta);
        await Api("traspasos", conjunto with { linea = conjunto.linea with { asignacionId = 999999 } }, 409);
        Assert.Equal("Asignado", await Estado(d));
        await Api("traspasos", conjunto, 201);
        Assert.Equal("Transferido", await Estado(d));
        var particular = await Api($"lineas/{numeroD}");
        Assert.False(particular.GetProperty("corporativa").GetBoolean());
        Assert.Equal(JsonValueKind.Null, particular.GetProperty("plan").ValueKind);
        Assert.Equal("Activa", particular.GetProperty("estadoServicio").GetString());
        await Api($"lineas/{numeroD}/asignaciones", new { empleadoId, fechaEfectiva = DateTimeOffset.UtcNow }, 409);
        Assert.Equal(2, (await Api("traspasos?sd=SD403")).GetProperty("total").GetInt32());
        Assert.DoesNotContain("Otra persona", (await Api("traspasos?sd=SD403", token: consulta)).ToString());
        var e = await Equipo(5);
        var ae = await Entregar(e, empleadoId);
        var numeroE = await Linea(e, "1141111103");
        await Api("traspasos", new { equipo = new { dispositivoId = e, asignacionId = ae, lineasEnEquipoPropio = new[] { numeroE } },
            destinatarioId = empleadoId, fecha = DateTimeOffset.UtcNow }, 201);
        Assert.True((await Api($"lineas/{numeroE}")).GetProperty("uso").GetProperty("esEquipoPropio").GetBoolean());
        await Api("traspasos", new { linea = new { lineaId = numero, asignacionId = await Titular(numero) },
            destinatarioId = empleadoId, fecha = DateTimeOffset.UtcNow }, 201);
        Assert.False((await Api($"lineas/{numero}")).GetProperty("corporativa").GetBoolean());

        var g = await Equipo(7);
        var ag = await Entregar(g, empleadoId);
        var h = await Equipo(8);
        var envio = await Api("entregas/despachos", new { dispositivoId = h, empleadoId, anteriorId = g,
            modalidad = "Entrega", medio = "CorreoInterno", fechaSalida = DateTimeOffset.UtcNow }, 201);
        var envioId = envio.GetProperty("filas")[0].GetProperty("entregaId").GetInt64();
        await Api("devoluciones", devolver with { dispositivoId = g, asignacionId = ag, fechaDevolucion = DateTimeOffset.UtcNow }, 201);
        var recepcion = new { fechaRecepcion = DateTimeOffset.UtcNow };
        var recibida = await Api($"entregas/{envioId}/recepcion", recepcion, clave: "recepcion41");
        Assert.False(recibida.GetProperty("filas")[0].GetProperty("anteriorPendiente").GetBoolean());
        Assert.Equal(recibida.ToString(), (await Api($"entregas/{envioId}/recepcion", recepcion, clave: "recepcion41")).ToString());
        Assert.Equal("Disponible", await Estado(g));
        var ah = await db.Set<AsignacionDispositivo>().Where(x => x.DispositivoId == h).Select(x => x.Id).SingleAsync();
        var perdido = await Api("incidentes", new { dispositivoId = h, asignacionId = ah, tipo = "Extravio", sd = "SD411" }, 201);
        Assert.True(perdido.GetProperty("referencias")[0].GetProperty("id").GetInt64() > 0);
        Assert.Equal("Extraviado", await Estado(h));
        Assert.Contains("SD411", (await Api($"dispositivos/{h}/historial")).ToString());
        var f = await Equipo(6);
        var af = await Entregar(f, empleadoId);
        var extravio = new { dispositivoId = f, asignacionId = af, tipo = "Extravio" };
        var carrera = await Task.WhenAll(Enviar("POST", "incidentes", extravio, admin),
            Enviar("POST", "devoluciones", devolver with { dispositivoId = f, asignacionId = af, fechaDevolucion = DateTimeOffset.UtcNow }, operador));
        Assert.Equal(new[] { 201, 409 }, carrera.Select(x => (int)x.StatusCode).Order());
        Assert.Equal(1, await db.Set<Devolucion>().CountAsync(x => x.DispositivoId == f) +
            await db.Set<IncidenteDispositivo>().CountAsync(x => x.DispositivoId == f));
    }
}
