using Imobiliaria.Application.Features.Clientes.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Clientes.Queries.ObterClientePorId;

public class ObterClientePorIdQuery : IRequest<ClienteResponse?>
{
    public Guid Id { get; set; }
}

public class ObterClientePorIdQueryHandler : IRequestHandler<ObterClientePorIdQuery, ClienteResponse?>
{
    private readonly IClienteRepository _clienteRepository;

    public ObterClientePorIdQueryHandler(IClienteRepository clienteRepository) => _clienteRepository = clienteRepository;

    public async Task<ClienteResponse?> Handle(ObterClientePorIdQuery request, CancellationToken ct)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(request.Id, ct);
        if (cliente is null) return null;

        return new ClienteResponse
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Cpf = cliente.Cpf.Formatado,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            CriadoEm = cliente.CriadoEm
        };
    }
}
