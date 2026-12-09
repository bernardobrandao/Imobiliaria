namespace Imobiliaria.Domain.Enums;

public enum StatusPagamento
{
    Pendente,
    Pago
}

public enum StatusBoleto
{
    Pendente,
    Pago,
    Atrasado
}

public enum FormaPagamentoRepasse
{
    Pix,
    Ted
}

public enum StatusRepasse
{
    Pendente,
    Realizado
}

public enum CategoriaContaPagar
{
    Iptu,
    Condominio,
    TaxaDeIncendio
}
