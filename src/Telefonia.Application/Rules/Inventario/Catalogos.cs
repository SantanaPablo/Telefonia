namespace Telefonia.Application.Rules.Inventario;

public static class Catalogos
{
    public static string Texto(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor) || valor.Trim().Length > 180)
            throw new Rechazo(Motivo.Invalido, $"{campo} debe tener entre 1 y 180 caracteres.");
        return valor.Trim();
    }

    public static ModeloDto Proyectar(Modelo modelo) =>
        new(modelo.Id, modelo.Marca.Id, modelo.Marca.Nombre, modelo.Nombre, modelo.Grupo);
}
