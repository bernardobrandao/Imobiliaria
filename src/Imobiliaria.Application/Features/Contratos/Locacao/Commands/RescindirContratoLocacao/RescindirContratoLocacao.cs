using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Contratos.Locacao.Commands.RescindirContratoLocacao;

/// <summary>
/// Fluxo relatado no levantamento: cliente formaliza por e-mail, combina-se a saída
/// e é gerado um documento de rescisão. Aqui registramos a decisão já tomada.
/// </summary>
public class RescindirContratoLocacaoCommand : IRequest
{
    public Guid ContratoLocacaoId { get; set; }
    public DateOnly DataRescisao { get; set; }
    public string Motivo { get; set; } = null!;
}

public class RescindirContratoLocacaoCommandValidator : AbstractValidator<RescindirContratoLocacaoCommand>
{
    public RescindirContratoLocacaoCommandValidator()
    {
        RuleFor(c => c.Motivo).NotEmpty().MaximumLength(1000);
        RuleFor(c => c.DataRescisao).NotEqual(default(DateOnly));
    }
}

public class RescindirContratoLocacaoCommandHandler : IRequestHandler<RescindirContratoLocacaoCommand>
{
    private readonly IContratoLocacaoRepository _contratoRepository;
    private readonly IImovelRepository _imovelRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RescindirContratoLocacaoCommandHandler(
        IContratoLocacaoRepository contratoRepository, IImovelRepository imovelRepository, IUnitOfWork unitOfWork)
    {
        _contratoRepository = contratoRepository;
        _imovelRepository = imovelRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RescindirContratoLocacaoCommand request, CancellationToken ct)
    {
        var contrato = await _contratoRepository.ObterPorIdAsync(request.ContratoLocacaoId, ct)
            ?? throw new DomainException("Contrato de locação não encontrado.");

        contrato.Rescindir(request.DataRescisao, request.Motivo);
        await _contratoRepository.AtualizarAsync(contrato, ct);

        // Libera o imóvel de volta pra Disponivel — única transição permitida a partir de Alugado.
        var imovel = await _imovelRepository.ObterPorIdAsync(contrato.ImovelId, ct)
            ?? throw new DomainException("Imóvel do contrato não encontrado.");

        if (imovel.Status == StatusImovel.Alugado)
        {
            imovel.AlterarStatus(StatusImovel.Disponivel);
            await _imovelRepository.AtualizarAsync(imovel, ct);
        }

        await _unitOfWork.SalvarAsync(ct);
    }
}
