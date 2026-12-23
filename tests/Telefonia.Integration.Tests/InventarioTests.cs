using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Telefonia.Infrastructure.Persistence;
using Telefonia.Domain.Entidades;
using Xunit;

public partial class ApiTests
{
    private async Task VerificarInventario(IServiceProvider servicios, string admin, string operador, string consulta)
    {
        async Task<JsonElement> Peticion(string metodo, string ruta, object? datos = null, int esperado = 200,
            string? token = null, string? claveOperacion = null)
        {
            using var respuesta = await Enviar(metodo, ruta, datos, token ?? operador, claveOperacion);
            var texto = await respuesta.Content.ReadAsStringAsync();
            Assert.True((int)respuesta.StatusCode == esperado, $"{metodo} {ruta}: {(int)respuesta.StatusCode} {texto}");
            if (esperado >= 400 || texto.Length == 0) return default;
            return JsonSerializer.Deserialize<JsonElement>(texto);
        }

        var marca = await Peticion("POST", "marcas", new { nombre = "Demo" }, 201);
        var marcaId = marca.GetProperty("id").GetInt64();
        Assert.Equal(marcaId, (await Peticion("GET", "marcas", token: consulta))[0].GetProperty("id").GetInt64());
        await Peticion("PUT", $"marcas/{marcaId}", new { nombre = "Marca demo" });
        await Peticion("POST", "marcas", new { nombre = "Prohibida" }, 403, consulta);
        var modelo = await Peticion("POST", "modelos", new { marcaId, nombre = "A", grupo = "Tradicional" }, 201);
        var modeloId = modelo.GetProperty("id").GetInt64();
        await Peticion("PUT", $"modelos/{modeloId}", new { marcaId, nombre = "A1", grupo = "Tradicional" }, token: admin);
        Assert.Equal("A1", (await Peticion("GET", $"modelos?marcaId={marcaId}", token: consulta))[0].GetProperty("nombre").GetString());
        var opciones = await Peticion("GET", "dispositivos/opciones");
        Assert.Contains("Excelente", opciones.GetProperty("sugerenciasCondicionFisica").ToString());

        const string principal = "012345678901237", secundario = "012345678901245";
        var alta = new { modeloId, imeiPrincipal = principal, imeiSecundario = secundario,
            propietario = "Claro", condicionStock = "Usado", condicionFisica = "Pantalla rayada",
            fechaClaro = "2025-02-10", evaluacion = "EnRevision" };
        await Peticion("POST", "dispositivos", alta, 403, consulta);
        await Peticion("POST", "dispositivos", alta with { evaluacion = "Apto" }, 400);
        var resultado = await Peticion("POST", "dispositivos", alta, 201, claveOperacion: "alta-1");
        var ficha = resultado.GetProperty("ficha");
        var id = ficha.GetProperty("dispositivoId").GetInt64();
        var ruta = $"dispositivos/{id}";
        Assert.Equal("EnRevision", ficha.GetProperty("estadoOperativo").GetString());
        Assert.Equal("2025-02-10", ficha.GetProperty("fechaClaro").GetString());
        Assert.Equal("Pantalla rayada", ficha.GetProperty("condicionFisica").GetString());
        var repetida = await Peticion("POST", "dispositivos", alta, 201, claveOperacion: "alta-1");
        Assert.Equal(id, repetida.GetProperty("ficha").GetProperty("dispositivoId").GetInt64());
        await Peticion("POST", "dispositivos", alta with { condicionFisica = "Otra" }, 409, claveOperacion: "alta-1");
        foreach (var imei in new[] { principal, secundario })
        {
            var vista = await Peticion("POST", "dispositivos/busqueda-imei", new { imei }, token: consulta);
            Assert.Equal(id, vista.GetProperty("dispositivoId").GetInt64());
            Assert.Equal(principal, vista.GetProperty("imeiPrincipal").GetString());
            Assert.Equal("2025-02-10", vista.GetProperty("fechaClaro").GetString());
            Assert.DoesNotContain("Habilitar", vista.GetProperty("acciones").ToString());
        }
        Assert.Equal(1, (await Peticion("GET", "dispositivos")).GetProperty("total").GetInt32());
        Assert.Equal(0, (await Peticion("GET", "dispositivos/disponibles")).GetProperty("total").GetInt32());
        Assert.Equal(1, (await Peticion("GET", ruta + "/historial")).GetArrayLength());
        var habilitar = new { version = 1, usoPermitido = "SoloMuleto", motivo = "Revisado" };
        await Peticion("POST", ruta + "/habilitacion", habilitar, 403, consulta);
        await Peticion("POST", ruta + "/habilitacion", habilitar, claveOperacion: "habilitar");
        await Peticion("POST", ruta + "/habilitacion", habilitar, claveOperacion: "habilitar");
        Assert.Equal(1, (await Peticion("GET", "dispositivos/disponibles?modalidad=Prestamo")).GetProperty("total").GetInt32());
        Assert.Equal(1, (await Peticion("GET", "dispositivos/disponibles")).GetProperty("total").GetInt32());
        Assert.Equal(0, (await Peticion("GET", "dispositivos/disponibles?modalidad=Entrega")).GetProperty("total").GetInt32());
        var nota = new { version = 2, observaciones = "Revisar funda", motivo = "Aclaración" };
        await Peticion("PATCH", ruta + "/observaciones", nota);
        await Peticion("PATCH", ruta + "/observaciones", nota, 409);
        var actual = await Peticion("GET", ruta, token: consulta);
        Assert.Equal("Revisado", actual.GetProperty("motivoDisponibilidad").GetString());
        Assert.Equal("Revisar funda", actual.GetProperty("observaciones").GetString());
        Assert.Equal(2, (await Peticion("GET", ruta + "/historial", token: consulta)).GetArrayLength());

        object Lote(string segundo) => new { modeloId, propietario = "ARSA", condicionStock = "Reacondicionado",
            evaluacion = "Apto", usoPermitido = "Ambos", filas = new object[] {
                new { imeiPrincipal = "012345678901252", observaciones = "Uno", motivo = "Ingreso" },
                new { imeiPrincipal = "012345678901253", imeiSecundario = segundo, observaciones = "Dos" }
            } };
        var erroneo = Lote("012345678901252");
        var revision = await Peticion("POST", "dispositivos/lotes/revision", erroneo);
        Assert.False(revision.GetProperty("valido").GetBoolean());
        Assert.All(revision.GetProperty("filas").EnumerateArray(), fila => Assert.True(fila.GetProperty("errores").GetArrayLength() > 0));
        await Peticion("POST", "dispositivos/lotes", new { cantidad = 2, lote = Lote(principal) }, 409);
        Assert.Equal(1, (await Peticion("GET", "dispositivos")).GetProperty("total").GetInt32());
        var lote = Lote("012345678901254");
        Assert.True((await Peticion("POST", "dispositivos/lotes/revision", lote)).GetProperty("valido").GetBoolean());
        await Peticion("POST", "dispositivos/lotes", new { cantidad = 1, lote }, 400);
        var confirmado = await Peticion("POST", "dispositivos/lotes", new { cantidad = 2, lote }, 201, claveOperacion: "caja-1");
        var filas = confirmado.GetProperty("filas");
        Assert.Equal("Uno", filas[0].GetProperty("ficha").GetProperty("observaciones").GetString());
        Assert.Equal("Dos", filas[1].GetProperty("ficha").GetProperty("observaciones").GetString());
        var reenvio = await Peticion("POST", "dispositivos/lotes", new { cantidad = 2, lote }, 201, claveOperacion: "caja-1");
        Assert.Equal(confirmado.GetProperty("operacionId").GetGuid(), reenvio.GetProperty("operacionId").GetGuid());
        var disponibles = await Peticion("GET", "dispositivos/disponibles?modalidad=Entrega&usoPermitido=Ambos");
        Assert.Equal(2, disponibles.GetProperty("total").GetInt32());
        Assert.All(disponibles.GetProperty("equipos").EnumerateArray(), equipo =>
        {
            Assert.True(equipo.GetProperty("admiteEntrega").GetBoolean());
            Assert.True(equipo.GetProperty("admitePrestamo").GetBoolean());
            Assert.Equal(JsonValueKind.Null, equipo.GetProperty("fechaClaro").ValueKind);
        });
        var bitacora = await Peticion("GET", "auditoria/cambios?modulo=Inventario", token: admin);
        Assert.Equal(2, bitacora.EnumerateArray().Count(x => x.GetProperty("operacionId").GetGuid() == confirmado.GetProperty("operacionId").GetGuid()));
        var paginada = await Peticion("GET", $"dispositivos?modeloId={modeloId}&propietario=ARSA&tamano=1");
        Assert.Equal(2, paginada.GetProperty("total").GetInt32());
        Assert.Equal(1, paginada.GetProperty("equipos").GetArrayLength());

        var a = alta with { imeiPrincipal = "012345678901260", imeiSecundario = "012345678901261" };
        var b = alta with { imeiPrincipal = "012345678901262", imeiSecundario = a.imeiPrincipal };
        var carrera = await Task.WhenAll(Enviar("POST", "dispositivos", a, admin), Enviar("POST", "dispositivos", b, operador));
        Assert.Equal(new[] { 201, 409 }, carrera.Select(r => (int)r.StatusCode).Order());

        await using var scope = servicios.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(4, await db.Set<Dispositivo>().CountAsync());
        Assert.Equal(5, await db.Set<Movimiento>().CountAsync());
        var previas = await db.Set<Auditoria>().CountAsync();
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE Movimiento ADD CONSTRAINT falla_mov CHECK (Motivo <> 'FallaMovimiento')");
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE AuditoriaDetalle ADD CONSTRAINT falla_aud CHECK (Despues <> 'FallaAuditoria')");
        foreach (var motivo in new[] { "FallaMovimiento", "FallaAuditoria" })
        {
            var rechazado = new { modeloId, propietario = "ARSA", condicionStock = "Nuevo", evaluacion = "EnRevision",
                filas = new[] { new { imeiPrincipal = "012345678901280", motivo = "Bien" }, new { imeiPrincipal = "012345678901281", motivo } } };
            await Peticion("POST", "dispositivos/lotes", new { cantidad = 2, lote = rechazado }, 500);
            Assert.Equal(4, await db.Set<Dispositivo>().CountAsync());
            Assert.Equal(5, await db.Set<Movimiento>().CountAsync());
            Assert.Equal(previas, await db.Set<Auditoria>().CountAsync());
        }
    }
}
