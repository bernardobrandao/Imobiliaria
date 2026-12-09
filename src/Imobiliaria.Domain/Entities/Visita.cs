using Imobiliaria.Domain.Common;

namespace Imobiliaria.Domain.Entities;

public class Visita : Entity
{
    public Guid ImovelId { get; private set; }
    public Guid ClienteId { get; private set; }
    public Guid? CorretorId { get; private set; }
    public DateTime DataHora { get; private set; }
    public string? Feedback { get; private set; }
    public bool? GostouDoImovel { get; private set; }

    protected Visita() { } // EF Core

    private Visita(Guid imovelId, Guid clienteId, Guid? corretorId, DateTime dataHora)
    {
        if (dataHora < DateTime.UtcNow.AddHours(-1))
            throw new DomainException("Não é possível agendar uma visita no passado.");

        ImovelId = imovelId;
        ClienteId = clienteId;
        CorretorId = corretorId;
        DataHora = dataHora;
    }

    public static Visita Agendar(Guid imovelId, Guid clienteId, DateTime dataHora, Guid? corretorId = null) =>
        new(imovelId, clienteId, corretorId, dataHora);

    public void RegistrarFeedback(string feedback, bool gostouDoImovel)
    {
        Feedback = feedback;
        GostouDoImovel = gostouDoImovel;
    }

    public void Reagendar(DateTime novaDataHora)
    {
        if (novaDataHora < DateTime.UtcNow)
            throw new DomainException("Não é possível reagendar para uma data passada.");

        DataHora = novaDataHora;
    }
}
