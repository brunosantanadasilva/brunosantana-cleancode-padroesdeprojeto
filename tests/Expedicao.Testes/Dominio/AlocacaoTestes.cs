using Expedicao.Dominio.Alocacao;
using Expedicao.Dominio.Veiculos;
using static Expedicao.Testes.Apoio.Exemplos;

namespace Expedicao.Testes.Dominio;

public class AlocacaoTestes
{
    [Fact]
    public void PorPesoComecaPelosPedidosMaisPesados()
    {
        var pedidos = new[] { PedidoDe(300m), PedidoDe(2_000m), PedidoDe(900m) };

        var ordem = new AlocacaoPorPeso().Priorizar(pedidos).Select(pedido => pedido.PesoKg);

        Assert.Equal([2_000m, 900m, 300m], ordem);
    }

    [Fact]
    public void PorPrioridadeComecaPelasLojasPrioritarias()
    {
        var pedidoComum = PedidoDaLoja(LojaComum, 3_000m);
        var pedidoPrioritario = PedidoDaLoja(LojaPrioritaria, 200m);

        var ordem = new AlocacaoPorPrioridadeDaLoja().Priorizar([pedidoComum, pedidoPrioritario]);

        Assert.Equal([pedidoPrioritario, pedidoComum], ordem);
    }

    [Fact]
    public void MontadorLevaApenasOsPedidosQueCabemNoVeiculo()
    {
        var pedidos = new[] { PedidoDe(2_000m), PedidoDe(1_000m), PedidoDe(1_200m) };
        var montador = new MontadorDeCarga(new AlocacaoPorPeso());

        var carga = montador.Montar(pedidos, CaminhaoPequeno());

        Assert.Equal("Alocada", carga.Situacao);
        Assert.Equal(3_200m, carga.PesoTotalKg);
        Assert.True(pedidos[1].EstaDisponivel);
    }

    [Fact]
    public void EstrategiaEscolhidaMudaOsPedidosQueEntramNaCarga()
    {
        var pedidoComumPesado = PedidoDaLoja(LojaComum, 3_000m);
        var pedidoPrioritarioLeve = PedidoDaLoja(LojaPrioritaria, 1_000m);
        var montador = new MontadorDeCarga(new AlocacaoPorPrioridadeDaLoja());

        var carga = montador.Montar([pedidoComumPesado, pedidoPrioritarioLeve], CaminhaoPequeno());

        Assert.Equal([pedidoPrioritarioLeve], carga.Pedidos);
    }

    [Fact]
    public void MontadorRecusaVeiculoEmUsoSemReservarNenhumPedido()
    {
        var caminhao = CaminhaoPequeno();
        var montador = new MontadorDeCarga(new AlocacaoPorPeso());
        montador.Montar([PedidoDe(1_000m)], caminhao);
        var pedidoDaProximaCarga = PedidoDe(500m);

        Assert.Throws<VeiculoEmUsoException>(() => montador.Montar([pedidoDaProximaCarga], caminhao));
        Assert.True(pedidoDaProximaCarga.EstaDisponivel);
    }
}
