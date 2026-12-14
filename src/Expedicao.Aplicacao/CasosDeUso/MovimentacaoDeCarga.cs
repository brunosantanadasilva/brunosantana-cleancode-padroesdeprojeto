using Expedicao.Aplicacao.Comum;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Cargas;

namespace Expedicao.Aplicacao.CasosDeUso;

public abstract class MovimentacaoDeCarga<TSolicitacao>(IRepositorioDeCargas cargas, IRepositorioDePedidos pedidos)
{
    public async Task<CargaResumo> ExecutarAsync(TSolicitacao solicitacao)
    {
        var carga = await cargas.ObterExistenteAsync(CargaDa(solicitacao));

        Movimentar(carga, solicitacao);

        await pedidos.SalvarTodosAsync(carga.Pedidos);
        await cargas.SalvarAsync(carga);
        return CargaResumo.De(carga);
    }

    protected abstract Guid CargaDa(TSolicitacao solicitacao);

    protected abstract void Movimentar(Carga carga, TSolicitacao solicitacao);
}

public sealed class DespacharCarga(IRepositorioDeCargas cargas, IRepositorioDePedidos pedidos)
    : MovimentacaoDeCarga<Guid>(cargas, pedidos)
{
    protected override Guid CargaDa(Guid cargaId) => cargaId;

    protected override void Movimentar(Carga carga, Guid _) => carga.Despachar();
}

public sealed class ConfirmarEntregaNaLoja(IRepositorioDeCargas cargas, IRepositorioDePedidos pedidos)
    : MovimentacaoDeCarga<ConfirmacaoDeEntrega>(cargas, pedidos)
{
    protected override Guid CargaDa(ConfirmacaoDeEntrega confirmacao) => confirmacao.CargaId;

    protected override void Movimentar(Carga carga, ConfirmacaoDeEntrega confirmacao) =>
        carga.ConfirmarEntregaNaLoja(confirmacao.LojaId);
}
