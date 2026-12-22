namespace Telefonia.Application.UseCases.Auditoria.Queries.ConsultarAuditoria;

public sealed record ConsultarAuditoriaQuery(DateTime? Desde, DateTime? Hasta, long? Operador, string? Legajo, string? Modulo, string? Accion, long? Referencia);
