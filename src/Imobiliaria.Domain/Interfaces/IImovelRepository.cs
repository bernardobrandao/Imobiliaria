using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IImovelRepository
{
    Task<Imovel?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Imovel>> ListarDisponiveisAsync(CancellationToken ct = default);
    Task AdicionarAsync(Imovel imovel, CancellationToken ct = default);
    Task AtualizarAsync(Imovel imovel, CancellationToken ct = default);
}
