namespace Imobiliaria.Infrastructure.Persistence.JoinEntities;

/// <summary>
/// Representa uma linha da tabela ImovelProprietario.
/// Existe só na camada de persistência: o domínio (Imovel.ProprietarioIds) não conhece isso,
/// ele só guarda os Guids. É o ImovelRepository que sincroniza essas linhas com a lista de Ids
/// ao salvar (ver Repositories/ImovelRepository.cs).
/// </summary>
public class ImovelProprietarioRow
{
    public Guid ImovelId { get; set; }
    public Guid ProprietarioId { get; set; }
}

/// <summary>Mesma lógica do ImovelProprietarioRow, para a tabela ImovelCorretor.</summary>
public class ImovelCorretorRow
{
    public Guid ImovelId { get; set; }
    public Guid CorretorId { get; set; }
}
