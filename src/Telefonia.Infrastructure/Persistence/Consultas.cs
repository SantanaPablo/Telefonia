namespace Telefonia.Infrastructure.Persistence;

internal sealed class Consultas(AppDbContext db) : IConsultas
{
    public Task<List<Ficha>> UsuariosAsync(long? id, string? buscar, bool? activo, CancellationToken ct)
    {
        var q = db.Set<Usuario>().AsNoTracking();
        if (id.HasValue) q = q.Where(x => x.Id == id);
        if (activo.HasValue) q = q.Where(x => x.Activo == activo);
        if (!string.IsNullOrWhiteSpace(buscar))
            q = q.Where(x => x.Legajo.Contains(buscar) || x.Nombre.Contains(buscar) || x.Correo.Contains(buscar));
        return q.OrderBy(x => x.Id).Select(x => new Ficha(x.Id, x.Legajo, x.Nombre, x.Correo,
            x.Rol.Nombre, x.Activo)).ToListAsync(ct);
    }

    public Task<List<Cambio>> CambiosAsync(DateTime? desde, DateTime? hasta, long? operador,
        string? legajo, string? modulo, string? accion, long? referencia, CancellationToken ct)
    {
        var q = db.Set<Auditoria>().AsNoTracking();
        if (desde.HasValue) q = q.Where(x => x.RegistradoUtc >= desde);
        if (hasta.HasValue) q = q.Where(x => x.RegistradoUtc <= hasta);
        if (operador.HasValue) q = q.Where(x => x.UsuarioId == operador);
        if (legajo != null) q = q.Where(x => x.Usuario!.Legajo == legajo);
        if (modulo != null) q = q.Where(x => x.Modulo == modulo);
        if (accion != null) q = q.Where(x => x.Accion == accion);
        if (referencia.HasValue) q = q.Where(x => (x.CuentaId ?? x.MarcaId ?? x.ModeloId ?? x.DispositivoId
            ?? x.EmpleadoId ?? x.PrestadorId ?? x.PlanId ?? x.LineaId ?? x.EntregaId ?? x.MotivoDevolucionId) == referencia);
        return q.OrderByDescending(x => x.Id).Select(x => new Cambio(x.OperacionId, x.UsuarioId,
            x.RegistradoUtc, x.Modulo, x.Accion,
            x.CuentaId.HasValue ? "Usuario" : x.MarcaId.HasValue ? "Marca" : x.ModeloId.HasValue ? "Modelo" :
            x.DispositivoId.HasValue ? "Dispositivo" : x.EmpleadoId.HasValue ? "Empleado" :
            x.PrestadorId.HasValue ? "Prestador" : x.PlanId.HasValue ? "PlanServicio" : x.LineaId.HasValue ? "Linea" : x.EntregaId.HasValue ? "Entrega" : "MotivoDevolucion",
            (x.CuentaId ?? x.MarcaId ?? x.ModeloId ?? x.DispositivoId ?? x.EmpleadoId ?? x.PrestadorId ?? x.PlanId ?? x.LineaId ?? x.EntregaId ?? x.MotivoDevolucionId)!.Value,
            x.Detalles.Select(d => new Detalle(d.Campo, d.Antes, d.Despues)).ToList())).ToListAsync(ct);
    }

    public Task<List<AccesoDto>> AccesosAsync(DateTime? desde, DateTime? hasta, long? cuenta, string? resultado, CancellationToken ct)
    {
        var q = db.Set<EventoAcceso>().AsNoTracking();
        if (desde.HasValue) q = q.Where(x => x.RegistradoUtc >= desde);
        if (hasta.HasValue) q = q.Where(x => x.RegistradoUtc <= hasta);
        if (cuenta.HasValue) q = q.Where(x => x.UsuarioId == cuenta);
        if (resultado != null) q = q.Where(x => x.Resultado == resultado);
        return q.OrderByDescending(x => x.Id).Select(x => new AccesoDto(x.UsuarioId, x.RegistradoUtc,
            x.Evento, x.Resultado)).ToListAsync(ct);
    }
}
