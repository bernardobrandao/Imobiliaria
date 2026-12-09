using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class ContratoVendaRepository : IContratoVendaRepository
{
    private readonly Persistence.AppDbContext _db;

    public ContratoVendaRepository(Persistence.AppDbContext db) => _db = db;

    public Task<ContratoVenda?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.ContratosVenda.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> ExisteVendaAtivaAsync(Guid imovelId, CancellationToken ct = default) =>
        _db.ContratosVenda.AnyAsync(c => c.ImovelId == imovelId && c.Status == StatusContrato.Ativo, ct);

    public Task AdicionarAsync(ContratoVenda contrato, CancellationToken ct = default)
    {
        _db.ContratosVenda.Add(contrato);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(ContratoVenda contrato, CancellationToken ct = default)
    {
        _db.ContratosVenda.Update(contrato);
        return Task.CompletedTask;
    }
}
