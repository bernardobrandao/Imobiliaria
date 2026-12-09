using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IBoletoRepository
{
    Task<Boleto?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExisteParaCompetenciaAsync(Guid contratoLocacaoId, string competencia, CancellationToken ct = default);
    Task<IReadOnlyList<Boleto>> ListarAtrasadosAsync(CancellationToken ct = default);
    Task AdicionarAsync(Boleto boleto, CancellationToken ct = default);
    Task AtualizarAsync(Boleto boleto, CancellationToken ct = default);
}

public interface IRepasseProprietarioRepository
{
    Task AdicionarAsync(RepasseProprietario repasse, CancellationToken ct = default);
}
