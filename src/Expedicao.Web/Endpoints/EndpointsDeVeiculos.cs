using Expedicao.Aplicacao.CasosDeUso;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;

namespace Expedicao.Web.Endpoints;

public static class EndpointsDeVeiculos
{
    public static void MapearVeiculos(this RouteGroupBuilder api)
    {
        var veiculos = api.MapGroup("/veiculos");

        veiculos.MapGet("/", ListarAsync);
        veiculos.MapPost("/", RegistrarAsync);
    }

    private static async Task<IEnumerable<VeiculoResumo>> ListarAsync(IRepositorioDeVeiculos veiculos) =>
        (await veiculos.ListarAsync())
            .OrderByDescending(veiculo => veiculo.CapacidadeKg)
            .Select(VeiculoResumo.De);

    private static async Task<IResult> RegistrarAsync(NovoVeiculo novoVeiculo, RegistrarVeiculo registrarVeiculo)
    {
        var veiculo = await registrarVeiculo.ExecutarAsync(novoVeiculo);
        return Results.Created($"/api/veiculos/{veiculo.Id}", veiculo);
    }
}
