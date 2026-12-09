using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class ComissaoRepository : IComissaoRepository
{
    private readonly Persistence.AppDbContext _db;

    public ComissaoRepository(Persistence.AppDbContext db) => _db = db;

    public Task<Comissao?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Comissoes.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Comissao>> ListarPorContratoAsync(Guid contratoId, CancellationToken ct = default) =>
        await _db.Comissoes.Where(c => c.ContratoId == contratoId).ToListAsync(ct);

    public Task AdicionarAsync(Comissao comissao, CancellationToken ct = default)
    {
        _db.Comissoes.Add(comissao);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Comissao comissao, CancellationToken ct = default)
    {
        _db.Comissoes.Update(comissao);
        return Task.CompletedTask;
    }
}
