using ValidadorNfe.Api.Modelos;
using ValidadorNfe.Api.Servicos;

namespace ValidadorNfe.Tests;

public class CalculadoraImpostosTests
{
    private readonly CalculadoraImpostos _calc = new();

    private static Item NovoItem(decimal qtd, decimal unitario, Icms icms, Ipi? ipi = null, decimal desconto = 0, decimal frete = 0) => new()
    {
        Numero = 1,
        Quantidade = qtd,
        ValorUnitario = unitario,
        ValorProduto = Math.Round(qtd * unitario, 2),
        Desconto = desconto,
        Frete = frete,
        Icms = icms,
        Ipi = ipi
    };

    [Fact]
    public void Icms00_aplica_aliquota_sobre_valor_da_operacao()
    {
        var item = NovoItem(10, 10m, new Icms { Grupo = "ICMS00", Cst = "00", Aliquota = 18 }, frete: 5);

        var r = _calc.CalcularItem(item, false);

        Assert.Equal(105m, r.BaseIcms);
        Assert.Equal(18.90m, r.Icms);
    }

    [Fact]
    public void Icms20_reduz_a_base()
    {
        var item = NovoItem(3, 1249.90m, new Icms { Grupo = "ICMS20", Cst = "20", ReducaoBase = 33.33m, Aliquota = 18 }, desconto: 149.70m);

        var r = _calc.CalcularItem(item, false);

        Assert.Equal(2400.12m, r.BaseIcms);
        Assert.Equal(432.02m, r.Icms);
    }

    [Fact]
    public void Ipi_entra_na_base_do_icms_para_consumidor_final()
    {
        var icms = new Icms { Grupo = "ICMS00", Cst = "00", Aliquota = 18 };
        var ipi = new Ipi { Cst = "50", Tributado = true, Aliquota = 10 };

        var paraRevenda = _calc.CalcularItem(NovoItem(1, 1000m, icms, ipi), false);
        var paraConsumidor = _calc.CalcularItem(NovoItem(1, 1000m, icms, ipi), true);

        Assert.Equal(100m, paraRevenda.Ipi);
        Assert.Equal(1000m, paraRevenda.BaseIcms);
        Assert.Equal(1100m, paraConsumidor.BaseIcms);
        Assert.Equal(198m, paraConsumidor.Icms);
    }

    [Fact]
    public void Ipi_por_unidade()
    {
        var ipi = new Ipi { Cst = "50", Tributado = true, QuantidadeUnidades = 120, ValorUnidade = 0.12m };
        var item = NovoItem(120, 6.49m, new Icms { Grupo = "ICMSSN102", Cst = "102" }, ipi);

        var r = _calc.CalcularItem(item, false);

        Assert.Equal(14.40m, r.Ipi);
        Assert.Equal(0m, r.BaseIpi);
    }

    [Fact]
    public void Icms10_calcula_st_com_mva_e_desconta_icms_proprio()
    {
        var icms = new Icms { Grupo = "ICMS10", Cst = "10", Aliquota = 18, Mva = 70, AliquotaSt = 18 };
        var ipi = new Ipi { Cst = "50", Tributado = true, QuantidadeUnidades = 120, ValorUnidade = 0.12m };

        var r = _calc.CalcularItem(NovoItem(120, 6.49m, icms, ipi), false);

        Assert.Equal(140.18m, r.Icms);
        Assert.Equal(1348.44m, r.BaseIcmsSt);
        Assert.Equal(102.54m, r.IcmsSt);
    }

    [Fact]
    public void Simples_nacional_calcula_credito()
    {
        var item = NovoItem(8, 129.90m, new Icms { Grupo = "ICMSSN101", Cst = "101", AliquotaCreditoSn = 2.56m }, desconto: 39.20m);

        var r = _calc.CalcularItem(item, false);

        Assert.Equal(25.60m, r.CreditoSimples);
        Assert.Equal(0m, r.Icms);
    }

    [Theory]
    [InlineData("ICMS40", "40")]
    [InlineData("ICMS60", "60")]
    [InlineData("ICMSSN102", "102")]
    public void Grupos_sem_destaque_nao_geram_icms(string grupo, string cst)
    {
        var r = _calc.CalcularItem(NovoItem(1, 100m, new Icms { Grupo = grupo, Cst = cst }), false);

        Assert.Equal(0m, r.BaseIcms);
        Assert.Equal(0m, r.Icms);
    }

    [Fact]
    public void Conferir_aponta_divergencia_no_item_e_no_total()
    {
        var item = NovoItem(1, 100m, new Icms { Grupo = "ICMS00", Cst = "00", BaseCalculo = 100, Aliquota = 18, Valor = 20 });
        var nota = new NotaFiscal
        {
            Itens = [item],
            Totais = new Totais { BaseIcms = 100, Icms = 20, Produtos = 100, ValorNota = 100 }
        };

        var conf = _calc.Conferir(nota);

        Assert.False(conf.Ok);
        Assert.Equal(2, conf.Divergencias.Count);
        Assert.Contains(conf.Divergencias, d => d.Item == 1 && d.Campo == "ICMS.vICMS" && d.Calculado == 18m);
        Assert.Contains(conf.Divergencias, d => d.Item == null && d.Campo == "vICMS");
    }

    [Fact]
    public void Conferir_aceita_diferenca_de_um_centavo()
    {
        var item = NovoItem(1, 100m, new Icms { Grupo = "ICMS00", Cst = "00", BaseCalculo = 100, Aliquota = 18, Valor = 18.01m });
        var nota = new NotaFiscal
        {
            Itens = [item],
            Totais = new Totais { BaseIcms = 100, Icms = 18.01m, Produtos = 100, ValorNota = 100 }
        };

        Assert.True(_calc.Conferir(nota).Ok);
    }

    [Fact]
    public void Conferir_valida_quantidade_vezes_unitario()
    {
        var item = new Item
        {
            Numero = 1,
            Quantidade = 3,
            ValorUnitario = 10,
            ValorProduto = 33,
            Icms = new Icms { Grupo = "ICMSSN102", Cst = "102" }
        };
        var nota = new NotaFiscal { Itens = [item], Totais = new Totais { Produtos = 33, ValorNota = 33 } };

        var conf = _calc.Conferir(nota);

        Assert.Single(conf.Divergencias);
        Assert.Equal("vProd", conf.Divergencias[0].Campo);
    }
}
