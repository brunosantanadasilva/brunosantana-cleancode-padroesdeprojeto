using Expedicao.Aplicacao.Comum;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Pedidos;

namespace Expedicao.Aplicacao.CasosDeUso;

public sealed class CadastrarPedido(IRepositorioDeLojas lojas, IRepositorioDePedidos pedidos)
{
    public async Task<PedidoResumo> ExecutarAsync(NovoPedido novoPedido)
    {
        var loja = await lojas.ObterExistenteAsync(novoPedido.LojaId);
        var pedido = new Pedido(loja, novoPedido.PesoKg);

        await pedidos.SalvarAsync(pedido);
        return PedidoResumo.De(pedido);
    }
}
