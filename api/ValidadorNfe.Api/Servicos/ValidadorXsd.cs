using System.Xml;
using System.Xml.Schema;
using ValidadorNfe.Api.Modelos;

namespace ValidadorNfe.Api.Servicos;

public class ValidadorXsd
{
    public const string NamespaceNfe = "http://www.portalfiscal.inf.br/nfe";

    private readonly XmlSchemaSet _schemas = new();

    public ValidadorXsd(string caminhoXsd)
    {
        using var reader = XmlReader.Create(File.OpenRead(caminhoXsd));
        _schemas.Add(NamespaceNfe, reader);
        _schemas.Compile();
    }

    public List<ErroXsd> Validar(string xml)
    {
        var erros = new List<ErroXsd>();

        var settings = new XmlReaderSettings
        {
            ValidationType = ValidationType.Schema,
            Schemas = _schemas,
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };
        settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
        settings.ValidationEventHandler += (_, e) =>
            erros.Add(new ErroXsd(e.Exception?.LineNumber ?? 0, e.Exception?.LinePosition ?? 0, Limpar(e.Message)));

        try
        {
            using var reader = XmlReader.Create(new StringReader(xml), settings);
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element || reader.Depth != 0)
                    continue;

                var raizOk = reader.NamespaceURI == NamespaceNfe && reader.LocalName is "NFe" or "nfeProc";
                if (!raizOk)
                {
                    var info = (IXmlLineInfo)reader;
                    erros.Clear();
                    erros.Add(new ErroXsd(info.LineNumber, info.LinePosition,
                        $"Elemento raiz '{reader.Name}' não é uma NF-e. Esperado NFe ou nfeProc no namespace {NamespaceNfe}"));
                    break;
                }
            }
        }
        catch (XmlException ex)
        {
            erros.Add(new ErroXsd(ex.LineNumber, ex.LinePosition, ex.Message));
        }

        return erros;
    }

    private static string Limpar(string msg) => msg
        .Replace($" in namespace '{NamespaceNfe}'", "")
        .Replace($"{NamespaceNfe}:", "");
}
