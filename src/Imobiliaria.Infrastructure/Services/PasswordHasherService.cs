using Imobiliaria.Application.Common.Interfaces;
using Imobiliaria.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Imobiliaria.Infrastructure.Services;

/// <summary>
/// Usa o PasswordHasher&lt;T&gt; do ASP.NET Identity de forma "solta" (sem o resto do
/// framework de Identity/UserManager), já que o Usuario aqui é a nossa própria entidade
/// de domínio, não um IdentityUser. É o mesmo algoritmo (PBKDF2), só sem o framework em volta.
/// </summary>
public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string Hash(string senha) => _hasher.HashPassword(null!, senha);

    public bool Verificar(string senhaHash, string senhaFornecida)
    {
        var resultado = _hasher.VerifyHashedPassword(null!, senhaHash, senhaFornecida);
        return resultado is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
