using Expedicao.Dominio.Cargas;
using Expedicao.Dominio.Lojas;
using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Aplicacao.Dtos;

public sealed record LojaResumo(Guid Id, string Nome, string Prioridade, bool PodeReceberPush)
{
    public static LojaResumo De(Loja loja) =>
        new(loja.Id, loja.Nome, loja.Prioridade.ToString(), loja.PodeReceberPush);
}

public sealed record PedidoResumo(Guid Id, string Loja, decimal PesoKg, string Situacao)
{
    public static PedidoResumo De(Pedido pedido) =>
        new(pedido.Id, pedido.Loja.Nome, pedido.PesoKg, pedido.Situacao.Descricao);
}

public sealed record VeiculoResumo(Guid Id, string Placa, string Modelo, decimal CapacidadeKg, bool EmUso)
{
    public static VeiculoResumo De(Veiculo veiculo) =>
        new(veiculo.Id, veiculo.Placa, veiculo.Modelo, veiculo.CapacidadeKg, veiculo.EmUso);
}

public sealed record ParadaResumo(Guid LojaId, string Loja, bool Entregue);

public sealed record CargaResumo(
    Guid Id,
    string Codigo,
    string Situacao,
    VeiculoResumo? Veiculo,
    decimal PesoTotalKg,
    IReadOnlyList<PedidoResumo> Pedidos,
    IReadOnlyList<ParadaResumo> Paradas,
    IReadOnlyList<RegistroDeSituacao> Historico)
{
    public static CargaResumo De(Carga carga) =>
        new(
            carga.Id,
            carga.Codigo,
            carga.Situacao,
            carga.Veiculo is null ? null : VeiculoResumo.De(carga.Veiculo),
            carga.PesoTotalKg,
            carga.Pedidos.Select(PedidoResumo.De).ToList(),
            ParadasDe(carga),
            carga.Historico);

    private static List<ParadaResumo> ParadasDe(Carga carga)
    {
        var aguardando = carga.LojasAguardandoEntrega.ToHashSet();

        return carga.LojasDeDestino
            .Select(loja => new ParadaResumo(loja.Id, loja.Nome, !aguardando.Contains(loja)))
            .ToList();
    }
}
