using Imobiliaria.Application.Features.Notificacoes.Commands.EnviarNotificacoesPendentes;
using Imobiliaria.Application.Features.Notificacoes.Commands.GerarNotificacoesPendentes;
using MediatR;

namespace Imobiliaria.API.BackgroundServices;

/// <summary>
/// Roda em loop, a cada intervalo configurado, gerando notificações pra eventos novos
/// e enviando as pendentes. Usa IServiceScopeFactory porque BackgroundService é Singleton,
/// mas o MediatR/DbContext são Scoped — precisa de um escopo novo a cada rodada.
/// </summary>
public class NotificacaoBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificacaoBackgroundService> _logger;
    private readonly TimeSpan _intervalo;

    public NotificacaoBackgroundService(
        IServiceScopeFactory scopeFactory, ILogger<NotificacaoBackgroundService> logger, IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var minutos = int.TryParse(configuration["Notificacoes:IntervaloMinutos"], out var m) ? m : 60;
        _intervalo = TimeSpan.FromMinutes(minutos);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_intervalo);

        do
        {
            try
            {
                await RodarCicloAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                // Uma falha num ciclo não deve derrubar o BackgroundService — ele continua
                // tentando no próximo intervalo.
                _logger.LogError(ex, "Erro ao processar notificações automáticas.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RodarCicloAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var geradas = await mediator.Send(new GerarNotificacoesPendentesCommand(), ct);
        var enviadas = await mediator.Send(new EnviarNotificacoesPendentesCommand(), ct);

        _logger.LogInformation(
            "Ciclo de notificações concluído: {Geradas} geradas, {Enviadas} enviadas.", geradas, enviadas);
    }
}
