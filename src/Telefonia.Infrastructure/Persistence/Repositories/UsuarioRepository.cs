namespace Telefonia.Infrastructure.Persistence.Repositories;

internal sealed class UsuarioRepository(AppDbContext db) : IUsuarioRepository
{
    private DbSet<Usuario> Cuentas => db.Set<Usuario>();
    public Task<bool> HayCuentasAsync(CancellationToken ct) => Cuentas.AnyAsync(ct);
    public Task<Usuario?> BuscarAsync(long id, CancellationToken ct) =>
        Cuentas.Include(x => x.Rol).SingleOrDefaultAsync(x => x.Id == id, ct);
    public Task<Usuario?> PorLegajoAsync(string legajo, CancellationToken ct) =>
        Cuentas.Include(x => x.Rol).SingleOrDefaultAsync(x => x.LegajoNormalizado == legajo, ct);
    public Task<bool> DuplicadoAsync(string legajo, string correo, long excepto, CancellationToken ct) =>
        Cuentas.AnyAsync(x => x.Id != excepto && (x.LegajoNormalizado == legajo || x.CorreoNormalizado == correo), ct);
    public Task<int> AdministradoresAsync(CancellationToken ct) =>
        Cuentas.CountAsync(x => x.Activo && x.Rol.Nombre == Telefonia.Application.Rules.Acceso.Permisos.Admin, ct);
    public void Agregar(Usuario usuario) => Cuentas.Add(usuario);
}
