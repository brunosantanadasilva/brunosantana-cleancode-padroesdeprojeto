using Expedicao.Dominio.Lojas;

namespace Expedicao.Aplicacao.Portas;

public interface INotificador
{
    Task NotificarAsync(Loja loja, string mensagem);
}
