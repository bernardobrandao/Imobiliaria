using Imobiliaria.Application.Features.Clientes.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Clientes.Queries.ListarClientes;

public class ListarClientesQuery : IRequest<List<ClienteResponse>> { }
