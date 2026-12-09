using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IVisitaRepository
{
    Task<Visita?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Visita>> ListarPorDataAsync(DateOnly data, CancellationToken ct = default);
    Task AdicionarAsync(Visita visita, CancellationToken ct = default);
    Task AtualizarAsync(Visita visita, CancellationToken ct = default);
}
