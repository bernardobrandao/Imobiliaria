using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;

namespace Imobiliaria.Domain.Entities;

public class Documento : Entity
{
    public TipoEntidadeDocumento EntidadeTipo { get; private set; }
    public Guid EntidadeId { get; private set; }
    public string TipoDocumento { get; private set; } = null!;
    public string CaminhoArquivo { get; private set; } = null!;
    public DateTime DataUpload { get; private set; } = DateTime.UtcNow;

    protected Documento() { } // EF Core

    private Documento(TipoEntidadeDocumento entidadeTipo, Guid entidadeId, string tipoDocumento, string caminhoArquivo)
    {
        EntidadeTipo = entidadeTipo;
        EntidadeId = entidadeId;
        TipoDocumento = tipoDocumento;
        CaminhoArquivo = caminhoArquivo;
    }

    public static Documento Criar(TipoEntidadeDocumento entidadeTipo, Guid entidadeId,
        string tipoDocumento, string caminhoArquivo) =>
        new(entidadeTipo, entidadeId, tipoDocumento, caminhoArquivo);
}
