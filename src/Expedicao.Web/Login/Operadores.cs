using System.Security.Claims;
using Expedicao.Aplicacao.Portas;

namespace Expedicao.Web.Login;

public sealed class OperadorAtualGoogle(IHttpContextAccessor acessoAoContexto) : IOperadorAtual
{
    public string Nome => LerDeclaracao(ClaimTypes.Name);
    public string Email => LerDeclaracao(ClaimTypes.Email);
    public string Perfil => LerDeclaracao(ClaimTypes.Role);

    private string LerDeclaracao(string tipo) =>
        acessoAoContexto.HttpContext?.User.FindFirstValue(tipo) ?? string.Empty;
}
