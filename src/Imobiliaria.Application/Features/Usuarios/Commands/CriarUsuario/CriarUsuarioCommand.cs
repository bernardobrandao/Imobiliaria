using MediatR;

namespace Imobiliaria.Application.Features.Usuarios.Commands.CriarUsuario;

public class CriarUsuarioCommand : IRequest<Guid>
{
    public string Nome { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Senha { get; set; } = null!;
    public Guid PerfilId { get; set; }
}
