using Expedicao.Dominio.Cargas;
using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;
using static Expedicao.Testes.Apoio.Exemplos;

namespace Expedicao.Testes.Dominio;

public class CargaTestes
{
    [Fact]
    public void PercorreAsSituacoesAprovadasAteAEntrega()
    {
        var carga = CargaAlocadaCom(PedidoDe(1_000m));

        carga.Despachar();
        carga.ConfirmarEntregaNaLoja(LojaComum.Id);

        Assert.Equal("Entregue", carga.Situacao);
        Assert.Equal(["Criada", "Alocada", "Em Trânsito", "Entregue"], carga.Historico.Select(registro => registro.Situacao));
    }

    [Fact]
    public void PedidosAcompanhamODespachoEAEntrega()
    {
        var pedido = PedidoDe(1_000m);
        var carga = CargaAlocadaCom(pedido);
        Assert.Equal(SituacaoDoPedido.Alocado, pedido.Situacao);

        carga.Despachar();
        Assert.Equal(SituacaoDoPedido.EmTransito, pedido.Situacao);

        carga.ConfirmarEntregaNaLoja(LojaComum.Id);
        Assert.Equal(SituacaoDoPedido.Entregue, pedido.Situacao);
    }

    [Fact]
    public void ACargaSoFicaEntregueDepoisDeAtenderTodasAsLojas()
    {
        var carga = CargaAlocadaCom(PedidoDaLoja(LojaComum, 500m), PedidoDaLoja(LojaPrioritaria, 700m));
        carga.Despachar();

        carga.ConfirmarEntregaNaLoja(LojaComum.Id);
        Assert.Equal("Em Trânsito", carga.Situacao);
        Assert.Equal([LojaPrioritaria], carga.LojasAguardandoEntrega);

        carga.ConfirmarEntregaNaLoja(LojaPrioritaria.Id);
        Assert.Equal("Entregue", carga.Situacao);
    }

    [Fact]
    public void ConfirmarALojaEntregaTodosOsPedidosDelaNaCarga()
    {
        var primeiro = PedidoDaLoja(LojaComum, 500m);
        var segundo = PedidoDaLoja(LojaComum, 300m);
        var carga = CargaAlocadaCom(primeiro, segundo);
        carga.Despachar();

        carga.ConfirmarEntregaNaLoja(LojaComum.Id);

        Assert.All([primeiro, segundo], pedido => Assert.Equal(SituacaoDoPedido.Entregue, pedido.Situacao));
    }

    [Fact]
    public void NaoConfirmaEntregaAntesDoDespacho()
    {
        var carga = CargaAlocadaCom(PedidoDe(1_000m));

        Assert.Throws<TransicaoInvalidaException>(() => carga.ConfirmarEntregaNaLoja(LojaComum.Id));
    }

    [Fact]
    public void NaoConfirmaDuasVezesAMesmaLoja()
    {
        var carga = CargaAlocadaCom(PedidoDaLoja(LojaComum, 500m), PedidoDaLoja(LojaPrioritaria, 700m));
        carga.Despachar();
        carga.ConfirmarEntregaNaLoja(LojaComum.Id);

        Assert.Throws<PedidoNaoEstaEmTransitoException>(() => carga.ConfirmarEntregaNaLoja(LojaComum.Id));
    }

    [Fact]
    public void NaoConfirmaEntregaEmLojaQueNaoEstaNaCarga()
    {
        var carga = CargaAlocadaCom(PedidoDe(500m));
        carga.Despachar();

        Assert.Throws<LojaForaDaCargaException>(() => carga.ConfirmarEntregaNaLoja(LojaPrioritaria.Id));
    }

    [Fact]
    public void SoACargaEmTransitoAguardaEntregas()
    {
        var carga = CargaAlocadaCom(PedidoDe(500m));
        Assert.False(carga.AguardaEntregas);

        carga.Despachar();
        Assert.True(carga.AguardaEntregas);
    }

    [Fact]
    public void NaoAlocaCargaAcimaDaCapacidadeDoVeiculo()
    {
        var carga = new Carga();
        carga.Adicionar(PedidoDe(4_000m));

        Assert.Throws<CapacidadeExcedidaException>(() => carga.AlocarEm(CaminhaoPequeno()));
        Assert.Equal("Criada", carga.Situacao);
    }

    [Fact]
    public void OVeiculoFicaEmUsoAteAUltimaLojaSerAtendida()
    {
        var caminhao = CaminhaoPequeno();
        var carga = CargaAlocadaNo(caminhao, PedidoDaLoja(LojaComum, 500m), PedidoDaLoja(LojaPrioritaria, 700m));
        Assert.True(caminhao.EmUso);

        carga.Despachar();
        carga.ConfirmarEntregaNaLoja(LojaComum.Id);
        Assert.True(caminhao.EmUso);

        carga.ConfirmarEntregaNaLoja(LojaPrioritaria.Id);
        Assert.False(caminhao.EmUso);
    }

    [Fact]
    public void NaoAlocaVeiculoQueJaEstaEmOutraCarga()
    {
        var caminhao = CaminhaoPequeno();
        CargaAlocadaNo(caminhao, PedidoDe(500m));
        var outraCarga = new Carga();
        outraCarga.Adicionar(PedidoDe(300m));

        Assert.Throws<VeiculoEmUsoException>(() => outraCarga.AlocarEm(caminhao));
        Assert.Equal("Criada", outraCarga.Situacao);
    }

    [Fact]
    public void NaoAlocaCargaVazia()
    {
        var carga = new Carga();

        Assert.Throws<CargaVaziaException>(() => carga.AlocarEm(CaminhaoGrande()));
    }

    [Fact]
    public void NaoDespachaCargaQueAindaNaoFoiAlocada()
    {
        var carga = new Carga();

        Assert.Throws<TransicaoInvalidaException>(carga.Despachar);
    }

    [Fact]
    public void NaoAceitaNovosPedidosDepoisDeAlocada()
    {
        var carga = CargaAlocadaCom(PedidoDe(1_000m));

        Assert.Throws<TransicaoInvalidaException>(() => carga.Adicionar(PedidoDe(100m)));
    }

    [Fact]
    public void CargaEntregueRecusaQualquerOperacao()
    {
        var carga = CargaAlocadaCom(PedidoDe(1_000m));
        carga.Despachar();
        carga.ConfirmarEntregaNaLoja(LojaComum.Id);

        Assert.Throws<TransicaoInvalidaException>(carga.Despachar);
        Assert.Throws<TransicaoInvalidaException>(() => carga.ConfirmarEntregaNaLoja(LojaComum.Id));
    }

    [Fact]
    public void PedidoAdicionadoFicaReservadoEDeixaDeEstarDisponivel()
    {
        var pedido = PedidoDe(500m);
        new Carga().Adicionar(pedido);

        Assert.Equal(SituacaoDoPedido.Alocado, pedido.Situacao);
        Assert.Throws<PedidoIndisponivelException>(() => new Carga().Adicionar(pedido));
    }

    private static Carga CargaAlocadaCom(params Pedido[] pedidos) => CargaAlocadaNo(CaminhaoPequeno(), pedidos);

    private static Carga CargaAlocadaNo(Veiculo veiculo, params Pedido[] pedidos)
    {
        var carga = new Carga();

        foreach (var pedido in pedidos)
            carga.Adicionar(pedido);

        carga.AlocarEm(veiculo);
        return carga;
    }
}
