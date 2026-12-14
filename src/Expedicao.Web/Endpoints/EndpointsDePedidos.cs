using Expedicao.Aplicacao.CasosDeUso;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;

namespace Expedicao.Web.Endpoints;

public static class EndpointsDePedidos
{
    public static void MapearPedidos(this RouteGroupBuilder api)
    {
        var pedidos = api.MapGroup("/pedidos");

        pedidos.MapGet("/", ListarAsync);
        pedidos.MapPost("/", CadastrarAsync);
    }

    private static async Task<IEnumerable<PedidoResumo>> ListarAsync(IRepositorioDePedidos pedidos) =>
        (await pedidos.ListarAsync())
            .OrderBy(pedido => pedido.Situacao.Ordem)
            .ThenBy(pedido => pedido.Loja.Nome)
            .Select(PedidoResumo.De);

    private static async Task<IResult> CadastrarAsync(NovoPedido novoPedido, CadastrarPedido cadastrarPedido)
    {
        var pedido = await cadastrarPedido.ExecutarAsync(novoPedido);
        return Results.Created($"/api/pedidos/{pedido.Id}", pedido);
    }
}
