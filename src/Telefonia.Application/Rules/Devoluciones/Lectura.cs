namespace Telefonia.Application.Rules.Devoluciones;

public static class Lectura
{
    public static DateTime Utc(DateTime fecha) => DateTime.SpecifyKind(fecha, DateTimeKind.Utc);
    public static DateTime? Opcional(DateTime? fecha) => fecha.HasValue ? Utc(fecha.Value) : null;
    public static Pagina<T> Paginar<T>(IEnumerable<T> datos, FiltroResoluciones filtro)
    {
        var filas = datos.ToList();
        return new(filtro.Pagina, filtro.Tamano, filas.Count,
            filas.Skip((filtro.Pagina - 1) * filtro.Tamano).Take(filtro.Tamano).ToList());
    }
}
