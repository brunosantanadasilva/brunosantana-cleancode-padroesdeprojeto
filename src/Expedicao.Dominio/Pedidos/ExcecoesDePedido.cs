using Compartilhado;

namespace Expedicao.Dominio.Pedidos;

public sealed class PesoInvalidoException(decimal pesoKg)
    : RegraDeNegocioException($"O peso do pedido deve ser maior que zero. Informado: {pesoKg} kg.");

public sealed class PedidoIndisponivelException(Guid pedidoId)
    : RegraDeNegocioException($"O pedido {pedidoId} já está em outra carga.");

public sealed class PedidoNaoEstaEmTransitoException(Guid pedidoId, SituacaoDoPedido situacao)
    : RegraDeNegocioException($"O pedido {pedidoId} está '{situacao.Descricao}' e só pode ser entregue em trânsito.");
