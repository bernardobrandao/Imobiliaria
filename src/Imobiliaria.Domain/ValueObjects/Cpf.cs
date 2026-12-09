using Imobiliaria.Domain.Common;

namespace Imobiliaria.Domain.ValueObjects;

/// <summary>
/// Value Object para CPF. Garante que nenhum CPF inválido entre no sistema,
/// independente de qual entidade (Cliente, Proprietario, Corretor) o utiliza.
/// </summary>
public sealed class Cpf : IEquatable<Cpf>
{
    public string Numero { get; }

    private Cpf(string numero)
    {
        Numero = numero;
    }

    public static Cpf Criar(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new DomainException("CPF é obrigatório.");

        var digitos = new string(numero.Where(char.IsDigit).ToArray());

        if (digitos.Length != 11)
            throw new DomainException("CPF deve conter 11 dígitos.");

        if (digitos.Distinct().Count() == 1)
            throw new DomainException("CPF inválido.");

        if (!ValidarDigitosVerificadores(digitos))
            throw new DomainException("CPF inválido.");

        return new Cpf(digitos);
    }

    private static bool ValidarDigitosVerificadores(string cpf)
    {
        int[] multiplicadores1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicadores2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        var digitos = cpf[..9];
        var soma = CalcularSoma(digitos, multiplicadores1);
        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        digitos += digito1;
        soma = CalcularSoma(digitos, multiplicadores2);
        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return cpf.EndsWith($"{digito1}{digito2}");
    }

    private static int CalcularSoma(string digitos, int[] multiplicadores) =>
        digitos.Select((c, i) => (c - '0') * multiplicadores[i]).Sum();

    /// <summary>Formato exibível: 000.000.000-00</summary>
    public string Formatado => $"{Numero[..3]}.{Numero[3..6]}.{Numero[6..9]}-{Numero[9..]}";

    public bool Equals(Cpf? other) => other is not null && Numero == other.Numero;
    public override bool Equals(object? obj) => Equals(obj as Cpf);
    public override int GetHashCode() => Numero.GetHashCode();
    public override string ToString() => Formatado;
}
