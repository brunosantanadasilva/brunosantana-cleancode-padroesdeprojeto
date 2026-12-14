using Expedicao.Aplicacao.CasosDeUso;
using Expedicao.Aplicacao.Comum;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;
using Microsoft.AspNetCore.Mvc;

namespace Expedicao.Web.Endpoints;

public static class EndpointsDeCargas
{
    public static void MapearCargas(this RouteGroupBuilder api)
    {
        var cargas = api.MapGroup("/cargas");

        cargas.MapGet("/", ListarAsync);
        cargas.MapGet("/{cargaId:guid}", ObterAsync);
        cargas.MapPost("/", MontarAsync);
        cargas.MapPost("/{cargaId:guid}/despacho", (Guid cargaId, DespacharCarga despachar) => despachar.ExecutarAsync(cargaId));
    }

    public static void MapearEntregas(this RouteGroupBuilder api)
    {
        var entregas = api.MapGroup("/entregas");

        entregas.MapGet("/", ListarAguardandoEntregaAsync);
        entregas.MapPost("/{cargaId:guid}/lojas/{lojaId:guid}", ConfirmarAsync);
    }

    private static async Task<IEnumerable<CargaResumo>> ListarAsync(IRepositorioDeCargas cargas) =>
        (await cargas.ListarAsync())
            .OrderByDescending(carga => carga.Historico[0].Em)
            .Select(CargaResumo.De);

    private static async Task<IEnumerable<CargaResumo>> ListarAguardandoEntregaAsync(IRepositorioDeCargas cargas) =>
        (await cargas.ListarAsync())
            .Where(carga => carga.AguardaEntregas)
            .OrderBy(carga => carga.Historico[0].Em)
            .Select(CargaResumo.De);

    private static Task<CargaResumo> ConfirmarAsync([AsParameters] RequisicaoDeEntrega requisicao) =>
        requisicao.CasoDeUso.ExecutarAsync(new ConfirmacaoDeEntrega(requisicao.CargaId, requisicao.LojaId));

    private sealed record RequisicaoDeEntrega(
        Guid CargaId,
        Guid LojaId,
        [FromServices] ConfirmarEntregaNaLoja CasoDeUso);

    private static async Task<CargaResumo> ObterAsync(Guid cargaId, IRepositorioDeCargas cargas) =>
        CargaResumo.De(await cargas.ObterExistenteAsync(cargaId));

    private static async Task<IResult> MontarAsync(SolicitacaoDeMontagem solicitacao, MontarCarga montarCarga)
    {
        var carga = await montarCarga.ExecutarAsync(solicitacao);
        return Results.Created($"/api/cargas/{carga.Id}", carga);
    }
}
