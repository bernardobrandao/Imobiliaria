using Imobiliaria.Application.Features.Relatorios.Common;

namespace Imobiliaria.Application.Common.Interfaces;

/// <summary>
/// Serviço de leitura agregada — diferente dos repositórios (que giram em torno de UM
/// agregado por vez), aqui a implementação consulta várias tabelas ao mesmo tempo pra
/// montar números consolidados. É leitura pura, então não passa pelo Domain.
/// </summary>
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
