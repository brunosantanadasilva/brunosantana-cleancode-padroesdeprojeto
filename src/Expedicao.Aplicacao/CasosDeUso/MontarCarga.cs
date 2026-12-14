using Expedicao.Aplicacao.Comum;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Alocacao;

namespace Expedicao.Aplicacao.CasosDeUso;

public sealed class MontarCarga(
    IRepositorioDeVeiculos veiculos,
    IRepositorioDePedidos pedidos,
    IRepositorioDeCargas cargas,
    CatalogoDeEstrategias estrategias)
{
    public async Task<CargaResumo> ExecutarAsync(SolicitacaoDeMontagem solicitacao)
    {
        var veiculo = await veiculos.ObterExistenteAsync(solicitacao.VeiculoId);
        var pedidosDisponiveis = await pedidos.ListarDisponiveisAsync();
        var montador = new MontadorDeCarga(estrategias.Para(solicitacao.Criterio));

        var carga = montador.Montar(pedidosDisponiveis, veiculo);

        await pedidos.SalvarTodosAsync(carga.Pedidos);
        await cargas.SalvarAsync(carga);
        return CargaResumo.De(carga);
    }
}
