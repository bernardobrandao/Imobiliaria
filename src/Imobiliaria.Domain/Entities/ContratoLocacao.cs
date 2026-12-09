using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class ContratoLocacao : Contrato
{
    public TipoGarantiaLocacao TipoGarantia { get; private set; }
    public int DiaVencimento { get; private set; }
    public IndiceReajuste IndiceReajuste { get; private set; }
    public DateOnly? DataProximoReajuste { get; private set; }
    public TipoRenovacaoContrato? RenovacaoTipo { get; private set; }
    public DateOnly? DataRescisao { get; private set; }
    public string? MotivoRescisao { get; private set; }

    protected ContratoLocacao() { } // EF Core

    private ContratoLocacao(Guid imovelId, Guid clienteId, decimal valorNegociado, DateOnly dataInicio,
        TipoGarantiaLocacao tipoGarantia, int diaVencimento, IndiceReajuste indiceReajuste)
        : base(imovelId, clienteId, TipoContrato.Locacao, valorNegociado, dataInicio)
    {
        if (diaVencimento is < 1 or > 31)
            throw new DomainException("Dia de vencimento deve estar entre 1 e 31.");

        TipoGarantia = tipoGarantia;
        DiaVencimento = diaVencimento;
        IndiceReajuste = indiceReajuste;
        DataProximoReajuste = dataInicio.AddYears(1); // reajuste ocorre a cada 12 meses
    }

    public static ContratoLocacao Criar(Guid imovelId, Guid clienteId, decimal valorNegociado, DateOnly dataInicio,
        TipoGarantiaLocacao tipoGarantia, int diaVencimento, IndiceReajuste indiceReajuste) =>
        new(imovelId, clienteId, valorNegociado, dataInicio, tipoGarantia, diaVencimento, indiceReajuste);

    /// <summary>Aplica o reajuste anual e agenda o próximo para 12 meses à frente.</summary>
    public void AplicarReajuste(decimal novoValorAluguel)
    {
        if (novoValorAluguel <= 0)
            throw new DomainException("Valor de aluguel reajustado deve ser maior que zero.");

        DataProximoReajuste = DataProximoReajuste?.AddYears(1) ?? DateOnly.FromDateTime(DateTime.UtcNow).AddYears(1);
        MarcarComoAtualizado();
    }

    public void DefinirRenovacao(TipoRenovacaoContrato tipo) => RenovacaoTipo = tipo;

    /// <summary>
    /// Fluxo relatado no levantamento: cliente formaliza por e-mail, combina-se a saída
    /// e é gerado um documento de rescisão.
    /// </summary>
    public void Rescindir(DateOnly dataRescisao, string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new DomainException("Motivo da rescisão é obrigatório.");

        DataRescisao = dataRescisao;
        MotivoRescisao = motivo;
        MudarStatus(StatusContrato.Rescindido);
        MarcarComoAtualizado();
    }
}
