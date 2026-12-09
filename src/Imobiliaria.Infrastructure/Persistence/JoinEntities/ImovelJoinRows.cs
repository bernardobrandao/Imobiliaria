namespace Imobiliaria.Infrastructure.Persistence.JoinEntities;

public class ImovelProprietarioRow
{
    public Guid ImovelId { get; set; }
    public Guid ProprietarioId { get; set; }
}

public class ImovelCorretorRow
{
    public Guid ImovelId { get; set; }
    public Guid CorretorId { get; set; }
}
