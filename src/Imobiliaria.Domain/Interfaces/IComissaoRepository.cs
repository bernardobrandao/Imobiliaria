using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IComissaoRepository
{
    Task<Comissao?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Comissao>> ListarPorContratoAsync(Guid contratoId, CancellationToken ct = default);
    Task AdicionarAsync(Comissao comissao, CancellationToken ct = default);
    Task AtualizarAsync(Comissao comissao, CancellationToken ct = default);
}
