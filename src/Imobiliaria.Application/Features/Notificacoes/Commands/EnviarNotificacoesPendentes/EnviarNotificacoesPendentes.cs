using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Notificacoes.Commands.EnviarNotificacoesPendentes;

public class EnviarNotificacoesPendentesCommand : IRequest<int> { }

public class EnviarNotificacoesPendentesCommandHandler : IRequestHandler<EnviarNotificacoesPendentesCommand, int>
{
    private readonly INotificacaoRepository _notificacaoRepository;
    private readonly IContratoLocacaoRepository _contratoRepository;
    private readonly IBoletoRepository _boletoRepository;
    private readonly IVisitaRepository _visitaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly INotificacaoSender _sender;
    private readonly IUnitOfWork _unitOfWork;

    public EnviarNotificacoesPendentesCommandHandler(
        INotificacaoRepository notificacaoRepository,
        IContratoLocacaoRepository contratoRepository,
        IBoletoRepository boletoRepository,
        IVisitaRepository visitaRepository,
        IClienteRepository clienteRepository,
        INotificacaoSender sender,
        IUnitOfWork unitOfWork)
    {
        _notificacaoRepository = notificacaoRepository;
        _contratoRepository = contratoRepository;
        _boletoRepository = boletoRepository;
        _visitaRepository = visitaRepository;
        _clienteRepository = clienteRepository;
        _sender = sender;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(EnviarNotificacoesPendentesCommand request, CancellationToken ct)
    {
        var pendentes = await _notificacaoRepository.ListarPendentesAsync(ct);
        var enviadas = 0;

        foreach (var notificacao in pendentes)
        {
            var destinatario = await ResolverDestinatarioAsync(notificacao, ct);

            if (destinatario is null)
            {
                notificacao.MarcarComoFalha();
                await _notificacaoRepository.AtualizarAsync(notificacao, ct);
                continue;
            }

            var (cliente, mensagem) = destinatario.Value;
            var contato = notificacao.Canal == CanalNotificacao.Email ? cliente.Email : cliente.Telefone;

            if (string.IsNullOrWhiteSpace(contato))
            {
                notificacao.MarcarComoFalha();
            }
            else
            {
                var sucesso = await _sender.EnviarAsync(notificacao.Canal, contato, mensagem, ct);
                if (sucesso) { notificacao.MarcarComoEnviada(); enviadas++; }
                else notificacao.MarcarComoFalha();
            }

            await _notificacaoRepository.AtualizarAsync(notificacao, ct);
        }

        if (pendentes.Count > 0)
            await _unitOfWork.SalvarAsync(ct);

        return enviadas;
    }

    /// <summary>
    /// Resolve quem é o "Locatário" (destinatário) e a mensagem, de acordo com o tipo
    /// de notificação — cada tipo aponta pra uma entidade diferente via ReferenciaId.
    /// </summary>
    private async Task<(Cliente Cliente, string Mensagem)?> ResolverDestinatarioAsync(
        Notificacao notificacao, CancellationToken ct)
    {
        switch (notificacao.Tipo)
        {
            case TipoNotificacao.ContratoVencendo:
            case TipoNotificacao.ReajusteAluguel:
            {
                var contrato = await _contratoRepository.ObterPorIdAsync(notificacao.ReferenciaId, ct);
                if (contrato is null) return null;

                var cliente = await _clienteRepository.ObterPorIdAsync(contrato.ClienteId, ct);
                if (cliente is null) return null;

                var mensagem = notificacao.Tipo == TipoNotificacao.ContratoVencendo
                    ? $"Olá {cliente.Nome}, seu contrato de locação vence em {contrato.DataFim:dd/MM/yyyy}. Entre em contato para tratar da renovação."
                    : $"Olá {cliente.Nome}, o reajuste anual do seu aluguel está previsto para {contrato.DataProximoReajuste:dd/MM/yyyy}.";

                return (cliente, mensagem);
            }

            case TipoNotificacao.AluguelAtrasado:
            {
                var boleto = await _boletoRepository.ObterPorIdAsync(notificacao.ReferenciaId, ct);
                if (boleto is null) return null;

                var contrato = await _contratoRepository.ObterPorIdAsync(boleto.ContratoLocacaoId, ct);
                if (contrato is null) return null;

                var cliente = await _clienteRepository.ObterPorIdAsync(contrato.ClienteId, ct);
                if (cliente is null) return null;

                var mensagem = $"Olá {cliente.Nome}, identificamos que o aluguel referente a {boleto.Competencia} " +
                    $"(vencimento {boleto.DataVencimento:dd/MM/yyyy}) está em aberto. Regularize para evitar negativação.";

                return (cliente, mensagem);
            }

            case TipoNotificacao.VisitaAgendada:
            {
                var visita = await _visitaRepository.ObterPorIdAsync(notificacao.ReferenciaId, ct);
                if (visita is null) return null;

                var cliente = await _clienteRepository.ObterPorIdAsync(visita.ClienteId, ct);
                if (cliente is null) return null;

                var mensagem = $"Olá {cliente.Nome}, lembrete da sua visita agendada para {visita.DataHora:dd/MM/yyyy HH:mm}.";
                return (cliente, mensagem);
            }

            default:
                return null;
        }
    }
}
