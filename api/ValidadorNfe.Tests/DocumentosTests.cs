using ValidadorNfe.Api.Servicos;

namespace ValidadorNfe.Tests;

public class DocumentosTests
{
    [Theory]
    [InlineData("47815236000140", true)]
    [InlineData("08452119000107", true)]
    [InlineData("47815236000141", false)]
    [InlineData("11111111111111", false)]
    [InlineData("4781523600014", false)]
    [InlineData("47.815.236/0001-40", false)]
    public void Valida_cnpj(string cnpj, bool esperado)
    {
        Assert.Equal(esperado, Documentos.CnpjValido(cnpj));
    }

    [Theory]
    [InlineData("52998224725", true)]
    [InlineData("52998224726", false)]
    [InlineData("00000000000", false)]
    public void Valida_cpf(string cpf, bool esperado)
    {
        Assert.Equal(esperado, Documentos.CpfValido(cpf));
    }

    [Fact]
    public void Calcula_digito_da_chave()
    {
        var chave = "35261147815236000140550010000041871739204157";

        Assert.Equal(7, Documentos.DigitoChave(chave[..43]));
        Assert.True(Documentos.ChaveValida(chave));
        Assert.False(Documentos.ChaveValida(chave[..43] + "3"));
    }
}
