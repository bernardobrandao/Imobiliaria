using Imobiliaria.Domain.Entities;

namespace Imobiliaria.Domain.Interfaces;

public interface IContratoLocacaoRepository
{
    Task<ContratoLocacao?> ObterPorIdAsync(Guid id, CancellationToken ct = default);

    /// Verifica se já existe locação ativa para o imóvel — um imóvel não pode ter duas locações ativas.
    Task<bool> ExisteLocacaoAtivaAsync(Guid imovelId, CancellationToken ct = default);

    /// Contratos ativos cuja DataFim (ou DataProximoReajuste) cai dentro dos próximos N dias.
    Task<IReadOnlyList<ContratoLocacao>> ListarVencendoEmAsync(int dias, CancellationToken ct = default);

    Task AdicionarAsync(ContratoLocacao contrato, CancellationToken ct = default);
    Task AtualizarAsync(ContratoLocacao contrato, CancellationToken ct = default);
}
