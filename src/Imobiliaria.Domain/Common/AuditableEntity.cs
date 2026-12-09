namespace Imobiliaria.Domain.Common;

/// <summary>
/// Entidade com campos de auditoria automática (data de criação/atualização).
/// Quem alterou (usuário) fica a cargo do LogAuditoria + SaveChangesInterceptor na Infrastructure,
/// já que o Domain não deve saber quem é o "usuário logado". Ainda faltando ajustar isso na WEB.
/// </summary>
public abstract class AuditableEntity : Entity
{
    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; private set; }

    protected AuditableEntity() : base() { }
    protected AuditableEntity(Guid id) : base(id) { }

    public void MarcarComoAtualizado() => AtualizadoEm = DateTime.UtcNow;
}
