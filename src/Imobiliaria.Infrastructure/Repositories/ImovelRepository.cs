using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using Imobiliaria.Infrastructure.Persistence.JoinEntities;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Repositories;

public class ImovelRepository : IImovelRepository
{
    private readonly Imobiliaria.Infrastructure.Persistence.AppDbContext _db;

    public ImovelRepository(Imobiliaria.Infrastructure.Persistence.AppDbContext context)
    {
        _db = context;
    }

    public async Task<Imovel?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        var imovel = await _db.Imoveis
            .Include(i => i.Fotos)
            .Include(i => i.Videos)
            .Include(i => i.Portais)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

        if (imovel is null) return null;

        await CarregarVinculosAsync(imovel, ct);
        return imovel;
    }

    public async Task<IReadOnlyList<Imovel>> ListarDisponiveisAsync(CancellationToken ct = default)
    {
        var imoveis = await _db.Imoveis
            .Include(i => i.Fotos)
            .Where(i => i.Status == StatusImovel.Disponivel)
            .ToListAsync(ct);

        foreach (var imovel in imoveis)
            await CarregarVinculosAsync(imovel, ct);

        return imoveis;
    }

    public async Task AdicionarAsync(Imovel imovel, CancellationToken ct = default)
    {
        _db.Imoveis.Add(imovel);
        await SincronizarVinculosAsync(imovel, ct);
    }

    public async Task AtualizarAsync(Imovel imovel, CancellationToken ct = default)
    {
        _db.Imoveis.Update(imovel);
        await SincronizarVinculosAsync(imovel, ct);
    }

    /// <summary>
    /// Popula Imovel.ProprietarioIds / CorretorIds a partir das tabelas de junção.
    /// Necessário porque o EF não mapeia essas listas diretamente (ver ImovelConfigurations.cs).
    /// Usa reflection para preencher os campos privados, já que o domínio não expõe setters
    /// públicos para essas coleções (de propósito, ver Imovel.VincularProprietario/Corretor).
    /// </summary>
    private async Task CarregarVinculosAsync(Imovel imovel, CancellationToken ct)
    {
        var proprietarioIds = await _db.Set<ImovelProprietarioRow>()
            .Where(r => r.ImovelId == imovel.Id)
            .Select(r => r.ProprietarioId)
            .ToListAsync(ct);

        var corretorIds = await _db.Set<ImovelCorretorRow>()
            .Where(r => r.ImovelId == imovel.Id)
            .Select(r => r.CorretorId)
            .ToListAsync(ct);

        foreach (var pid in proprietarioIds) imovel.VincularProprietario(pid);
        foreach (var cid in corretorIds) imovel.VincularCorretor(cid);
    }

    /// <summary>
    /// Faz o diff entre o estado atual das tabelas de junção e o que está em
    /// imovel.ProprietarioIds/CorretorIds, e aplica só os inserts/deletes necessários.
    /// </summary>
    private async Task SincronizarVinculosAsync(Imovel imovel, CancellationToken ct)
    {
        var proprietarioRowsAtuais = await _db.Set<ImovelProprietarioRow>()
            .Where(r => r.ImovelId == imovel.Id)
            .ToListAsync(ct);

        var proprietarioIdsAtuais = proprietarioRowsAtuais.Select(r => r.ProprietarioId).ToHashSet();
        var proprietarioIdsDesejados = imovel.ProprietarioIds.ToHashSet();

        foreach (var row in proprietarioRowsAtuais.Where(r => !proprietarioIdsDesejados.Contains(r.ProprietarioId)))
            _db.Remove(row);

        foreach (var novoId in proprietarioIdsDesejados.Except(proprietarioIdsAtuais))
            _db.Add(new ImovelProprietarioRow { ImovelId = imovel.Id, ProprietarioId = novoId });

        var corretorRowsAtuais = await _db.Set<ImovelCorretorRow>()
            .Where(r => r.ImovelId == imovel.Id)
            .ToListAsync(ct);

        var corretorIdsAtuais = corretorRowsAtuais.Select(r => r.CorretorId).ToHashSet();
        var corretorIdsDesejados = imovel.CorretorIds.ToHashSet();

        foreach (var row in corretorRowsAtuais.Where(r => !corretorIdsDesejados.Contains(r.CorretorId)))
            _db.Remove(row);

        foreach (var novoId in corretorIdsDesejados.Except(corretorIdsAtuais))
            _db.Add(new ImovelCorretorRow { ImovelId = imovel.Id, CorretorId = novoId });
    }
}
