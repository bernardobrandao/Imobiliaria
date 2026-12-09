namespace Imobiliaria.Application.Features.Contratos.Venda.Common;

public class ContratoVendaResponse
{
    public Guid Id { get; set; }
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public decimal ValorNegociado { get; set; }
    public DateOnly DataInicio { get; set; }
    public string FormaPagamento { get; set; } = null!;
    public string EtapaAtual { get; set; } = null!;
    public DateOnly? DataAssinaturaArras { get; set; }
    public string Status { get; set; } = null!;
}
