using Imobiliaria.Application.Features.Contratos.Locacao.Commands.CriarContratoLocacao;
using Imobiliaria.Application.Features.Contratos.Locacao.Commands.RescindirContratoLocacao;
using Imobiliaria.Application.Features.Contratos.Locacao.Common;
using Imobiliaria.Application.Features.Contratos.Locacao.Queries.ListarContratosVencendo;
using Imobiliaria.Application.Features.Contratos.Venda.Commands.AvancarEtapaVenda;
using Imobiliaria.Application.Features.Contratos.Venda.Commands.CriarContratoVenda;
using Imobiliaria.Application.Features.Contratos.Venda.Commands.RegistrarAssinaturaArras;
using Imobiliaria.Application.Features.Contratos.Venda.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/contratos")]
[Authorize(Policy = "Atendimento")]
public class ContratosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContratosController(IMediator mediator) => _mediator = mediator;

    /// 
    /// Fecha um contrato de locação: cria o contrato e altera o status do imóvel para Alugado.
    /// 
    [HttpPost("locacao")]
    [ProducesResponseType(typeof(ContratoLocacaoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ContratoLocacaoResponse>> CriarLocacao(
        [FromBody] CriarContratoLocacaoCommand command, CancellationToken ct)
    {
        var contrato = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(CriarLocacao), new { id = contrato.Id }, contrato);
    }

    /// Rescinde um contrato de locação e libera o imóvel de volta pra Disponível.
    [HttpPatch("locacao/{id:guid}/rescisao")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RescindirLocacao(
        Guid id, [FromBody] RescindirContratoLocacaoCommand command, CancellationToken ct)
    {
        command.ContratoLocacaoId = id;
        await _mediator.Send(command, ct);
        return NoContent();
    }

    /// Inicia um contrato de venda. O imóvel só é marcado como Vendido na assinatura do ARRAS.
    [HttpPost("venda")]
    [ProducesResponseType(typeof(ContratoVendaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ContratoVendaResponse>> CriarVenda(
        [FromBody] CriarContratoVendaCommand command, CancellationToken ct)
    {
        var contrato = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(CriarVenda), new { id = contrato.Id }, contrato);
    }

    /// Avança a etapa da venda (Banco, Certidões, ITBI, Cartório).
    [HttpPatch("venda/{id:guid}/etapa")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AvancarEtapaVenda(
        Guid id, [FromBody] AvancarEtapaVendaCommand command, CancellationToken ct)
    {
        command.ContratoVendaId = id;
        await _mediator.Send(command, ct);
        return NoContent();
    }

    /// Registra a assinatura do ARRAS — momento em que a venda é considerada concluída.
    [HttpPatch("venda/{id:guid}/arras")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RegistrarArras(
        Guid id, [FromBody] RegistrarAssinaturaArrasCommand command, CancellationToken ct)
    {
        command.ContratoVendaId = id;
        await _mediator.Send(command, ct);
        return NoContent();
    }

    /// Lista contratos de locação com fim ou reajuste próximos (dashboard: "contratos próximos do vencimento").
    [HttpGet("locacao/vencendo")]
    [ProducesResponseType(typeof(List<ContratoVencendoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ContratoVencendoResponse>>> ListarLocacoesVencendo(
        [FromQuery] int dias = 30, CancellationToken ct = default)
    {
        var contratos = await _mediator.Send(new ListarContratosVencendoQuery { Dias = dias }, ct);
        return Ok(contratos);
    }
}
