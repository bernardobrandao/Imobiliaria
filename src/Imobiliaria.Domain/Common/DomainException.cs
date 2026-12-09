namespace Imobiliaria.Domain.Common;


/// Lançada quando uma regra de negócio do domínio é violada.
/// A Application layer captura isso e traduz para uma resposta HTTP 400/422.

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
