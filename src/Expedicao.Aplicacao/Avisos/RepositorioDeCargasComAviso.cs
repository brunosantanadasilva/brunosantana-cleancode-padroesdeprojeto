using System.Collections.Concurrent;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Cargas;
using Expedicao.Dominio.Pedidos;

namespace Expedicao.Aplicacao.Avisos;

public sealed class RepositorioDeCargasComAviso(IRepositorioDeCargas repositorio, INotificador notificador)
    : IRepositorioDeCargas
{
    private static readonly IReadOnlyDictionary<SituacaoDoPedido, Func<Carga, string>> AvisoDaSituacao =
        new Dictionary<SituacaoDoPedido, Func<Carga, string>>
        {
            [SituacaoDoPedido.Alocado] = carga => $"Seu pedido foi alocado na carga {carga.Codigo}.",
            [SituacaoDoPedido.EmTransito] = carga => $"A carga {carga.Codigo} saiu para entrega.",
            [SituacaoDoPedido.Entregue] = carga => $"O motorista confirmou a entrega da carga {carga.Codigo}."
        };

    private readonly ConcurrentDictionary<Guid, SituacaoDoPedido> _ultimaSituacaoAvisada = new();

    public Task<Carga?> ObterPorIdAsync(Guid id) => repositorio.ObterPorIdAsync(id);

    public Task<IReadOnlyList<Carga>> ListarAsync() => repositorio.ListarAsync();

    public async Task SalvarAsync(Carga carga)
    {
        await repositorio.SalvarAsync(carga);

        var pedidosQueMudaram = carga.Pedidos.Where(AindaNaoFoiAvisado).ToList();
        pedidosQueMudaram.ForEach(MarcarComoAvisado);

        await AvisarLojasAsync(pedidosQueMudaram, carga);
    }

    private bool AindaNaoFoiAvisado(Pedido pedido) =>
        _ultimaSituacaoAvisada.GetValueOrDefault(pedido.Id) != pedido.Situacao;

    private void MarcarComoAvisado(Pedido pedido) =>
        _ultimaSituacaoAvisada[pedido.Id] = pedido.Situacao;

    private Task AvisarLojasAsync(IEnumerable<Pedido> pedidosQueMudaram, Carga carga)
    {
        var avisos = pedidosQueMudaram
            .DistinctBy(pedido => (pedido.Loja.Id, pedido.Situacao))
            .Select(pedido => notificador.NotificarAsync(pedido.Loja, AvisoDaSituacao[pedido.Situacao](carga)));

        return Task.WhenAll(avisos);
    }
}
