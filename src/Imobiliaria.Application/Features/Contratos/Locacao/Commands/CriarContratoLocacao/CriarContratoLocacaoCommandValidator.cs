using FluentValidation;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;

namespace Imobiliaria.Application.Features.Contratos.Locacao.Commands.CriarContratoLocacao;

public class CriarContratoLocacaoCommandValidator : AbstractValidator<CriarContratoLocacaoCommand>
{
    public CriarContratoLocacaoCommandValidator(
        IImovelRepository imovelRepository,
        IClienteRepository clienteRepository,
        IContratoLocacaoRepository contratoLocacaoRepository)
    {
        RuleFor(c => c.ImovelId)
            .MustAsync(async (id, ct) =>
            {
                var imovel = await imovelRepository.ObterPorIdAsync(id, ct);
                return imovel is not null && imovel.Status is StatusImovel.Disponivel or StatusImovel.EmNegociacao;
            })
            .WithMessage("Imóvel não encontrado ou não está disponível para locação (já vendido/alugado).");

        RuleFor(c => c.ImovelId)
            .MustAsync(async (id, ct) => !await contratoLocacaoRepository.ExisteLocacaoAtivaAsync(id, ct))
            .WithMessage("Já existe uma locação ativa para este imóvel.");

        RuleFor(c => c.ClienteId)
            .MustAsync(async (id, ct) => await clienteRepository.ObterPorIdAsync(id, ct) is not null)
            .WithMessage("Cliente não encontrado.");

        RuleFor(c => c.ValorNegociado).GreaterThan(0);
        RuleFor(c => c.DataInicio).NotEqual(default(DateOnly));
        RuleFor(c => c.DiaVencimento).InclusiveBetween(1, 31);

        RuleFor(c => c.TipoGarantia)
            .Must(g => Enum.TryParse<TipoGarantiaLocacao>(g, out _))
            .WithMessage("Tipo de garantia inválido. Valores aceitos: " +
                string.Join(", ", Enum.GetNames<TipoGarantiaLocacao>()));

        RuleFor(c => c.IndiceReajuste)
            .Must(i => Enum.TryParse<IndiceReajuste>(i, out _))
            .WithMessage("Índice de reajuste inválido. Valores aceitos: " +
                string.Join(", ", Enum.GetNames<IndiceReajuste>()));
    }
}
