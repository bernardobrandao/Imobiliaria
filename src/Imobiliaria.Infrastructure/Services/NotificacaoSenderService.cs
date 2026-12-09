using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Infrastructure.Services;

/// <summary>
/// STUB: só loga a notificação como se tivesse sido enviada. Substitua por uma implementação
/// real quando tiverem credenciais de SMTP (e-mail) e da API do WhatsApp Business (WhatsApp).
///
/// Sugestão pra troca futura:
/// - E-mail: MailKit/SmtpClient, configurado via appsettings (Smtp:Host, Smtp:Porta, etc.)
/// - WhatsApp: API oficial da Meta (Cloud API) ou um provedor como Twilio/Zenvia
///
/// A troca é só nesta classe — o resto do sistema já está pronto, chamando via INotificacaoSender.
/// </summary>
public class NotificacaoSenderService : INotificacaoSender
{
    private readonly ILogger<NotificacaoSenderService> _logger;

    public NotificacaoSenderService(ILogger<NotificacaoSenderService> logger) => _logger = logger;

    public Task<bool> EnviarAsync(CanalNotificacao canal, string destinatario, string mensagem, CancellationToken ct = default)
    {
        _logger.LogInformation(
            "[STUB] Notificação por {Canal} para {Destinatario}: {Mensagem}", canal, destinatario, mensagem);

        return Task.FromResult(true);
    }
}
