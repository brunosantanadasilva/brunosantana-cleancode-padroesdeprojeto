namespace Expedicao.Web.Login;

public static class ModosDeLogin
{
    private const string SecaoDoGoogle = "Autenticacao:Google";

    public static ModoDeLogin Escolher(IConfiguration configuracao)
    {
        var credenciais = configuracao.GetSection(SecaoDoGoogle).Get<CredenciaisDoGoogle>();

        return credenciais is { EstaoPreenchidas: true }
            ? new LoginComGoogle(credenciais)
            : new LoginGoogleSimulado();
    }
}

public sealed class CredenciaisDoGoogle
{
    public string ClientId { get; init; } = "";
    public string ClientSecret { get; init; } = "";

    public bool EstaoPreenchidas =>
        !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);
}
