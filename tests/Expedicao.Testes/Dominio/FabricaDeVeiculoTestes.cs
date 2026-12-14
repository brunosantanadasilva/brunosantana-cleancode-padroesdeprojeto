using Expedicao.Dominio.Veiculos;

namespace Expedicao.Testes.Dominio;

public class FabricaDeVeiculoTestes
{
    private readonly CatalogoDeFabricas _catalogo =
        new([new FabricaDeCaminhaoGrande(), new FabricaDeCaminhaoPequeno()]);

    [Theory]
    [InlineData(TipoDeVeiculo.CaminhaoGrande, typeof(CaminhaoGrande), 14_000)]
    [InlineData(TipoDeVeiculo.CaminhaoPequeno, typeof(CaminhaoPequeno), 3_500)]
    public void CadaFabricaCriaSeuCaminhaoComSuaCapacidade(TipoDeVeiculo tipo, Type tipoEsperado, int capacidadeKg)
    {
        var veiculo = _catalogo.Para(tipo).Registrar("abc1d23");

        Assert.IsType(tipoEsperado, veiculo);
        Assert.Equal(capacidadeKg, veiculo.CapacidadeKg);
        Assert.Equal("ABC1D23", veiculo.Placa);
    }

    [Fact]
    public void RecusaPlacaVazia()
    {
        var fabrica = _catalogo.Para(TipoDeVeiculo.CaminhaoGrande);

        Assert.Throws<PlacaInvalidaException>(() => fabrica.Registrar(" "));
    }

    [Fact]
    public void RecusaTipoSemFabricaRegistrada()
    {
        var catalogoIncompleto = new CatalogoDeFabricas([new FabricaDeCaminhaoGrande()]);

        Assert.Throws<TipoDeVeiculoNaoSuportadoException>(() => catalogoIncompleto.Para(TipoDeVeiculo.CaminhaoPequeno));
    }
}
