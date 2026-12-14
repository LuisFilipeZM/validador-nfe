using System.Globalization;
using System.Xml.Linq;
using ValidadorNfe.Api.Modelos;

namespace ValidadorNfe.Api.Servicos;

public class ProcessadorNfe(ValidadorXsd validador, LeitorNfe leitor, CalculadoraImpostos calculadora)
{
    public ResultadoValidacao Processar(string xml, string nomeArquivo)
    {
        var resultado = new ResultadoValidacao { Arquivo = nomeArquivo };

        resultado.ErrosXsd = validador.Validar(xml);
        resultado.XsdValido = resultado.ErrosXsd.Count == 0;
        if (!resultado.XsdValido)
            return resultado;

        var nota = leitor.Ler(XDocument.Parse(xml));
        resultado.Nota = nota;
        resultado.Conferencia = calculadora.Conferir(nota);
        resultado.Avisos = GerarAvisos(nota);

        return resultado;
    }

    private static List<string> GerarAvisos(NotaFiscal nota)
    {
        var avisos = new List<string>();
        var ide = nota.Ide;
        var chave = nota.Chave;

        if (!Documentos.ChaveValida(chave))
            avisos.Add($"Dígito verificador da chave de acesso inválido (esperado {Documentos.DigitoChave(chave[..43])})");

        var docEmitente = nota.Emitente.Documento.PadLeft(14, '0');
        var campos = new List<string>();
        if (chave[..2] != ide.CodigoUf) campos.Add("cUF");
        if (chave[2..6] != ide.DataEmissao.ToString("yyMM", CultureInfo.InvariantCulture)) campos.Add("ano/mês de emissão");
        if (chave[6..20] != docEmitente) campos.Add("CNPJ do emitente");
        if (chave[20..22] != ide.Modelo) campos.Add("mod");
        if (chave[22..25] != ide.Serie.PadLeft(3, '0')) campos.Add("serie");
        if (chave[25..34] != ide.Numero.PadLeft(9, '0')) campos.Add("nNF");
        if (chave[34..35] != ide.TipoEmissao) campos.Add("tpEmis");
        if (chave[35..43] != ide.CodigoNumerico) campos.Add("cNF");
        if (chave[43..] != ide.DigitoVerificador) campos.Add("cDV");

        if (campos.Count > 0)
            avisos.Add("Chave de acesso não bate com os dados da nota: " + string.Join(", ", campos));

        if (!DocumentoValido(nota.Emitente.Documento))
            avisos.Add($"Documento do emitente ({nota.Emitente.Documento}) com dígito verificador inválido");

        if (nota.Destinatario != null && !DocumentoValido(nota.Destinatario.Documento))
            avisos.Add($"Documento do destinatário ({nota.Destinatario.Documento}) com dígito verificador inválido");

        if (ide.Ambiente == 2)
            avisos.Add("Nota emitida em ambiente de homologação, sem valor fiscal");

        if (nota.Protocolo != null && nota.Protocolo.Status != "100")
            avisos.Add($"Protocolo com status {nota.Protocolo.Status}: {nota.Protocolo.Motivo}");

        return avisos;
    }

    private static bool DocumentoValido(string doc) => doc.Length switch
    {
        14 => Documentos.CnpjValido(doc),
        11 => Documentos.CpfValido(doc),
        _ => true
    };
}
