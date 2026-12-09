using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class NotificacaoRepository : INotificacaoRepository
{
    private readonly Persistence.AppDbContext _db;

    public NotificacaoRepository(Persistence.AppDbContext db) => _db = db;

    public Task<bool> ExisteAsync(
        TipoNotificacao tipo, Guid referenciaId, CanalNotificacao canal, CancellationToken ct = default) =>
        _db.Notificacoes.AnyAsync(n => n.Tipo == tipo && n.ReferenciaId == referenciaId && n.Canal == canal, ct);

    public async Task<IReadOnlyList<Notificacao>> ListarPendentesAsync(CancellationToken ct = default) =>
        await _db.Notificacoes.Where(n => n.Status == StatusNotificacao.Pendente).ToListAsync(ct);

    public Task AdicionarAsync(Notificacao notificacao, CancellationToken ct = default)
    {
        _db.Notificacoes.Add(notificacao);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Notificacao notificacao, CancellationToken ct = default)
    {
        _db.Notificacoes.Update(notificacao);
        return Task.CompletedTask;
    }
}
