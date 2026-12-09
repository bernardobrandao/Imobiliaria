using FluentValidation;

namespace Imobiliaria.Application.Features.Visitas.Commands.RegistrarFeedback;

public class RegistrarFeedbackVisitaCommandValidator : AbstractValidator<RegistrarFeedbackVisitaCommand>
{
    public RegistrarFeedbackVisitaCommandValidator()
    {
        RuleFor(c => c.Feedback).NotEmpty().MaximumLength(2000);
    }
}
