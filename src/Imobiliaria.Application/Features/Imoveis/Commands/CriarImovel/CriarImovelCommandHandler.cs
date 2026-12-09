using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Imoveis.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using Imobiliaria.Domain.ValueObjects;
using MediatR;

namespace Imobiliaria.Application.Features.Imoveis.Commands.CriarImovel;

public class CriarImovelCommandHandler : IRequestHandler<CriarImovelCommand, ImovelResponse>
{
    private readonly IImovelRepository _imovelRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarImovelCommandHandler(IImovelRepository imovelRepository, IUnitOfWork unitOfWork)
    {
        _imovelRepository = imovelRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ImovelResponse> Handle(CriarImovelCommand request, CancellationToken ct)
    {
        // Tipo/Finalidade já foram validados no CriarImovelCommandValidator — Parse aqui é seguro.
        var tipo = Enum.Parse<TipoImovel>(request.Tipo);
        var finalidade = Enum.Parse<FinalidadeImovel>(request.Finalidade);

        var endereco = Endereco.Criar(
            request.Logradouro, request.Numero, request.Complemento,
            request.Bairro, request.Cidade, request.Uf, request.Cep);

        var imovel = Imovel.Criar(tipo, finalidade, endereco, request.Metragem);

        imovel.DefinirValores(request.ValorVenda, request.ValorAluguel, request.ValorCondominio, request.ValorIptu);

        imovel.DefinirCaracteristicas(
            request.Quartos, request.Suites, request.Banheiros, request.Vagas, request.Andar,
            request.Mobiliado, request.Piscina, request.Elevador, request.Varanda);

        imovel.DefinirComposicaoEMatricula(request.Composicao, request.Matricula);

        foreach (var proprietarioId in request.ProprietarioIds)
            imovel.VincularProprietario(proprietarioId);

        await _imovelRepository.AdicionarAsync(imovel, ct);
        await _unitOfWork.SalvarAsync(ct);

        return new ImovelResponse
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
        };
    }
}
