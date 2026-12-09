using Imobiliaria.Application.Features.Propostas.Commands.AceitarProposta;
using Imobiliaria.Application.Features.Propostas.Commands.CriarProposta;
using Imobiliaria.Application.Features.Propostas.Commands.RecusarProposta;
using Imobiliaria.Application.Features.Propostas.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Atendimento")]
public class PropostasController : ControllerBase
{
    private readonly IMediator _mediator;

    public PropostasController(IMediator mediator) => _mediator = mediator;

    /// <summary>Registra uma proposta de compra para um imóvel.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PropostaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PropostaResponse>> Criar([FromBody] CriarPropostaCommand command, CancellationToken ct)
    {
        var proposta = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(Criar), new { id = proposta.Id }, proposta);
    }

    /// <summary>Aceita a proposta — move o imóvel para "Em negociação".</summary>
    [HttpPatch("{id:guid}/aceitar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Aceitar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new AceitarPropostaCommand { PropostaId = id }, ct);
        return NoContent();
    }

    /// <summary>Recusa a proposta.</summary>
    [HttpPatch("{id:guid}/recusar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Recusar(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new RecusarPropostaCommand { PropostaId = id }, ct);
        return NoContent();
    }
}
