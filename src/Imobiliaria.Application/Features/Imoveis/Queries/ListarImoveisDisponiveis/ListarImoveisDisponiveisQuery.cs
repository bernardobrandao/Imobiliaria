using Imobiliaria.Application.Features.Imoveis.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Imoveis.Queries.ListarImoveisDisponiveis;

public class ListarImoveisDisponiveisQuery : IRequest<List<ImovelResponse>> { }

public class ListarImoveisDisponiveisQueryHandler
    : IRequestHandler<ListarImoveisDisponiveisQuery, List<ImovelResponse>>
{
    private readonly IImovelRepository _imovelRepository;

    public ListarImoveisDisponiveisQueryHandler(IImovelRepository imovelRepository) =>
        _imovelRepository = imovelRepository;

    public async Task<List<ImovelResponse>> Handle(ListarImoveisDisponiveisQuery request, CancellationToken ct)
    {
        var imoveis = await _imovelRepository.ListarDisponiveisAsync(ct);

        return imoveis.Select(imovel => new ImovelResponse
        {
            Id = imovel.Id,
            Tipo = imovel.Tipo.ToString(),
            Finalidade = imovel.Finalidade.ToString(),
            Status = imovel.Status.ToString(),
            Metragem = imovel.Metragem,
            ValorVenda = imovel.ValorVenda,
            ValorAluguel = imovel.ValorAluguel,
            EnderecoResumido = $"{imovel.Endereco.Bairro}, {imovel.Endereco.Cidade}/{imovel.Endereco.Uf}",
            CriadoEm = imovel.CriadoEm
        }).ToList();
    }
}
