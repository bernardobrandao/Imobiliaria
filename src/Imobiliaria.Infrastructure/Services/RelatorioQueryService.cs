using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Relatorios.Common;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Imobiliaria.Infrastructure.Services;

public class RelatorioQueryService : IRelatorioQueryService
{
    private readonly AppDbContext _db;

    public RelatorioQueryService(AppDbContext db) => _db = db;

    public async Task<DashboardResponse> ObterDashboardAsync(CancellationToken ct = default)
    {
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        var inicioHoje = DateTime.UtcNow.Date;
        var fimHoje = inicioHoje.AddDays(1);
        var ha30Dias = DateTime.UtcNow.AddDays(-30);
        var em30Dias = hoje.AddDays(30);

        var valorAReceber = await _db.Boletos
            .Where(b => b.Status == StatusBoleto.Pendente || b.Status == StatusBoleto.Atrasado)
            .SumAsync(b => (decimal?)b.Valor, ct) ?? 0;

        return new DashboardResponse
        {
            VisitasAgendadasHoje = await _db.Visitas
                .CountAsync(v => v.DataHora >= inicioHoje && v.DataHora < fimHoje, ct),

            PropostasEmAndamento = await _db.Propostas
                .CountAsync(p => p.Status == StatusProposta.Enviada, ct),

            ContratosVencendoEm30Dias = await _db.ContratosLocacao
                .CountAsync(c => c.Status == StatusContrato.Ativo &&
                    ((c.DataFim != null && c.DataFim >= hoje && c.DataFim <= em30Dias) ||
                     (c.DataProximoReajuste != null && c.DataProximoReajuste >= hoje && c.DataProximoReajuste <= em30Dias)), ct),

            AlugueisAtrasados = await _db.Boletos
                .CountAsync(b => b.Status == StatusBoleto.Atrasado ||
                    (b.Status == StatusBoleto.Pendente && b.DataVencimento < hoje), ct),

            ValorAReceber = valorAReceber,

            NovosClientesUltimos30Dias = await _db.Clientes.CountAsync(c => c.CriadoEm >= ha30Dias, ct),

            ImoveisCadastradosUltimos30Dias = await _db.Imoveis.CountAsync(i => i.CriadoEm >= ha30Dias, ct)
        };
    }

    public async Task<List<ImovelPorStatusResponse>> ObterImoveisPorStatusAsync(CancellationToken ct = default)
    {
        var grupos = await _db.Imoveis
            .GroupBy(i => i.Status)
            .Select(g => new { Status = g.Key, Quantidade = g.Count() })
            .ToListAsync(ct);

        return grupos.Select(g => new ImovelPorStatusResponse
        {
            Status = g.Status.ToString(),
            Quantidade = g.Quantidade
        }).ToList();
    }

    public async Task<List<RepasseRelatorioResponse>> ObterRepassesAsync(DateOnly? de, DateOnly? ate, CancellationToken ct = default)
    {
        var query = _db.Repasses.Join(_db.Boletos, r => r.BoletoId, b => b.Id, (r, b) => new { Repasse = r, Boleto = b });

        if (de.HasValue)
            query = query.Where(x => x.Boleto.DataVencimento >= de.Value);
        if (ate.HasValue)
            query = query.Where(x => x.Boleto.DataVencimento <= ate.Value);

        var itens = await query.ToListAsync(ct);

        return itens.Select(x => new RepasseRelatorioResponse
        {
            Id = x.Repasse.Id,
            ProprietarioId = x.Repasse.ProprietarioId,
            BoletoId = x.Repasse.BoletoId,
            Competencia = x.Boleto.Competencia,
            Valor = x.Repasse.Valor,
            FormaPagamento = x.Repasse.FormaPagamento.ToString(),
            Status = x.Repasse.Status.ToString(),
            DataRepasse = x.Repasse.DataRepasse
        }).ToList();
    }

    public async Task<List<ComissaoPorCorretorResponse>> ObterComissoesPorCorretorAsync(CancellationToken ct = default)
    {
        // Precisa do ValorNegociado do Contrato pra calcular comissões definidas por percentual.
        var linhas = await _db.Comissoes
            .Join(_db.Contratos, c => c.ContratoId, ct2 => ct2.Id, (c, ct2) => new { Comissao = c, ct2.ValorNegociado })
            .Join(_db.Corretores, x => x.Comissao.CorretorId, cr => cr.Id, (x, cr) => new { x.Comissao, x.ValorNegociado, Corretor = cr })
            .ToListAsync(ct);

        return linhas
            .GroupBy(x => new { x.Corretor.Id, x.Corretor.Nome })
            .Select(g => new ComissaoPorCorretorResponse
            {
                CorretorId = g.Key.Id,
                NomeCorretor = g.Key.Nome,
                QuantidadeComissoes = g.Count(),
                TotalPendente = g.Where(x => x.Comissao.StatusPagamento == StatusPagamento.Pendente)
                    .Sum(x => x.Comissao.CalcularValor(x.ValorNegociado)),
                TotalPago = g.Where(x => x.Comissao.StatusPagamento == StatusPagamento.Pago)
                    .Sum(x => x.Comissao.CalcularValor(x.ValorNegociado))
            })
            .OrderByDescending(r => r.TotalPago + r.TotalPendente)
            .ToList();
    }

    public Task<List<NegocioPorCorretorResponse>> ObterVendasPorCorretorAsync(CancellationToken ct = default) =>
        ObterNegociosPorCorretorAsync(TipoContrato.Venda, ct);

    public Task<List<NegocioPorCorretorResponse>> ObterLocacoesPorCorretorAsync(CancellationToken ct = default) =>
        ObterNegociosPorCorretorAsync(TipoContrato.Locacao, ct);

    /// <summary>
    /// "Vendas/locações por corretor" são derivadas da tabela Comissao — é ela que liga
    /// Contrato a Corretor (o Contrato em si não tem corretor "responsável" único,
    /// conforme o levantamento: "Existe um corretor responsável pelo imóvel? R: não").
    /// </summary>
    private async Task<List<NegocioPorCorretorResponse>> ObterNegociosPorCorretorAsync(TipoContrato tipo, CancellationToken ct)
    {
        var linhas = await _db.Comissoes
            .Join(_db.Contratos.Where(c => c.Tipo == tipo), c => c.ContratoId, ct2 => ct2.Id,
                (c, ct2) => new { c.CorretorId, ct2.Id, ct2.ValorNegociado })
            .Join(_db.Corretores, x => x.CorretorId, cr => cr.Id, (x, cr) => new { x.Id, x.ValorNegociado, Corretor = cr })
            .Distinct()
            .ToListAsync(ct);

        return linhas
            .GroupBy(x => new { x.Corretor.Id, x.Corretor.Nome })
            .Select(g => new NegocioPorCorretorResponse
            {
                CorretorId = g.Key.Id,
                NomeCorretor = g.Key.Nome,
                Quantidade = g.Select(x => x.Id).Distinct().Count(),
                ValorTotal = g.Select(x => new { x.Id, x.ValorNegociado }).Distinct().Sum(x => x.ValorNegociado)
            })
            .OrderByDescending(r => r.ValorTotal)
            .ToList();
    }

    public async Task<FaturamentoResponse> ObterFaturamentoAsync(DateOnly inicio, DateOnly fim, CancellationToken ct = default)
    {
        var inicioDt = inicio.ToDateTime(TimeOnly.MinValue);
        var fimDt = fim.ToDateTime(TimeOnly.MaxValue);

        var totalAlugueis = await _db.Boletos
            .Where(b => b.Status == StatusBoleto.Pago && b.DataPagamento >= inicioDt && b.DataPagamento <= fimDt)
            .SumAsync(b => (decimal?)b.Valor, ct) ?? 0;

        var totalVendas = await _db.ContratosVenda
            .Where(c => c.DataAssinaturaArras != null && c.DataAssinaturaArras >= inicio && c.DataAssinaturaArras <= fim)
            .SumAsync(c => (decimal?)c.ValorNegociado, ct) ?? 0;

        return new FaturamentoResponse
        {
            PeriodoInicio = inicio,
            PeriodoFim = fim,
            TotalAlugueisRecebidos = totalAlugueis,
            TotalVendasConcluidas = totalVendas
        };
    }
}
