using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class VisitaRepository : IVisitaRepository
{
    private readonly Persistence.AppDbContext _db;

    public VisitaRepository(Persistence.AppDbContext db) => _db = db;

    public Task<Visita?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Visitas.FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<IReadOnlyList<Visita>> ListarPorDataAsync(DateOnly data, CancellationToken ct = default)
    {
        var inicio = data.ToDateTime(TimeOnly.MinValue);
        var fim = data.ToDateTime(TimeOnly.MaxValue);
        return await _db.Visitas.Where(v => v.DataHora >= inicio && v.DataHora <= fim).ToListAsync(ct);
    }

    public Task AdicionarAsync(Visita visita, CancellationToken ct = default)
    {
        _db.Visitas.Add(visita);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Visita visita, CancellationToken ct = default)
    {
        _db.Visitas.Update(visita);
        return Task.CompletedTask;
    }
}
