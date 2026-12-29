using Microsoft.Extensions.DependencyInjection;
using Telefonia.Infrastructure.Identity;
using Telefonia.Infrastructure.Persistence;
using Telefonia.Infrastructure.Persistence.Repositories;

namespace Telefonia.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AgregarInfraestructura(this IServiceCollection services, string conexion)
    {
        services.AddDbContext<AppDbContext>(o => o.UseMySQL(conexion));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IConsultas, Consultas>();
        services.AddScoped<IMotivoDevolucionRepository, MotivoDevolucionRepository>();
        services.AddScoped<IDevolucionRepository, DevolucionRepository>();
        services.AddScoped<IIncidenteRepository, IncidenteRepository>();
        services.AddScoped<ITraspasoRepository, TraspasoRepository>();
        services.AddScoped<IEntregaRepository, EntregaRepository>();
        services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
        services.AddScoped<IPrestadorRepository, PrestadorRepository>();
        services.AddScoped<IPlanServicioRepository, PlanServicioRepository>();
        services.AddScoped<ILineaRepository, LineaRepository>();
        services.AddScoped<IMarcaRepository, MarcaRepository>();
        services.AddScoped<IModeloRepository, ModeloRepository>();
        services.AddScoped<IDispositivoRepository, DispositivoRepository>();
        services.AddScoped<IInventarioLectura, InventarioLectura>();
        services.AddScoped<IIdentidad, Identidad>();

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRolRepository, RolRepository>();
        services.AddScoped<ISesionRepository, SesionRepository>();
        services.AddScoped<IEventoAccesoRepository, EventoAccesoRepository>();
        services.AddScoped<IAuditoriaRepository, AuditoriaRepository>();
        return services;
    }

    public static Task PrepararDemoAsync(this IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<AppDbContext>().Database.MigrateAsync(ct);
}
