using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class ProprietarioRepository : IProprietarioRepository
{
    private readonly Persistence.AppDbContext _db;

    public ProprietarioRepository(Persistence.AppDbContext db) => _db = db;

    public Task<bool> ExisteAsync(Guid id, CancellationToken ct = default) =>
        _db.Proprietarios.AnyAsync(p => p.Id == id, ct);

    public Task<Proprietario?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Proprietarios.FirstOrDefaultAsync(p => p.Id == id, ct);
}
