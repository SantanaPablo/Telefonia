namespace Telefonia.Application.Rules.Inventario;

public static class Identificacion
{
    public static bool EsImei(string? valor) => valor is { Length: 15 } && valor.All(char.IsAsciiDigit);

    public static void Validar(string imei)
    {
        if (!EsImei(imei)) throw new Rechazo(Motivo.Invalido, "El IMEI debe tener 15 dígitos.");
    }

    public static void ValidarFilas(IReadOnlyList<AltaEquipo> filas)
    {
        if (filas is not { Count: > 0 } || filas.Any(x => x is null))
            throw new Rechazo(Motivo.Invalido, "Se requieren filas de alta.");
    }

    public static string[] Numeros(IReadOnlyList<AltaEquipo> filas) =>
        filas.SelectMany(f => new[] { f.ImeiPrincipal, f.ImeiSecundario }).OfType<string>().Where(EsImei).ToArray();

    public static RevisionLote Revisar(IReadOnlyList<AltaEquipo> filas, IEnumerable<long> modelos, HashSet<string> ocupados,
        string[] propietarios)
    {
        var catalogo = modelos.ToHashSet();
        var repetidos = Numeros(filas).GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
        var resultados = new List<RevisionFila>();
        foreach (var f in filas)
        {
            var errores = new List<string>();
            void Comprobar(string? valor, string campo)
            {
                if (!EsImei(valor)) errores.Add($"IMEI {campo}: se requieren 15 dígitos.");
                else if (repetidos.Contains(valor!)) errores.Add($"IMEI {campo} repetido en la carga.");
                else if (ocupados.Contains(valor!)) errores.Add($"IMEI {campo} ya registrado.");
            }
            Comprobar(f.ImeiPrincipal, "principal");
            if (f.ImeiSecundario != null) Comprobar(f.ImeiSecundario, "secundario");
            if (!catalogo.Contains(f.ModeloId)) errores.Add("Modelo inexistente.");
            if (!propietarios.Contains(f.Propietario, StringComparer.OrdinalIgnoreCase)) errores.Add("Propietario inválido.");
            if (!Enum.IsDefined(f.CondicionStock)) errores.Add("Condición de stock inválida.");
            if (!Enum.IsDefined(f.Evaluacion)) errores.Add("Indicá la evaluación de aptitud.");
            if (f.UsoPermitido is { } uso && !Enum.IsDefined(uso)) errores.Add("Uso inválido.");
            if (f.UsoPermitido == null && f.Evaluacion != Evaluacion.EnRevision)
                errores.Add("Solo se admite uso sin definir en revisión.");
            resultados.Add(new(resultados.Count + 1, f.ImeiPrincipal, f.ImeiSecundario, errores));
        }
        return new(resultados.All(r => r.Errores.Count == 0), resultados);
    }
}
