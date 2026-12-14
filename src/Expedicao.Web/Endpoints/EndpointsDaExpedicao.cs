using Expedicao.Web.Login;

namespace Expedicao.Web.Endpoints;

public static class EndpointsDaExpedicao
{
    public static void MapearEndpointsDaExpedicao(this RouteGroupBuilder api)
    {
        api.MapearOperador();

        var operador = api.MapGroup(string.Empty).RequireAuthorization(Perfis.Operador);
        operador.MapearLojas();
        operador.MapearPedidos();
        operador.MapearVeiculos();
        operador.MapearCargas();
        operador.MapearAvisos();

        var motorista = api.MapGroup(string.Empty).RequireAuthorization(Perfis.Motorista);
        motorista.MapearEntregas();
    }
}
