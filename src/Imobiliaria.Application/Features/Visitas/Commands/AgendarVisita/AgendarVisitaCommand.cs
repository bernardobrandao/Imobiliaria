using Imobiliaria.Application.Features.Visitas.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Visitas.Commands.AgendarVisita;

public class AgendarVisitaCommand : IRequest<VisitaResponse>
{
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid? CorretorId { get; set; }
    public DateTime DataHora { get; set; }
}
