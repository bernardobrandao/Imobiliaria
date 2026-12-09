using Imobiliaria.Application.Features.Visitas.Commands.AgendarVisita;
using Imobiliaria.Application.Features.Visitas.Commands.RegistrarFeedback;
using Imobiliaria.Application.Features.Visitas.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Atendimento")]
public class VisitasController : ControllerBase
{
    private readonly IMediator _mediator;

    public VisitasController(IMediator mediator) => _mediator = mediator;

    /// Agenda uma visita a um imóvel.
    [HttpPost]
    [ProducesResponseType(typeof(VisitaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<VisitaResponse>> Agendar([FromBody] AgendarVisitaCommand command, CancellationToken ct)
    {
        var visita = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(Agendar), new { id = visita.Id }, visita);
    }

    /// Registra o feedback do cliente após a visita (nem sempre existe).
    [HttpPatch("{id:guid}/feedback")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegistrarFeedback(
        Guid id, [FromBody] RegistrarFeedbackVisitaCommand command, CancellationToken ct)
    {
        command.VisitaId = id;
        await _mediator.Send(command, ct);
        return NoContent();
    }
}
