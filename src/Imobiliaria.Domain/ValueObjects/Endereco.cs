using Imobiliaria.Domain.Common;

namespace Imobiliaria.Domain.ValueObjects;

/// <summary>
/// Value Object de endereço. Imutável — para "alterar" o endereço de um imóvel,
/// substitui-se a instância inteira (ver Imovel.AtualizarEndereco).
/// </summary>
public sealed class Endereco : IEquatable<Endereco>
{
    public string Logradouro { get; }
    public string Numero { get; }
    public string? Complemento { get; }
    public string Bairro { get; }
    public string Cidade { get; }
    public string Uf { get; }
    public string Cep { get; }

    private Endereco(string logradouro, string numero, string? complemento,
        string bairro, string cidade, string uf, string cep)
    {
        Logradouro = logradouro;
        Numero = numero;
        Complemento = complemento;
        Bairro = bairro;
        Cidade = cidade;
        Uf = uf;
        Cep = cep;
    }

    public static Endereco Criar(string logradouro, string numero, string? complemento,
        string bairro, string cidade, string uf, string cep)
    {
        if (string.IsNullOrWhiteSpace(logradouro))
            throw new DomainException("Logradouro é obrigatório.");
        if (string.IsNullOrWhiteSpace(bairro))
            throw new DomainException("Bairro é obrigatório.");
        if (string.IsNullOrWhiteSpace(cidade))
            throw new DomainException("Cidade é obrigatória.");
        if (string.IsNullOrWhiteSpace(uf) || uf.Length != 2)
            throw new DomainException("UF deve ter 2 letras.");

        var cepDigitos = new string(cep.Where(char.IsDigit).ToArray());
        if (cepDigitos.Length != 8)
            throw new DomainException("CEP deve conter 8 dígitos.");

        return new Endereco(logradouro, numero, complemento, bairro, cidade,
            uf.ToUpperInvariant(), cepDigitos);
    }

    public string CepFormatado => $"{Cep[..5]}-{Cep[5..]}";

    public bool Equals(Endereco? other) =>
        other is not null &&
        Logradouro == other.Logradouro &&
        Numero == other.Numero &&
        Complemento == other.Complemento &&
        Bairro == other.Bairro &&
        Cidade == other.Cidade &&
        Uf == other.Uf &&
        Cep == other.Cep;

    public override bool Equals(object? obj) => Equals(obj as Endereco);
    public override int GetHashCode() =>
        HashCode.Combine(Logradouro, Numero, Bairro, Cidade, Uf, Cep);

    public override string ToString() =>
        $"{Logradouro}, {Numero}{(Complemento is null ? "" : $" - {Complemento}")}, {Bairro}, {Cidade}/{Uf} - {CepFormatado}";
}
