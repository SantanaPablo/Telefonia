using Telefonia.Application.Interfaces;
using Telefonia.Application.Interfaces.Persistence;
using Telefonia.Application.Rules.Inventario;
using Xunit;

public class InventarioTests
{
    [Theory]
    [InlineData("012345678901237", true)]
    [InlineData("12345678901234", false)]
    [InlineData("1234567890123456", false)]
    [InlineData("01234567890123A", false)]
    [InlineData(" 12345678901234", false)]
    public void ImeiTextual(string valor, bool valido) => Assert.Equal(valido, Identificacion.EsImei(valor));

    [Theory]
    [InlineData(UsoEquipo.Permanente, true, false)]
    [InlineData(UsoEquipo.SoloMuleto, false, true)]
    [InlineData(UsoEquipo.Ambos, true, true)]
    [InlineData(null, false, false)]
    public void Modalidades(UsoEquipo? uso, bool entrega, bool prestamo)
    {
        Assert.Equal(entrega, Disponibilidad.Admite(EstadoEquipo.Disponible, uso, Modalidad.Entrega));
        Assert.Equal(prestamo, Disponibilidad.Admite(EstadoEquipo.Disponible, uso, Modalidad.Prestamo));
        Assert.False(Disponibilidad.Admite(EstadoEquipo.EnRevision, uso, null));
    }

    [Fact]
    public void UsoIndefinidoSoloEnRevision()
    {
        var fila = new AltaEquipo(1, "012345678901237", "ARSA", CondicionStock.Nuevo, Evaluacion.EnRevision);
        Assert.True(Identificacion.Revisar([fila], [1], [], ["ARSA", "Claro"]).Valido);
        Assert.False(Identificacion.Revisar([fila with { Evaluacion = Evaluacion.Apto }], [1], [], ["ARSA", "Claro"]).Valido);
        Assert.False(Identificacion.Revisar([fila with { ImeiSecundario = fila.ImeiPrincipal }], [1], [], ["ARSA", "Claro"]).Valido);
    }

    [Fact]
    public void MarcaAmbasFilasYRespetaOrden()
    {
        var fila = new AltaEquipo(1, "012345678901237", "Claro", CondicionStock.Usado, Evaluacion.EnRevision);
        var otra = fila with { ImeiPrincipal = "012345678901245", ImeiSecundario = fila.ImeiPrincipal };
        var r = Identificacion.Revisar([fila, otra], [1], [], ["ARSA", "Claro"]);
        Assert.False(r.Valido);
        Assert.Equal(new[] { 1, 2 }, r.Filas.Select(x => x.Fila));
        Assert.All(r.Filas, f => Assert.Single(f.Errores));
    }
}
