using Compartilhado;
using Expedicao.Dominio.Lojas;

namespace Expedicao.Dominio.Pedidos;

public sealed class Pedido : IEntidade
{
    public Pedido(Loja loja, decimal pesoKg)
    {
        GarantirPesoPositivo(pesoKg);
        Loja = loja;
        PesoKg = pesoKg;
    }

    public Guid Id { get; } = Guid.NewGuid();
    public Loja Loja { get; }
    public decimal PesoKg { get; }
    public SituacaoDoPedido Situacao { get; private set; } = SituacaoDoPedido.Aprovado;

    public bool EstaDisponivel => Situacao == SituacaoDoPedido.Aprovado;

    internal void ReservarParaCarga()
    {
        if (!EstaDisponivel)
            throw new PedidoIndisponivelException(Id);

        Situacao = SituacaoDoPedido.Alocado;
    }

    internal void MarcarEmTransito() => Situacao = SituacaoDoPedido.EmTransito;

    internal void MarcarEntregue()
    {
        if (Situacao != SituacaoDoPedido.EmTransito)
            throw new PedidoNaoEstaEmTransitoException(Id, Situacao);

        Situacao = SituacaoDoPedido.Entregue;
    }

    private static void GarantirPesoPositivo(decimal pesoKg)
    {
        if (pesoKg <= 0)
            throw new PesoInvalidoException(pesoKg);
    }
}
