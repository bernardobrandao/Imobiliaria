using Imobiliaria.Application.Features.Financeiro.Boletos.Commands.GerarBoleto;
using Imobiliaria.Application.Features.Financeiro.Boletos.Commands.RegistrarPagamentoBoleto;
using Imobiliaria.Application.Features.Financeiro.Boletos.Common;
using Imobiliaria.Application.Features.Financeiro.Boletos.Queries.ListarBoletosAtrasados;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/boletos")]
[Authorize(Policy = "Financeiro")]
public class BoletosController : ControllerBase
{
    private readonly IMediator _mediator;

    public BoletosController(IMediator mediator) => _mediator = mediator;

    /// <summary>Gera o boleto do mês para um contrato de locação, já com os repasses aos proprietários.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(BoletoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<BoletoResponse>> Gerar([FromBody] GerarBoletoCommand command, CancellationToken ct)
    {
        var boleto = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(Gerar), new { id = boleto.Id }, boleto);
    }

    /// <summary>Registra o pagamento de um boleto.</summary>
    [HttpPatch("{id:guid}/pagamento")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RegistrarPagamento(
        Guid id, [FromBody] RegistrarPagamentoBoletoCommand command, CancellationToken ct)
    {
        command.BoletoId = id;
        await _mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>Lista boletos em atraso (dashboard: "aluguéis atrasados").</summary>
    [HttpGet("atrasados")]
    [ProducesResponseType(typeof(List<BoletoAtrasadoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BoletoAtrasadoResponse>>> ListarAtrasados(CancellationToken ct)
    {
        var boletos = await _mediator.Send(new ListarBoletosAtrasadosQuery(), ct);
        return Ok(boletos);
    }
}
