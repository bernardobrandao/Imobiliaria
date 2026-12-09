using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Propostas.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Propostas.Commands.CriarProposta;

/// <summary>"É possível existir mais de uma proposta simultaneamente? R: não." — o Validator
/// garante isso checando se já existe proposta Enviada pendente pro mesmo imóvel.</summary>
public class CriarPropostaCommand : IRequest<PropostaResponse>
{
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid? CorretorId { get; set; }
    public decimal Valor { get; set; }
}

public class CriarPropostaCommandValidator : AbstractValidator<CriarPropostaCommand>
{
    public CriarPropostaCommandValidator(
        IImovelRepository imovelRepository, IClienteRepository clienteRepository, IPropostaRepository propostaRepository)
    {
        RuleFor(c => c.ImovelId)
            .MustAsync(async (id, ct) => await imovelRepository.ObterPorIdAsync(id, ct) is not null)
            .WithMessage("Imóvel não encontrado.");

        RuleFor(c => c.ImovelId)
            .MustAsync(async (id, ct) => !await propostaRepository.ExistePropostaEnviadaAsync(id, ct))
            .WithMessage("Já existe uma proposta em aberto para este imóvel.");

        RuleFor(c => c.ClienteId)
            .MustAsync(async (id, ct) => await clienteRepository.ObterPorIdAsync(id, ct) is not null)
            .WithMessage("Cliente não encontrado.");

        RuleFor(c => c.Valor).GreaterThan(0);
    }
}

public class CriarPropostaCommandHandler : IRequestHandler<CriarPropostaCommand, PropostaResponse>
{
    private readonly IPropostaRepository _propostaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarPropostaCommandHandler(IPropostaRepository propostaRepository, IUnitOfWork unitOfWork)
    {
        _propostaRepository = propostaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PropostaResponse> Handle(CriarPropostaCommand request, CancellationToken ct)
    {
        var proposta = Proposta.Criar(request.ImovelId, request.ClienteId, request.Valor, request.CorretorId);

        await _propostaRepository.AdicionarAsync(proposta, ct);
        await _unitOfWork.SalvarAsync(ct);

        return new PropostaResponse
        {
            Id = proposta.Id,
            ImovelId = proposta.ImovelId,
            ClienteId = proposta.ClienteId,
            CorretorId = proposta.CorretorId,
            Valor = proposta.Valor,
            Status = proposta.Status.ToString(),
            DataProposta = proposta.DataProposta
        };
    }
}
