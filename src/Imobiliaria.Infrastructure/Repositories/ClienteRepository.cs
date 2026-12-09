using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly Persistence.AppDbContext _db;

    public ClienteRepository(Persistence.AppDbContext db) => _db = db;

    public Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Clientes
            .Include(c => c.Documentos)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    // Cpf é um Value Object (OwnsOne) mapeado na mesma tabela Cliente — dá pra
    // acessar Cliente.Cpf.Numero direto no LINQ, o EF traduz pra coluna "Cpf".
    public Task<bool> ExisteCpfAsync(string cpf, CancellationToken ct = default) =>
        _db.Clientes.AnyAsync(c => c.Cpf.Numero == cpf, ct);

    public async Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken ct = default) =>
        await _db.Clientes.OrderBy(c => c.Nome).ToListAsync(ct);

    public Task AdicionarAsync(Cliente cliente, CancellationToken ct = default)
    {
        _db.Clientes.Add(cliente);
        return Task.CompletedTask;
    }
}
