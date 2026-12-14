using Expedicao.Dominio.Cargas;
using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Dominio.Alocacao;

public sealed class MontadorDeCarga(IEstrategiaDeAlocacao estrategia)
{
    public Carga Montar(IEnumerable<Pedido> pedidosDisponiveis, Veiculo veiculo)
    {
        veiculo.GarantirQueEstaLivre();
        var carga = new Carga();

        foreach (var pedido in SelecionarQueCabem(pedidosDisponiveis, veiculo))
            carga.Adicionar(pedido);

        carga.AlocarEm(veiculo);
        return carga;
    }

    private IEnumerable<Pedido> SelecionarQueCabem(IEnumerable<Pedido> pedidosDisponiveis, Veiculo veiculo)
    {
        var pesoAcumuladoKg = 0m;

        foreach (var pedido in estrategia.Priorizar(pedidosDisponiveis))
        {
            if (!veiculo.Suporta(pesoAcumuladoKg + pedido.PesoKg))
                continue;

            pesoAcumuladoKg += pedido.PesoKg;
            yield return pedido;
        }
    }
}
