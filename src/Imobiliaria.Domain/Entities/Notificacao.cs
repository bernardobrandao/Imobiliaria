using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class Notificacao : Entity
{
    public TipoNotificacao Tipo { get; private set; }
    public CanalNotificacao Canal { get; private set; }
    public string DestinatarioTipo { get; private set; } = "Locatario";
    public Guid ReferenciaId { get; private set; } // id do contrato/boleto relacionado
    public DateTime? DataEnvio { get; private set; }
    public StatusNotificacao Status { get; private set; } = StatusNotificacao.Pendente;

    protected Notificacao() { } // EF Core

    private Notificacao(TipoNotificacao tipo, CanalNotificacao canal, Guid referenciaId)
    {
        Tipo = tipo;
        Canal = canal;
        ReferenciaId = referenciaId;
    }

    public static Notificacao Criar(TipoNotificacao tipo, CanalNotificacao canal, Guid referenciaId) =>
        new(tipo, canal, referenciaId);

    public void MarcarComoEnviada()
    {
        Status = StatusNotificacao.Enviada;
        DataEnvio = DateTime.UtcNow;
    }

    public void MarcarComoFalha() => Status = StatusNotificacao.Falhou;
}
