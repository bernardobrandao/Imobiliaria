using Imobiliaria.Application.Features.Notificacoes.Commands.EnviarNotificacoesPendentes;
using Imobiliaria.Application.Features.Notificacoes.Commands.GerarNotificacoesPendentes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/notificacoes")]
[Authorize(Policy = "Administrador")]
public class NotificacoesController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificacoesController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Dispara manualmente um ciclo completo (gerar + enviar). O BackgroundService já faz
    /// isso automaticamente no intervalo configurado — este endpoint é útil pra testar
    /// sem esperar o timer, ou pra forçar um envio fora do horário programado.
    /// </summary>
    [HttpPost("processar")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> Processar(CancellationToken ct)
    {
        var geradas = await _mediator.Send(new GerarNotificacoesPendentesCommand(), ct);
        var enviadas = await _mediator.Send(new EnviarNotificacoesPendentesCommand(), ct);

        return Ok(new { geradas, enviadas });
    }
}
