using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class Boleto : Entity
{
    public Guid ContratoLocacaoId { get; private set; }
    public string Competencia { get; private set; } = null!; // formato "AAAA-MM"
    public decimal Valor { get; private set; }
    public DateOnly DataVencimento { get; private set; }
    public DateTime? DataPagamento { get; private set; }
    public StatusBoleto Status { get; private set; } = StatusBoleto.Pendente;
    public decimal? Multa { get; private set; }
    public decimal? Juros { get; private set; }
    public string? LinhaDigitavel { get; private set; }

    protected Boleto() { } // EF Core

    private Boleto(Guid contratoLocacaoId, string competencia, decimal valor, DateOnly dataVencimento)
    {
        if (valor <= 0)
            throw new DomainException("Valor do boleto deve ser maior que zero.");

        if (!System.Text.RegularExpressions.Regex.IsMatch(competencia, @"^\d{4}-\d{2}$"))
            throw new DomainException("Competência deve estar no formato AAAA-MM.");

        ContratoLocacaoId = contratoLocacaoId;
        Competencia = competencia;
        Valor = valor;
        DataVencimento = dataVencimento;
    }

    public static Boleto Gerar(Guid contratoLocacaoId, string competencia, decimal valor, DateOnly dataVencimento) =>
        new(contratoLocacaoId, competencia, valor, dataVencimento);

    public void DefinirLinhaDigitavel(string linhaDigitavel) => LinhaDigitavel = linhaDigitavel;

    public void RegistrarPagamento(DateTime dataPagamento)
    {
        if (Status == StatusBoleto.Pago)
            throw new DomainException("Boleto já está pago.");

        DataPagamento = dataPagamento;
        Status = StatusBoleto.Pago;
    }

    /// <summary>Chamado por um job diário comparando DataVencimento com a data atual.</summary>
    public void MarcarComoAtrasadoSeVencido(decimal? multa = null, decimal? juros = null)
    {
        if (Status != StatusBoleto.Pendente) return;
        if (DataVencimento >= DateOnly.FromDateTime(DateTime.UtcNow)) return;

        Status = StatusBoleto.Atrasado;
        Multa = multa;
        Juros = juros;
    }
}
