using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class BoletoRepository : IBoletoRepository
{
    private readonly Persistence.AppDbContext _db;

    public BoletoRepository(Persistence.AppDbContext db) => _db = db;

    public Task<Boleto?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Boletos.FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<bool> ExisteParaCompetenciaAsync(Guid contratoLocacaoId, string competencia, CancellationToken ct = default) =>
        _db.Boletos.AnyAsync(b => b.ContratoLocacaoId == contratoLocacaoId && b.Competencia == competencia, ct);

    // Considera tanto os já marcados como Atrasado quanto os Pendentes cujo vencimento já passou
    // (a marcação formal via Boleto.MarcarComoAtrasadoSeVencido roda por um job separado).
    public async Task<IReadOnlyList<Boleto>> ListarAtrasadosAsync(CancellationToken ct = default)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _db.Boletos
            .Where(b => b.Status == StatusBoleto.Atrasado ||
                (b.Status == StatusBoleto.Pendente && b.DataVencimento < hoje))
            .ToListAsync(ct);
    }

    public Task AdicionarAsync(Boleto boleto, CancellationToken ct = default)
    {
        _db.Boletos.Add(boleto);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Boleto boleto, CancellationToken ct = default)
    {
        _db.Boletos.Update(boleto);
        return Task.CompletedTask;
    }
}

public class RepasseProprietarioRepository : IRepasseProprietarioRepository
{
    private readonly Persistence.AppDbContext _db;

    public RepasseProprietarioRepository(Persistence.AppDbContext db) => _db = db;

    public Task AdicionarAsync(RepasseProprietario repasse, CancellationToken ct = default)
    {
        _db.Repasses.Add(repasse);
        return Task.CompletedTask;
    }
}
