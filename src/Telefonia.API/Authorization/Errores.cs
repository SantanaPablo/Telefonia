namespace Telefonia.API.Authorization;

public sealed class Errores(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext contexto)
    {
        contexto.Response.Headers.CacheControl = "no-store";
        try { await next(contexto); }
        catch (Telefonia.Application.Rules.Inventario.RevisionRechazada e)
        {
            contexto.Response.StatusCode = e.Conflicto ? 409 : 400;
            await contexto.Response.WriteAsJsonAsync(e.Revision);
        }
        catch (Rechazo e)
        {
            contexto.Response.StatusCode = e.Motivo switch
            {
                Motivo.SinSesion => 401, Motivo.Denegado => 403, Motivo.Inexistente => 404,
                Motivo.Conflicto => 409, _ => 400
            };
            await contexto.Response.WriteAsJsonAsync(new { error = e.Message });
        }
        catch (Exception) when (!contexto.RequestAborted.IsCancellationRequested && !contexto.Response.HasStarted)
        {
            contexto.Response.StatusCode = 500;
            await contexto.Response.WriteAsJsonAsync(new { error = "No se pudo completar la operación." });
        }
        if (contexto.Response.StatusCode is 403 or 401 && contexto.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() == null)
        {
            await using var scope = contexto.RequestServices.CreateAsyncScope();
            var registrar = scope.ServiceProvider.GetRequiredService<IHandler<RegistrarDenegacionCommand, bool>>();
            long? actor = long.TryParse(contexto.User.FindFirst("sub")?.Value, out var id) ? id : null;
            await registrar.Handle(new(actor, contexto.GetEndpoint()?.DisplayName ?? "Acceso"), contexto.RequestAborted);
        }
    }
}
