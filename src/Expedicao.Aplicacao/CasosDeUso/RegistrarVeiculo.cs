using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Aplicacao.CasosDeUso;

public sealed class RegistrarVeiculo(CatalogoDeFabricas fabricas, IRepositorioDeVeiculos veiculos)
{
    public async Task<VeiculoResumo> ExecutarAsync(NovoVeiculo novoVeiculo)
    {
        var veiculo = fabricas.Para(novoVeiculo.Tipo).Registrar(novoVeiculo.Placa);

        await veiculos.SalvarAsync(veiculo);
        return VeiculoResumo.De(veiculo);
    }
}
