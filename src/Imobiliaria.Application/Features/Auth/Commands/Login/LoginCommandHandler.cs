using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Application.Features.Auth.Common;
using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Interfaces;
using MediatR;

namespace Imobiliaria.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPerfilRepository _perfilRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(
        IUsuarioRepository usuarioRepository,
        IPerfilRepository perfilRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _perfilRepository = perfilRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken ct)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, ct);

        // Mensagem genérica de propósito: não revelar se foi o e-mail ou a senha que errou.
        if (usuario is null || !usuario.Ativo)
            throw new DomainException("E-mail ou senha inválidos.");

        if (!_passwordHasher.Verificar(usuario.SenhaHash, request.Senha))
            throw new DomainException("E-mail ou senha inválidos.");

        var perfil = await _perfilRepository.ObterPorIdAsync(usuario.PerfilId, ct)
            ?? throw new DomainException("Perfil do usuário não encontrado.");

        usuario.RegistrarAcesso();
        await _unitOfWork.SalvarAsync(ct);

        var (token, expiraEm) = _jwtTokenGenerator.Gerar(usuario, perfil.Nome);

        return new AuthResponse
        {
            Token = token,
            ExpiraEm = expiraEm,
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = perfil.Nome
        };
    }
}
