using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Lojas;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Logging;

namespace Expedicao.Infraestrutura.Notificacoes;

public sealed class NotificadorFirebase(FirebaseMessaging firebase, ILogger<NotificadorFirebase> logger) : INotificador
{
    private const string TituloDoAviso = "Atualização da sua carga";

    public static NotificadorFirebase Criar(string arquivoDeCredencial, ILogger<NotificadorFirebase> logger)
    {
        var credencial = CredentialFactory.FromFile<ServiceAccountCredential>(arquivoDeCredencial).ToGoogleCredential();
        var aplicativo = FirebaseApp.Create(new AppOptions { Credential = credencial });

        return new NotificadorFirebase(FirebaseMessaging.GetMessaging(aplicativo), logger);
    }

    public async Task NotificarAsync(Loja loja, string mensagem)
    {
        if (!loja.PodeReceberPush)
            return;

        try
        {
            await firebase.SendAsync(CriarMensagem(loja, mensagem));
        }
        catch (FirebaseMessagingException erro)
        {
            logger.LogWarning(erro, "Falha ao enviar push para a loja {Loja}", loja.Nome);
        }
    }

    private static Message CriarMensagem(Loja loja, string mensagem) => new()
    {
        Fid = loja.IdentificadorDoDispositivo,
        Notification = new Notification { Title = TituloDoAviso, Body = mensagem }
    };
}
