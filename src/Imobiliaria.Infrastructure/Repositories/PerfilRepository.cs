using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class PerfilRepository : IPerfilRepository
{
    private readonly Persistence.AppDbContext _db;

    public PerfilRepository(Persistence.AppDbContext db) => _db = db;

    public Task<Perfil?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Perfis.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<bool> ExisteAsync(Guid id, CancellationToken ct = default) =>
        _db.Perfis.AnyAsync(p => p.Id == id, ct);
}
