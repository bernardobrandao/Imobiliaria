using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IPropostaRepository
{
    Task<Proposta?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistePropostaEnviadaAsync(Guid imovelId, CancellationToken ct = default);
    Task AdicionarAsync(Proposta proposta, CancellationToken ct = default);
    Task AtualizarAsync(Proposta proposta, CancellationToken ct = default);
}
