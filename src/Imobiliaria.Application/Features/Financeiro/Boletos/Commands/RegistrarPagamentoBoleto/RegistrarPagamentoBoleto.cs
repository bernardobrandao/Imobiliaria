using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Financeiro.Boletos.Commands.RegistrarPagamentoBoleto;

public class RegistrarPagamentoBoletoCommand : IRequest
{
    public Guid BoletoId { get; set; }
    public DateTime DataPagamento { get; set; }
}

public class RegistrarPagamentoBoletoCommandValidator : AbstractValidator<RegistrarPagamentoBoletoCommand>
{
    public RegistrarPagamentoBoletoCommandValidator()
    {
        RuleFor(c => c.DataPagamento).NotEqual(default(DateTime));
    }
}

public class RegistrarPagamentoBoletoCommandHandler : IRequestHandler<RegistrarPagamentoBoletoCommand>
{
    private readonly IBoletoRepository _boletoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarPagamentoBoletoCommandHandler(IBoletoRepository boletoRepository, IUnitOfWork unitOfWork)
    {
        _boletoRepository = boletoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RegistrarPagamentoBoletoCommand request, CancellationToken ct)
    {
        var boleto = await _boletoRepository.ObterPorIdAsync(request.BoletoId, ct)
            ?? throw new DomainException("Boleto não encontrado.");

        boleto.RegistrarPagamento(request.DataPagamento);

        await _boletoRepository.AtualizarAsync(boleto, ct);
        await _unitOfWork.SalvarAsync(ct);
    }
}
