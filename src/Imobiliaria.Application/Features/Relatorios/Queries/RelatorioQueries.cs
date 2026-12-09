using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Relatorios.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Relatorios.Queries;

public class ObterDashboardQuery : IRequest<DashboardResponse> { }
public class ObterImoveisPorStatusQuery : IRequest<List<ImovelPorStatusResponse>> { }
public class ObterComissoesPorCorretorQuery : IRequest<List<ComissaoPorCorretorResponse>> { }
public class ObterVendasPorCorretorQuery : IRequest<List<NegocioPorCorretorResponse>> { }
public class ObterLocacoesPorCorretorQuery : IRequest<List<NegocioPorCorretorResponse>> { }

public class ObterRepassesQuery : IRequest<List<RepasseRelatorioResponse>>
{
    public DateOnly? De { get; set; }
    public DateOnly? Ate { get; set; }
}

public class ObterFaturamentoQuery : IRequest<FaturamentoResponse>
{
    public DateOnly Inicio { get; set; }
    public DateOnly Fim { get; set; }
}

public class ObterDashboardQueryHandler : IRequestHandler<ObterDashboardQuery, DashboardResponse>
{
    private readonly IRelatorioQueryService _service;
    public ObterDashboardQueryHandler(IRelatorioQueryService service) => _service = service;
    public Task<DashboardResponse> Handle(ObterDashboardQuery request, CancellationToken ct) =>
        _service.ObterDashboardAsync(ct);
}

public class ObterImoveisPorStatusQueryHandler : IRequestHandler<ObterImoveisPorStatusQuery, List<ImovelPorStatusResponse>>
{
    private readonly IRelatorioQueryService _service;
    public ObterImoveisPorStatusQueryHandler(IRelatorioQueryService service) => _service = service;
    public Task<List<ImovelPorStatusResponse>> Handle(ObterImoveisPorStatusQuery request, CancellationToken ct) =>
        _service.ObterImoveisPorStatusAsync(ct);
}

public class ObterRepassesQueryHandler : IRequestHandler<ObterRepassesQuery, List<RepasseRelatorioResponse>>
{
    private readonly IRelatorioQueryService _service;
    public ObterRepassesQueryHandler(IRelatorioQueryService service) => _service = service;
    public Task<List<RepasseRelatorioResponse>> Handle(ObterRepassesQuery request, CancellationToken ct) =>
        _service.ObterRepassesAsync(request.De, request.Ate, ct);
}

public class ObterComissoesPorCorretorQueryHandler : IRequestHandler<ObterComissoesPorCorretorQuery, List<ComissaoPorCorretorResponse>>
{
    private readonly IRelatorioQueryService _service;
    public ObterComissoesPorCorretorQueryHandler(IRelatorioQueryService service) => _service = service;
    public Task<List<ComissaoPorCorretorResponse>> Handle(ObterComissoesPorCorretorQuery request, CancellationToken ct) =>
        _service.ObterComissoesPorCorretorAsync(ct);
}

public class ObterVendasPorCorretorQueryHandler : IRequestHandler<ObterVendasPorCorretorQuery, List<NegocioPorCorretorResponse>>
{
    private readonly IRelatorioQueryService _service;
    public ObterVendasPorCorretorQueryHandler(IRelatorioQueryService service) => _service = service;
    public Task<List<NegocioPorCorretorResponse>> Handle(ObterVendasPorCorretorQuery request, CancellationToken ct) =>
        _service.ObterVendasPorCorretorAsync(ct);
}

public class ObterLocacoesPorCorretorQueryHandler : IRequestHandler<ObterLocacoesPorCorretorQuery, List<NegocioPorCorretorResponse>>
{
    private readonly IRelatorioQueryService _service;
    public ObterLocacoesPorCorretorQueryHandler(IRelatorioQueryService service) => _service = service;
    public Task<List<NegocioPorCorretorResponse>> Handle(ObterLocacoesPorCorretorQuery request, CancellationToken ct) =>
        _service.ObterLocacoesPorCorretorAsync(ct);
}

public class ObterFaturamentoQueryHandler : IRequestHandler<ObterFaturamentoQuery, FaturamentoResponse>
{
    private readonly IRelatorioQueryService _service;
    public ObterFaturamentoQueryHandler(IRelatorioQueryService service) => _service = service;
    public Task<FaturamentoResponse> Handle(ObterFaturamentoQuery request, CancellationToken ct) =>
        _service.ObterFaturamentoAsync(request.Inicio, request.Fim, ct);
}
