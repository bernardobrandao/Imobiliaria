namespace Imobiliaria.Application.Features.Auth.Common;

public class AuthResponse
{
    public string Token { get; set; } = null!;
    public DateTime ExpiraEm { get; set; }
    public Guid UsuarioId { get; set; }
    public string Nome { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Perfil { get; set; } = null!;
}
