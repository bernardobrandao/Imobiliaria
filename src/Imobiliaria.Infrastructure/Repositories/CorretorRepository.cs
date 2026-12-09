using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class CorretorRepository : ICorretorRepository
{
    private readonly Persistence.AppDbContext _db;

    public CorretorRepository(Persistence.AppDbContext db) => _db = db;

    public Task<bool> ExisteAsync(Guid id, CancellationToken ct = default) =>
        _db.Corretores.AnyAsync(c => c.Id == id, ct);

    public Task<Corretor?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Corretores.FirstOrDefaultAsync(c => c.Id == id, ct);
}
