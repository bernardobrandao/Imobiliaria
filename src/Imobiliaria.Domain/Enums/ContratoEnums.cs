namespace Imobiliaria.Domain.Enums;

public enum TipoContrato
{
    Venda,
    Locacao
}

public enum StatusContrato
{
    Ativo,
    Encerrado,
    Rescindido
}

public enum FormaPagamentoVenda
{
    Financiamento,
    AVista
}

public enum EtapaVenda
{
    Documentacao,
    Banco,
    Certidoes,
    Itbi,
    Cartorio,
    Concluida
}

public enum TipoGarantiaLocacao
{
    Fiador,
    Caucao,
    SeguroFianca,
    TituloDeCapitalizacao,
    Outra
}

public enum IndiceReajuste
{
    Igpm,
    Ipca
}

public enum TipoRenovacaoContrato
{
    Automatica,
    Aditivo
}
