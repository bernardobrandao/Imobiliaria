using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Contratos.Locacao.Queries.ListarContratosVencendo;

/// <summary>Item explícito do dashboard pedido no levantamento: "contratos próximos do vencimento".</summary>
public class ListarContratosVencendoQuery : IRequest<List<ContratoVencendoResponse>>
{
    public int Dias { get; set; } = 30;
}

public class ContratoVencendoResponse
{
    public Guid Id { get; set; }
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public DateOnly? DataFim { get; set; }
    public DateOnly? DataProximoReajuste { get; set; }
}

public class ListarContratosVencendoQueryHandler
    : IRequestHandler<ListarContratosVencendoQuery, List<ContratoVencendoResponse>>
{
    private readonly IContratoLocacaoRepository _contratoRepository;

    public ListarContratosVencendoQueryHandler(IContratoLocacaoRepository contratoRepository) =>
        _contratoRepository = contratoRepository;

    public async Task<List<ContratoVencendoResponse>> Handle(ListarContratosVencendoQuery request, CancellationToken ct)
    {
        var contratos = await _contratoRepository.ListarVencendoEmAsync(request.Dias, ct);

        return contratos.Select(c => new ContratoVencendoResponse
        {
            Id = c.Id,
            ImovelId = c.ImovelId,
            ClienteId = c.ClienteId,
            DataFim = c.DataFim,
            DataProximoReajuste = c.DataProximoReajuste
        }).ToList();
    }
}
