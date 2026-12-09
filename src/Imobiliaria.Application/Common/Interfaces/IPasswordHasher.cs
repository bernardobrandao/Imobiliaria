namespace Imobiliaria.Application.Common.Interfaces;

/// <summary>
/// Abstrai o algoritmo de hashing de senha. A Application nunca vê a senha em texto puro
/// além do momento de receber o comando — quem hasheia/verifica é a Infrastructure
/// (implementação usa o PasswordHasher do ASP.NET Identity).
/// </summary>
public interface IPasswordHasher
{
    string Hash(string senha);
    bool Verificar(string senhaHash, string senhaFornecida);
}
