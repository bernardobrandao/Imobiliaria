using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IContratoVendaRepository
{
    Task<ContratoVenda?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExisteVendaAtivaAsync(Guid imovelId, CancellationToken ct = default);
    Task AdicionarAsync(ContratoVenda contrato, CancellationToken ct = default);
    Task AtualizarAsync(ContratoVenda contrato, CancellationToken ct = default);
}
