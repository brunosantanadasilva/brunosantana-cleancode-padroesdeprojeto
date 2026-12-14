using Expedicao.Aplicacao.Portas;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Expedicao.Web.Login;

public abstract class ModoDeLogin
{
    protected const string EsquemaDaSessao = CookieAuthenticationDefaults.AuthenticationScheme;
    protected static AuthenticationProperties VoltarParaInicio() => new() { RedirectUri = "/" };

    public void RegistrarServicos(IServiceCollection servicos)
    {
        var autenticacao = servicos
            .AddAuthentication(EsquemaDaSessao)
            .AddCookie(ResponderSemRedirecionar);

        RegistrarProvedor(autenticacao);

        servicos.AddAuthorization(Perfis.CriarPoliticas);
        servicos.AddHttpContextAccessor();
        servicos.AddScoped<IOperadorAtual, OperadorAtualGoogle>();
    }

    public void Ativar(WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapGet("/login", (string? perfil) => Perfis.Existe(perfil) ? Entrar(perfil) : Results.Redirect("/"));
        app.MapGet("/logout", () => Results.SignOut(VoltarParaInicio(), [EsquemaDaSessao]));
    }

    public void Proteger(RouteGroupBuilder api) => api.RequireAuthorization();

    protected abstract void RegistrarProvedor(AuthenticationBuilder autenticacao);

    protected abstract IResult Entrar(string perfil);

    private static void ResponderSemRedirecionar(CookieAuthenticationOptions opcoes)
    {
        opcoes.Events.OnRedirectToLogin = contexto => Responder(contexto, StatusCodes.Status401Unauthorized);
        opcoes.Events.OnRedirectToAccessDenied = contexto => Responder(contexto, StatusCodes.Status403Forbidden);
    }

    private static Task Responder(RedirectContext<CookieAuthenticationOptions> contexto, int status)
    {
        contexto.Response.StatusCode = status;
        return Task.CompletedTask;
    }
}
