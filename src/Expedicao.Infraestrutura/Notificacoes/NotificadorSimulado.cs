using System.Collections.Concurrent;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Lojas;
using Microsoft.Extensions.Logging;

namespace Expedicao.Infraestrutura.Notificacoes;

public sealed class NotificadorSimulado(CaixaDeAvisosSimulados caixa, ILogger<NotificadorSimulado> logger) : INotificador
{
    public Task NotificarAsync(Loja loja, string mensagem)
    {
        caixa.Guardar(new AvisoSimulado(loja.Id, loja.Nome, mensagem));
        logger.LogInformation("Push simulado para {Loja}: {Mensagem}", loja.Nome, mensagem);
        return Task.CompletedTask;
    }
}

public sealed record AvisoSimulado(Guid LojaId, string Loja, string Mensagem)
{
    public DateTimeOffset Em { get; } = DateTimeOffset.Now;
}

public sealed class CaixaDeAvisosSimulados
{
    private readonly ConcurrentQueue<AvisoSimulado> _avisos = new();

    public void Guardar(AvisoSimulado aviso) => _avisos.Enqueue(aviso);

    public IReadOnlyList<AvisoSimulado> ListarDoMaisRecente() => _avisos.Reverse().ToList();
}
