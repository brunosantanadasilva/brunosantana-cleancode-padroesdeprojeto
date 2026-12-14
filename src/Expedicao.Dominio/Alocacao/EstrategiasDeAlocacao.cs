using Expedicao.Dominio.Pedidos;

namespace Expedicao.Dominio.Alocacao;

public sealed class AlocacaoPorPeso : IEstrategiaDeAlocacao
{
    public CriterioDeAlocacao Criterio => CriterioDeAlocacao.PorPeso;

    public IEnumerable<Pedido> Priorizar(IEnumerable<Pedido> pedidosDisponiveis) =>
        pedidosDisponiveis.OrderByDescending(pedido => pedido.PesoKg);
}

public sealed class AlocacaoPorPrioridadeDaLoja : IEstrategiaDeAlocacao
{
    public CriterioDeAlocacao Criterio => CriterioDeAlocacao.PorPrioridadeDaLoja;

    public IEnumerable<Pedido> Priorizar(IEnumerable<Pedido> pedidosDisponiveis) =>
        pedidosDisponiveis
            .OrderBy(pedido => pedido.Loja.Prioridade)
            .ThenByDescending(pedido => pedido.PesoKg);
}
