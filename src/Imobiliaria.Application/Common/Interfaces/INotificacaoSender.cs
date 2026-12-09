using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Application.Common.Interfaces;

public interface INotificacaoSender
{
    /// true se o envio foi bem-sucedido (ou simulado com sucesso); false se falhou.
    Task<bool> EnviarAsync(CanalNotificacao canal, string destinatario, string mensagem, CancellationToken ct = default);
}
