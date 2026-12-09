using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Propostas.Commands.RecusarProposta;

public class RecusarPropostaCommand : IRequest
{
    public Guid PropostaId { get; set; }
}

public class RecusarPropostaCommandHandler : IRequestHandler<RecusarPropostaCommand>
{
    private readonly IPropostaRepository _propostaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RecusarPropostaCommandHandler(IPropostaRepository propostaRepository, IUnitOfWork unitOfWork)
    {
        _propostaRepository = propostaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RecusarPropostaCommand request, CancellationToken ct)
    {
        var proposta = await _propostaRepository.ObterPorIdAsync(request.PropostaId, ct)
            ?? throw new DomainException("Proposta não encontrada.");

        proposta.Recusar();

        await _propostaRepository.AtualizarAsync(proposta, ct);
        await _unitOfWork.SalvarAsync(ct);
    }
}
