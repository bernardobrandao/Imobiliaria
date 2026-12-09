using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Imoveis.Queries.ObterImovelPorId;

public class ObterImovelPorIdQueryHandler : IRequestHandler<ObterImovelPorIdQuery, ImovelDetalhesResponse?>
{
    private readonly IImovelRepository _imovelRepository;

    public ObterImovelPorIdQueryHandler(IImovelRepository imovelRepository) => _imovelRepository = imovelRepository;

    public async Task<ImovelDetalhesResponse?> Handle(ObterImovelPorIdQuery request, CancellationToken ct)
    {
        var imovel = await _imovelRepository.ObterPorIdAsync(request.Id, ct);
        if (imovel is null) return null;

        return new ImovelDetalhesResponse
        {
            Id = imovel.Id,
            Tipo = imovel.Tipo.ToString(),
            Finalidade = imovel.Finalidade.ToString(),
            Status = imovel.Status.ToString(),
            Metragem = imovel.Metragem,
            ValorVenda = imovel.ValorVenda,
            ValorAluguel = imovel.ValorAluguel,
            EnderecoResumido = $"{imovel.Endereco.Bairro}, {imovel.Endereco.Cidade}/{imovel.Endereco.Uf}",
            CriadoEm = imovel.CriadoEm,
            Composicao = imovel.Composicao,
            Matricula = imovel.Matricula,
            Quartos = imovel.Quartos,
            Suites = imovel.Suites,
            Banheiros = imovel.Banheiros,
            Vagas = imovel.Vagas,
            Mobiliado = imovel.Mobiliado,
            Piscina = imovel.Piscina,
            Fotos = imovel.Fotos.OrderBy(f => f.Ordem).Select(f => f.Url).ToList(),
            ProprietarioIds = imovel.ProprietarioIds.ToList()
        };
    }
}
