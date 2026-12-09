using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Comissoes.Commands.MarcarComissaoPaga;

/// <summary>"Quando a comissão é considerada paga? R: quando o negócio é concluído."
/// A Application não decide isso sozinha — é o corretor/financeiro que aciona esse comando
/// no momento em que confirma que o negócio (venda ou locação) foi concluído.</summary>
public class MarcarComissaoPagaCommand : IRequest
{
    public Guid ComissaoId { get; set; }
}

public class MarcarComissaoPagaCommandHandler : IRequestHandler<MarcarComissaoPagaCommand>
{
    private readonly IComissaoRepository _comissaoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarcarComissaoPagaCommandHandler(IComissaoRepository comissaoRepository, IUnitOfWork unitOfWork)
    {
        _comissaoRepository = comissaoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(MarcarComissaoPagaCommand request, CancellationToken ct)
    {
        var comissao = await _comissaoRepository.ObterPorIdAsync(request.ComissaoId, ct)
            ?? throw new DomainException("Comissão não encontrada.");

        comissao.MarcarComoPaga();

        await _comissaoRepository.AtualizarAsync(comissao, ct);
        await _unitOfWork.SalvarAsync(ct);
    }
}
