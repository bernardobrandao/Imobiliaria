using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

/// <summary>
/// Classe base abstrata para contratos. Mapeada como TPT no EF Core:
/// a tabela Contrato guarda os campos comuns, e ContratoVenda/ContratoLocacao
/// guardam os campos específicos de cada tipo de negócio.
/// </summary>
public abstract class Contrato : AuditableEntity
{
    public Guid ImovelId { get; private set; }
    public Guid ClienteId { get; private set; }
    public TipoContrato Tipo { get; private set; }
    public decimal ValorNegociado { get; private set; }
    public DateOnly DataInicio { get; private set; }
    public DateOnly? DataFim { get; private set; }
    public StatusContrato Status { get; private set; } = StatusContrato.Ativo;
    public string? CaminhoContratoPdf { get; private set; }

    protected Contrato() { } // EF Core

    protected Contrato(Guid imovelId, Guid clienteId, TipoContrato tipo, decimal valorNegociado, DateOnly dataInicio)
    {
        if (valorNegociado <= 0)
            throw new DomainException("Valor negociado deve ser maior que zero.");

        ImovelId = imovelId;
        ClienteId = clienteId;
        Tipo = tipo;
        ValorNegociado = valorNegociado;
        DataInicio = dataInicio;
    }

    public void AnexarPdf(string caminho)
    {
        CaminhoContratoPdf = caminho;
        MarcarComoAtualizado();
    }

    public void Encerrar(DateOnly dataFim)
    {
        if (Status != StatusContrato.Ativo)
            throw new DomainException("Apenas contratos ativos podem ser encerrados.");

        DataFim = dataFim;
        Status = StatusContrato.Encerrado;
        MarcarComoAtualizado();
    }

    protected void MudarStatus(StatusContrato status) => Status = status;
}
