using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Financeiro.Boletos.Queries.ListarBoletosAtrasados;

public class ListarBoletosAtrasadosQueryHandler
    : IRequestHandler<ListarBoletosAtrasadosQuery, List<BoletoAtrasadoResponse>>
{
    private readonly IBoletoRepository _boletoRepository;

    public ListarBoletosAtrasadosQueryHandler(IBoletoRepository boletoRepository) => _boletoRepository = boletoRepository;

    public async Task<List<BoletoAtrasadoResponse>> Handle(ListarBoletosAtrasadosQuery request, CancellationToken ct)
    {
        var boletos = await _boletoRepository.ListarAtrasadosAsync(ct);
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);

        return boletos
            .OrderByDescending(b => hoje.DayNumber - b.DataVencimento.DayNumber)
            .Select(b => new BoletoAtrasadoResponse
            {
                Id = b.Id,
                ContratoLocacaoId = b.ContratoLocacaoId,
                Competencia = b.Competencia,
                Valor = b.Valor,
                DataVencimento = b.DataVencimento,
                DiasEmAtraso = hoje.DayNumber - b.DataVencimento.DayNumber
            }).ToList();
    }
}
