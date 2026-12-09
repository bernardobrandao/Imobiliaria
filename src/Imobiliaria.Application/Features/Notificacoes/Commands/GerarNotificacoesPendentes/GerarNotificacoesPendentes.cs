using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Notificacoes.Commands.GerarNotificacoesPendentes;

/// <summary>
/// Varre os eventos que o levantamento definiu como gatilho de alerta: contrato próximo
/// do vencimento, aluguel atrasado, reajuste de aluguel e visita agendada — sempre por
/// e-mail e WhatsApp, como especificado. Idempotente: rodar de novo no mesmo dia não duplica.
/// </summary>
public class GerarNotificacoesPendentesCommand : IRequest<int>
{
    /// <summary>Quantos dias de antecedência contam como "próximo do vencimento/reajuste".</summary>
    public int DiasDeAntecedencia { get; set; } = 7;
}

public class GerarNotificacoesPendentesCommandHandler : IRequestHandler<GerarNotificacoesPendentesCommand, int>
{
    private static readonly CanalNotificacao[] Canais = { CanalNotificacao.Email, CanalNotificacao.WhatsApp };

    private readonly IContratoLocacaoRepository _contratoRepository;
    private readonly IBoletoRepository _boletoRepository;
    private readonly IVisitaRepository _visitaRepository;
    private readonly INotificacaoRepository _notificacaoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GerarNotificacoesPendentesCommandHandler(
        IContratoLocacaoRepository contratoRepository,
        IBoletoRepository boletoRepository,
        IVisitaRepository visitaRepository,
        INotificacaoRepository notificacaoRepository,
        IUnitOfWork unitOfWork)
    {
        _contratoRepository = contratoRepository;
        _boletoRepository = boletoRepository;
        _visitaRepository = visitaRepository;
        _notificacaoRepository = notificacaoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(GerarNotificacoesPendentesCommand request, CancellationToken ct)
    {
        var criadas = 0;
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        var limite = hoje.AddDays(request.DiasDeAntecedencia);

        var contratosVencendo = await _contratoRepository.ListarVencendoEmAsync(request.DiasDeAntecedencia, ct);
        foreach (var contrato in contratosVencendo)
        {
            if (contrato.DataFim is { } dataFim && dataFim >= hoje && dataFim <= limite)
                criadas += await CriarSeNaoExisteAsync(TipoNotificacao.ContratoVencendo, contrato.Id, ct);

            if (contrato.DataProximoReajuste is { } dataReajuste && dataReajuste >= hoje && dataReajuste <= limite)
                criadas += await CriarSeNaoExisteAsync(TipoNotificacao.ReajusteAluguel, contrato.Id, ct);
        }

        var boletosAtrasados = await _boletoRepository.ListarAtrasadosAsync(ct);
        foreach (var boleto in boletosAtrasados)
            criadas += await CriarSeNaoExisteAsync(TipoNotificacao.AluguelAtrasado, boleto.Id, ct);

        var visitasAmanha = await _visitaRepository.ListarPorDataAsync(hoje.AddDays(1), ct);
        foreach (var visita in visitasAmanha)
            criadas += await CriarSeNaoExisteAsync(TipoNotificacao.VisitaAgendada, visita.Id, ct);

        if (criadas > 0)
            await _unitOfWork.SalvarAsync(ct);

        return criadas;
    }

    private async Task<int> CriarSeNaoExisteAsync(TipoNotificacao tipo, Guid referenciaId, CancellationToken ct)
    {
        var criadas = 0;

        foreach (var canal in Canais)
        {
            if (await _notificacaoRepository.ExisteAsync(tipo, referenciaId, canal, ct))
                continue;

            await _notificacaoRepository.AdicionarAsync(Notificacao.Criar(tipo, canal, referenciaId), ct);
            criadas++;
        }

        return criadas;
    }
}
