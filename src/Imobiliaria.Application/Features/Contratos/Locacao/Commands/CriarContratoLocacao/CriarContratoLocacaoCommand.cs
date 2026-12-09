using Imobiliaria.Application.Features.Contratos.Locacao.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Contratos.Locacao.Commands.CriarContratoLocacao;

/// <summary>
/// Fecha o fluxo relatado no levantamento: visita > documentação > análise de ficha >
/// contrato > pagamento da garantia > vistoria. Este comando cobre a etapa "contrato" —
/// a análise de crédito e a vistoria continuam sendo passos externos/manuais por enquanto.
/// </summary>
public class CriarContratoLocacaoCommand : IRequest<ContratoLocacaoResponse>
{
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public decimal ValorNegociado { get; set; }
    public DateOnly DataInicio { get; set; }
    public string TipoGarantia { get; set; } = null!;   // Fiador, Caucao, SeguroFianca, TituloDeCapitalizacao, Outra
    public int DiaVencimento { get; set; }
    public string IndiceReajuste { get; set; } = null!; // Igpm, Ipca
}
