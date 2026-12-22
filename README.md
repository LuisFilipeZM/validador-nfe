# Validador de NF-e

Projeto de estudo para trabalhar com XML fiscal. A API recebe o XML de uma NF-e (modelo 55, leiaute 4.00), valida contra um XSD, extrai os dados da nota e recalcula ICMS, ICMS ST e IPI para conferir se os valores declarados batem. O front em Next.js faz o upload e mostra o resultado.

## O que ele faz

- Valida o XML contra o schema (`api/ValidadorNfe.Api/Schemas/nfe_v4.00_simplificado.xsd`) e devolve os erros com linha e coluna
- Aceita tanto a `NFe` sozinha quanto o `nfeProc`
- Extrai identificação, emitente, destinatário, itens, impostos e totais
- Recalcula por item e compara com o que veio no XML (tolerância de R$ 0,01):
  - ICMS 00, 10, 20, 40/41/50, 60 e 90
  - ICMS ST (CST 10 e 90) usando MVA e redução de base informadas na nota
  - Crédito do Simples Nacional (CSOSN 101)
  - IPI por alíquota ou por unidade
- Confere os totais do grupo `ICMSTot`, incluindo o `vNF`
- Confere o dígito verificador da chave de acesso e se ela bate com os campos da `ide`
- Confere dígito verificador de CNPJ/CPF do emitente e destinatário

## Stack

- **API:** .NET 10, ASP.NET Core (minimal API), `System.Xml.Schema` para o XSD, `System.Xml.Linq` para leitura, xUnit nos testes
- **Front:** Next.js 16, React 19, TypeScript e Tailwind