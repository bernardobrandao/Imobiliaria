namespace Imobiliaria.Application.Features.Contratos.Locacao.Common;

public class ContratoLocacaoResponse
{
    public Guid Id { get; set; }
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public decimal ValorNegociado { get; set; }
    public DateOnly DataInicio { get; set; }
    public string TipoGarantia { get; set; } = null!;
    public int DiaVencimento { get; set; }
    public string IndiceReajuste { get; set; } = null!;
    public DateOnly? DataProximoReajuste { get; set; }
    public string Status { get; set; } = null!;
}
