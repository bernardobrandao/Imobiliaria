using Imobiliaria.Application.Features.Relatorios.Common;

namespace Imobiliaria.Application.Common.Interfaces;

public interface IRelatorioQueryService
{
    Task<DashboardResponse> ObterDashboardAsync(CancellationToken ct = default);
    Task<List<ImovelPorStatusResponse>> ObterImoveisPorStatusAsync(CancellationToken ct = default);
    Task<List<RepasseRelatorioResponse>> ObterRepassesAsync(DateOnly? de, DateOnly? ate, CancellationToken ct = default);
    Task<List<ComissaoPorCorretorResponse>> ObterComissoesPorCorretorAsync(CancellationToken ct = default);
    Task<List<NegocioPorCorretorResponse>> ObterVendasPorCorretorAsync(CancellationToken ct = default);
    Task<List<NegocioPorCorretorResponse>> ObterLocacoesPorCorretorAsync(CancellationToken ct = default);
    Task<FaturamentoResponse> ObterFaturamentoAsync(DateOnly inicio, DateOnly fim, CancellationToken ct = default);
}
