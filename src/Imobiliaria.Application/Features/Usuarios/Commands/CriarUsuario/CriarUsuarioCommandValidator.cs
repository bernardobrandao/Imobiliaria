using FluentValidation;
using Imobiliaria.Domain.Interfaces;

namespace Imobiliaria.Application.Features.Usuarios.Commands.CriarUsuario;

public class CriarUsuarioCommandValidator : AbstractValidator<CriarUsuarioCommand>
{
    public CriarUsuarioCommandValidator(IUsuarioRepository usuarioRepository, IPerfilRepository perfilRepository)
    {
        RuleFor(c => c.Nome).NotEmpty().MaximumLength(150);

        RuleFor(c => c.Email)
            .NotEmpty().EmailAddress()
            .MustAsync(async (email, ct) => !await usuarioRepository.ExisteEmailAsync(email, ct))
            .WithMessage("Já existe um usuário cadastrado com este e-mail.");

        RuleFor(c => c.Senha)
            .NotEmpty()
            .MinimumLength(8).WithMessage("Senha deve ter no mínimo 8 caracteres.");

        RuleFor(c => c.PerfilId)
            .MustAsync(async (id, ct) => await perfilRepository.ExisteAsync(id, ct))
            .WithMessage("Perfil informado não existe.");
    }
}
