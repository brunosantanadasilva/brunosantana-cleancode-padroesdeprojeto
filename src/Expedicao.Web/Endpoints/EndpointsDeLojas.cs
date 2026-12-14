using Expedicao.Aplicacao.CasosDeUso;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Microsoft.AspNetCore.Mvc;

namespace Expedicao.Web.Endpoints;

public static class EndpointsDeLojas
{
    public static void MapearLojas(this RouteGroupBuilder api)
    {
        var lojas = api.MapGroup("/lojas");

        lojas.MapGet("/", ListarAsync);
        lojas.MapPut("/{lojaId:guid}/dispositivo", RegistrarDispositivoAsync);
    }

    private static async Task<IEnumerable<LojaResumo>> ListarAsync(IRepositorioDeLojas lojas) =>
        (await lojas.ListarAsync()).OrderBy(loja => loja.Prioridade).Select(LojaResumo.De);

    private static Task<LojaResumo> RegistrarDispositivoAsync([AsParameters] RequisicaoDeDispositivo requisicao) =>
        requisicao.CasoDeUso.ExecutarAsync(requisicao.LojaId, requisicao.Dispositivo);

    private sealed record RequisicaoDeDispositivo(
        Guid LojaId,
        [FromBody] NovoDispositivo Dispositivo,
        [FromServices] RegistrarDispositivoDaLoja CasoDeUso);
}
