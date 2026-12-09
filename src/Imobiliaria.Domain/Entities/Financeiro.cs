using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class RepasseProprietario : Entity
{
    public Guid BoletoId { get; private set; }
    public Guid ProprietarioId { get; private set; }
    public decimal Valor { get; private set; }
    public FormaPagamentoRepasse FormaPagamento { get; private set; }
    public DateTime? DataRepasse { get; private set; }
    public StatusRepasse Status { get; private set; } = StatusRepasse.Pendente;

    protected RepasseProprietario() { } // EF Core

    private RepasseProprietario(Guid boletoId, Guid proprietarioId, decimal valor, FormaPagamentoRepasse formaPagamento)
    {
        if (valor <= 0)
            throw new DomainException("Valor do repasse deve ser maior que zero.");

        BoletoId = boletoId;
        ProprietarioId = proprietarioId;
        Valor = valor;
        FormaPagamento = formaPagamento;
    }

    public static RepasseProprietario Criar(Guid boletoId, Guid proprietarioId, decimal valor,
        FormaPagamentoRepasse formaPagamento) => new(boletoId, proprietarioId, valor, formaPagamento);

    public void Confirmar(DateTime dataRepasse)
    {
        if (Status == StatusRepasse.Realizado)
            throw new DomainException("Repasse já foi realizado.");

        DataRepasse = dataRepasse;
        Status = StatusRepasse.Realizado;
    }
}

public class ContaPagar : Entity
{
    public Guid? ImovelId { get; private set; }
    public CategoriaContaPagar Categoria { get; private set; }
    public string? Descricao { get; private set; }
    public decimal Valor { get; private set; }
    public DateOnly DataVencimento { get; private set; }
    public DateTime? DataPagamento { get; private set; }

    protected ContaPagar() { } // EF Core

    private ContaPagar(Guid? imovelId, CategoriaContaPagar categoria, string? descricao,
        decimal valor, DateOnly dataVencimento)
    {
        if (valor <= 0)
            throw new DomainException("Valor da conta deve ser maior que zero.");

        ImovelId = imovelId;
        Categoria = categoria;
        Descricao = descricao;
        Valor = valor;
        DataVencimento = dataVencimento;
    }

    public static ContaPagar Criar(CategoriaContaPagar categoria, decimal valor, DateOnly dataVencimento,
        Guid? imovelId = null, string? descricao = null) =>
        new(imovelId, categoria, descricao, valor, dataVencimento);

    public void RegistrarPagamento(DateTime dataPagamento) => DataPagamento = dataPagamento;

    public bool EstaPaga => DataPagamento is not null;
}
