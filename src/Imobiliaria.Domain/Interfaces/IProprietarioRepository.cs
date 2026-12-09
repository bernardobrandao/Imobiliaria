using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IProprietarioRepository
{
    Task<bool> ExisteAsync(Guid id, CancellationToken ct = default);
    Task<Proprietario?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
}
