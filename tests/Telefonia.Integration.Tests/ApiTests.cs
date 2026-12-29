using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Telefonia.Infrastructure.Persistence;
using Xunit;

public partial class ApiTests
{
    private readonly string clave = Guid.NewGuid().ToString("N");
    private HttpClient http = null!;

    private async Task<HttpResponseMessage> Enviar(string metodo, string ruta, object? datos = null, string? token = null, string? reintento = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(metodo), "/api/" + ruta);
        if (token != null) request.Headers.Add("Authorization", token);
        if (reintento != null) request.Headers.Add("Idempotency-Key", reintento);
        if (datos != null) request.Content = JsonContent.Create(datos);
        return await http.SendAsync(request);
    }

    private async Task<string> Entrar(string legajo, string? password = null)
    {
        var r = await Enviar("POST", "acceso/sesion", new { legajo, clave = password ?? clave });
        Assert.Equal(200, (int)r.StatusCode);
        return r.Headers.GetValues("Authorization").Single();
    }

    [Fact]
    public async Task RecorridoE0AE41EnMySql()
    {
        Assert.Equal("Testing", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
        await using var factory = new WebApplicationFactory<Program>();
        http = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        var swagger = await http.GetStringAsync("/swagger/v1/swagger.json");
        var ui = await http.GetStringAsync("/swagger/index.html");
        Assert.Contains("swagger-ui", ui);
        using var documento = JsonDocument.Parse(swagger);
        Assert.Equal(74, documento.RootElement.GetProperty("paths").EnumerateObject()
            .Sum(path => path.Value.EnumerateObject().Count(p => p.Name is "get" or "put" or "post" or "patch" or "delete")));
        Assert.Contains("/api/acceso/sesion", swagger);
        Assert.Contains("Bearer", swagger);
        Assert.Equal(401, (int)(await Enviar("GET", "usuarios")).StatusCode);
        Assert.DoesNotContain("/api/acceso/activacion", swagger);
        Assert.DoesNotContain("/api/acceso/recuperacion", swagger);
        var admin = await Entrar("0001", Environment.GetEnvironmentVariable("DemoLocal__Administrador__Clave"));
        Assert.StartsWith("Bearer ", admin);
        Assert.Equal(401, (int)(await Enviar("GET", "acceso/sesion", null, "Bearer invalido")).StatusCode);
        Assert.Equal(200, (int)(await Enviar("GET", "acceso/sesion", null, admin)).StatusCode);
        Assert.Equal(409, (int)(await Enviar("PUT", "usuarios/1/rol", new { rol = "Consulta" }, admin)).StatusCode);
        async Task<long> Crear(string legajo, string rol)
        {
            var r = await Enviar("POST", "usuarios", new { legajo, nombre = "Demo", correo = legajo + "@example.invalid", rol, clave }, admin);
            Assert.Equal(201, (int)r.StatusCode);
            var id = (await r.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt64();
            return id;
        }

        var id = await Crear("Op07", "Operador");
        var ruta = "usuarios/" + id;
        var operador = await Entrar(" op07 ");
        await Crear("C08", "Consulta");
        await VerificarInventario(factory.Services, admin, operador, await Entrar("C08"));
        await VerificarLineas(factory.Services, admin, operador, await Entrar("C08"));
        await VerificarEntregas(factory.Services, admin, operador, await Entrar("C08"));
        await VerificarDevoluciones(factory.Services, admin, operador, await Entrar("C08"));
        Assert.Equal(403, (int)(await Enviar("GET", "usuarios", null, operador)).StatusCode);
        foreach (var (legajo, correo) in new[] { (" OP07 ", "otro@example.invalid"), ("22", " OP07@example.invalid ") })
            Assert.Equal(409, (int)(await Enviar("POST", "usuarios", new { legajo, correo, nombre = "Otro", rol = "Consulta", clave }, admin)).StatusCode);
        Assert.Equal(204, (int)(await Enviar("PUT", ruta + "/rol", new { rol = "Consulta" }, admin)).StatusCode);
        Assert.Equal(401, (int)(await Enviar("GET", "acceso/sesion", null, operador)).StatusCode);
        var consulta = await Entrar("op07");
        Assert.Equal(400, (int)(await Enviar("PUT", "acceso/clave", new { claveActual = clave, claveNueva = "corta" }, consulta)).StatusCode);
        Assert.Equal(400, (int)(await Enviar("PUT", "acceso/clave", new { claveActual = "incorrecta", claveNueva = clave }, consulta)).StatusCode);
        Assert.Equal(403, (int)(await Enviar("GET", "auditoria/cambios", null, consulta)).StatusCode);
        Assert.Equal(204, (int)(await Enviar("PUT", ruta, new { legajo = "0007", nombre = "Lucía Demo", correo = "lucia@example.invalid" }, admin)).StatusCode);
        consulta = await Entrar("0007");
        var nueva = Guid.NewGuid().ToString("N");
        var cambio = new { claveNueva = nueva };
        Assert.Equal(403, (int)(await Enviar("PUT", ruta + "/clave", cambio, consulta)).StatusCode);
        Assert.Equal(400, (int)(await Enviar("PUT", "usuarios/1/clave", cambio, admin)).StatusCode);
        Assert.Equal(400, (int)(await Enviar("PUT", ruta + "/clave", new { claveNueva = "corta" }, admin)).StatusCode);
        Assert.Equal(204, (int)(await Enviar("PUT", ruta + "/clave", cambio, admin)).StatusCode);
        Assert.Equal(401, (int)(await Enviar("GET", "acceso/sesion", null, consulta)).StatusCode);
        Assert.Equal(401, (int)(await Enviar("POST", "acceso/sesion", new { legajo = "0007", clave })).StatusCode);
        consulta = await Entrar("0007", nueva);
        Assert.Equal(204, (int)(await Enviar("PUT", "acceso/clave", new { claveActual = nueva, claveNueva = clave }, consulta)).StatusCode);
        Assert.Equal(401, (int)(await Enviar("GET", "acceso/sesion", null, consulta)).StatusCode);
        consulta = await Entrar("0007");
        Assert.Equal(204, (int)(await Enviar("POST", ruta + "/desactivacion", null, admin)).StatusCode);
        var entregaHistorica = await (await Enviar("GET", "entregas?numero=1100110011", null, admin))
            .Content.ReadFromJsonAsync<JsonElement>();
        var primeraEntrega = Assert.Single(entregaHistorica.GetProperty("elementos").EnumerateArray());
        Assert.Equal(id, primeraEntrega.GetProperty("operadorId").GetInt64());
        Assert.Equal("E300", primeraEntrega.GetProperty("legajo").GetString());
        var autoria = await (await Enviar("GET", $"auditoria/cambios?modulo=Entregas&operador={id}", null, admin))
            .Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(autoria.EnumerateArray(), x => x.GetProperty("operacionId").GetGuid() == primeraEntrega.GetProperty("operacionId").GetGuid());
        Assert.Equal(401, (int)(await Enviar("GET", "acceso/sesion", null, consulta)).StatusCode);
        Assert.Equal(401, (int)(await Enviar("POST", "acceso/sesion", new { legajo = "0007", clave })).StatusCode);
        Assert.Equal(204, (int)(await Enviar("POST", ruta + "/reactivacion", null, admin)).StatusCode);
        consulta = await Entrar("0007");
        Assert.Equal(204, (int)(await Enviar("DELETE", "acceso/sesion", null, consulta)).StatusCode);
        Assert.Equal(401, (int)(await Enviar("GET", "acceso/sesion", null, consulta)).StatusCode);

        var cambios = await (await Enviar("GET", $"auditoria/cambios?referencia={id}&accion=CambiarRol", null, admin)).Content.ReadAsStringAsync();
        Assert.Contains("Operador", cambios);
        Assert.Contains("Consulta", cambios);
        var eventos = await (await Enviar("GET", "auditoria/accesos?resultado=Denegado", null, admin)).Content.ReadAsStringAsync();
        Assert.Contains("Denegado", eventos);
        var lista = await (await Enviar("GET", "usuarios", null, admin)).Content.ReadAsStringAsync();
        Assert.Contains("0007", lista);
        cambios = await (await Enviar("GET", "auditoria/cambios", null, admin)).Content.ReadAsStringAsync();
        Assert.Contains("RestablecerClaveUsuario", cambios);
        foreach (var valor in new[] { clave, nueva, "passwordHash", "comprobante" })
            Assert.DoesNotContain(valor, lista + cambios + eventos);

        var segundo = await Crear("0002", "Administrador");
        var admin2 = await Entrar("0002");
        var bajas = await Task.WhenAll(Enviar("POST", "usuarios/1/desactivacion", null, admin),
            Enviar("POST", $"usuarios/{segundo}/desactivacion", null, admin2));
        Assert.Equal(new[] { 204, 409 }, bajas.Select(r => (int)r.StatusCode).Order());
        var restante = (int)bajas[0].StatusCode == 204 ? admin2 : admin;
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.ExecuteSqlRawAsync("ALTER TABLE AuditoriaDetalle ADD CONSTRAINT falla CHECK (Despues <> 'NoConfirmar')");
        var previo = await db.Set<Telefonia.Domain.Entidades.Auditoria>().CountAsync();
        Assert.Equal(500, (int)(await Enviar("PUT", ruta, new { legajo = "0007", nombre = "NoConfirmar", correo = "lucia@example.invalid" }, restante)).StatusCode);
        Assert.Equal(previo, await db.Set<Telefonia.Domain.Entidades.Auditoria>().CountAsync());
        var ficha = await (await Enviar("GET", ruta, null, restante)).Content.ReadAsStringAsync();
        Assert.DoesNotContain("NoConfirmar", ficha);
        Assert.Contains("0007", ficha);
        for (var i = 0; i < 5; i++)
            Assert.Equal(401, (int)(await Enviar("POST", "acceso/sesion", new { legajo = "0007", clave = "incorrecta" })).StatusCode);
        Assert.Equal(401, (int)(await Enviar("POST", "acceso/sesion", new { legajo = "0007", clave })).StatusCode);
    }
}
