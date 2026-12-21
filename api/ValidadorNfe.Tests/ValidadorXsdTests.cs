using ValidadorNfe.Api.Servicos;

namespace ValidadorNfe.Tests;

public class ValidadorXsdTests
{
    private static readonly ValidadorXsd Validador =
        new(Path.Combine(AppContext.BaseDirectory, "Schemas", "nfe_v4.00_simplificado.xsd"));

    private static string Exemplo(string nome) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "exemplos", nome));

    [Theory]
    [InlineData("01-industria-icms-ipi.xml")]
    [InlineData("02-icms-st-bebidas.xml")]
    [InlineData("03-simples-nacional.xml")]
    [InlineData("04-icms-divergente.xml")]
    public void Exemplos_validos_passam_no_schema(string arquivo)
    {
        var erros = Validador.Validar(Exemplo(arquivo));

        Assert.Empty(erros);
    }

    [Fact]
    public void Xml_fora_do_layout_retorna_erros_com_linha()
    {
        var erros = Validador.Validar(Exemplo("05-fora-do-layout.xml"));

        Assert.True(erros.Count >= 4);
        Assert.All(erros, e => Assert.True(e.Linha > 0));
        Assert.Contains(erros, e => e.Mensagem.Contains("CFOP"));
        Assert.Contains(erros, e => e.Mensagem.Contains("NCM"));
    }

    [Fact]
    public void Raiz_diferente_de_nfe_e_rejeitada()
    {
        var erros = Validador.Validar("<pedido><numero>1</numero></pedido>");

        var erro = Assert.Single(erros);
        Assert.Contains("não é uma NF-e", erro.Mensagem);
    }

    [Fact]
    public void Xml_mal_formado_vira_erro()
    {
        var erros = Validador.Validar("<NFe xmlns=\"http://www.portalfiscal.inf.br/nfe\"><infNFe>");

        Assert.NotEmpty(erros);
    }
}
