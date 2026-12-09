using Imobiliaria.Domain.Common;
using Imobiliaria.Domain.Enums;
using Imobiliaria.Domain.ValueObjects;

namespace Imobiliaria.Domain.Entities;

public class Cliente : AuditableEntity
{
    public string Nome { get; private set; } = null!;
    public Cpf Cpf { get; private set; } = null!;
    public string? Email { get; private set; }
    public string? Telefone { get; private set; }
    public string? EstadoCivil { get; private set; }

    private ClientePreferencia? _preferencia;
    public ClientePreferencia? Preferencia => _preferencia;

    private readonly List<ClienteDocumento> _documentos = new();
    public IReadOnlyCollection<ClienteDocumento> Documentos => _documentos.AsReadOnly();

    protected Cliente() { } // EF Core

    private Cliente(string nome, Cpf cpf, string? email, string? telefone, string? estadoCivil)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("Nome do cliente é obrigatório.");

        Nome = nome;
        Cpf = cpf;
        Email = email;
        Telefone = telefone;
        EstadoCivil = estadoCivil;
    }

    public static Cliente Criar(string nome, string cpf, string? email, string? telefone, string? estadoCivil) =>
        new(nome, Cpf.Criar(cpf), email, telefone, estadoCivil);

    public void DefinirPreferencia(
        FinalidadeBusca finalidade,
        decimal? faixaPrecoMin,
        decimal? faixaPrecoMax,
        int? quartosDesejados,
        string? bairros,
        string? caracteristicasDesejadas)
    {
        if (faixaPrecoMin.HasValue && faixaPrecoMax.HasValue && faixaPrecoMin > faixaPrecoMax)
            throw new DomainException("Faixa de preço mínima não pode ser maior que a máxima.");

        _preferencia = ClientePreferencia.Criar(
            Id, finalidade, faixaPrecoMin, faixaPrecoMax, quartosDesejados, bairros, caracteristicasDesejadas);

        MarcarComoAtualizado();
    }

    public void AdicionarDocumento(string tipo, string caminhoArquivo)
    {
        _documentos.Add(ClienteDocumento.Criar(Id, tipo, caminhoArquivo));
        MarcarComoAtualizado();
    }
}

public class ClientePreferencia : Entity
{
    public Guid ClienteId { get; private set; }
    public FinalidadeBusca Finalidade { get; private set; }
    public decimal? FaixaPrecoMin { get; private set; }
    public decimal? FaixaPrecoMax { get; private set; }
    public int? QuartosDesejados { get; private set; }
    public string? Bairros { get; private set; }
    public string? CaracteristicasDesejadas { get; private set; }

    protected ClientePreferencia() { } // EF Core

    private ClientePreferencia(Guid clienteId, FinalidadeBusca finalidade, decimal? faixaPrecoMin,
        decimal? faixaPrecoMax, int? quartosDesejados, string? bairros, string? caracteristicasDesejadas)
    {
        ClienteId = clienteId;
        Finalidade = finalidade;
        FaixaPrecoMin = faixaPrecoMin;
        FaixaPrecoMax = faixaPrecoMax;
        QuartosDesejados = quartosDesejados;
        Bairros = bairros;
        CaracteristicasDesejadas = caracteristicasDesejadas;
    }

    public static ClientePreferencia Criar(Guid clienteId, FinalidadeBusca finalidade, decimal? faixaPrecoMin,
        decimal? faixaPrecoMax, int? quartosDesejados, string? bairros, string? caracteristicasDesejadas) =>
        new(clienteId, finalidade, faixaPrecoMin, faixaPrecoMax, quartosDesejados, bairros, caracteristicasDesejadas);
}

public class ClienteDocumento : Entity
{
    public Guid ClienteId { get; private set; }
    public string Tipo { get; private set; } = null!; // Identidade, CPF, Comprovante de residência, Comprovante de renda
    public string CaminhoArquivo { get; private set; } = null!;
    public DateTime DataUpload { get; private set; } = DateTime.UtcNow;

    protected ClienteDocumento() { } // EF Core

    private ClienteDocumento(Guid clienteId, string tipo, string caminhoArquivo)
    {
        ClienteId = clienteId;
        Tipo = tipo;
        CaminhoArquivo = caminhoArquivo;
    }

    public static ClienteDocumento Criar(Guid clienteId, string tipo, string caminhoArquivo) =>
        new(clienteId, tipo, caminhoArquivo);
}
