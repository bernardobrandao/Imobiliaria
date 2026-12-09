using System.Text;
using Imobiliaria.Application.Features.Financeiro.Boletos.Queries.ListarBoletosAtrasados;
using Imobiliaria.Application.Features.Relatorios.Common;
using Imobiliaria.Application.Features.Relatorios.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Imobiliaria.API.Controllers;

[ApiController]
[Route("api/relatorios")]
[Authorize(Policy = "Atendimento")]
public class RelatoriosController : ControllerBase
{
    private readonly IMediator _mediator;

    public RelatoriosController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Resumo do dashboard: visitas de hoje, propostas em andamento, contratos vencendo,
    /// aluguéis atrasados, valor a receber, novos clientes e imóveis cadastrados — os
    /// mesmos números pedidos no levantamento pra tela inicial do sistema.
    /// </summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DashboardResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse>> Dashboard(CancellationToken ct)
    {
        var dashboard = await _mediator.Send(new ObterDashboardQuery(), ct);
        return Ok(dashboard);
    }

    /// <summary>Quantidade de imóveis por status (Disponível, Em negociação, Vendido, Alugado).</summary>
    [HttpGet("imoveis-por-status")]
    [ProducesResponseType(typeof(List<ImovelPorStatusResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ImovelPorStatusResponse>>> ImoveisPorStatus(CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ObterImoveisPorStatusQuery(), ct);
        return Ok(relatorio);
    }

    /// <summary>Relatório de inadimplência (boletos em atraso).</summary>
    [HttpGet("inadimplencia")]
    [Authorize(Policy = "Financeiro")]
    [ProducesResponseType(typeof(List<BoletoAtrasadoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BoletoAtrasadoResponse>>> Inadimplencia(CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ListarBoletosAtrasadosQuery(), ct);
        return Ok(relatorio);
    }

    /// <summary>Relatório de inadimplência em CSV (abre direto no Excel).</summary>
    [HttpGet("inadimplencia/exportar")]
    [Authorize(Policy = "Financeiro")]
    public async Task<IActionResult> ExportarInadimplencia(CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ListarBoletosAtrasadosQuery(), ct);

        var csv = new StringBuilder();
        csv.AppendLine("ContratoLocacaoId;Competencia;Valor;DataVencimento;DiasEmAtraso");
        foreach (var item in relatorio)
            csv.AppendLine($"{item.ContratoLocacaoId};{item.Competencia};{item.Valor:F2};{item.DataVencimento:yyyy-MM-dd};{item.DiasEmAtraso}");

        return ArquivoCsv(csv.ToString(), "inadimplencia.csv");
    }

    /// <summary>Repasses aos proprietários, com filtro opcional de período (por vencimento do boleto).</summary>
    [HttpGet("repasses")]
    [Authorize(Policy = "Financeiro")]
    [ProducesResponseType(typeof(List<RepasseRelatorioResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RepasseRelatorioResponse>>> Repasses(
        [FromQuery] DateOnly? de, [FromQuery] DateOnly? ate, CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ObterRepassesQuery { De = de, Ate = ate }, ct);
        return Ok(relatorio);
    }

    /// <summary>Comissões acumuladas por corretor (pendente vs. pago).</summary>
    [HttpGet("comissoes-por-corretor")]
    [Authorize(Policy = "Financeiro")]
    [ProducesResponseType(typeof(List<ComissaoPorCorretorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ComissaoPorCorretorResponse>>> ComissoesPorCorretor(CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ObterComissoesPorCorretorQuery(), ct);
        return Ok(relatorio);
    }

    /// <summary>Vendas concluídas por corretor.</summary>
    [HttpGet("vendas-por-corretor")]
    [ProducesResponseType(typeof(List<NegocioPorCorretorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<NegocioPorCorretorResponse>>> VendasPorCorretor(CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ObterVendasPorCorretorQuery(), ct);
        return Ok(relatorio);
    }

    /// <summary>Locações fechadas por corretor.</summary>
    [HttpGet("locacoes-por-corretor")]
    [ProducesResponseType(typeof(List<NegocioPorCorretorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<NegocioPorCorretorResponse>>> LocacoesPorCorretor(CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ObterLocacoesPorCorretorQuery(), ct);
        return Ok(relatorio);
    }

    /// <summary>Faturamento (aluguéis recebidos + vendas concluídas) num período.</summary>
    [HttpGet("faturamento")]
    [Authorize(Policy = "Financeiro")]
    [ProducesResponseType(typeof(FaturamentoResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<FaturamentoResponse>> Faturamento(
        [FromQuery] DateOnly inicio, [FromQuery] DateOnly fim, CancellationToken ct)
    {
        var relatorio = await _mediator.Send(new ObterFaturamentoQuery { Inicio = inicio, Fim = fim }, ct);
        return Ok(relatorio);
    }

    /// <summary>Faturamento em CSV (abre direto no Excel).</summary>
    [HttpGet("faturamento/exportar")]
    [Authorize(Policy = "Financeiro")]
    public async Task<IActionResult> ExportarFaturamento(
        [FromQuery] DateOnly inicio, [FromQuery] DateOnly fim, CancellationToken ct)
    {
        var r = await _mediator.Send(new ObterFaturamentoQuery { Inicio = inicio, Fim = fim }, ct);

        var csv = new StringBuilder();
        csv.AppendLine("PeriodoInicio;PeriodoFim;TotalAlugueisRecebidos;TotalVendasConcluidas;TotalGeral");
        csv.AppendLine($"{r.PeriodoInicio:yyyy-MM-dd};{r.PeriodoFim:yyyy-MM-dd};{r.TotalAlugueisRecebidos:F2};{r.TotalVendasConcluidas:F2};{r.TotalGeral:F2}");

        return ArquivoCsv(csv.ToString(), $"faturamento_{inicio:yyyyMMdd}_{fim:yyyyMMdd}.csv");
    }

    // UTF-8 com BOM: sem isso o Excel abre acentuação quebrada em arquivos CSV.
    private FileContentResult ArquivoCsv(string conteudo, string nomeArquivo)
    {
        var bytes = new UTF8Encoding(true).GetBytes(conteudo);
        return File(bytes, "text/csv", nomeArquivo);
    }
}
