using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Propostas.Commands.AceitarProposta;

public class AceitarPropostaCommand : IRequest
{
    public Guid PropostaId { get; set; }
}

public class AceitarPropostaCommandHandler : IRequestHandler<AceitarPropostaCommand>
{
    private readonly IPropostaRepository _propostaRepository;
    private readonly IImovelRepository _imovelRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AceitarPropostaCommandHandler(
        IPropostaRepository propostaRepository, IImovelRepository imovelRepository, IUnitOfWork unitOfWork)
    {
        _propostaRepository = propostaRepository;
        _imovelRepository = imovelRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AceitarPropostaCommand request, CancellationToken ct)
    {
        var proposta = await _propostaRepository.ObterPorIdAsync(request.PropostaId, ct)
            ?? throw new DomainException("Proposta não encontrada.");

        proposta.Aceitar();
        await _propostaRepository.AtualizarAsync(proposta, ct);

        // Aceitar a proposta é o sinal de que o negócio entrou em negociação —
        // o próximo passo natural é a criação do Contrato (Venda ou Locação).
        var imovel = await _imovelRepository.ObterPorIdAsync(proposta.ImovelId, ct);
        if (imovel is not null && imovel.Status == StatusImovel.Disponivel)
        {
            imovel.AlterarStatus(StatusImovel.EmNegociacao);
            await _imovelRepository.AtualizarAsync(imovel, ct);
        }

        await _unitOfWork.SalvarAsync(ct);
    }
}
