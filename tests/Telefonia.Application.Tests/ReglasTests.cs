using Telefonia.Application.Interfaces;
using Telefonia.Application.Interfaces.Persistence;
using Telefonia.Application.Rules.Acceso;
using Telefonia.Application.Rules.Usuarios;
using Telefonia.Application.UseCases.Usuarios.Queries.ListarUsuarios;
using Telefonia.Domain.Entidades;
using Xunit;

public class ReglasTests
{
    private static readonly Politica PoliticaSesion = new() { InactividadMinutos = 30, DuracionHoras = 8 };
    [Fact]
    public void DomainSoloTienePropiedades()
    {
        var assembly = typeof(Usuario).Assembly;
        Assert.DoesNotContain(assembly.GetReferencedAssemblies(), a => a.Name!.StartsWith("Telefonia."));
        foreach (var tipo in assembly.GetExportedTypes())
        {
            Assert.DoesNotContain(tipo.GetMethods(), m => m.DeclaringType == tipo && !m.IsSpecialName);
            Assert.All(tipo.GetProperties(), p => Assert.True(p.CanRead && p.CanWrite &&
                p.GetMethod!.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false)
                && p.SetMethod!.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false)));
        }
    }

    [Theory]
    [InlineData(" 0007 ", "0007")]
    [InlineData(" LegA ", "LEGA")]
    public void Normalizacion(string dato, string esperado) => Assert.Equal(esperado, Cuentas.Normalizar(dato));

    [Fact]
    public void ProtegeUltimoAdministrador()
    {
        var usuario = new Usuario { Activo = true, Rol = new Rol { Nombre = Permisos.Admin } };
        Assert.Throws<Rechazo>(() => Cuentas.ProtegerUltimo(usuario, 1));
        Cuentas.ProtegerUltimo(usuario, 2);
    }

    [Theory]
    [InlineData(29, 479, true)]
    [InlineData(30, 60, false)]
    [InlineData(1, 480, false)]
    public void Vencimiento(int inactividad, int edad, bool resultado)
    {
        var ahora = DateTime.UtcNow;
        var s = new Sesion { Usuario = new Usuario { Activo = true }, InicioUtc = ahora.AddMinutes(-edad),
            ActividadUtc = ahora.AddMinutes(-inactividad) };
        Assert.Equal(resultado, Permisos.Vigente(s, ahora, PoliticaSesion));
    }

    [Fact]
    public async Task DeniegaListadoAntesDeConsultar()
    {
        var doble = new Doble();
        var handler = new ListarUsuariosHandler(new Permisos(doble, doble, TimeProvider.System, PoliticaSesion), null!);
        var e = await Assert.ThrowsAsync<Rechazo>(() => handler.Handle(new(null, null), default));
        Assert.Equal(Motivo.Denegado, e.Motivo);
    }

    [Fact]
    public async Task ConsultaNoPuedeRevisarAltasAunqueOmitaLaApi()
    {
        var doble = new Doble();
        var permisos = new Permisos(doble, doble, TimeProvider.System, PoliticaSesion);
        var handler = new Telefonia.Application.UseCases.Dispositivos.Queries.RevisarAltaDispositivos
            .RevisarAltaDispositivosHandler(permisos, null!, null!, null!);
        var error = await Assert.ThrowsAsync<Rechazo>(() => handler.Handle(new([]), default));
        Assert.Equal(Motivo.Denegado, error.Motivo);
    }

    private class Doble : ISesionRepository, IActor
    {
        public Guid SesionId => Guid.Empty;
        public Task<Sesion?> BuscarAsync(Guid id, CancellationToken ct) => Task.FromResult<Sesion?>(new Sesion
        {
            InicioUtc = DateTime.UtcNow, ActividadUtc = DateTime.UtcNow,
            Usuario = new Usuario { Activo = true, Rol = new Rol { Nombre = "Consulta" } }
        });
        public void Agregar(Sesion sesion) => throw new NotSupportedException();
        public Task RevocarAsync(long id, CancellationToken ct) => throw new NotSupportedException();
    }
}
