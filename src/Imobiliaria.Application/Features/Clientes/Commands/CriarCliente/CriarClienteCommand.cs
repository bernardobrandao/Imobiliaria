using Imobiliaria.Application.Features.Clientes.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Clientes.Commands.CriarCliente;

public class CriarClienteCommand : IRequest<ClienteResponse>
{
    public string Nome { get; set; } = null!;
    public string Cpf { get; set; } = null!;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? EstadoCivil { get; set; }

    // Preferência de busca — captada já no primeiro contato via WhatsApp, segundo o levantamento de requisitos
    public string? FinalidadeBusca { get; set; }   // Comprar, Alugar, Ambos
    public decimal? FaixaPrecoMin { get; set; }
    public decimal? FaixaPrecoMax { get; set; }
    public int? QuartosDesejados { get; set; }
    public string? Bairros { get; set; }
    public string? CaracteristicasDesejadas { get; set; }
}
