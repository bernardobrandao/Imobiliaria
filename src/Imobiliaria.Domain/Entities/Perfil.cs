using Imobiliaria.Domain.Common;

namespace Imobiliaria.Domain.Entities;

public class Perfil : Entity
{
    public string Nome { get; private set; } = null!;
    public string? Descricao { get; private set; }

    private readonly List<PerfilPermissao> _permissoes = new();
    public IReadOnlyCollection<PerfilPermissao> Permissoes => _permissoes.AsReadOnly();

    protected Perfil() { } // EF Core

    private Perfil(string nome, string? descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do perfil é obrigatório.");

        Nome = nome;
        Descricao = descricao;
    }

    public static Perfil Criar(string nome, string? descricao = null) => new(nome, descricao);

    public void ConcederPermissao(string recurso, bool visualizar, bool criar, bool editar, bool excluir)
    {
        var existente = _permissoes.FirstOrDefault(p => p.Recurso == recurso);
        if (existente is not null)
        {
            existente.Atualizar(visualizar, criar, editar, excluir);
            return;
        }

        _permissoes.Add(PerfilPermissao.Criar(Id, recurso, visualizar, criar, editar, excluir));
    }
}

public class PerfilPermissao : Entity
{
    public Guid PerfilId { get; private set; }
    public string Recurso { get; private set; } = null!;
    public bool PodeVisualizar { get; private set; }
    public bool PodeCriar { get; private set; }
    public bool PodeEditar { get; private set; }
    public bool PodeExcluir { get; private set; }

    protected PerfilPermissao() { } // EF Core

    private PerfilPermissao(Guid perfilId, string recurso, bool visualizar, bool criar, bool editar, bool excluir)
    {
        PerfilId = perfilId;
        Recurso = recurso;
        PodeVisualizar = visualizar;
        PodeCriar = criar;
        PodeEditar = editar;
        PodeExcluir = excluir;
    }

    public static PerfilPermissao Criar(Guid perfilId, string recurso, bool visualizar, bool criar, bool editar, bool excluir) =>
        new(perfilId, recurso, visualizar, criar, editar, excluir);

    public void Atualizar(bool visualizar, bool criar, bool editar, bool excluir)
    {
        PodeVisualizar = visualizar;
        PodeCriar = criar;
        PodeEditar = editar;
        PodeExcluir = excluir;
    }
}
