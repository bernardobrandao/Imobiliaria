using Imobiliaria.Application.Features.Imoveis.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Imoveis.Queries.ObterImovelPorId;

public class ObterImovelPorIdQuery : IRequest<ImovelDetalhesResponse?>
{
    public Guid Id { get; set; }
}

public class ImovelDetalhesResponse : ImovelResponse
{
    public string? Composicao { get; set; }
    public string? Matricula { get; set; }
    public int? Quartos { get; set; }
    public int? Suites { get; set; }
    public int? Banheiros { get; set; }
    public int? Vagas { get; set; }
    public bool Mobiliado { get; set; }
    public bool Piscina { get; set; }
    public List<string> Fotos { get; set; } = new();
    public List<Guid> ProprietarioIds { get; set; } = new();
}
