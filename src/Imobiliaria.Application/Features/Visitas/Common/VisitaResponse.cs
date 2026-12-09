namespace Imobiliaria.Application.Features.Visitas.Common;

public class VisitaResponse
{
    public Guid Id { get; set; }
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid? CorretorId { get; set; }
    public DateTime DataHora { get; set; }
}
