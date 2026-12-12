namespace ValidadorNfe.Api.Servicos;

public static class Documentos
{
    private static readonly int[] PesosCnpj1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] PesosCnpj2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public static bool CnpjValido(string cnpj)
    {
        if (cnpj.Length != 14 || !cnpj.All(char.IsAsciiDigit) || cnpj.Distinct().Count() == 1)
            return false;

        var d1 = Mod11(cnpj[..12], PesosCnpj1);
        var d2 = Mod11(cnpj[..12] + d1, PesosCnpj2);
        return cnpj.EndsWith($"{d1}{d2}");
    }

    public static bool CpfValido(string cpf)
    {
        if (cpf.Length != 11 || !cpf.All(char.IsAsciiDigit) || cpf.Distinct().Count() == 1)
            return false;

        var d1 = Mod11(cpf[..9], [10, 9, 8, 7, 6, 5, 4, 3, 2]);
        var d2 = Mod11(cpf[..9] + d1, [11, 10, 9, 8, 7, 6, 5, 4, 3, 2]);
        return cpf.EndsWith($"{d1}{d2}");
    }

    public static int DigitoChave(string chave43)
    {
        var soma = 0;
        var peso = 2;
        for (var i = chave43.Length - 1; i >= 0; i--)
        {
            soma += (chave43[i] - '0') * peso;
            peso = peso == 9 ? 2 : peso + 1;
        }

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    public static bool ChaveValida(string chave)
    {
        if (chave.Length != 44 || !chave.All(char.IsAsciiDigit))
            return false;

        return DigitoChave(chave[..43]) == chave[43] - '0';
    }

    private static int Mod11(string numeros, int[] pesos)
    {
        var soma = 0;
        for (var i = 0; i < numeros.Length; i++)
            soma += (numeros[i] - '0') * pesos[i];

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
