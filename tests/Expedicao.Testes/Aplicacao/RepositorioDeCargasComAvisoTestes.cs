using Compartilhado;
using Expedicao.Aplicacao.Avisos;
using Expedicao.Aplicacao.CasosDeUso;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Cargas;
using Expedicao.Dominio.Lojas;
using Expedicao.Infraestrutura.Persistencia;
using static Expedicao.Testes.Apoio.Exemplos;

namespace Expedicao.Testes.Aplicacao;

public class RepositorioDeCargasComAvisoTestes
{
    private readonly NotificadorEspiao _notificador = new();
    private readonly RepositorioDePedidosEmMemoria _pedidos = new();
    private readonly IRepositorioDeCargas _cargas;

    public RepositorioDeCargasComAvisoTestes() =>
        _cargas = new RepositorioDeCargasComAviso(new RepositorioDeCargasEmMemoria(), _notificador);

    [Fact]
    public async Task AoAlocarAvisaCadaLojaDeDestino()
    {
        var carga = CargaAlocadaParaDuasLojas();

        await _cargas.SalvarAsync(carga);

        Assert.Equal([LojaComum, LojaPrioritaria], _notificador.Avisos.Select(aviso => aviso.Loja));
        Assert.All(_notificador.Avisos, aviso => Assert.Contains("alocado na carga", aviso.Mensagem));
    }

    [Fact]
    public async Task AvisaUmaVezSoPorLojaMesmoComVariosPedidosDela()
    {
        var carga = new Carga();
        carga.Adicionar(PedidoDaLoja(LojaComum, 500m));
        carga.Adicionar(PedidoDaLoja(LojaComum, 300m));
        carga.AlocarEm(CaminhaoPequeno());

        await _cargas.SalvarAsync(carga);

        Assert.Single(_notificador.Avisos);
    }

    [Fact]
    public async Task NaoRepeteOAvisoQuandoASituacaoNaoMudou()
    {
        var carga = CargaAlocadaParaDuasLojas();

        await _cargas.SalvarAsync(carga);
        await _cargas.SalvarAsync(carga);

        Assert.Equal(2, _notificador.Avisos.Count);
    }

    [Fact]
    public async Task AoDespacharAvisaQueACargaSaiuParaEntrega()
    {
        var carga = CargaAlocadaParaDuasLojas();
        await _cargas.SalvarAsync(carga);

        await new DespacharCarga(_cargas, _pedidos).ExecutarAsync(carga.Id);

        Assert.Equal(4, _notificador.Avisos.Count);
        Assert.All(_notificador.Avisos.Skip(2), aviso => Assert.Contains("saiu para entrega", aviso.Mensagem));
    }

    [Fact]
    public async Task AEntregaConfirmadaAvisaSoALojaAtendida()
    {
        var carga = CargaAlocadaParaDuasLojas();
        carga.Despachar();
        await _cargas.SalvarAsync(carga);
        var avisosAntes = _notificador.Avisos.Count;

        await new ConfirmarEntregaNaLoja(_cargas, _pedidos).ExecutarAsync(new ConfirmacaoDeEntrega(carga.Id, LojaComum.Id));

        var aviso = Assert.Single(_notificador.Avisos.Skip(avisosAntes));
        Assert.Equal(LojaComum, aviso.Loja);
        Assert.Contains("confirmou a entrega", aviso.Mensagem);
    }

    [Fact]
    public async Task MovimentarCargaInexistenteInformaQueNaoEncontrou()
    {
        var despachar = new DespacharCarga(_cargas, _pedidos);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => despachar.ExecutarAsync(Guid.NewGuid()));
    }

    private static Carga CargaAlocadaParaDuasLojas()
    {
        var carga = new Carga();
        carga.Adicionar(PedidoDaLoja(LojaComum, 500m));
        carga.Adicionar(PedidoDaLoja(LojaPrioritaria, 700m));
        carga.AlocarEm(CaminhaoPequeno());
        return carga;
    }

    private sealed class NotificadorEspiao : INotificador
    {
        public List<(Loja Loja, string Mensagem)> Avisos { get; } = [];

        public Task NotificarAsync(Loja loja, string mensagem)
        {
            Avisos.Add((loja, mensagem));
            return Task.CompletedTask;
        }
    }
}
