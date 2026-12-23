namespace Telefonia.Application.UseCases.Dispositivos.Queries.ConsultarOpcionesAlta;

public record OpcionesAlta(PropietarioEquipo[] Propietarios, CondicionStock[] CondicionesStock,
    UsoEquipo[] UsosPermitidos, EstadoEquipo[] Estados, Evaluacion[] Evaluaciones, string[] SugerenciasCondicionFisica);
