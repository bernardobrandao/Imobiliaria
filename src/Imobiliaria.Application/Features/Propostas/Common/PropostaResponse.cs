namespace Imobiliaria.Application.Features.Propostas.Common;

public class PropostaResponse
{
    public Guid Id { get; set; }
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid? CorretorId { get; set; }
    public decimal Valor { get; set; }
    public string Status { get; set; } = null!;
    public DateTime DataProposta { get; set; }
}
