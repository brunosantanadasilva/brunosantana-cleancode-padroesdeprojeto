using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OAuth;

namespace Expedicao.Web.Login;

public sealed class LoginComGoogle(CredenciaisDoGoogle credenciais) : ModoDeLogin
{
    private const string ChaveDoPerfil = "perfil";

    protected override void RegistrarProvedor(AuthenticationBuilder autenticacao) =>
        autenticacao.AddGoogle(ConfigurarGoogle);

    protected override IResult Entrar(string perfil)
    {
        var propriedades = VoltarParaInicio();
        propriedades.Items[ChaveDoPerfil] = perfil;

        return Results.Challenge(propriedades, [GoogleDefaults.AuthenticationScheme]);
    }

    private void ConfigurarGoogle(GoogleOptions opcoes)
    {
        opcoes.ClientId = credenciais.ClientId;
        opcoes.ClientSecret = credenciais.ClientSecret;
        opcoes.CorrelationCookie.SameSite = SameSiteMode.Lax;
        opcoes.Events.OnCreatingTicket = GuardarPerfilEscolhido;
    }

    private static Task GuardarPerfilEscolhido(OAuthCreatingTicketContext contexto)
    {
        var perfil = contexto.Properties.Items[ChaveDoPerfil]!;
        contexto.Identity?.AddClaim(new Claim(ClaimTypes.Role, perfil));
        return Task.CompletedTask;
    }
}
