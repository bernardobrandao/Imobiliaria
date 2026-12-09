using Imobiliaria.Application.Features.Clientes.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Clientes.Queries.ListarClientes;

public class ListarClientesQueryHandler : IRequestHandler<ListarClientesQuery, List<ClienteResponse>>
{
    private readonly IClienteRepository _clienteRepository;

    public ListarClientesQueryHandler(IClienteRepository clienteRepository) => _clienteRepository = clienteRepository;

    public async Task<List<ClienteResponse>> Handle(ListarClientesQuery request, CancellationToken ct)
    {
        var clientes = await _clienteRepository.ListarAsync(ct);

        return clientes.Select(c => new ClienteResponse
        {
            Id = c.Id,
            Nome = c.Nome,
            Cpf = c.Cpf.Formatado,
            Email = c.Email,
            Telefone = c.Telefone,
            CriadoEm = c.CriadoEm
        }).ToList();
    }
}
