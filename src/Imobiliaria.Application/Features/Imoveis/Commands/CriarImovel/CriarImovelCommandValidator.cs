using FluentValidation;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;

namespace Imobiliaria.Application.Features.Imoveis.Commands.CriarImovel;

public class CriarImovelCommandValidator : AbstractValidator<CriarImovelCommand>
{
    public CriarImovelCommandValidator(IProprietarioRepository proprietarioRepository)
    {
        RuleFor(c => c.Tipo)
            .NotEmpty()
            .Must(t => Enum.TryParse<TipoImovel>(t, out _))
            .WithMessage("Tipo de imóvel inválido. Valores aceitos: " +
                string.Join(", ", Enum.GetNames<TipoImovel>()));

        RuleFor(c => c.Finalidade)
            .NotEmpty()
            .Must(f => Enum.TryParse<FinalidadeImovel>(f, out _))
            .WithMessage("Finalidade inválida. Valores aceitos: " +
                string.Join(", ", Enum.GetNames<FinalidadeImovel>()));

        RuleFor(c => c.Logradouro).NotEmpty().MaximumLength(200);
        RuleFor(c => c.Bairro).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Cidade).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Uf).NotEmpty().Length(2);
        RuleFor(c => c.Cep).NotEmpty().Matches(@"^\d{5}-?\d{3}$")
            .WithMessage("CEP deve estar no formato 00000-000.");

        // As regras "valor de venda obrigatório se Finalidade = Venda" etc. já existem
        // no Domain (Imovel.DefinirValores) — aqui só garantimos que não vêm valores negativos.
        RuleFor(c => c.ValorVenda).GreaterThan(0).When(c => c.ValorVenda.HasValue);
        RuleFor(c => c.ValorAluguel).GreaterThan(0).When(c => c.ValorAluguel.HasValue);
        RuleFor(c => c.Metragem).GreaterThan(0).When(c => c.Metragem.HasValue);

        RuleForEach(c => c.ProprietarioIds)
            .MustAsync(async (id, ct) => await proprietarioRepository.ExisteAsync(id, ct))
            .WithMessage(id => $"Proprietário '{id}' não encontrado.");
    }
}
