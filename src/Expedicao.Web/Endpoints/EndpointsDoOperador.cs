using Expedicao.Aplicacao.Portas;
using Expedicao.Infraestrutura.Notificacoes;

namespace Expedicao.Web.Endpoints;

public static class EndpointsDoOperador
{
    public static void MapearOperador(this RouteGroupBuilder api) =>
        api.MapGet("/operador", (IOperadorAtual operador) => new { operador.Nome, operador.Email, operador.Perfil });

    public static void MapearAvisos(this RouteGroupBuilder api) =>
        api.MapGet("/avisos", (CaixaDeAvisosSimulados caixa) => caixa.ListarDoMaisRecente());
}
