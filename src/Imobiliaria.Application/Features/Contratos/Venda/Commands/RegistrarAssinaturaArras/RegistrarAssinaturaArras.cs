using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Contratos.Venda.Commands.RegistrarAssinaturaArras;

/// <summary>"Em que momento a venda é considerada concluída? R: quando é assinado o
/// documento chamado 'ARRAS'." — este comando é esse exato momento.</summary>
public class RegistrarAssinaturaArrasCommand : IRequest
{
    public Guid ContratoVendaId { get; set; }
    public DateOnly DataAssinatura { get; set; }
}

public class RegistrarAssinaturaArrasCommandValidator : AbstractValidator<RegistrarAssinaturaArrasCommand>
{
    public RegistrarAssinaturaArrasCommandValidator()
    {
        RuleFor(c => c.DataAssinatura).NotEqual(default(DateOnly));
    }
}

public class RegistrarAssinaturaArrasCommandHandler : IRequestHandler<RegistrarAssinaturaArrasCommand>
{
    private readonly IContratoVendaRepository _contratoRepository;
    private readonly IImovelRepository _imovelRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarAssinaturaArrasCommandHandler(
        IContratoVendaRepository contratoRepository, IImovelRepository imovelRepository, IUnitOfWork unitOfWork)
    {
        _contratoRepository = contratoRepository;
        _imovelRepository = imovelRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RegistrarAssinaturaArrasCommand request, CancellationToken ct)
    {
        var contrato = await _contratoRepository.ObterPorIdAsync(request.ContratoVendaId, ct)
            ?? throw new DomainException("Contrato de venda não encontrado.");

        contrato.RegistrarAssinaturaArras(request.DataAssinatura);
        await _contratoRepository.AtualizarAsync(contrato, ct);

        var imovel = await _imovelRepository.ObterPorIdAsync(contrato.ImovelId, ct)
            ?? throw new DomainException("Imóvel do contrato não encontrado.");

        if (imovel.Status == StatusImovel.Disponivel)
            imovel.AlterarStatus(StatusImovel.EmNegociacao);

        imovel.AlterarStatus(StatusImovel.Vendido);
        await _imovelRepository.AtualizarAsync(imovel, ct);

        await _unitOfWork.SalvarAsync(ct);
    }
}
