using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class Corretor : AuditableEntity
{
    public string Nome { get; private set; } = null!;
    public TipoVinculoCorretor TipoVinculo { get; private set; }
    public decimal? PercentualComissaoPadrao { get; private set; }

    protected Corretor() { } // EF Core

    private Corretor(string nome, TipoVinculoCorretor tipoVinculo, decimal? percentualComissaoPadrao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do corretor é obrigatório.");

        if (percentualComissaoPadrao is < 0 or > 100)
            throw new DomainException("Percentual de comissão deve estar entre 0 e 100.");

        Nome = nome;
        TipoVinculo = tipoVinculo;
        PercentualComissaoPadrao = percentualComissaoPadrao;
    }

    public static Corretor Criar(string nome, TipoVinculoCorretor tipoVinculo, decimal? percentualComissaoPadrao = null) =>
        new(nome, tipoVinculo, percentualComissaoPadrao);
}
