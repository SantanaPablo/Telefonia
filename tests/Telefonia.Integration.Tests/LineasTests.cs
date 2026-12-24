using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Telefonia.Domain.Entidades;
using Telefonia.Infrastructure.Persistence;
using Xunit;

public partial class ApiTests
{
    private async Task VerificarLineas(IServiceProvider servicios, string admin, string operador, string consulta)
    {
        async Task<JsonElement> Api(string ruta, object? datos = null, int codigo = 200, string? token = null,
            string? intento = null, string? verbo = null)
        {
            using var r = await Enviar(verbo ?? (datos == null ? "GET" : "POST"), ruta, datos, token ?? operador, intento);
            var texto = await r.Content.ReadAsStringAsync();
            Assert.True((int)r.StatusCode == codigo, $"{ruta} esperaba {codigo}, recibió {r.StatusCode} {texto}");
            return texto == "" || codigo >= 400 ? default : JsonSerializer.Deserialize<JsonElement>(texto);
        }
        async Task<long> Alta(string ruta, object datos) => (await Api(ruta, datos, 201)).GetProperty("id").GetInt64();
        async Task<long> Asignacion(long id) => (await Api($"lineas/{id}")).GetProperty("titular").GetProperty("asignacionId").GetInt64();

        await using var scope = servicios.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var cuentas = await db.Set<Usuario>().CountAsync();
        var dispositivoId = await db.Set<Dispositivo>().MinAsync(x => x.Id);
        var persona = new { legajo = "0001", nombre = "Ana", apellido = "Prueba", correo = "ana@example.invalid", sector = "SectorUno" };
        await Api("empleados", persona, 403, consulta);
        var empleadoId = await Alta("empleados", persona);
        await Api("empleados", persona, 409);
        await Api("empleados", persona with { legajo = "03", correo = "mal" }, 400);
        Assert.Equal(cuentas, await db.Set<Usuario>().CountAsync());
        var ficha = $"empleados/{empleadoId}";
        await Api(ficha, persona with { sector = "SectorDos" }, verbo: "PUT");
        Assert.Contains("SectorDos", (await Api(ficha)).ToString());
        var busqueda = await Api("empleados/busqueda", new { texto = "Ana" }, token: consulta);
        Assert.Contains("0001", busqueda.ToString());
        Assert.DoesNotContain("correo", busqueda.ToString());
        Assert.DoesNotContain("SectorDos", (await Api(ficha, token: consulta)).ToString());

        var prestadorId = await Alta("prestadores", new { nombre = "Claro" });
        var planId = await Alta("planes", new { prestadorId, nombreServicio = "Inicial" });
        var segundo = await Alta("planes", new { prestadorId, nombreServicio = "Plus" });
        await Api($"prestadores/{prestadorId}", new { nombre = "Claro Demo" }, verbo: "PUT");
        await Api($"planes/{segundo}", new { prestadorId, nombreServicio = "Plus Demo" }, verbo: "PUT");
        await Api($"planes/{segundo}", new { prestadorId = 99999, nombreServicio = "No existe" }, 404, verbo: "PUT");
        Assert.Equal(2, (await Api($"lineas/planes?prestadorId={prestadorId}")).GetProperty("total").GetInt32());
        await Api("prestadores");
        var t = new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero);
        var alta = new { numero = "1144445555", estadoServicio = "Activa", empleadoId, fechaEfectiva = t,
            uso = new { esEquipoPropio = true, descripcionEquipoPropio = "Modelo ficticio" } };
        await Api("lineas", alta with { numero = "+541144445555" }, 400);
        var primera = await Api("lineas", alta, 201, intento: "alta-A");
        Assert.Equal(primera.ToString(), (await Api("lineas", alta, 201, intento: "alta-A")).ToString());
        await Api("lineas", alta with { numero = "1144445554" }, 409, intento: "alta-A");
        await Api("lineas", alta, 409);
        var a = primera.GetProperty("id").GetInt64();
        var ruta = $"lineas/{a}";
        Assert.Equal(JsonValueKind.Null, (await Api(ruta)).GetProperty("plan").ValueKind);
        await Api(ruta + "/cambios-plan", new { planId, fechaEfectiva = t });
        await Api(ruta + "/cambios-plan", new { planId = segundo, fechaEfectiva = t.AddDays(1) });
        await Api(ruta + "/cambios-plan", new { planId, fechaEfectiva = t.AddHours(1) }, 409);
        Assert.Contains("Inicial", (await Api(ruta + "?fecha=2025-02-01T23:59:59.999999Z")).ToString());
        var frontera = await Api(ruta + "?fecha=2025-02-02T00:00:00Z");
        Assert.Contains("Plus", frontera.ToString());
        Assert.Contains("Modelo ficticio", frontera.ToString());
        var b = await Alta("lineas", new { numero = "1144445556", estadoServicio = "Suspendida", empleadoId, fechaEfectiva = t });
        await Api($"lineas/{b}/cambios-plan", new { planId, fechaEfectiva = t.AddHours(12) });
        Assert.Equal(2, (await Api(ficha + "/lineas")).GetProperty("total").GetInt32());
        await Api(ficha + "/desactivacion", new { }, 409);
        var cierre = new { asignacionId = await Asignacion(a), fechaEfectiva = t.AddDays(2) };
        await Api(ruta + "/desasignacion", cierre, 409);
        await Api(ruta + "/desasignacion", new { cierre.asignacionId, cierre.fechaEfectiva, uso = new { accion = "Retirar" } });
        Assert.Contains("Plus", (await Api(ruta)).ToString());
        await Api(ficha + "/desactivacion", new { }, 409);
        await Api($"lineas/{b}/desasignacion", new { asignacionId = await Asignacion(b), cierre.fechaEfectiva });
        var sinTitular = await Api($"lineas/{b}");
        Assert.Contains("Inicial", sinTitular.ToString());
        Assert.Contains("Suspendida", sinTitular.ToString());
        await Api(ficha + "/desactivacion", new { }, 204);
        Assert.False((await Api(ficha)).GetProperty("activo").GetBoolean());
        Assert.Equal(2, (await Api(ficha, token: consulta)).GetProperty("asignaciones").GetArrayLength());
        Assert.Equal(2, (await Api("lineas?asignada=false")).GetProperty("total").GetInt32());
        Assert.Equal(2, (await Api(ficha + "/lineas?fecha=2025-02-01T12:00:00Z")).GetProperty("total").GetInt32());
        var historia = await Api(ruta + "/historial", token: consulta);
        Assert.DoesNotContain("correo", historia.ToString());
        Assert.Equal(2, historia.GetProperty("planes").GetArrayLength());
        Assert.Contains("Activo", (await Api($"auditoria/cambios?accion=DesactivarEmpleado&referencia={empleadoId}", token: admin)).ToString());
        var nueva = new { empleadoId, fechaEfectiva = t.AddDays(3) };
        await Api(ruta + "/asignaciones", nueva, 409);
        var otro = await Alta("empleados", persona with { legajo = "0002" });
        var tercero = await Alta("empleados", persona with { legajo = "0003" });
        await Api(ruta + "/asignaciones", nueva with { empleadoId = otro, fechaEfectiva = t.AddHours(1) }, 409);
        await Api(ruta + "/asignaciones", nueva with { empleadoId = otro });
        await Api($"lineas/{b}/asignaciones", nueva with { empleadoId = otro });
        await Api($"lineas/{b}/estado", new { estadoServicio = "Activa" }, verbo: "PUT");
        var instalar = new { destino = new { dispositivoId }, fechaEfectiva = t.AddDays(4) };
        await Api(ruta + "/cambios-uso", instalar);
        await Api($"lineas/{b}/cambios-uso", instalar);
        var reemplazo = new { asignacionId = await Asignacion(a), fechaEfectiva = t.AddDays(6),
            uso = new { accion = "Reemplazar", dispositivoId, lineaNuevaId = b } };
        var cuarto = await Alta("empleados", persona with { legajo = "0004" });
        var ajena = await Alta("lineas", new { numero = "1144445559", estadoServicio = "Activa", empleadoId = cuarto, fechaEfectiva = t });
        await Api(ruta + "/desasignacion", reemplazo with { uso = reemplazo.uso with { lineaNuevaId = ajena } }, 409);
        await Api(ruta + "/desasignacion", reemplazo, 409);
        Assert.Equal(reemplazo.asignacionId, await Asignacion(a));
        var usoId = (await Api($"lineas/{b}")).GetProperty("uso").GetProperty("usoId").GetInt64();
        await Api($"lineas/{b}/cambios-uso", new { usoId, fechaEfectiva = t.AddDays(5) });
        var comprobante = await Api(ruta + "/desasignacion", reemplazo, intento: "reemplazo");
        Assert.Equal(alta.numero, comprobante.GetProperty("numero").GetString());
        Assert.Equal(b, comprobante.GetProperty("lineaNuevaId").GetInt64());
        Assert.Equal(comprobante.ToString(), (await Api(ruta + "/desasignacion", reemplazo, intento: "reemplazo")).ToString());
        Assert.Equal(dispositivoId, (await Api($"lineas/{b}")).GetProperty("uso").GetProperty("dispositivoId").GetInt64());
        var transferir = new { asignacionId = await Asignacion(ajena), empleadoId = otro, fechaEfectiva = t.AddDays(7) };
        var cambios = await Task.WhenAll(
            Enviar("POST", $"lineas/{ajena}/asignaciones", transferir, admin),
            Enviar("POST", $"lineas/{ajena}/asignaciones", transferir with { fechaEfectiva = t.AddDays(8) }, operador));
        Assert.Equal(new[] { 200, 409 }, cambios.Select(r => (int)r.StatusCode).Order());
        var titulares = (await Api($"lineas/{ajena}/historial")).GetProperty("titulares");
        Assert.Equal(2, titulares.GetArrayLength());
        Assert.Equal(titulares[0].GetProperty("hasta").GetDateTime(), titulares[1].GetProperty("desde").GetDateTime());
        Assert.Equal(otro, titulares[1].GetProperty("empleado").GetProperty("empleadoId").GetInt64());

        var libre = await Alta("lineas", new { numero = "1144445557", estadoServicio = "Activa" });
        var carrera = await Task.WhenAll(Enviar("POST", $"empleados/{tercero}/desactivacion", null, admin),
            Enviar("POST", $"lineas/{libre}/asignaciones", nueva with { empleadoId = tercero }, operador));
        Assert.Equal(1, carrera.Count(x => x.IsSuccessStatusCode));
        Assert.Contains(carrera, x => (int)x.StatusCode == 409);
        Assert.Equal((await Api($"empleados/{tercero}")).GetProperty("activo").GetBoolean(),
            (await Api($"lineas/{libre}")).GetProperty("titular").ValueKind != JsonValueKind.Null);
        await Api("lineas", alta with { numero = "1144445558", empleadoId = otro,
            uso = alta.uso with { descripcionEquipoPropio = "FallaAuditoria" } }, 500);
        Assert.False(await db.Set<Linea>().AnyAsync(x => x.Numero == "1144445558"));
        Assert.Equal(4, await db.Set<Dispositivo>().CountAsync());
        Assert.Equal(5, await db.Set<Movimiento>().CountAsync());
    }
}
