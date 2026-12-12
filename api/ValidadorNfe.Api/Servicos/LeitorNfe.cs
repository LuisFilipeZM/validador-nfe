using System.Globalization;
using System.Xml.Linq;
using ValidadorNfe.Api.Modelos;

namespace ValidadorNfe.Api.Servicos;

public class LeitorNfe
{
    private static readonly XNamespace Ns = ValidadorXsd.NamespaceNfe;

    public NotaFiscal Ler(XDocument doc)
    {
        var inf = doc.Descendants(Ns + "infNFe").FirstOrDefault()
            ?? throw new InvalidOperationException("Grupo infNFe não encontrado");

        var ide = inf.Element(Ns + "ide");
        var emit = inf.Element(Ns + "emit");
        var dest = inf.Element(Ns + "dest");
        var tot = inf.Element(Ns + "total")?.Element(Ns + "ICMSTot");

        return new NotaFiscal
        {
            Chave = ((string?)inf.Attribute("Id") ?? "").Replace("NFe", ""),
            Versao = (string?)inf.Attribute("versao") ?? "",
            Ide = LerIde(ide),
            Emitente = LerParticipante(emit, "enderEmit"),
            Destinatario = dest == null ? null : LerParticipante(dest, "enderDest"),
            Itens = inf.Elements(Ns + "det").Select(LerItem).ToList(),
            Totais = LerTotais(tot),
            Protocolo = LerProtocolo(doc)
        };
    }

    private static Identificacao LerIde(XElement? ide) => new()
    {
        CodigoUf = Txt(ide, "cUF"),
        CodigoNumerico = Txt(ide, "cNF"),
        NaturezaOperacao = Txt(ide, "natOp"),
        Modelo = Txt(ide, "mod"),
        Serie = Txt(ide, "serie"),
        Numero = Txt(ide, "nNF"),
        DataEmissao = DateTimeOffset.Parse(Txt(ide, "dhEmi"), CultureInfo.InvariantCulture),
        TipoOperacao = Int(ide, "tpNF"),
        TipoEmissao = Txt(ide, "tpEmis"),
        DigitoVerificador = Txt(ide, "cDV"),
        Ambiente = Int(ide, "tpAmb"),
        Finalidade = Int(ide, "finNFe"),
        ConsumidorFinal = Txt(ide, "indFinal") == "1"
    };

    private static Participante LerParticipante(XElement? el, string tagEndereco)
    {
        var end = el?.Element(Ns + tagEndereco);
        var doc = Txt(el, "CNPJ");
        if (doc == "") doc = Txt(el, "CPF");
        if (doc == "") doc = Txt(el, "idEstrangeiro");

        var crt = Txt(el, "CRT");

        return new Participante
        {
            Documento = doc,
            Nome = Txt(el, "xNome"),
            NomeFantasia = TxtOpc(el, "xFant"),
            Ie = TxtOpc(el, "IE"),
            Municipio = TxtOpc(end, "xMun"),
            Uf = TxtOpc(end, "UF"),
            Crt = crt == "" ? null : int.Parse(crt)
        };
    }

    private static Item LerItem(XElement det)
    {
        var prod = det.Element(Ns + "prod");
        var imposto = det.Element(Ns + "imposto");

        return new Item
        {
            Numero = int.Parse((string?)det.Attribute("nItem") ?? "0"),
            Codigo = Txt(prod, "cProd"),
            Descricao = Txt(prod, "xProd"),
            Ncm = Txt(prod, "NCM"),
            Cfop = Txt(prod, "CFOP"),
            Unidade = Txt(prod, "uCom"),
            Quantidade = Dec(prod, "qCom"),
            ValorUnitario = Dec(prod, "vUnCom"),
            ValorProduto = Dec(prod, "vProd"),
            Frete = Dec(prod, "vFrete"),
            Seguro = Dec(prod, "vSeg"),
            Desconto = Dec(prod, "vDesc"),
            OutrasDespesas = Dec(prod, "vOutro"),
            CompoeTotal = Txt(prod, "indTot") != "0",
            Icms = LerIcms(imposto?.Element(Ns + "ICMS")),
            Ipi = LerIpi(imposto?.Element(Ns + "IPI"))
        };
    }

    private static Icms LerIcms(XElement? icms)
    {
        var g = icms?.Elements().FirstOrDefault();
        if (g == null)
            return new Icms();

        var cst = Txt(g, "CST");
        if (cst == "") cst = Txt(g, "CSOSN");

        return new Icms
        {
            Grupo = g.Name.LocalName,
            Origem = Txt(g, "orig"),
            Cst = cst,
            BaseCalculo = DecOpc(g, "vBC"),
            Aliquota = DecOpc(g, "pICMS"),
            Valor = DecOpc(g, "vICMS"),
            ReducaoBase = DecOpc(g, "pRedBC"),
            Mva = DecOpc(g, "pMVAST"),
            ReducaoBaseSt = DecOpc(g, "pRedBCST"),
            BaseCalculoSt = DecOpc(g, "vBCST"),
            AliquotaSt = DecOpc(g, "pICMSST"),
            ValorSt = DecOpc(g, "vICMSST"),
            AliquotaCreditoSn = DecOpc(g, "pCredSN"),
            ValorCreditoSn = DecOpc(g, "vCredICMSSN"),
            ValorDesonerado = DecOpc(g, "vICMSDeson")
        };
    }

    private static Ipi? LerIpi(XElement? ipi)
    {
        if (ipi == null)
            return null;

        var trib = ipi.Element(Ns + "IPITrib");
        var nt = ipi.Element(Ns + "IPINT");

        return new Ipi
        {
            Enquadramento = TxtOpc(ipi, "cEnq"),
            Tributado = trib != null,
            Cst = trib != null ? Txt(trib, "CST") : Txt(nt, "CST"),
            BaseCalculo = DecOpc(trib, "vBC"),
            Aliquota = DecOpc(trib, "pIPI"),
            QuantidadeUnidades = DecOpc(trib, "qUnid"),
            ValorUnidade = DecOpc(trib, "vUnid"),
            Valor = DecOpc(trib, "vIPI")
        };
    }

    private static Totais LerTotais(XElement? t) => new()
    {
        BaseIcms = Dec(t, "vBC"),
        Icms = Dec(t, "vICMS"),
        IcmsDesonerado = Dec(t, "vICMSDeson"),
        BaseIcmsSt = Dec(t, "vBCST"),
        IcmsSt = Dec(t, "vST"),
        Produtos = Dec(t, "vProd"),
        Frete = Dec(t, "vFrete"),
        Seguro = Dec(t, "vSeg"),
        Desconto = Dec(t, "vDesc"),
        Ii = Dec(t, "vII"),
        Ipi = Dec(t, "vIPI"),
        IpiDevolvido = Dec(t, "vIPIDevol"),
        Pis = Dec(t, "vPIS"),
        Cofins = Dec(t, "vCOFINS"),
        OutrasDespesas = Dec(t, "vOutro"),
        ValorNota = Dec(t, "vNF")
    };

    private static Protocolo? LerProtocolo(XDocument doc)
    {
        var inf = doc.Descendants(Ns + "infProt").FirstOrDefault();
        if (inf == null)
            return null;

        var data = Txt(inf, "dhRecbto");
        return new Protocolo(
            Txt(inf, "nProt"),
            Txt(inf, "cStat"),
            Txt(inf, "xMotivo"),
            data == "" ? null : DateTimeOffset.Parse(data, CultureInfo.InvariantCulture));
    }

    private static string Txt(XElement? el, string nome) => el?.Element(Ns + nome)?.Value.Trim() ?? "";

    private static string? TxtOpc(XElement? el, string nome)
    {
        var v = Txt(el, nome);
        return v == "" ? null : v;
    }

    private static int Int(XElement? el, string nome) => int.TryParse(Txt(el, nome), out var v) ? v : 0;

    private static decimal Dec(XElement? el, string nome) => DecOpc(el, nome) ?? 0m;

    private static decimal? DecOpc(XElement? el, string nome)
    {
        var v = Txt(el, nome);
        if (v == "")
            return null;
        return decimal.Parse(v, NumberStyles.Number, CultureInfo.InvariantCulture);
    }
}
