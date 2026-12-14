using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Expedicao.Web.Login;

public sealed class LoginGoogleSimulado : ModoDeLogin
{
    private static readonly IReadOnlyDictionary<string, ContaDeDemonstracao> ContaDoPerfil =
        new Dictionary<string, ContaDeDemonstracao>
        {
            [Perfis.Operador] = new("Operador de expedição (demonstração)", "operador.demonstracao@gmail.com"),
            [Perfis.Motorista] = new("Motorista (demonstração)", "motorista.demonstracao@gmail.com")
        };

    protected override void RegistrarProvedor(AuthenticationBuilder autenticacao)
    {
    }

    protected override IResult Entrar(string perfil) =>
        Results.SignIn(ContaDoPerfil[perfil].ComoUsuario(perfil), VoltarParaInicio(), EsquemaDaSessao);

    private sealed record ContaDeDemonstracao(string Nome, string Email)
    {
        public ClaimsPrincipal ComoUsuario(string perfil) => new(new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, Nome),
                new Claim(ClaimTypes.Email, Email),
                new Claim(ClaimTypes.Role, perfil)
            ],
            EsquemaDaSessao));
    }
}
