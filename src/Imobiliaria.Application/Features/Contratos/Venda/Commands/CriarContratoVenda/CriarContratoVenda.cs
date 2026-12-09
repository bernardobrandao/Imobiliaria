using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Contratos.Venda.Common;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Contratos.Venda.Commands.CriarContratoVenda;

/// <summary>
/// Diferente da locação, a venda NÃO conclui o negócio na assinatura do contrato:
/// o imóvel só vira Vendido quando o ARRAS é assinado (ver RegistrarAssinaturaArras).
/// Por isso aqui o imóvel só avança até EmNegociacao.
/// </summary>
public class CriarContratoVendaCommand : IRequest<ContratoVendaResponse>
{
    public Guid ImovelId { get; set; }
    public Guid ClienteId { get; set; }
    public decimal ValorNegociado { get; set; }
    public DateOnly DataInicio { get; set; }
    public string FormaPagamento { get; set; } = null!; // Financiamento, AVista
}

public class CriarContratoVendaCommandValidator : AbstractValidator<CriarContratoVendaCommand>
{
    public CriarContratoVendaCommandValidator(
        IImovelRepository imovelRepository, IClienteRepository clienteRepository, IContratoVendaRepository contratoVendaRepository)
    {
        RuleFor(c => c.ImovelId)
            .MustAsync(async (id, ct) =>
            {
                var imovel = await imovelRepository.ObterPorIdAsync(id, ct);
                return imovel is not null && imovel.Status is StatusImovel.Disponivel or StatusImovel.EmNegociacao;
            })
            .WithMessage("Imóvel não encontrado ou não está disponível para venda (já vendido/alugado).");

        RuleFor(c => c.ImovelId)
            .MustAsync(async (id, ct) => !await contratoVendaRepository.ExisteVendaAtivaAsync(id, ct))
            .WithMessage("Já existe uma venda em andamento para este imóvel.");

        RuleFor(c => c.ClienteId)
            .MustAsync(async (id, ct) => await clienteRepository.ObterPorIdAsync(id, ct) is not null)
            .WithMessage("Cliente não encontrado.");

        RuleFor(c => c.ValorNegociado).GreaterThan(0);
        RuleFor(c => c.DataInicio).NotEqual(default(DateOnly));

        RuleFor(c => c.FormaPagamento)
            .Must(f => Enum.TryParse<FormaPagamentoVenda>(f, out _))
            .WithMessage("Forma de pagamento inválida. Valores aceitos: Financiamento, AVista.");
    }
}

public class CriarContratoVendaCommandHandler : IRequestHandler<CriarContratoVendaCommand, ContratoVendaResponse>
{
    private readonly IImovelRepository _imovelRepository;
    private readonly IContratoVendaRepository _contratoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarContratoVendaCommandHandler(
        IImovelRepository imovelRepository, IContratoVendaRepository contratoRepository, IUnitOfWork unitOfWork)
    {
        _imovelRepository = imovelRepository;
        _contratoRepository = contratoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ContratoVendaResponse> Handle(CriarContratoVendaCommand request, CancellationToken ct)
    {
        var imovel = await _imovelRepository.ObterPorIdAsync(request.ImovelId, ct)
            ?? throw new DomainException("Imóvel não encontrado.");

        var contrato = ContratoVenda.Criar(
            request.ImovelId, request.ClienteId, request.ValorNegociado, request.DataInicio,
            Enum.Parse<FormaPagamentoVenda>(request.FormaPagamento));

        await _contratoRepository.AdicionarAsync(contrato, ct);

        if (imovel.Status == StatusImovel.Disponivel)
        {
            imovel.AlterarStatus(StatusImovel.EmNegociacao);
            await _imovelRepository.AtualizarAsync(imovel, ct);
        }

        await _unitOfWork.SalvarAsync(ct);

        return new ContratoVendaResponse
        {
            Id = contrato.Id,
            ImovelId = contrato.ImovelId,
            ClienteId = contrato.ClienteId,
            ValorNegociado = contrato.ValorNegociado,
            DataInicio = contrato.DataInicio,
            FormaPagamento = contrato.FormaPagamento.ToString(),
            EtapaAtual = contrato.EtapaAtual.ToString(),
            DataAssinaturaArras = contrato.DataAssinaturaArras,
            Status = contrato.Status.ToString()
        };
    }
}
