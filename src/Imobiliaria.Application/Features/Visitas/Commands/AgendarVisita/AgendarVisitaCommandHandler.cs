using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Visitas.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Visitas.Commands.AgendarVisita;

public class AgendarVisitaCommandHandler : IRequestHandler<AgendarVisitaCommand, VisitaResponse>
{
    private readonly IVisitaRepository _visitaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AgendarVisitaCommandHandler(IVisitaRepository visitaRepository, IUnitOfWork unitOfWork)
    {
        _visitaRepository = visitaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<VisitaResponse> Handle(AgendarVisitaCommand request, CancellationToken ct)
    {
        // Existência de Imovel/Cliente/Corretor já foi checada no Validator.
        var visita = Visita.Agendar(request.ImovelId, request.ClienteId, request.DataHora, request.CorretorId);

        await _visitaRepository.AdicionarAsync(visita, ct);
        await _unitOfWork.SalvarAsync(ct);

        return new VisitaResponse
        {
            Id = visita.Id,
            ImovelId = visita.ImovelId,
            ClienteId = visita.ClienteId,
            CorretorId = visita.CorretorId,
            DataHora = visita.DataHora
        };
    }
}
