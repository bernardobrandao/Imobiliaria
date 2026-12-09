namespace Imobiliaria.Domain.Enums;

public enum TipoNotificacao
{
    ContratoVencendo,
    AluguelAtrasado,
    ReajusteAluguel,
    VisitaAgendada
}

public enum CanalNotificacao
{
    Email,
    WhatsApp
}

public enum StatusNotificacao
{
    Pendente,
    Enviada,
    Falhou
}

public enum TipoEntidadeDocumento
{
    Imovel,
    Cliente
}
