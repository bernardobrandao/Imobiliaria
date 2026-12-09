namespace Imobiliaria.Application.Common.Interfaces;

/// <summary>
/// Abstrai o "commit" da unidade de trabalho. A Application chama SalvarAsync()
/// depois de orquestrar mudanças nas entidades via repositório — quem implementa
/// isso de fato (Infrastructure) é quem sabe que por trás tem um DbContext do EF Core.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SalvarAsync(CancellationToken ct = default);
}
