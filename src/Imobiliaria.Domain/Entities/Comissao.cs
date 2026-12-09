using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class Comissao : Entity
{
    public Guid ContratoId { get; private set; }
    public Guid CorretorId { get; private set; }
    public decimal? Percentual { get; private set; }
    public decimal? ValorFixo { get; private set; }
    public StatusPagamento StatusPagamento { get; private set; } = StatusPagamento.Pendente;
    public DateTime? DataPagamento { get; private set; }

    protected Comissao() { } // EF Core

    private Comissao(Guid contratoId, Guid corretorId, decimal? percentual, decimal? valorFixo)
    {
        if (percentual is null && valorFixo is null)
            throw new DomainException("Comissão deve ter percentual ou valor fixo definido.");

        if (percentual is not null && valorFixo is not null)
            throw new DomainException("Comissão não pode ter percentual e valor fixo ao mesmo tempo.");

        if (percentual is < 0 or > 100)
            throw new DomainException("Percentual de comissão deve estar entre 0 e 100.");

        ContratoId = contratoId;
        CorretorId = corretorId;
        Percentual = percentual;
        ValorFixo = valorFixo;
    }

    public static Comissao CriarPorPercentual(Guid contratoId, Guid corretorId, decimal percentual) =>
        new(contratoId, corretorId, percentual, null);

    public static Comissao CriarPorValorFixo(Guid contratoId, Guid corretorId, decimal valorFixo) =>
        new(contratoId, corretorId, null, valorFixo);

    public decimal CalcularValor(decimal valorContrato) =>
        ValorFixo ?? Math.Round(valorContrato * (Percentual!.Value / 100m), 2);

    /// <summary>A comissão é considerada paga quando o negócio é concluído.</summary>
    public void MarcarComoPaga()
    {
        if (StatusPagamento == StatusPagamento.Pago)
            throw new DomainException("Comissão já está paga.");

        StatusPagamento = StatusPagamento.Pago;
        DataPagamento = DateTime.UtcNow;
    }
}
