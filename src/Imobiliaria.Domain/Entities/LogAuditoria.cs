using Imobiliaria.Domain.Common;

namespace Imobiliaria.Domain.Entities;

/// <summary>
/// Registro de auditoria. Criado automaticamente pelo SaveChangesInterceptor
/// na Infrastructure — nenhuma outra parte do sistema deve criar isso manualmente.
/// </summary>
public class LogAuditoria : Entity
{
    public Guid UsuarioId { get; private set; }
    public string Entidade { get; private set; } = null!;
    public Guid EntidadeId { get; private set; }
    public string Acao { get; private set; } = null!; // Criacao, Edicao, Exclusao
    public string? ValoresAnteriores { get; private set; } // JSON
    public string? ValoresNovos { get; private set; } // JSON
    public DateTime DataHora { get; private set; } = DateTime.UtcNow;

    protected LogAuditoria() { } // EF Core

    private LogAuditoria(Guid usuarioId, string entidade, Guid entidadeId, string acao,
        string? valoresAnteriores, string? valoresNovos)
    {
        UsuarioId = usuarioId;
        Entidade = entidade;
        EntidadeId = entidadeId;
        Acao = acao;
        ValoresAnteriores = valoresAnteriores;
        ValoresNovos = valoresNovos;
    }

    public static LogAuditoria Registrar(Guid usuarioId, string entidade, Guid entidadeId,
        string acao, string? valoresAnteriores, string? valoresNovos) =>
        new(usuarioId, entidade, entidadeId, acao, valoresAnteriores, valoresNovos);
}
