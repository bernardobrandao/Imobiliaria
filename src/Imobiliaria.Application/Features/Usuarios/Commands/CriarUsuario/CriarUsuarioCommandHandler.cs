using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Entities;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Usuarios.Commands.CriarUsuario;

public class CriarUsuarioCommandHandler : IRequestHandler<CriarUsuarioCommand, Guid>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CriarUsuarioCommandHandler(
        IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CriarUsuarioCommand request, CancellationToken ct)
    {
        // A senha em texto puro NUNCA chega ao Domain — é hasheada aqui, na fronteira
        // da Application, antes de virar um Usuario.
        var senhaHash = _passwordHasher.Hash(request.Senha);

        var usuario = Usuario.Criar(request.Nome, request.Email, senhaHash, request.PerfilId);

        await _usuarioRepository.AdicionarAsync(usuario, ct);
        await _unitOfWork.SalvarAsync(ct);

        return usuario.Id;
    }
}
