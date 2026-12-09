using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Contratos.Locacao.Common;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Contratos.Locacao.Commands.CriarContratoLocacao;

public class CriarContratoLocacaoCommandHandler
    : IRequestHandler<CriarContratoLocacaoCommand, ContratoLocacaoResponse>
{
    private readonly IImovelRepository _imovelRepository;
    private readonly IContratoLocacaoRepository _contratoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarContratoLocacaoCommandHandler(
        IImovelRepository imovelRepository,
        IContratoLocacaoRepository contratoRepository,
        IUnitOfWork unitOfWork)
    {
        _imovelRepository = imovelRepository;
        _contratoRepository = contratoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ContratoLocacaoResponse> Handle(CriarContratoLocacaoCommand request, CancellationToken ct)
    {
        // Existência/disponibilidade do imóvel já foi checada no Validator, mas o handler
        // busca de novo porque precisa da instância pra poder alterar o status dela.
        var imovel = await _imovelRepository.ObterPorIdAsync(request.ImovelId, ct)
            ?? throw new DomainException("Imóvel não encontrado.");

        var contrato = ContratoLocacao.Criar(
            request.ImovelId,
            request.ClienteId,
            request.ValorNegociado,
            request.DataInicio,
            Enum.Parse<TipoGarantiaLocacao>(request.TipoGarantia),
            request.DiaVencimento,
            Enum.Parse<IndiceReajuste>(request.IndiceReajuste));

        await _contratoRepository.AdicionarAsync(contrato, ct);

        // Imovel.AlterarStatus só permite Disponivel -> EmNegociacao -> Alugado (não pula direto).
        // Assinar o contrato de locação é o evento que fecha esse fluxo de uma vez.
        if (imovel.Status == StatusImovel.Disponivel)
            imovel.AlterarStatus(StatusImovel.EmNegociacao);

        imovel.AlterarStatus(StatusImovel.Alugado);
        await _imovelRepository.AtualizarAsync(imovel, ct);

        await _unitOfWork.SalvarAsync(ct);

        return new ContratoLocacaoResponse
        {
            Id = contrato.Id,
            ImovelId = contrato.ImovelId,
            ClienteId = contrato.ClienteId,
            ValorNegociado = contrato.ValorNegociado,
            DataInicio = contrato.DataInicio,
            TipoGarantia = contrato.TipoGarantia.ToString(),
            DiaVencimento = contrato.DiaVencimento,
            IndiceReajuste = contrato.IndiceReajuste.ToString(),
            DataProximoReajuste = contrato.DataProximoReajuste,
            Status = contrato.Status.ToString()
        };
    }
}
