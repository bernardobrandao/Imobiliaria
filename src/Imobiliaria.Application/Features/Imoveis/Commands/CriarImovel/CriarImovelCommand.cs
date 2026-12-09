using Imobiliaria.Application.Features.Imoveis.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Imoveis.Commands.CriarImovel;

/// <summary>
/// Representa o caso de uso "cadastro de imóvel" descrito no levantamento:
/// tira fotos, registra dados básicos e (opcionalmente) já vincula proprietário(s).
/// Os campos aqui são os que o formulário de cadastro vai enviar; enums chegam como string
/// pra não acoplar o contrato da API aos valores numéricos do enum em C#.
/// </summary>
public class CriarImovelCommand : IRequest<ImovelResponse>
{
    public string Tipo { get; set; } = null!;           // Casa, Apartamento, SalaComercial, Loja, Terreno, Galpao, Outro
    public string Finalidade { get; set; } = null!;      // Venda, Aluguel, Ambos
    public decimal? Metragem { get; set; }

    // Endereço
    public string Logradouro { get; set; } = null!;
    public string Numero { get; set; } = null!;
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = null!;
    public string Cidade { get; set; } = null!;
    public string Uf { get; set; } = null!;
    public string Cep { get; set; } = null!;

    // Valores
    public decimal? ValorVenda { get; set; }
    public decimal? ValorAluguel { get; set; }
    public decimal? ValorCondominio { get; set; }
    public decimal? ValorIptu { get; set; }

    // Características
    public int? Quartos { get; set; }
    public int? Suites { get; set; }
    public int? Banheiros { get; set; }
    public int? Vagas { get; set; }
    public int? Andar { get; set; }
    public bool Mobiliado { get; set; }
    public bool Piscina { get; set; }
    public bool Elevador { get; set; }
    public bool Varanda { get; set; }

    public string? Composicao { get; set; }
    public string? Matricula { get; set; }

    public List<Guid> ProprietarioIds { get; set; } = new();
}
