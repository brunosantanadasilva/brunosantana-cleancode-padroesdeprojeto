using Expedicao.Dominio.Pedidos;

namespace Expedicao.Dominio.Alocacao;

public interface IEstrategiaDeAlocacao
{
    CriterioDeAlocacao Criterio { get; }

    IEnumerable<Pedido> Priorizar(IEnumerable<Pedido> pedidosDisponiveis);
}
