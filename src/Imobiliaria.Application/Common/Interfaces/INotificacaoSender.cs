using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Application.Common.Interfaces;

/// <summary>
/// Abstrai o envio por canal. A implementação real (SMTP pra e-mail, API do WhatsApp
/// Business pra WhatsApp) fica na Infrastructure e depende de credenciais que ainda
/// não existem — por enquanto há um "stub" que só loga a tentativa de envio
/// (ver NotificacaoSenderService), sem quebrar o restante do fluxo.
/// </summary>
public interface INotificacaoSender
{
    /// <returns>true se o envio foi bem-sucedido (ou simulado com sucesso); false se falhou.</returns>
    Task<bool> EnviarAsync(CanalNotificacao canal, string destinatario, string mensagem, CancellationToken ct = default);
}
