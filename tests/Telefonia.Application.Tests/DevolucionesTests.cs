using Telefonia.Application.Interfaces;
using Telefonia.Application.Interfaces.Persistence;
using Telefonia.Application.Rules.Acceso;
using Telefonia.Application.Rules.Devoluciones;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Traspasos.Commands.RegistrarTraspaso;
using Telefonia.Domain.Entidades;
using Xunit;

public class DevolucionesTests
{
    [Theory]
    [InlineData(DestinoDevolucion.Disponible, EstadoEquipo.Disponible)]
    [InlineData(DestinoDevolucion.EnRevision, EstadoEquipo.EnRevision)]
    [InlineData(DestinoDevolucion.Reparacion, EstadoEquipo.EnReparacion)]
    [InlineData(DestinoDevolucion.Scrap, EstadoEquipo.PendienteScrap)]
    public void DestinoExplicito(DestinoDevolucion destino, EstadoEquipo estado)
    {
        var datos = new DatosDevolucion(1, destino, CondicionStock.Usado, UsoPermitido: UsoEquipo.SoloMuleto);
        Assert.Equal(estado, Cierres.Estado(datos, null));
    }

    [Fact]
    public void DisponibilidadRequiereCondicionYUso()
    {
        var datos = new DatosDevolucion(1, DestinoDevolucion.Disponible, CondicionStock.Usado);
        Assert.Throws<Rechazo>(() => Cierres.Estado(datos, null));
        Assert.Throws<Rechazo>(() => Cierres.Estado(datos with { CondicionStock = 0 }, (byte)UsoEquipo.Ambos));
    }

    [Fact]
    public void CierraSoloElPeriodoAbiertoYSusUsos()
    {
        var ahora = DateTime.UtcNow;
        var equipo = new Dispositivo
        {
            EstadoOperativo = (byte)EstadoEquipo.Asignado,
            Asignaciones = [new() { Id = 1, Hasta = ahora.AddDays(-5) }, new() { Id = 2, Desde = ahora.AddDays(-4) }],
            Usos = [new() { Hasta = ahora.AddDays(-1) }, new() { Desde = ahora.AddDays(-3) }, new() { Desde = ahora.AddDays(-2) }]
        };
        Assert.Throws<Rechazo>(() => Cierres.Validar(equipo, 1, ahora));
        Assert.Throws<Rechazo>(() => Cierres.Validar(equipo, 2, ahora.AddDays(-3)));
        var actual = Cierres.Validar(equipo, 2, ahora);
        Cierres.Cerrar(equipo, actual, ahora, new());
        Assert.Equal(ahora, actual.Hasta);
        Assert.Equal(ahora.AddDays(-1), equipo.Usos[0].Hasta);
        Assert.All(equipo.Usos.Skip(1), x => Assert.Equal(ahora, x.Hasta));
    }

    [Theory]
    [InlineData(EstadoEquipo.Transferido)]
    [InlineData(EstadoEquipo.Robado)]
    [InlineData(EstadoEquipo.Extraviado)]
    [InlineData(EstadoEquipo.PendienteScrap)]
    public void EquipoFueraDeServicioNoRecibeOtraLinea(EstadoEquipo estado) =>
        Assert.Throws<Rechazo>(() => Vigencias.ValidarEquipoReceptor(new() { EstadoOperativo = (byte)estado }, 1));

    [Fact]
    public async Task ConsultaNoPuedeTraspasarAunqueOmitaLaApi()
    {
        var doble = new Doble();
        var permisos = new Permisos(doble, doble, TimeProvider.System, new() { DuracionHoras = 1, InactividadMinutos = 5 });
        var handler = new RegistrarTraspasoHandler(permisos, null!, null!, null!, null!, doble, null!, TimeProvider.System);
        var error = await Assert.ThrowsAsync<Rechazo>(() => handler.Handle(new(new(DateTimeOffset.UtcNow), null), default));
        Assert.Equal(Motivo.Denegado, error.Motivo);
    }

    private sealed class Doble : IUnitOfWork, ISesionRepository, IActor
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
