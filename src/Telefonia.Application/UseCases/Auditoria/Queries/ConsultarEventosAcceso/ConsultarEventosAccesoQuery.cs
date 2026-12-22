namespace Telefonia.Application.UseCases.Auditoria.Queries.ConsultarEventosAcceso;

public sealed record ConsultarEventosAccesoQuery(DateTime? Desde, DateTime? Hasta, long? Cuenta, string? Resultado);
