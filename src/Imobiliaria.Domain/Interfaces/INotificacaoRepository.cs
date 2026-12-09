using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Interfaces;

public interface INotificacaoRepository
{
    /// Evita gerar a mesma notificação (mesmo tipo+referência+canal) duas vezes.
    Task<bool> ExisteAsync(TipoNotificacao tipo, Guid referenciaId, CanalNotificacao canal, CancellationToken ct = default);

    Task<IReadOnlyList<Notificacao>> ListarPendentesAsync(CancellationToken ct = default);
    Task AdicionarAsync(Notificacao notificacao, CancellationToken ct = default);
    Task AtualizarAsync(Notificacao notificacao, CancellationToken ct = default);
}
