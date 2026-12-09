using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Imobiliaria.Infrastructure.Services;

/// STUB: só loga a notificação como se tivesse sido enviada. Substitua por uma implementação
/// real quando tiverem credenciais de SMTP (e-mail) e da API do WhatsApp Business (WhatsApp).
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
