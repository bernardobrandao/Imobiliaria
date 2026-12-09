using MediatR;

namespace Imobiliaria.Application.Features.Financeiro.Boletos.Queries.ListarBoletosAtrasados;

public class ListarBoletosAtrasadosQuery : IRequest<List<BoletoAtrasadoResponse>> { }

public class BoletoAtrasadoResponse
{
    public Guid Id { get; set; }
    public Guid ContratoLocacaoId { get; set; }
    public string Competencia { get; set; } = null!;
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public int DiasEmAtraso { get; set; }
}
