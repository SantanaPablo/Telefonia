using Telefonia.Application.Interfaces;
using Telefonia.Application.Interfaces.Persistence;
using Telefonia.Application.Rules.Acceso;
using Telefonia.Application.Rules.Entregas;
using Telefonia.Application.UseCases.Entregas.Commands.RegistrarEntrega;
using Telefonia.Domain.Entidades;
using Xunit;

public class EntregasTests
{
    private static readonly Salida Salida = new(1, Modalidad.Entrega, DateTimeOffset.UtcNow, DispositivoId: 5);

    [Theory]
    [InlineData(UsoEquipo.Permanente, Modalidad.Entrega, true)]
    [InlineData(UsoEquipo.Permanente, Modalidad.Prestamo, false)]
    [InlineData(UsoEquipo.SoloMuleto, Modalidad.Prestamo, true)]
    [InlineData(UsoEquipo.SoloMuleto, Modalidad.Entrega, false)]
    [InlineData(UsoEquipo.Ambos, Modalidad.Entrega, true)]
    [InlineData(UsoEquipo.Ambos, Modalidad.Prestamo, true)]
    public void Compatibilidad(UsoEquipo uso, Modalidad modalidad, bool admite)
    {
        var d = new Dispositivo { EstadoOperativo = (byte)EstadoEquipo.Disponible, UsoPermitido = (byte)uso };
        void Validar() => ReglasEntrega.Equipo(d, Salida with { Modalidad = modalidad }, DateTime.UtcNow, false);
        if (admite) Validar();
        else Assert.Equal(Motivo.Conflicto, Assert.Throws<Rechazo>(Validar).Motivo);
    }

    [Fact]
    public void DatosDeRetiroYTraslado()
    {
        ReglasEntrega.ValidarFila(Salida);
        Assert.Throws<Rechazo>(() => ReglasEntrega.ValidarFila(Salida with { ReceptorId = 3, ReceptorExterno = "Demo" }));
        Assert.Throws<Rechazo>(() => ReglasEntrega.ValidarFila(Salida with { UsoAnteriorId = 3 }));
        Assert.Throws<Rechazo>(() => ReglasEntrega.ValidarFila(Salida with { Imei = "123" }));
        Assert.Throws<Rechazo>(() => ReglasEntrega.ValidarFila(Salida with { Medio = MedioEntrega.CorreoInterno, ReceptorId = 3 }));
    }

    [Fact]
    public void TrasladoConTitularVigenteSinPlan()
    {
        var fecha = DateTime.UtcNow;
        var l = new Linea { EstadoServicio = (byte)EstadoServicio.Activa,
            Asignaciones = [new() { EmpleadoId = 1, Desde = fecha.AddDays(-1) }],
            Usos = [new() { Id = 9, Desde = fecha.AddDays(-1), EsEquipoPropio = true }] };
        var s = Salida with { LineaId = 3, UsoAnteriorId = 9 };
        Assert.Same(l.Usos[0], ReglasEntrega.ValidarLinea(l, s, 5, fecha));
        Assert.Throws<Rechazo>(() => ReglasEntrega.ValidarLinea(l, s with { UsoAnteriorId = null }, 5, fecha));
        Assert.Throws<Rechazo>(() => ReglasEntrega.ValidarLinea(l, s with { EmpleadoId = 7 }, 5, fecha));
        l.EstadoServicio = (byte)EstadoServicio.Suspendida;
        Assert.Throws<Rechazo>(() => ReglasEntrega.ValidarLinea(l, s, 5, fecha));
    }

    [Fact]
    public async Task ConsultaNoPuedeConfirmarDirectamente()
    {
        var d = new Doble();
        var permisos = new Permisos(d, d, TimeProvider.System, new() { DuracionHoras = 1, InactividadMinutos = 10 });
        var handler = new RegistrarEntregaHandler(permisos, d, null!, TimeProvider.System, null!, null!);
        var error = await Assert.ThrowsAsync<Rechazo>(() => handler.Handle(new(Salida, null), default));
        Assert.Equal(Motivo.Denegado, error.Motivo);
    }

    private sealed class Doble : IUnitOfWork, IActor, ISesionRepository
    {
        public Guid SesionId => Guid.Empty;
        public Task IniciarAsync(CancellationToken ct) => Task.CompletedTask;
        public Task ConfirmarAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task<Sesion?> BuscarAsync(Guid id, CancellationToken ct) => Task.FromResult<Sesion?>(new()
        {
            InicioUtc = DateTime.UtcNow, ActividadUtc = DateTime.UtcNow,
            Usuario = new() { Activo = true, Rol = new() { Nombre = "Consulta" } }
        });
        public void Agregar(Sesion sesion) => throw new NotSupportedException();
        public Task RevocarAsync(long usuarioId, CancellationToken ct) => throw new NotSupportedException();
    }
}
