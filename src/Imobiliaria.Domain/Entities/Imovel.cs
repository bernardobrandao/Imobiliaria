using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.ValueObjects;

namespace Imobiliaria.Domain.Entities;

public class Imovel : AuditableEntity
{
    public TipoImovel Tipo { get; private set; }
    public FinalidadeImovel Finalidade { get; private set; }
    public decimal? Metragem { get; private set; }
    public decimal? ValorVenda { get; private set; }
    public decimal? ValorAluguel { get; private set; }
    public decimal? ValorCondominio { get; private set; }
    public decimal? ValorIptu { get; private set; }
    public string? Composicao { get; private set; }
    public string? Matricula { get; private set; }
    public StatusImovel Status { get; private set; } = StatusImovel.Disponivel;

    public int? Quartos { get; private set; }
    public int? Suites { get; private set; }
    public int? Banheiros { get; private set; }
    public int? Vagas { get; private set; }
    public int? Andar { get; private set; }
    public bool Mobiliado { get; private set; }
    public bool Piscina { get; private set; }
    public bool Elevador { get; private set; }
    public bool Varanda { get; private set; }

    public Endereco Endereco { get; private set; } = null!;

    private readonly List<ImovelFoto> _fotos = new();
    public IReadOnlyCollection<ImovelFoto> Fotos => _fotos.AsReadOnly();

    private readonly List<ImovelVideo> _videos = new();
    public IReadOnlyCollection<ImovelVideo> Videos => _videos.AsReadOnly();

    private readonly List<ImovelPortal> _portais = new();
    public IReadOnlyCollection<ImovelPortal> Portais => _portais.AsReadOnly();

    // Ids de proprietários e corretores vinculados (N:N) — mantidos como coleção de Ids
    // para não acoplar o agregado Imovel a Proprietario/Corretor completos.
    private readonly List<Guid> _proprietarioIds = new();
    public IReadOnlyCollection<Guid> ProprietarioIds => _proprietarioIds.AsReadOnly();

    private readonly List<Guid> _corretorIds = new();
    public IReadOnlyCollection<Guid> CorretorIds => _corretorIds.AsReadOnly();

    protected Imovel() { } // EF Core

    private Imovel(TipoImovel tipo, FinalidadeImovel finalidade, Endereco endereco, decimal? metragem)
    {
        Tipo = tipo;
        Finalidade = finalidade;
        Endereco = endereco;
        Metragem = metragem;
    }

    public static Imovel Criar(TipoImovel tipo, FinalidadeImovel finalidade, Endereco endereco, decimal? metragem = null) =>
        new(tipo, finalidade, endereco, metragem);

    public void DefinirValores(decimal? valorVenda, decimal? valorAluguel, decimal? condominio, decimal? iptu)
    {
        if (Finalidade is FinalidadeImovel.Venda or FinalidadeImovel.Ambos && valorVenda is null)
            throw new DomainException("Valor de venda é obrigatório para imóveis à venda.");

        if (Finalidade is FinalidadeImovel.Aluguel or FinalidadeImovel.Ambos && valorAluguel is null)
            throw new DomainException("Valor de aluguel é obrigatório para imóveis para locação.");

        ValorVenda = valorVenda;
        ValorAluguel = valorAluguel;
        ValorCondominio = condominio;
        ValorIptu = iptu;
        MarcarComoAtualizado();
    }

    public void DefinirCaracteristicas(int? quartos, int? suites, int? banheiros, int? vagas,
        int? andar, bool mobiliado, bool piscina, bool elevador, bool varanda)
    {
        Quartos = quartos;
        Suites = suites;
        Banheiros = banheiros;
        Vagas = vagas;
        Andar = andar;
        Mobiliado = mobiliado;
        Piscina = piscina;
        Elevador = elevador;
        Varanda = varanda;
        MarcarComoAtualizado();
    }

    public void DefinirComposicaoEMatricula(string? composicao, string? matricula)
    {
        Composicao = composicao;
        Matricula = matricula;
        MarcarComoAtualizado();
    }

    public void AtualizarEndereco(Endereco endereco)
    {
        Endereco = endereco ?? throw new DomainException("Endereço é obrigatório.");
        MarcarComoAtualizado();
    }

    public void VincularProprietario(Guid proprietarioId)
    {
        if (!_proprietarioIds.Contains(proprietarioId))
            _proprietarioIds.Add(proprietarioId);
    }

    public void DesvincularProprietario(Guid proprietarioId) => _proprietarioIds.Remove(proprietarioId);

    public void VincularCorretor(Guid corretorId)
    {
        if (!_corretorIds.Contains(corretorId))
            _corretorIds.Add(corretorId);
    }

    public void DesvincularCorretor(Guid corretorId) => _corretorIds.Remove(corretorId);

    public void AdicionarFoto(string url, int ordem = 0)
    {
        _fotos.Add(ImovelFoto.Criar(Id, url, ordem));
        MarcarComoAtualizado();
    }

    public void AdicionarVideo(string url)
    {
        _videos.Add(ImovelVideo.Criar(Id, url));
        MarcarComoAtualizado();
    }

    public void PublicarEmPortal(string portal)
    {
        if (_portais.Any(p => p.Portal == portal))
            throw new DomainException($"Imóvel já está publicado no portal {portal}.");

        _portais.Add(ImovelPortal.Criar(Id, portal));
        MarcarComoAtualizado();
    }

    /// <summary>
    /// Transições de status válidas: Disponivel -> EmNegociacao -> Vendido/Alugado.
    /// Um imóvel Vendido ou Alugado só volta a ficar Disponivel via ação explícita (ex: rescisão).
    /// </summary>
    public void AlterarStatus(StatusImovel novoStatus)
    {
        var transicoesValidas = new Dictionary<StatusImovel, StatusImovel[]>
        {
            [StatusImovel.Disponivel] = new[] { StatusImovel.EmNegociacao },
            [StatusImovel.EmNegociacao] = new[] { StatusImovel.Vendido, StatusImovel.Alugado, StatusImovel.Disponivel },
            [StatusImovel.Vendido] = Array.Empty<StatusImovel>(),
            [StatusImovel.Alugado] = new[] { StatusImovel.Disponivel } // ex: rescisão de contrato
        };

        if (!transicoesValidas[Status].Contains(novoStatus))
            throw new DomainException($"Não é possível alterar o status de {Status} para {novoStatus}.");

        Status = novoStatus;
        MarcarComoAtualizado();
    }
}

public class ImovelFoto : Entity
{
    public Guid ImovelId { get; private set; }
    public string Url { get; private set; } = null!;
    public int Ordem { get; private set; }

    protected ImovelFoto() { } // EF Core

    private ImovelFoto(Guid imovelId, string url, int ordem)
    {
        ImovelId = imovelId;
        Url = url;
        Ordem = ordem;
    }

    public static ImovelFoto Criar(Guid imovelId, string url, int ordem) => new(imovelId, url, ordem);
}

public class ImovelVideo : Entity
{
    public Guid ImovelId { get; private set; }
    public string Url { get; private set; } = null!;

    protected ImovelVideo() { } // EF Core

    private ImovelVideo(Guid imovelId, string url)
    {
        ImovelId = imovelId;
        Url = url;
    }

    public static ImovelVideo Criar(Guid imovelId, string url) => new(imovelId, url);
}

public class ImovelPortal : Entity
{
    public Guid ImovelId { get; private set; }
    public string Portal { get; private set; } = null!;
    public string Status { get; private set; } = "Publicado";

    protected ImovelPortal() { } // EF Core

    private ImovelPortal(Guid imovelId, string portal)
    {
        ImovelId = imovelId;
        Portal = portal;
    }

    public static ImovelPortal Criar(Guid imovelId, string portal) => new(imovelId, portal);

    public void Pausar() => Status = "Pausado";
}
