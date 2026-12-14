namespace Expedicao.Dominio.Veiculos;

public sealed class CatalogoDeFabricas(IEnumerable<FabricaDeVeiculo> fabricas)
{
    private readonly IReadOnlyDictionary<TipoDeVeiculo, FabricaDeVeiculo> _fabricasPorTipo =
        fabricas.ToDictionary(fabrica => fabrica.Tipo);

    public FabricaDeVeiculo Para(TipoDeVeiculo tipo) =>
        _fabricasPorTipo.GetValueOrDefault(tipo) ?? throw new TipoDeVeiculoNaoSuportadoException(tipo);
}
