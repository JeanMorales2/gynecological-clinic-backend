using Ginecologia.Modules.ConsultaMedica.Domain;
using Xunit;

namespace Ginecologia.Modules.Tests.ConsultaMedica;

public class ConsultaEstudioTests
{
    private const string DatosValidos = """{"header":{"medicoRealiza":"Dra. María Isabela Pavón"},"data":{"conclusion":"Normal"}}""";

    private static Consulta NuevaConsulta() => Consulta.CrearBorrador(Guid.NewGuid(), new DateOnly(2026, 12, 2), Guid.NewGuid());

    [Theory]
    [InlineData("usg-pelvico", "Ultrasonido")]
    [InlineData("usg-obstetrico-temprano", "Ultrasonido")]
    [InlineData("usg-obstetrico", "Ultrasonido")]
    [InlineData("us-primer-trimestre", "Ultrasonido")]
    [InlineData("estructural-segundo-trimestre", "Ultrasonido")]
    [InlineData("usg-gemelar", "Ultrasonido")]
    [InlineData("colposcopia", "Colposcopia")]
    public void Create_ConCadaTipoValido_AsignaLaCategoria(string tipo, string categoria)
    {
        var estudio = ConsultaEstudio.Create(Guid.NewGuid(), tipo, new DateOnly(2026, 12, 2), DatosValidos, Guid.NewGuid());

        Assert.Equal(tipo, estudio.Tipo);
        Assert.Equal(categoria, estudio.Categoria);
    }

    [Theory]
    [InlineData("")]
    [InlineData("rayos-x")]
    [InlineData("USG-PELVICO")]
    public void Create_ConTipoInvalido_Lanza(string tipo)
    {
        Assert.Throws<ArgumentException>(() => ConsultaEstudio.Create(Guid.NewGuid(), tipo, new DateOnly(2026, 12, 2), DatosValidos, Guid.NewGuid()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("no es json")]
    [InlineData("[1,2,3]")]
    [InlineData("\"texto\"")]
    public void Create_ConDatosQueNoSonUnObjetoJson_Lanza(string datos)
    {
        Assert.Throws<ArgumentException>(() => ConsultaEstudio.Create(Guid.NewGuid(), "colposcopia", new DateOnly(2026, 12, 2), datos, Guid.NewGuid()));
    }

    [Fact]
    public void Create_ConDatosMasGrandesQueElLimite_Lanza()
    {
        var datos = "{\"x\":\"" + new string('a', ConsultaEstudio.MaxDatosBytes) + "\"}";

        Assert.Throws<ArgumentException>(() => ConsultaEstudio.Create(Guid.NewGuid(), "colposcopia", new DateOnly(2026, 12, 2), datos, Guid.NewGuid()));
    }

    [Fact]
    public void Actualizar_CambiaFechaYDatos_PeroNoElTipo()
    {
        var estudio = ConsultaEstudio.Create(Guid.NewGuid(), "usg-pelvico", new DateOnly(2026, 12, 2), DatosValidos, Guid.NewGuid());

        estudio.Actualizar(new DateOnly(2026, 12, 3), """{"data":{"conclusion":"Otra"}}""");

        Assert.Equal(new DateOnly(2026, 12, 3), estudio.FechaEstudio);
        Assert.Contains("Otra", estudio.DatosJson);
        Assert.Equal("usg-pelvico", estudio.Tipo);
    }

    [Fact]
    public void AddEstudio_EnBorrador_QuedaLigadoALaConsulta()
    {
        var consulta = NuevaConsulta();

        var estudio = consulta.AddEstudio("colposcopia", new DateOnly(2026, 12, 2), DatosValidos, Guid.NewGuid());

        Assert.Equal(consulta.Id, estudio.ConsultaId);
        Assert.Single(consulta.Estudios);
    }

    [Fact]
    public void AddUpdateYRemoveEstudio_DespuesDeFinalizar_Lanzan()
    {
        var consulta = NuevaConsulta();
        var estudio = consulta.AddEstudio("usg-pelvico", new DateOnly(2026, 12, 2), DatosValidos, Guid.NewGuid());
        consulta.Finalizar();

        Assert.Throws<ConsultaFinalizadaException>(() => consulta.AddEstudio("colposcopia", new DateOnly(2026, 12, 2), DatosValidos, Guid.NewGuid()));
        Assert.Throws<ConsultaFinalizadaException>(() => consulta.UpdateEstudio(estudio.Id, new DateOnly(2026, 12, 2), DatosValidos));
        Assert.Throws<ConsultaFinalizadaException>(() => consulta.RemoveEstudio(estudio.Id));
    }

    [Fact]
    public void UpdateYRemoveEstudio_ConIdInexistente_LanzaKeyNotFound()
    {
        var consulta = NuevaConsulta();

        Assert.Throws<KeyNotFoundException>(() => consulta.UpdateEstudio(Guid.NewGuid(), new DateOnly(2026, 12, 2), DatosValidos));
        Assert.Throws<KeyNotFoundException>(() => consulta.RemoveEstudio(Guid.NewGuid()));
    }

    [Fact]
    public void RemoveEstudio_EnBorrador_LoQuita()
    {
        var consulta = NuevaConsulta();
        var estudio = consulta.AddEstudio("colposcopia", new DateOnly(2026, 12, 2), DatosValidos, Guid.NewGuid());

        consulta.RemoveEstudio(estudio.Id);

        Assert.Empty(consulta.Estudios);
    }
}
