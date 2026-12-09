using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface ICorretorRepository
{
    Task<bool> ExisteAsync(Guid id, CancellationToken ct = default);
    Task<Corretor?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
}
