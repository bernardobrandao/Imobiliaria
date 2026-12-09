using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly Persistence.AppDbContext _db;

    public UsuarioRepository(Persistence.AppDbContext db) => _db = db;

    // Sem AsNoTracking de propósito: o LoginCommandHandler chama usuario.RegistrarAcesso()
    // depois de buscar, e precisa que o EF Core continue rastreando a entidade pra persistir isso.
    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default) =>
        _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email.ToLower(), ct);

    public Task<bool> ExisteEmailAsync(string email, CancellationToken ct = default) =>
        _db.Usuarios.AnyAsync(u => u.Email == email.ToLower(), ct);

    public Task AdicionarAsync(Usuario usuario, CancellationToken ct = default)
    {
        _db.Usuarios.Add(usuario);
        return Task.CompletedTask;
    }
}
