using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Telefonia.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;
if (builder.Environment.IsDevelopment())
    config.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
        .AddEnvironmentVariables().AddCommandLine(args);
var conexion = config.GetConnectionString("Telefonia");
var firma = config["Jwt:Key"];
if (string.IsNullOrWhiteSpace(firma) || string.IsNullOrWhiteSpace(conexion))
    throw new InvalidOperationException(builder.Environment.IsDevelopment()
        ? "Falta configurar la demo. Desde la raíz ejecutá pwsh -File .\\scripts\\E0.ps1 -VisualStudio con Docker iniciado."
        : "Se requieren Jwt__Key en Base64 y ConnectionStrings__Telefonia.");
var key = new SymmetricSecurityKey(Convert.FromBase64String(firma));
if (key.KeySize < 256) throw new InvalidOperationException("Clave de firma insuficiente.");
var emisor = Requerido("Jwt:Issuer");
var audiencia = Requerido("Jwt:Audience");
services.AddSingleton(new EmisorJwt(key, emisor, audiencia));
services.AddSingleton(TimeProvider.System);
var politica = config.GetRequiredSection("Politica").Get<Politica>()!;
if (politica.InactividadMinutos <= 0 || politica.DuracionHoras <= 0 || politica.Intentos <= 0 || politica.BloqueoMinutos <= 0 ||
    politica.MinimoClave <= 0)
    throw new InvalidOperationException("Todos los valores de Politica deben ser enteros positivos.");
services.AddSingleton(politica);
services.AddHttpContextAccessor();
services.AddScoped<IActor, Actor>();
services.AddScoped<Permisos>();
services.AddScoped<Telefonia.Application.UseCases.Devoluciones.RecepcionEquipo>();
services.AddSingleton(new Propietarios(config.GetRequiredSection("Propietarios").Get<string[]>()!));
services.AddScoped<Telefonia.Application.UseCases.Entregas.PreparacionEntrega>();
services.AgregarInfraestructura(conexion);
foreach (var tipo in typeof(Permisos).Assembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract))
    foreach (var contrato in tipo.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IHandler<,>)))
        services.AddScoped(contrato, tipo);

services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter(allowIntegerValues: false)));
services.AddAuthorization();
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.IncludeErrorDetails = false;
    o.TokenValidationParameters = new()
    {
        ValidIssuer = emisor, ValidAudience = audiencia,
        ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true,
        ValidateIssuerSigningKey = true, IssuerSigningKey = key, RoleClaimType = "role",
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.Zero
    };
    o.Events = new JwtBearerEvents
    {
        OnTokenValidated = async c =>
        {
            if (!Guid.TryParse(c.Principal?.FindFirst("sid")?.Value, out var id))
            {
                c.Fail("Sesión inválida.");
                return;
            }
            c.HttpContext.Items["sesion"] = id;
            await using var scope = c.HttpContext.RequestServices.CreateAsyncScope();
            var validar = scope.ServiceProvider.GetRequiredService<IHandler<ValidarSesionCommand, Perfil>>();
            try
            {
                var perfil = await validar.Handle(new(), c.HttpContext.RequestAborted);
                if (perfil.Id.ToString() != c.Principal!.FindFirst("sub")?.Value || !c.Principal.IsInRole(perfil.Rol))
                    c.Fail("Sesión inválida.");
            }
            catch (Rechazo) { c.Fail("Sesión inválida."); }
        }
    };
});
var swagger = config.GetValue<bool>("Swagger:Habilitado");
var version = Requerido("Swagger:Version");
var titulo = Requerido("Swagger:Titulo");
services.AddSwaggerGen(o =>
{
    o.SwaggerDoc(version, new OpenApiInfo { Title = titulo, Version = version });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT",
        Description = "Ingresá el JWT del encabezado Authorization de inicio de sesión, sin Bearer."
    });
    o.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

var app = builder.Build();
if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Testing"))
    throw new InvalidOperationException("E0 utiliza exclusivamente datos de desarrollo.");
if (config.GetValue<bool>("InicializarDemo"))
{
    var inicial = config.GetRequiredSection("DemoLocal:Administrador").Get<InicializarDemoCommand>()!;
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.PrepararDemoAsync(default);
    await scope.ServiceProvider.GetRequiredService<IHandler<InicializarDemoCommand, long>>().Handle(inicial, default);
}
app.UseHttpsRedirection();
if (swagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(o => o.SwaggerEndpoint($"./{version}/swagger.json", titulo));
}
app.UseMiddleware<Errores>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

string Requerido(string clave) => !string.IsNullOrWhiteSpace(config[clave])
    ? config[clave]!
    : throw new InvalidOperationException($"Falta configurar {clave}.");

public partial class Program { }
