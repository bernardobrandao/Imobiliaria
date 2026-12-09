using Imobiliaria.Application.Features.Clientes.Commands.CriarCliente;
using Imobiliaria.Application.Features.Clientes.Common;
using Imobiliaria.Application.Features.Clientes.Queries.ListarClientes;
using Imobiliaria.Application.Features.Clientes.Queries.ObterClientePorId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Atendimento")]
public class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientesController(IMediator mediator) => _mediator = mediator;

    /// <summary>Cadastra um novo cliente/interessado, com preferência de busca opcional.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ClienteResponse>> Criar([FromBody] CriarClienteCommand command, CancellationToken ct)
    {
        var cliente = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = cliente.Id }, cliente);
    }

    /// <summary>Lista todos os clientes cadastrados.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ClienteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ClienteResponse>>> Listar(CancellationToken ct)
    {
        var clientes = await _mediator.Send(new ListarClientesQuery(), ct);
        return Ok(clientes);
    }

    /// <summary>Obtém um cliente pelo Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponse>> ObterPorId(Guid id, CancellationToken ct)
    {
        var cliente = await _mediator.Send(new ObterClientePorIdQuery { Id = id }, ct);
        return cliente is null ? NotFound() : Ok(cliente);
    }
}
