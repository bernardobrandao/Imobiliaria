using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IClienteRepository
{
    Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExisteCpfAsync(string cpf, CancellationToken ct = default);
    Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken ct = default);
    Task AdicionarAsync(Cliente cliente, CancellationToken ct = default);
}
