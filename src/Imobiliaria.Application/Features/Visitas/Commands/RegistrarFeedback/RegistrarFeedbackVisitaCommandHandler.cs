using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Visitas.Commands.RegistrarFeedback;

public class RegistrarFeedbackVisitaCommandHandler : IRequestHandler<RegistrarFeedbackVisitaCommand>
{
    private readonly IVisitaRepository _visitaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarFeedbackVisitaCommandHandler(IVisitaRepository visitaRepository, IUnitOfWork unitOfWork)
    {
        _visitaRepository = visitaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RegistrarFeedbackVisitaCommand request, CancellationToken ct)
    {
        var visita = await _visitaRepository.ObterPorIdAsync(request.VisitaId, ct)
            ?? throw new DomainException("Visita não encontrada.");

        visita.RegistrarFeedback(request.Feedback, request.GostouDoImovel);

        await _visitaRepository.AtualizarAsync(visita, ct);
        await _unitOfWork.SalvarAsync(ct);
    }
}
