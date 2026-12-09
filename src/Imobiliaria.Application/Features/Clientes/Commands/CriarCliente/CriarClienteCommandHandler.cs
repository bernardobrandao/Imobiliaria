using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Clientes.Common;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Clientes.Commands.CriarCliente;

public class CriarClienteCommandHandler : IRequestHandler<CriarClienteCommand, ClienteResponse>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarClienteCommandHandler(IClienteRepository clienteRepository, IUnitOfWork unitOfWork)
    {
        _clienteRepository = clienteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ClienteResponse> Handle(CriarClienteCommand request, CancellationToken ct)
    {
        var cliente = Cliente.Criar(request.Nome, request.Cpf, request.Email, request.Telefone, request.EstadoCivil);

        if (!string.IsNullOrWhiteSpace(request.FinalidadeBusca))
        {
            cliente.DefinirPreferencia(
                Enum.Parse<FinalidadeBusca>(request.FinalidadeBusca),
                request.FaixaPrecoMin,
                request.FaixaPrecoMax,
                request.QuartosDesejados,
                request.Bairros,
                request.CaracteristicasDesejadas);
        }

        await _clienteRepository.AdicionarAsync(cliente, ct);
        await _unitOfWork.SalvarAsync(ct);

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
