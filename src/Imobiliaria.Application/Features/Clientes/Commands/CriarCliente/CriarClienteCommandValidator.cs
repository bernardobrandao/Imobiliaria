using FluentValidation;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;

namespace Imobiliaria.Application.Features.Clientes.Commands.CriarCliente;

public class CriarClienteCommandValidator : AbstractValidator<CriarClienteCommand>
{
    public CriarClienteCommandValidator(IClienteRepository clienteRepository)
    {
        RuleFor(c => c.Nome).NotEmpty().MaximumLength(150);

        RuleFor(c => c.Cpf)
            .NotEmpty()
            .MustAsync(async (cpf, ct) => !await ClienteJaExiste(clienteRepository, cpf, ct))
            .WithMessage("Já existe um cliente cadastrado com este CPF.");

        RuleFor(c => c.Email).EmailAddress().When(c => !string.IsNullOrWhiteSpace(c.Email));

        RuleFor(c => c.FinalidadeBusca)
            .Must(f => Enum.TryParse<FinalidadeBusca>(f, out _))
            .When(c => !string.IsNullOrWhiteSpace(c.FinalidadeBusca))
            .WithMessage("Finalidade de busca inválida. Valores aceitos: " +
                string.Join(", ", Enum.GetNames<FinalidadeBusca>()));

        RuleFor(c => c.FaixaPrecoMax)
            .GreaterThanOrEqualTo(c => c.FaixaPrecoMin!.Value)
            .When(c => c.FaixaPrecoMin.HasValue && c.FaixaPrecoMax.HasValue)
            .WithMessage("Faixa de preço máxima deve ser maior ou igual à mínima.");
    }

    // Só checa duplicidade se o CPF tiver o formato mínimo esperado — evita disparar
    // exceção de validação do Value Object antes da mensagem de validação "normal" aparecer.
    private static async Task<bool> ClienteJaExiste(IClienteRepository repo, string cpf, CancellationToken ct)
    {
        var digitos = new string(cpf.Where(char.IsDigit).ToArray());
        return digitos.Length == 11 && await repo.ExisteCpfAsync(digitos, ct);
    }
}
