namespace Imobiliaria.Application.Features.Relatorios.Common;

public class DashboardResponse
{
    public int VisitasAgendadasHoje { get; set; }
    public int PropostasEmAndamento { get; set; }
    public int ContratosVencendoEm30Dias { get; set; }
    public int AlugueisAtrasados { get; set; }
    public decimal ValorAReceber { get; set; }
    public int NovosClientesUltimos30Dias { get; set; }
    public int ImoveisCadastradosUltimos30Dias { get; set; }
}

public class ImovelPorStatusResponse
{
    public string Status { get; set; } = null!;
    public int Quantidade { get; set; }
}

public class RepasseRelatorioResponse
{
    public Guid Id { get; set; }
    public Guid ProprietarioId { get; set; }
    public Guid BoletoId { get; set; }
    public string Competencia { get; set; } = null!;
    public decimal Valor { get; set; }
    public string FormaPagamento { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime? DataRepasse { get; set; }
}

public class ComissaoPorCorretorResponse
{
    public Guid CorretorId { get; set; }
    public string NomeCorretor { get; set; } = null!;
    public int QuantidadeComissoes { get; set; }
    public decimal TotalPendente { get; set; }
    public decimal TotalPago { get; set; }
}

public class NegocioPorCorretorResponse
{
    public Guid CorretorId { get; set; }
    public string NomeCorretor { get; set; } = null!;
    public int Quantidade { get; set; }
    public decimal ValorTotal { get; set; }
}

public class FaturamentoResponse
{
    public DateOnly PeriodoInicio { get; set; }
    public DateOnly PeriodoFim { get; set; }
    public decimal TotalAlugueisRecebidos { get; set; }
    public decimal TotalVendasConcluidas { get; set; }
    public decimal TotalGeral => TotalAlugueisRecebidos + TotalVendasConcluidas;
}
