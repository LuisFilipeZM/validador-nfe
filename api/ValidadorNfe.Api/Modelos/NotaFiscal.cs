namespace ValidadorNfe.Api.Modelos;

public class NotaFiscal
{
    public string Chave { get; init; } = "";
    public string Versao { get; init; } = "";
    public Identificacao Ide { get; init; } = new();
    public Participante Emitente { get; init; } = new();
    public Participante? Destinatario { get; init; }
    public List<Item> Itens { get; init; } = [];
    public Totais Totais { get; init; } = new();
    public Protocolo? Protocolo { get; init; }
}

public class Identificacao
{
    public string CodigoUf { get; init; } = "";
    public string CodigoNumerico { get; init; } = "";
    public string NaturezaOperacao { get; init; } = "";
    public string Modelo { get; init; } = "";
    public string Serie { get; init; } = "";
    public string Numero { get; init; } = "";
    public DateTimeOffset DataEmissao { get; init; }
    public int TipoOperacao { get; init; }
    public string TipoEmissao { get; init; } = "";
    public string DigitoVerificador { get; init; } = "";
    public int Ambiente { get; init; }
    public int Finalidade { get; init; }
    public bool ConsumidorFinal { get; init; }
}

public class Participante
{
    public string Documento { get; init; } = "";
    public string Nome { get; init; } = "";
    public string? NomeFantasia { get; init; }
    public string? Ie { get; init; }
    public string? Municipio { get; init; }
    public string? Uf { get; init; }
    public int? Crt { get; init; }
}

public class Item
{
    public int Numero { get; init; }
    public string Codigo { get; init; } = "";
    public string Descricao { get; init; } = "";
    public string Ncm { get; init; } = "";
    public string Cfop { get; init; } = "";
    public string Unidade { get; init; } = "";
    public decimal Quantidade { get; init; }
    public decimal ValorUnitario { get; init; }
    public decimal ValorProduto { get; init; }
    public decimal Frete { get; init; }
    public decimal Seguro { get; init; }
    public decimal Desconto { get; init; }
    public decimal OutrasDespesas { get; init; }
    public bool CompoeTotal { get; init; } = true;
    public Icms Icms { get; init; } = new();
    public Ipi? Ipi { get; init; }
}

public class Icms
{
    public string Grupo { get; init; } = "";
    public string Origem { get; init; } = "";
    public string Cst { get; init; } = "";
    public decimal? BaseCalculo { get; init; }
    public decimal? Aliquota { get; init; }
    public decimal? Valor { get; init; }
    public decimal? ReducaoBase { get; init; }
    public decimal? Mva { get; init; }
    public decimal? ReducaoBaseSt { get; init; }
    public decimal? BaseCalculoSt { get; init; }
    public decimal? AliquotaSt { get; init; }
    public decimal? ValorSt { get; init; }
    public decimal? AliquotaCreditoSn { get; init; }
    public decimal? ValorCreditoSn { get; init; }
    public decimal? ValorDesonerado { get; init; }
}

public class Ipi
{
    public string Cst { get; init; } = "";
    public string? Enquadramento { get; init; }
    public bool Tributado { get; init; }
    public decimal? BaseCalculo { get; init; }
    public decimal? Aliquota { get; init; }
    public decimal? QuantidadeUnidades { get; init; }
    public decimal? ValorUnidade { get; init; }
    public decimal? Valor { get; init; }
}

public class Totais
{
    public decimal BaseIcms { get; init; }
    public decimal Icms { get; init; }
    public decimal IcmsDesonerado { get; init; }
    public decimal BaseIcmsSt { get; init; }
    public decimal IcmsSt { get; init; }
    public decimal Produtos { get; init; }
    public decimal Frete { get; init; }
    public decimal Seguro { get; init; }
    public decimal Desconto { get; init; }
    public decimal Ii { get; init; }
    public decimal Ipi { get; init; }
    public decimal IpiDevolvido { get; init; }
    public decimal Pis { get; init; }
    public decimal Cofins { get; init; }
    public decimal OutrasDespesas { get; init; }
    public decimal ValorNota { get; init; }
}

public record Protocolo(string Numero, string Status, string Motivo, DateTimeOffset? DataRecebimento);
