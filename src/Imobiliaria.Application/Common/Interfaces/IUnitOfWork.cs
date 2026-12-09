namespace Imobiliaria.Application.Common.Interfaces;

/// Abstrai o "commit" da unidade de trabalho. A Application chama SalvarAsync()

public interface IUnitOfWork
{
    Task<int> SalvarAsync(CancellationToken ct = default);
}
