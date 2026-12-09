using Imobiliaria.Application.Features.Comissoes.Commands.MarcarComissaoPaga;
using Imobiliaria.Application.Features.Comissoes.Commands.RegistrarComissao;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/comissoes")]
[Authorize(Policy = "Financeiro")]
public class ComissoesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ComissoesController(IMediator mediator) => _mediator = mediator;

    /// <summary>Registra a(s) comissão(ões) de um contrato, já dividida entre os corretores informados.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(List<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<List<Guid>>> Registrar([FromBody] RegistrarComissaoCommand command, CancellationToken ct)
    {
        var ids = await _mediator.Send(command, ct);
        return Created(string.Empty, ids);
    }

    /// <summary>Marca uma comissão como paga — normalmente quando o negócio é concluído.</summary>
    [HttpPatch("{id:guid}/pagamento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarcarComoPaga(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new MarcarComissaoPagaCommand { ComissaoId = id }, ct);
        return NoContent();
    }
}
