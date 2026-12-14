using ValidadorNfe.Api.Modelos;

namespace ValidadorNfe.Api.Servicos;

public class CalculadoraImpostos
{
    public const decimal Tolerancia = 0.01m;

    public Conferencia Conferir(NotaFiscal nota)
    {
        var conf = new Conferencia();

        foreach (var item in nota.Itens)
        {
            var calc = CalcularItem(item, nota.Ide.ConsumidorFinal);
            conf.Itens.Add(calc);
            CompararItem(item, calc, conf.Divergencias);
        }

        conf.Totais = SomarTotais(nota, conf.Itens);
        CompararTotais(nota.Totais, conf.Totais, conf.Divergencias);

        return conf;
    }

    public ItemCalculado CalcularItem(Item item, bool consumidorFinal)
    {
        var calc = new ItemCalculado
        {
            Numero = item.Numero,
            ValorProduto = Arred(item.Quantidade * item.ValorUnitario)
        };

        var baseOperacao = item.ValorProduto + item.Frete + item.Seguro + item.OutrasDespesas - item.Desconto;

        if (item.Ipi is { Tributado: true } ipi)
        {
            if (ipi.Aliquota.HasValue)
            {
                calc.BaseIpi = Arred(baseOperacao);
                calc.Ipi = Arred(calc.BaseIpi * ipi.Aliquota.Value / 100);
            }
            else if (ipi.QuantidadeUnidades.HasValue && ipi.ValorUnidade.HasValue)
            {
                calc.Ipi = Arred(ipi.QuantidadeUnidades.Value * ipi.ValorUnidade.Value);
            }
        }

        var baseIcms = baseOperacao + (consumidorFinal ? calc.Ipi : 0);
        var icms = item.Icms;

        switch (icms.Grupo)
        {
            case "ICMS00":
            case "ICMS10":
                calc.BaseIcms = Arred(baseIcms);
                calc.Icms = Arred(calc.BaseIcms * (icms.Aliquota ?? 0) / 100);
                break;
            case "ICMS20":
                calc.BaseIcms = Arred(baseIcms * (1 - (icms.ReducaoBase ?? 0) / 100));
                calc.Icms = Arred(calc.BaseIcms * (icms.Aliquota ?? 0) / 100);
                break;
            case "ICMS90":
                if (icms.BaseCalculo.HasValue)
                {
                    calc.BaseIcms = Arred(baseIcms * (1 - (icms.ReducaoBase ?? 0) / 100));
                    calc.Icms = Arred(calc.BaseIcms * (icms.Aliquota ?? 0) / 100);
                }
                break;
            case "ICMSSN101":
                calc.CreditoSimples = Arred(baseOperacao * (icms.AliquotaCreditoSn ?? 0) / 100);
                break;
        }

        if (icms.Grupo is "ICMS10" or "ICMS90" && icms.AliquotaSt.HasValue)
        {
            var mva = icms.Mva ?? 0;
            var reducao = icms.ReducaoBaseSt ?? 0;
            calc.BaseIcmsSt = Arred((baseOperacao + calc.Ipi) * (1 + mva / 100) * (1 - reducao / 100));
            var icmsSt = Arred(calc.BaseIcmsSt * icms.AliquotaSt.Value / 100) - calc.Icms;
            calc.IcmsSt = icmsSt < 0 ? 0 : icmsSt;
        }

        return calc;
    }

    private static void CompararItem(Item item, ItemCalculado calc, List<Divergencia> divs)
    {
        var n = item.Numero;

        Comparar(divs, n, "vProd", "Valor do produto (qCom x vUnCom)", item.ValorProduto, calc.ValorProduto);

        if (item.Icms.BaseCalculo.HasValue)
            Comparar(divs, n, "ICMS.vBC", "Base de cálculo do ICMS", item.Icms.BaseCalculo.Value, calc.BaseIcms);
        if (item.Icms.Valor.HasValue)
            Comparar(divs, n, "ICMS.vICMS", "Valor do ICMS", item.Icms.Valor.Value, calc.Icms);
        if (item.Icms.BaseCalculoSt.HasValue)
            Comparar(divs, n, "ICMS.vBCST", "Base de cálculo do ICMS ST", item.Icms.BaseCalculoSt.Value, calc.BaseIcmsSt);
        if (item.Icms.ValorSt.HasValue)
            Comparar(divs, n, "ICMS.vICMSST", "Valor do ICMS ST", item.Icms.ValorSt.Value, calc.IcmsSt);
        if (item.Icms.ValorCreditoSn.HasValue)
            Comparar(divs, n, "ICMS.vCredICMSSN", "Crédito de ICMS do Simples Nacional", item.Icms.ValorCreditoSn.Value, calc.CreditoSimples);

        if (item.Ipi is { Tributado: true } ipi)
        {
            if (ipi.BaseCalculo.HasValue)
                Comparar(divs, n, "IPI.vBC", "Base de cálculo do IPI", ipi.BaseCalculo.Value, calc.BaseIpi);
            Comparar(divs, n, "IPI.vIPI", "Valor do IPI", ipi.Valor ?? 0, calc.Ipi);
        }
    }

    private static Totais SomarTotais(NotaFiscal nota, List<ItemCalculado> itens)
    {
        var noTotal = nota.Itens.Where(i => i.CompoeTotal).ToList();
        var declarado = nota.Totais;

        var produtos = noTotal.Sum(i => i.ValorProduto);
        var frete = nota.Itens.Sum(i => i.Frete);
        var seguro = nota.Itens.Sum(i => i.Seguro);
        var desconto = nota.Itens.Sum(i => i.Desconto);
        var outros = nota.Itens.Sum(i => i.OutrasDespesas);
        var st = itens.Sum(i => i.IcmsSt);
        var ipi = itens.Sum(i => i.Ipi);
        var desonerado = nota.Itens.Sum(i => i.Icms.ValorDesonerado ?? 0);

        return new Totais
        {
            BaseIcms = itens.Sum(i => i.BaseIcms),
            Icms = itens.Sum(i => i.Icms),
            IcmsDesonerado = desonerado,
            BaseIcmsSt = itens.Sum(i => i.BaseIcmsSt),
            IcmsSt = st,
            Produtos = produtos,
            Frete = frete,
            Seguro = seguro,
            Desconto = desconto,
            Ii = declarado.Ii,
            Ipi = ipi,
            IpiDevolvido = declarado.IpiDevolvido,
            Pis = declarado.Pis,
            Cofins = declarado.Cofins,
            OutrasDespesas = outros,
            ValorNota = produtos - desconto - desonerado + st + frete + seguro + outros + declarado.Ii + ipi + declarado.IpiDevolvido
        };
    }

    private static void CompararTotais(Totais declarado, Totais calculado, List<Divergencia> divs)
    {
        Comparar(divs, null, "vBC", "Total da base de cálculo do ICMS", declarado.BaseIcms, calculado.BaseIcms);
        Comparar(divs, null, "vICMS", "Total do ICMS", declarado.Icms, calculado.Icms);
        Comparar(divs, null, "vICMSDeson", "Total do ICMS desonerado", declarado.IcmsDesonerado, calculado.IcmsDesonerado);
        Comparar(divs, null, "vBCST", "Total da base de cálculo do ICMS ST", declarado.BaseIcmsSt, calculado.BaseIcmsSt);
        Comparar(divs, null, "vST", "Total do ICMS ST", declarado.IcmsSt, calculado.IcmsSt);
        Comparar(divs, null, "vProd", "Total dos produtos", declarado.Produtos, calculado.Produtos);
        Comparar(divs, null, "vFrete", "Total do frete", declarado.Frete, calculado.Frete);
        Comparar(divs, null, "vSeg", "Total do seguro", declarado.Seguro, calculado.Seguro);
        Comparar(divs, null, "vDesc", "Total do desconto", declarado.Desconto, calculado.Desconto);
        Comparar(divs, null, "vOutro", "Total de outras despesas", declarado.OutrasDespesas, calculado.OutrasDespesas);
        Comparar(divs, null, "vIPI", "Total do IPI", declarado.Ipi, calculado.Ipi);
        Comparar(divs, null, "vNF", "Valor total da nota", declarado.ValorNota, calculado.ValorNota);
    }

    private static void Comparar(List<Divergencia> divs, int? item, string campo, string descricao, decimal declarado, decimal calculado)
    {
        if (Math.Abs(declarado - calculado) > Tolerancia)
            divs.Add(new Divergencia(item, campo, descricao, declarado, calculado));
    }

    private static decimal Arred(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
}
