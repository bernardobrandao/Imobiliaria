namespace Imobiliaria.Application.Features.Imoveis.Common;

public class ImovelResponse
{
    public Guid Id { get; set; }
    public string Tipo { get; set; } = null!;
    public string Finalidade { get; set; } = null!;
    public string Status { get; set; } = null!;
    public decimal? Metragem { get; set; }
    public decimal? ValorVenda { get; set; }
    public decimal? ValorAluguel { get; set; }
    public string EnderecoResumido { get; set; } = null!;
    public DateTime CriadoEm { get; set; }
}
