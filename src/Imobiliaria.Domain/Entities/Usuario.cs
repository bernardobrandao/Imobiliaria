using Imobiliaria.Domain.Common;

namespace Imobiliaria.Domain.Entities;

public class Usuario : AuditableEntity
{
    public string Nome { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string SenhaHash { get; private set; } = null!;
    public Guid PerfilId { get; private set; }
    public bool Ativo { get; private set; } = true;
    public DateTime? UltimoAcesso { get; private set; }

    protected Usuario() { } // EF Core

    private Usuario(string nome, string email, string senhaHash, Guid perfilId)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do usuário é obrigatório.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("E-mail inválido.");
        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new DomainException("Senha é obrigatória.");

        Nome = nome;
        Email = email.ToLowerInvariant();
        SenhaHash = senhaHash;
        PerfilId = perfilId;
    }

    /// <summary>
    /// A senha já deve chegar hasheada aqui — o hashing é responsabilidade da Infrastructure
    /// (ASP.NET Identity PasswordHasher), o Domain só guarda o resultado.
    /// </summary>
    public static Usuario Criar(string nome, string email, string senhaHash, Guid perfilId) =>
        new(nome, email, senhaHash, perfilId);

    public void AlterarPerfil(Guid novoPerfilId)
    {
        PerfilId = novoPerfilId;
        MarcarComoAtualizado();
    }

    public void Desativar()
    {
        Ativo = false;
        MarcarComoAtualizado();
    }

    public void Reativar()
    {
        Ativo = true;
        MarcarComoAtualizado();
    }

    public void RegistrarAcesso() => UltimoAcesso = DateTime.UtcNow;
}
