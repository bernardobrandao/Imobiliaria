using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Contratos.Venda.Commands.AvancarEtapaVenda;

public class AvancarEtapaVendaCommand : IRequest
{
    public Guid ContratoVendaId { get; set; }
    public string ProximaEtapa { get; set; } = null!; // Banco, Certidoes, Itbi, Cartorio
}

public class AvancarEtapaVendaCommandValidator : AbstractValidator<AvancarEtapaVendaCommand>
{
    public AvancarEtapaVendaCommandValidator()
    {
        RuleFor(c => c.ProximaEtapa)
            .Must(e => Enum.TryParse<EtapaVenda>(e, out _))
            .WithMessage("Etapa inválida. Valores aceitos: " + string.Join(", ", Enum.GetNames<EtapaVenda>()));
    }
}

public class AvancarEtapaVendaCommandHandler : IRequestHandler<AvancarEtapaVendaCommand>
{
    private readonly IContratoVendaRepository _contratoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AvancarEtapaVendaCommandHandler(IContratoVendaRepository contratoRepository, IUnitOfWork unitOfWork)
    {
        _contratoRepository = contratoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AvancarEtapaVendaCommand request, CancellationToken ct)
    {
        var contrato = await _contratoRepository.ObterPorIdAsync(request.ContratoVendaId, ct)
            ?? throw new DomainException("Contrato de venda não encontrado.");

        contrato.AvancarEtapa(Enum.Parse<EtapaVenda>(request.ProximaEtapa));

        await _contratoRepository.AtualizarAsync(contrato, ct);
        await _unitOfWork.SalvarAsync(ct);
    }
}
