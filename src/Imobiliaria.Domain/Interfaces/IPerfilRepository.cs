using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IPerfilRepository
{
    Task<Perfil?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExisteAsync(Guid id, CancellationToken ct = default);
}
