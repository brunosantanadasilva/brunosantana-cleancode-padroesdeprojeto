using Expedicao.Aplicacao.CasosDeUso;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Lojas;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Web.Configuracao;

public static class DadosDeExemplo
{
    private static readonly decimal[] PesosDosPedidosKg = [1_200m, 800m, 2_500m, 400m, 3_100m, 950m];

    public static async Task PopularAsync(IServiceProvider servicos)
    {
        var lojas = await PopularLojasAsync(servicos.GetRequiredService<IRepositorioDeLojas>());
        await PopularVeiculosAsync(servicos.GetRequiredService<RegistrarVeiculo>());
        await PopularPedidosAsync(servicos.GetRequiredService<CadastrarPedido>(), lojas);
    }

    private static async Task<IReadOnlyList<Loja>> PopularLojasAsync(IRepositorioDeLojas repositorio)
    {
        Loja[] lojas =
        [
            new("Loja Centro", PrioridadeDaLoja.Alta),
            new("Loja Zona Norte", PrioridadeDaLoja.Media),
            new("Loja Zona Sul", PrioridadeDaLoja.Baixa)
        ];

        foreach (var loja in lojas)
            await repositorio.SalvarAsync(loja);

        return lojas;
    }

    private static async Task PopularVeiculosAsync(RegistrarVeiculo registrarVeiculo)
    {
        await registrarVeiculo.ExecutarAsync(new NovoVeiculo(TipoDeVeiculo.CaminhaoGrande, "RJB4E21"));
        await registrarVeiculo.ExecutarAsync(new NovoVeiculo(TipoDeVeiculo.CaminhaoPequeno, "RJP7C03"));
    }

    private static async Task PopularPedidosAsync(CadastrarPedido cadastrarPedido, IReadOnlyList<Loja> lojas)
    {
        var pedidos = PesosDosPedidosKg.Select((pesoKg, posicao) =>
            new NovoPedido(lojas[posicao % lojas.Count].Id, pesoKg));

        foreach (var pedido in pedidos)
            await cadastrarPedido.ExecutarAsync(pedido);
    }
}
