namespace ValidadorNfe.Api.Modelos;

public record ErroXsd(int Linha, int Coluna, string Mensagem);

public record Divergencia(int? Item, string Campo, string Descricao, decimal Declarado, decimal Calculado)
{
    public decimal Diferenca => Declarado - Calculado;
}

public class ItemCalculado
{
    public int Numero { get; set; }
    public decimal ValorProduto { get; set; }
    public decimal BaseIcms { get; set; }
    public decimal Icms { get; set; }
    public decimal BaseIcmsSt { get; set; }
    public decimal IcmsSt { get; set; }
    public decimal BaseIpi { get; set; }
    public decimal Ipi { get; set; }
    public decimal CreditoSimples { get; set; }
}

public class Conferencia
{
    public bool Ok => Divergencias.Count == 0;
    public List<ItemCalculado> Itens { get; set; } = [];
    public Totais Totais { get; set; } = new();
    public List<Divergencia> Divergencias { get; set; } = [];
}

public class ResultadoValidacao
{
    public string Arquivo { get; set; } = "";
    public bool XsdValido { get; set; }
    public List<ErroXsd> ErrosXsd { get; set; } = [];
    public NotaFiscal? Nota { get; set; }
    public Conferencia? Conferencia { get; set; }
    public List<string> Avisos { get; set; } = [];
}
