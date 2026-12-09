using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.ValueObjects;

namespace Imobiliaria.Domain.Entities;

public class Proprietario : AuditableEntity
{
    public string Nome { get; private set; } = null!;
    public Cpf Cpf { get; private set; } = null!;
    public string? Telefone { get; private set; } // WhatsApp — canal de contato principal

    protected Proprietario() { } // EF Core

    private Proprietario(string nome, Cpf cpf, string? telefone)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do proprietário é obrigatório.");

        Nome = nome;
        Cpf = cpf;
        Telefone = telefone;
    }

    public static Proprietario Criar(string nome, string cpf, string? telefone = null) =>
        new(nome, Cpf.Criar(cpf), telefone);

    public void AtualizarContato(string? telefone) => Telefone = telefone;
}
