using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class PropostaRepository : IPropostaRepository
{
    private readonly Persistence.AppDbContext _db;

    public PropostaRepository(Persistence.AppDbContext db) => _db = db;

    public Task<Proposta?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Propostas.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<bool> ExistePropostaEnviadaAsync(Guid imovelId, CancellationToken ct = default) =>
        _db.Propostas.AnyAsync(p => p.ImovelId == imovelId && p.Status == StatusProposta.Enviada, ct);

    public Task AdicionarAsync(Proposta proposta, CancellationToken ct = default)
    {
        _db.Propostas.Add(proposta);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Proposta proposta, CancellationToken ct = default)
    {
        _db.Propostas.Update(proposta);
        return Task.CompletedTask;
    }
}
