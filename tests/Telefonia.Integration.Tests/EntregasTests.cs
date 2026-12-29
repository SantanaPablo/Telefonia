using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Telefonia.Domain.Entidades;
using Telefonia.Infrastructure.Persistence;
using Xunit;

public partial class ApiTests
{
    private async Task VerificarEntregas(IServiceProvider servicios, string admin, string operador, string consulta)
    {
        await using var scope = servicios.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        async Task<JsonElement> Api(string ruta, object? datos = null, int esperado = 200,
            string? token = null, string? clave = null)
        {
            using var respuesta = await Enviar(datos == null ? "GET" : "POST", ruta, datos, token ?? operador, clave);
            var texto = await respuesta.Content.ReadAsStringAsync();
            Assert.True((int)respuesta.StatusCode == esperado, $"{ruta} esperaba {esperado}, recibió {respuesta.StatusCode} {texto}");
            return esperado >= 400 || texto.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(texto);
        }
        var modeloId = await db.Set<Modelo>().MinAsync(x => x.Id);
        async Task<long> Alta(int n, string uso = "Ambos")
        {
            var res = await Api("dispositivos", new { modeloId, propietario = "ARSA", condicionStock = "Nuevo",
                condicionFisica = "Excelente", evaluacion = "Apto", usoPermitido = uso, observaciones = "Nota general",
                imeiPrincipal = $"1111111111111{n:D2}", imeiSecundario = $"2222222222222{n:D2}" }, 201);
            return res.GetProperty("ficha").GetProperty("dispositivoId").GetInt64();
        }
        async Task<long> Persona(string legajo) => (await Api("empleados", new { legajo, nombre = "Demo", apellido = "Entrega" }, 201))
            .GetProperty("id").GetInt64();
        var empleadoId = await Persona("E300");
        var otro = await Persona("E301");
        var dispositivoId = await Alta(1);
        var muleto = await Alta(2, "SoloMuleto");
        var envioId = await Alta(3);
        var cuarto = await Alta(4);
        var quinto = await Alta(5);
        var sexto = await Alta(6);
        var septimo = await Alta(7);
        var octavo = await Alta(8);
        var planId = await db.Set<PlanServicio>().MinAsync(x => x.Id);
        var lineaId = (await Api("lineas", new { numero = "1100110011", estadoServicio = "Activa", empleadoId, planId,
            uso = new { esEquipoPropio = true } }, 201)).GetProperty("id").GetInt64();
        var propia = await Api($"lineas/{lineaId}");
        var usoAnteriorId = propia.GetProperty("uso").GetProperty("usoId").GetInt64();
        var fechaSalida = DateTimeOffset.UtcNow;
        var salida = new { empleadoId, dispositivoId, fechaSalida, modalidad = "Entrega", lineaId, usoAnteriorId,
            sd = "SD030", receptorId = otro, notas = "Nota privada" };
        await Api("entregas", salida, 403, consulta);
        await Api("entregas", salida with { usoAnteriorId = 99999 }, 409);
        await Api("entregas", salida with { dispositivoId = muleto }, 409);
        var alta = await Api("entregas", salida, 201, clave: "entrega-1");
        var id = alta.GetProperty("filas")[0].GetProperty("entregaId").GetInt64();
        Assert.Equal(alta.ToString(), (await Api("entregas", salida, 201, clave: "entrega-1")).ToString());
        await Api("entregas", salida with { sd = "Otro" }, 409, clave: "entrega-1");
        var dto = await Api($"entregas/{id}");
        Assert.Equal("Nuevo", dto.GetProperty("condicionStock").GetString());
        Assert.Equal("Excelente", dto.GetProperty("condicionFisica").GetString());
        Assert.Equal(otro, dto.GetProperty("receptorId").GetInt64());
        Assert.DoesNotContain("Nota privada", (await Api($"entregas/{id}", token: consulta)).ToString());
        var instalada = await Api($"lineas/{lineaId}");
        Assert.Equal(dispositivoId, instalada.GetProperty("uso").GetProperty("dispositivoId").GetInt64());
        Assert.Equal(propia.GetProperty("plan").ToString(), instalada.GetProperty("plan").ToString());
        var ficha = await Api($"dispositivos/{dispositivoId}");
        Assert.Equal(empleadoId, ficha.GetProperty("responsableId").GetInt64());
        Assert.False(ficha.GetProperty("admiteEntrega").GetBoolean());
        Assert.Contains("SD030", (await Api($"dispositivos/{dispositivoId}/historial")).ToString());
        Assert.Equal(1, (await Api("historial/busqueda", new { legajo = "E300", numero = "1100110011",
            imei = "222222222222201" })).GetProperty("total").GetInt32());
        var b = (await Api("lineas", new { numero = "1100110012", estadoServicio = "Activa", empleadoId }, 201))
            .GetProperty("id").GetInt64();
        await Api($"lineas/{lineaId}/desasignacion", new {
            asignacionId = instalada.GetProperty("titular").GetProperty("asignacionId").GetInt64(),
            fechaEfectiva = DateTimeOffset.UtcNow, uso = new { accion = "Reemplazar", dispositivoId, lineaNuevaId = b } });
        Assert.Equal("1100110011", (await Api($"entregas/{id}")).GetProperty("numero").GetString());
        Assert.Contains("1100110012", (await Api($"dispositivos/{dispositivoId}")).ToString());

        var despacho = new { empleadoId = otro, dispositivoId = envioId, fechaSalida, modalidad = "Entrega",
            medio = "JetPaq", guia = "J001" };
        var viaje = await Api("entregas/despachos", despacho, 201, clave: "envio");
        var entregaId = viaje.GetProperty("filas")[0].GetProperty("entregaId").GetInt64();
        var transito = await Api($"dispositivos/{envioId}");
        Assert.Equal("EnTransito", transito.GetProperty("estadoOperativo").GetString());
        Assert.Equal(JsonValueKind.Null, transito.GetProperty("responsableId").ValueKind);
        Assert.Equal(1, (await Api("pendientes")).GetProperty("total").GetInt32());
        var incompatible = new { empleadoId, numero = "1100110019", estadoServicio = "Activa", uso = new { dispositivoId = envioId } };
        await Api("lineas", incompatible, 409);
        var recibir = $"entregas/{entregaId}/recepcion";
        await Api(recibir, new { fechaRecepcion = fechaSalida.AddDays(-1) }, 409);
        var recepcion = new { fechaRecepcion = DateTimeOffset.UtcNow, receptorExterno = "Retira Demo" };
        var recibido = await Api(recibir, recepcion, clave: "recibir");
        Assert.Equal(recibido.ToString(), (await Api(recibir, recepcion, clave: "recibir")).ToString());
        Assert.Equal(viaje.ToString(), (await Api("entregas/despachos", despacho, 201, clave: "envio")).ToString());
        await Api(recibir, recepcion, 409);
        Assert.Equal(otro, (await Api($"dispositivos/{envioId}")).GetProperty("responsableId").GetInt64());
        await Api("lineas", incompatible, 409);
        var cronologia = await Api($"dispositivos/{envioId}/historial", token: consulta);
        Assert.Equal(JsonValueKind.Null, cronologia[1].GetProperty("empleadoId").ValueKind);
        Assert.Equal(otro, cronologia[2].GetProperty("empleadoId").GetInt64());
        Assert.Equal(JsonValueKind.Null, cronologia[2].GetProperty("operadorId").ValueKind);
        Assert.Equal(0, (await Api("pendientes")).GetProperty("total").GetInt32());

        var fila = new { empleadoId, dispositivoId = cuarto, fechaSalida, modalidad = "Entrega", sd = "SD030", notas = "Primera" };
        var fila2 = fila with { empleadoId = otro, dispositivoId = quinto, notas = "Segunda" };
        var repetida = await Api("entregas/lotes/revision", new object[] { fila, new { empleadoId, fechaSalida,
            modalidad = "Entrega", imei = "222222222222204" } });
        Assert.False(repetida.GetProperty("valido").GetBoolean());
        Assert.All(repetida.GetProperty("filas").EnumerateArray(), x => Assert.NotEmpty(x.GetProperty("errores").EnumerateArray()));
        var restringida = await Api("entregas/lotes/revision", new[] { fila with { dispositivoId = muleto } });
        Assert.False(restringida.GetProperty("valido").GetBoolean());
        Assert.Contains("Nota general", restringida.ToString());
        var filas = new[] { fila, fila2 };
        Assert.True((await Api("entregas/lotes/revision", filas)).GetProperty("valido").GetBoolean());
        await Api("entregas/lotes", new { cantidad = 1, filas }, 400);
        var lote = new { cantidad = 2, filas };
        var confirmado = await Api("entregas/lotes", lote, 201, clave: "lote-E3");
        Assert.Equal(confirmado.ToString(), (await Api("entregas/lotes", lote, 201, clave: "lote-E3")).ToString());
        Assert.Equal(3, (await Api("entregas?sd=SD030")).GetProperty("total").GetInt32());
        await Api("entregas/lotes", new { cantidad = 2, filas = new[] { fila with { dispositivoId = sexto }, fila2 } }, 409);
        Assert.False(await db.Set<Entrega>().AnyAsync(x => x.DispositivoId == sexto));
        var carrera = await Task.WhenAll(Enviar("POST", "entregas", fila with { dispositivoId = sexto }, admin),
            Enviar("POST", "entregas", fila with { dispositivoId = sexto }, operador));
        Assert.Equal(new[] { 201, 409 }, carrera.Select(x => (int)x.StatusCode).Order());
        await Api("entregas", new { empleadoId, dispositivoId = muleto, modalidad = "Prestamo",
            fechaSalida = DateTimeOffset.UtcNow, anteriorId = cuarto }, 201);
        Assert.True((await Api($"dispositivos/{muleto}")).GetProperty("prestado").GetBoolean());
        Assert.Equal(1, (await Api("pendientes")).GetProperty("total").GetInt32());
        await Api($"empleados/{otro}/desactivacion", new { }, 204);
        Assert.Equal(2, (await Api($"pendientes?empleadoId={otro}")).GetProperty("total").GetInt32());
        var inactivo = await Api($"empleados/{otro}");
        Assert.All(inactivo.GetProperty("equipos").EnumerateArray(), x => Assert.True(x.GetProperty("pendienteDevolucion").GetBoolean()));
        Assert.Contains("RegistrarEntrega", (await Api("auditoria/cambios?modulo=Entregas", token: admin)).ToString());

        var correo = await Api("entregas/despachos", despacho with { empleadoId = empleadoId, dispositivoId = octavo, medio = "CorreoInterno" }, 201);
        var envioInterno = correo.GetProperty("filas")[0].GetProperty("entregaId").GetInt64();
        await Api($"entregas/{envioInterno}/recepcion", new { fechaRecepcion = DateTimeOffset.UtcNow, receptorId = empleadoId });
        Assert.Equal(empleadoId, (await Api($"dispositivos/{octavo}")).GetProperty("responsableId").GetInt64());
        var numero = "1100110013";
        var sinEquipo = (await Api("lineas", new { numero, estadoServicio = "Activa", empleadoId, planId }, 201))
            .GetProperty("id").GetInt64();
        var previa = await Api($"lineas/{sinEquipo}");
        await Api("entregas", fila with { dispositivoId = septimo, sd = "FallaAuditoria" }, 500);
        Assert.False(await db.Set<Entrega>().AnyAsync(x => x.DispositivoId == septimo));
        var restriccion = $"ALTER TABLE Movimiento ADD CONSTRAINT falla_entrega CHECK (DispositivoId <> {septimo} OR Tipo <> 'Entrega')";
        await db.Database.ExecuteSqlRawAsync(restriccion);
        var fallida = new { empleadoId, dispositivoId = septimo, modalidad = "Entrega", fechaSalida = DateTimeOffset.UtcNow, lineaId = sinEquipo };
        await Api("entregas", fallida, 500);
        Assert.Equal(previa.ToString(), (await Api($"lineas/{sinEquipo}")).ToString());
        Assert.False(await db.Set<Entrega>().AnyAsync(x => x.DispositivoId == septimo));
        Assert.False(await db.Set<AsignacionDispositivo>().AnyAsync(x => x.DispositivoId == septimo));
        Assert.True((await Api($"dispositivos/{septimo}")).GetProperty("admiteEntrega").GetBoolean());
    }
}
