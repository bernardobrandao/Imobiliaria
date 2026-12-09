using MediatR;

namespace Imobiliaria.Application.Features.Visitas.Commands.RegistrarFeedback;

public class RegistrarFeedbackVisitaCommand : IRequest
{
    public Guid VisitaId { get; set; }
    public string Feedback { get; set; } = null!;
    public bool GostouDoImovel { get; set; }
}
