using Imobiliaria.Application.Features.Imoveis.Commands.CriarImovel;
using Imobiliaria.Application.Features.Imoveis.Common;
using Imobiliaria.Application.Features.Imoveis.Queries.ListarImoveisDisponiveis;
using Imobiliaria.Application.Features.Imoveis.Queries.ObterImovelPorId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Atendimento")]
public class ImoveisController : ControllerBase
{
    private readonly IMediator _mediator;

    public ImoveisController(IMediator mediator) => _mediator = mediator;

    /// <summary>Cadastra um novo imóvel.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ImovelResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ImovelResponse>> Criar(
        [FromBody] CriarImovelCommand command, CancellationToken ct)
    {
        var imovel = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = imovel.Id }, imovel);
    }

    /// <summary>Lista os imóveis disponíveis.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ImovelResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ImovelResponse>>> ListarDisponiveis(CancellationToken ct)
    {
        var imoveis = await _mediator.Send(new ListarImoveisDisponiveisQuery(), ct);
        return Ok(imoveis);
    }

    /// <summary>Obtém os detalhes de um imóvel.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ImovelDetalhesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ImovelDetalhesResponse>> ObterPorId(Guid id, CancellationToken ct)
    {
        var imovel = await _mediator.Send(new ObterImovelPorIdQuery { Id = id }, ct);
        return imovel is null ? NotFound() : Ok(imovel);
    }
}
