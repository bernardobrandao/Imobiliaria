using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class ContratoLocacaoRepository : IContratoLocacaoRepository
{
    private readonly Persistence.AppDbContext _db;

    public ContratoLocacaoRepository(Persistence.AppDbContext db) => _db = db;

    public Task<ContratoLocacao?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.ContratosLocacao.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> ExisteLocacaoAtivaAsync(Guid imovelId, CancellationToken ct = default) =>
        _db.ContratosLocacao.AnyAsync(c =>
            c.ImovelId == imovelId && c.Status == StatusContrato.Ativo, ct);

    // "Vencendo" cobre tanto o fim do contrato (DataFim) quanto o próximo reajuste
    // (DataProximoReajuste) — os dois aparecem como alertas distintos no levantamento.
    public async Task<IReadOnlyList<ContratoLocacao>> ListarVencendoEmAsync(int dias, CancellationToken ct = default)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        var limite = hoje.AddDays(dias);

        return await _db.ContratosLocacao
            .Where(c => c.Status == StatusContrato.Ativo &&
                ((c.DataFim != null && c.DataFim >= hoje && c.DataFim <= limite) ||
                 (c.DataProximoReajuste != null && c.DataProximoReajuste >= hoje && c.DataProximoReajuste <= limite)))
            .ToListAsync(ct);
    }

    public Task AdicionarAsync(ContratoLocacao contrato, CancellationToken ct = default)
    {
        _db.ContratosLocacao.Add(contrato);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(ContratoLocacao contrato, CancellationToken ct = default)
    {
        _db.ContratosLocacao.Update(contrato);
        return Task.CompletedTask;
    }
}
