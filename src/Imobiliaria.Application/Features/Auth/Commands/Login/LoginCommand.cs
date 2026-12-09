using Imobiliaria.Application.Features.Auth.Common;
using MediatR;

namespace Imobiliaria.Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<AuthResponse>
{
    public string Email { get; set; } = null!;
    public string Senha { get; set; } = null!;
}
