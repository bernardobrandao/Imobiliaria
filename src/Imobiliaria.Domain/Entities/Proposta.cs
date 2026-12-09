using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class Proposta : Entity
{
    public Guid ImovelId { get; private set; }
    public Guid ClienteId { get; private set; }
    public Guid? CorretorId { get; private set; }
    public decimal Valor { get; private set; }
    public StatusProposta Status { get; private set; } = StatusProposta.Enviada;
    public DateTime DataProposta { get; private set; } = DateTime.UtcNow;

    protected Proposta() { } // EF Core

    private Proposta(Guid imovelId, Guid clienteId, Guid? corretorId, decimal valor)
    {
        if (valor <= 0)
            throw new DomainException("Valor da proposta deve ser maior que zero.");

        ImovelId = imovelId;
        ClienteId = clienteId;
        CorretorId = corretorId;
        Valor = valor;
    }

    public static Proposta Criar(Guid imovelId, Guid clienteId, decimal valor, Guid? corretorId = null) =>
        new(imovelId, clienteId, corretorId, valor);

    public void Aceitar()
    {
        if (Status != StatusProposta.Enviada)
            throw new DomainException("Apenas propostas enviadas podem ser aceitas.");

        Status = StatusProposta.Aceita;
    }

    public void Recusar()
    {
        if (Status != StatusProposta.Enviada)
            throw new DomainException("Apenas propostas enviadas podem ser recusadas.");

        Status = StatusProposta.Recusada;
    }
}
