using System.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace Telefonia.Infrastructure.Persistence;

internal sealed class UnitOfWork(AppDbContext db) : IUnitOfWork, IAsyncDisposable
{
    private IDbContextTransaction? transaccion;

    public async Task IniciarAsync(CancellationToken ct)
    {
        transaccion = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        // Punto de exclusión común para las escrituras de cuentas y comprobantes de E0.
        await db.Set<Rol>().FromSqlRaw("SELECT * FROM Rol WHERE Id = 1 FOR UPDATE").ToListAsync(ct);
    }

    public async Task ConfirmarAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
        if (transaccion != null) await transaccion.CommitAsync(ct);
    }

    public async ValueTask DisposeAsync()
    {
        if (transaccion != null) await transaccion.DisposeAsync();
    }
}
