namespace Imobiliaria.Application.Features.Financeiro.Boletos.Common;

public class BoletoResponse
{
    public Guid Id { get; set; }
    public Guid ContratoLocacaoId { get; set; }
    public string Competencia { get; set; } = null!;
    public decimal Valor { get; set; }
    public DateOnly DataVencimento { get; set; }
    public string Status { get; set; } = null!;
    public List<RepasseResumo> Repasses { get; set; } = new();
}

public class RepasseResumo
{
    public Guid ProprietarioId { get; set; }
    public decimal Valor { get; set; }
    public string FormaPagamento { get; set; } = null!;
}
