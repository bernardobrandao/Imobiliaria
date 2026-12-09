using FluentValidation;
using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Financeiro.Boletos.Common;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Financeiro.Boletos.Commands.GerarBoleto;

/// <summary>
/// Substitui a geração manual de boleto relatada no levantamento como a tarefa que
/// mais toma tempo dos funcionários. Um boleto por competência (mês/ano) por contrato.
/// </summary>
public class GerarBoletoCommand : IRequest<BoletoResponse>
{
    public Guid ContratoLocacaoId { get; set; }

    /// <summary>Formato "AAAA-MM". Se não informado, usa o mês corrente.</summary>
    public string? Competencia { get; set; }

    /// <summary>Pix ou Ted — como vocês relataram que o repasse é feito hoje.</summary>
    public string FormaPagamentoRepasse { get; set; } = "Pix";
}

public class GerarBoletoCommandValidator : AbstractValidator<GerarBoletoCommand>
{
    public GerarBoletoCommandValidator(IContratoLocacaoRepository contratoRepository, IBoletoRepository boletoRepository)
    {
        RuleFor(c => c.ContratoLocacaoId)
            .MustAsync(async (id, ct) =>
            {
                var contrato = await contratoRepository.ObterPorIdAsync(id, ct);
                return contrato is not null && contrato.Status == StatusContrato.Ativo;
            })
            .WithMessage("Contrato de locação não encontrado ou não está ativo.");

        RuleFor(c => c.Competencia)
            .Matches(@"^\d{4}-\d{2}$")
            .When(c => !string.IsNullOrWhiteSpace(c.Competencia))
            .WithMessage("Competência deve estar no formato AAAA-MM.");

        RuleFor(c => c.FormaPagamentoRepasse)
            .Must(f => Enum.TryParse<FormaPagamentoRepasse>(f, out _))
            .WithMessage("Forma de pagamento inválida. Valores aceitos: Pix, Ted.");

        RuleFor(c => c)
            .MustAsync(async (cmd, ct) =>
            {
                var competencia = cmd.Competencia ?? DateTime.UtcNow.ToString("yyyy-MM");
                return !await boletoRepository.ExisteParaCompetenciaAsync(cmd.ContratoLocacaoId, competencia, ct);
            })
            .WithMessage("Já existe um boleto gerado para esta competência.");
    }
}

public class GerarBoletoCommandHandler : IRequestHandler<GerarBoletoCommand, BoletoResponse>
{
    private readonly IContratoLocacaoRepository _contratoRepository;
    private readonly IImovelRepository _imovelRepository;
    private readonly IBoletoRepository _boletoRepository;
    private readonly IRepasseProprietarioRepository _repasseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GerarBoletoCommandHandler(
        IContratoLocacaoRepository contratoRepository,
        IImovelRepository imovelRepository,
        IBoletoRepository boletoRepository,
        IRepasseProprietarioRepository repasseRepository,
        IUnitOfWork unitOfWork)
    {
        _contratoRepository = contratoRepository;
        _imovelRepository = imovelRepository;
        _boletoRepository = boletoRepository;
        _repasseRepository = repasseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BoletoResponse> Handle(GerarBoletoCommand request, CancellationToken ct)
    {
        var contrato = await _contratoRepository.ObterPorIdAsync(request.ContratoLocacaoId, ct)
            ?? throw new DomainException("Contrato de locação não encontrado.");

        var imovel = await _imovelRepository.ObterPorIdAsync(contrato.ImovelId, ct)
            ?? throw new DomainException("Imóvel do contrato não encontrado.");

        if (imovel.ProprietarioIds.Count == 0)
            throw new DomainException("Imóvel não possui proprietário(s) vinculado(s) — não é possível gerar o repasse.");

        var competencia = request.Competencia ?? DateTime.UtcNow.ToString("yyyy-MM");
        var dataVencimento = CalcularDataVencimento(competencia, contrato.DiaVencimento);

        var boleto = Boleto.Gerar(contrato.Id, competencia, contrato.ValorNegociado, dataVencimento);
        await _boletoRepository.AdicionarAsync(boleto, ct);

        var formaPagamento = Enum.Parse<FormaPagamentoRepasse>(request.FormaPagamentoRepasse);
        var repasses = CriarRepasses(boleto, imovel.ProprietarioIds, formaPagamento);

        foreach (var repasse in repasses)
            await _repasseRepository.AdicionarAsync(repasse, ct);

        await _unitOfWork.SalvarAsync(ct);

        return new BoletoResponse
        {
            Id = boleto.Id,
            ContratoLocacaoId = boleto.ContratoLocacaoId,
            Competencia = boleto.Competencia,
            Valor = boleto.Valor,
            DataVencimento = boleto.DataVencimento,
            Status = boleto.Status.ToString(),
            Repasses = repasses.Select(r => new RepasseResumo
            {
                ProprietarioId = r.ProprietarioId,
                Valor = r.Valor,
                FormaPagamento = r.FormaPagamento.ToString()
            }).ToList()
        };
    }

    private static DateOnly CalcularDataVencimento(string competencia, int diaVencimento)
    {
        var partes = competencia.Split('-');
        var ano = int.Parse(partes[0]);
        var mes = int.Parse(partes[1]);
        var diasNoMes = DateTime.DaysInMonth(ano, mes);
        return new DateOnly(ano, mes, Math.Min(diaVencimento, diasNoMes));
    }

    /// <summary>
    /// Divide o valor do boleto igualmente entre os proprietários vinculados ao imóvel.
    /// O último proprietário absorve o resto da divisão (centavos), pra soma sempre bater
    /// exatamente com o valor do boleto.
    /// </summary>
    private static List<RepasseProprietario> CriarRepasses(
        Boleto boleto, IReadOnlyCollection<Guid> proprietarioIds, FormaPagamentoRepasse formaPagamento)
    {
        var valorPorProprietario = Math.Round(boleto.Valor / proprietarioIds.Count, 2);
        var repasses = new List<RepasseProprietario>();
        var ids = proprietarioIds.ToList();

        for (var i = 0; i < ids.Count; i++)
        {
            var valor = i == ids.Count - 1
                ? boleto.Valor - valorPorProprietario * (ids.Count - 1)
                : valorPorProprietario;

            repasses.Add(RepasseProprietario.Criar(boleto.Id, ids[i], valor, formaPagamento));
        }

        return repasses;
    }
}
