using Compartilhado;
using Expedicao.Dominio.Cargas.Estados;
using Expedicao.Dominio.Lojas;
using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Dominio.Cargas;

public sealed class Carga : IEntidade
{
    private readonly List<Pedido> _pedidos = [];
    private readonly List<RegistroDeSituacao> _historico = [];
    private EstadoDaCarga _estado = new CargaCriada();

    public Carga() => RegistrarSituacaoAtual();

    public Guid Id { get; } = Guid.NewGuid();
    public string Codigo => Id.ToString()[..8].ToUpperInvariant();
    public string Situacao => _estado.Nome;
    public bool AguardaEntregas => _estado.AguardaEntregas;
    public Veiculo? Veiculo { get; private set; }
    public IReadOnlyList<Pedido> Pedidos => _pedidos;
    public IReadOnlyList<RegistroDeSituacao> Historico => _historico;
    public decimal PesoTotalKg => _pedidos.Sum(pedido => pedido.PesoKg);
    public IEnumerable<Loja> LojasDeDestino => _pedidos.Select(pedido => pedido.Loja).Distinct();
    public IEnumerable<Loja> LojasAguardandoEntrega => PedidosNaoEntregues.Select(pedido => pedido.Loja).Distinct();
    public bool TodasAsLojasForamAtendidas => !PedidosNaoEntregues.Any();

    private IEnumerable<Pedido> PedidosNaoEntregues =>
        _pedidos.Where(pedido => pedido.Situacao != SituacaoDoPedido.Entregue);

    public void Adicionar(Pedido pedido) => _estado.Adicionar(this, pedido);
    public void AlocarEm(Veiculo veiculo) => _estado.Alocar(this, veiculo);
    public void Despachar() => _estado.Despachar(this);
    public void ConfirmarEntregaNaLoja(Guid lojaId) => _estado.ConfirmarEntrega(this, lojaId);

    internal void IncluirPedido(Pedido pedido)
    {
        pedido.ReservarParaCarga();
        _pedidos.Add(pedido);
    }

    internal void VincularVeiculo(Veiculo veiculo)
    {
        GarantirQueNaoEstaVazia();
        GarantirQueCabeNo(veiculo);
        veiculo.Reservar();
        Veiculo = veiculo;
    }

    internal void LiberarVeiculo() => Veiculo?.Liberar();

    internal void MarcarPedidosEmTransito() => _pedidos.ForEach(pedido => pedido.MarcarEmTransito());

    internal void EntregarPedidosDaLoja(Guid lojaId)
    {
        foreach (var pedido in PedidosDaLoja(lojaId))
            pedido.MarcarEntregue();
    }

    internal void MudarPara(EstadoDaCarga novoEstado)
    {
        _estado = novoEstado;
        RegistrarSituacaoAtual();
    }

    private List<Pedido> PedidosDaLoja(Guid lojaId)
    {
        var pedidosDaLoja = _pedidos.Where(pedido => pedido.Loja.Id == lojaId).ToList();

        if (pedidosDaLoja.Count == 0)
            throw new LojaForaDaCargaException(lojaId, Codigo);

        return pedidosDaLoja;
    }

    private void GarantirQueNaoEstaVazia()
    {
        if (_pedidos.Count == 0)
            throw new CargaVaziaException();
    }

    private void GarantirQueCabeNo(Veiculo veiculo)
    {
        if (!veiculo.Suporta(PesoTotalKg))
            throw new CapacidadeExcedidaException(veiculo, PesoTotalKg);
    }

    private void RegistrarSituacaoAtual() =>
        _historico.Add(new RegistroDeSituacao(Situacao, DateTimeOffset.Now));
}
