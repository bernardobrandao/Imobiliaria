using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class ContratoVenda : Contrato
{
    public FormaPagamentoVenda FormaPagamento { get; private set; }
    public DateOnly? DataAssinaturaArras { get; private set; }
    public EtapaVenda EtapaAtual { get; private set; } = EtapaVenda.Documentacao;

    protected ContratoVenda() { } // EF Core

    private ContratoVenda(Guid imovelId, Guid clienteId, decimal valorNegociado, DateOnly dataInicio,
        FormaPagamentoVenda formaPagamento)
        : base(imovelId, clienteId, TipoContrato.Venda, valorNegociado, dataInicio)
    {
        FormaPagamento = formaPagamento;
    }

    public static ContratoVenda Criar(Guid imovelId, Guid clienteId, decimal valorNegociado,
        DateOnly dataInicio, FormaPagamentoVenda formaPagamento) =>
        new(imovelId, clienteId, valorNegociado, dataInicio, formaPagamento);


    /// Segue o fluxo relatado no levantamento: documentação -> banco (se financiamento) ->
    /// certidões -> ITBI -> cartório. A venda só é considerada concluída na assinatura do ARRAS.
    
    public void AvancarEtapa(EtapaVenda proximaEtapa)
    {
        if (proximaEtapa <= EtapaAtual)
            throw new DomainException("Não é possível retroceder ou repetir uma etapa da venda.");

        EtapaAtual = proximaEtapa;
        MarcarComoAtualizado();
    }

    /// A venda é considerada concluída quando o documento ARRAS é assinado.
    public void RegistrarAssinaturaArras(DateOnly data)
    {
        DataAssinaturaArras = data;
        EtapaAtual = EtapaVenda.Concluida;
        MudarStatus(StatusContrato.Encerrado);
        MarcarComoAtualizado();
    }
}
