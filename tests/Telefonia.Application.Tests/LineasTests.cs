using Telefonia.Application.Interfaces;
using Telefonia.Application.Interfaces.Persistence;
using Telefonia.Application.Rules.Acceso;
using Telefonia.Application.Rules.Lineas;
using Telefonia.Application.UseCases.Prestadores.Commands.RegistrarPrestador;
using Telefonia.Domain.Entidades;
using Xunit;

public class LineasTests
{
    [Theory]
    [InlineData("114444555")]
    [InlineData("١١٤٤٤٤٥٥٥٥")]
    [InlineData("1144445555 ")]
    [InlineData("11 4444555")]
    [InlineData(null)]
    public void NumeroInvalido(string? numero) =>
        Assert.Equal(Motivo.Invalido, Assert.Throws<Rechazo>(() => Vigencias.ValidarNumero(numero)).Motivo);

    [Fact]
    public void ConservaCeros()
    {
        Vigencias.ValidarNumero("0101010101");
        Assert.Equal("0001", Fichas.Validar(new(" 0001 ", "Ana", "Prueba")).Legajo);
    }

    [Fact]
    public void PropioEsExplicito()
    {
        Vigencias.ValidarDestino(new(EsEquipoPropio: true));
        Vigencias.ValidarDestino(new(15));
        Assert.Throws<Rechazo>(() => Vigencias.ValidarDestino(new()));
        Assert.Throws<Rechazo>(() => Vigencias.ValidarDestino(new(15, true)));
        Assert.Throws<Rechazo>(() => Vigencias.ValidarDestino(new(15, false, "Modelo")));
    }

    [Fact]
    public void LimiteUtcYPeriodosAnteriores()
    {
        var fecha = Vigencias.Instante(new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.FromHours(-3)).AddTicks(9));
        Assert.Equal(new DateTime(2025, 1, 1, 3, 0, 0, DateTimeKind.Utc), fecha);
        Assert.False(Vigencias.Vigente(fecha.AddDays(-1), fecha, fecha));
        Assert.True(Vigencias.Vigente(fecha, null, fecha));
        Vigencias.ValidarInicio([fecha], fecha);
        Assert.Throws<Rechazo>(() => Vigencias.ValidarInicio([fecha.AddDays(1), fecha], fecha));
        Assert.Throws<Rechazo>(() => Vigencias.ValidarInicio([null], fecha));
        Assert.Throws<Rechazo>(() => Vigencias.ValidarCierre(fecha, fecha));
    }

    [Fact]
    public void ReemplazoRequiereMismoTitularYLineaLibre()
    {
        var fecha = DateTime.UtcNow;
        var linea = new Linea { EstadoServicio = (byte)EstadoServicio.Activa,
            Asignaciones = [new() { EmpleadoId = 1, Desde = fecha }] };
        Vigencias.ValidarReemplazo(linea, 1, fecha);
        Assert.Throws<Rechazo>(() => Vigencias.ValidarReemplazo(linea, 2, fecha));
        linea.Usos.Add(new() { Desde = fecha, DispositivoId = 4 });
        Assert.Throws<Rechazo>(() => Vigencias.ValidarReemplazo(linea, 1, fecha));
    }

    [Theory]
    [InlineData("Consulta", false)]
    [InlineData("Operador", true)]
    [InlineData("Administrador", true)]
    public async Task HandlerValidaPermisosYConfirmaConAuditoria(string rol, bool permitido)
    {
        var doble = new Doble(rol);
        var permisos = new Permisos(doble, doble, TimeProvider.System, new() { DuracionHoras = 1, InactividadMinutos = 15 });
        var handler = new RegistrarPrestadorHandler(permisos, doble, doble, doble, TimeProvider.System);
        var comando = new RegistrarPrestadorCommand(new(" Demo "), null);
        if (permitido)
        {
            var respuesta = await handler.Handle(comando, default);
            Assert.Equal(9, respuesta.Id);
            Assert.Equal(doble.Cambio!.OperacionId, respuesta.OperacionId);
            Assert.Equal("Demo", doble.Cambio.Prestador!.Nombre);
            Assert.Equal(1, doble.Confirmaciones);
        }
        else
        {
            var error = await Assert.ThrowsAsync<Rechazo>(() => handler.Handle(comando, default));
            Assert.Equal(Motivo.Denegado, error.Motivo);
            Assert.Null(doble.Cambio);
            Assert.Equal(0, doble.Confirmaciones);
        }
    }

    private sealed class Doble(string rol) : ISesionRepository, IActor, IPrestadorRepository, IAuditoriaRepository, IUnitOfWork
    {
        public Guid SesionId => Guid.Empty;
        public Auditoria? Cambio { get; private set; }
        public int Confirmaciones { get; private set; }
        public Task<Sesion?> BuscarAsync(Guid id, CancellationToken ct) => Task.FromResult<Sesion?>(new()
        {
            InicioUtc = DateTime.UtcNow, ActividadUtc = DateTime.UtcNow,
            Usuario = new() { Id = 3, Activo = true, Rol = new() { Nombre = rol } }
        });
        public void Agregar(Sesion sesion) => throw new NotSupportedException();
        public Task RevocarAsync(long id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Prestador?> BuscarAsync(long id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Pagina<Prestador>> ListarAsync(int pagina, int tamano, CancellationToken ct) => throw new NotSupportedException();
        public void Agregar(Prestador entidad) => entidad.Id = 9;
        public void Agregar(Auditoria cambio) => Cambio = cambio;
        public Task<Auditoria?> ReintentoAsync(long usuarioId, string clave, CancellationToken ct) => throw new NotSupportedException();
        public Task IniciarAsync(CancellationToken ct) => Task.CompletedTask;
        public Task ConfirmarAsync(CancellationToken ct)
        {
            Cambio!.PrestadorId = Cambio.Prestador!.Id;
            Confirmaciones++;
            return Task.CompletedTask;
        }
    }
}
