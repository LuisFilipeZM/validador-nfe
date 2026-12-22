using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ValidadorNfe.Tests;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<JsonElement> Enviar(string arquivo)
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, "exemplos", arquivo);
        using var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(await File.ReadAllBytesAsync(caminho)), "arquivo", arquivo);

        var resp = await _client.PostAsync("/api/nfe/validar", form);
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        return await resp.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task Nota_correta_passa_em_tudo()
    {
        var json = await Enviar("01-industria-icms-ipi.xml");

        Assert.True(json.GetProperty("xsdValido").GetBoolean());
        Assert.True(json.GetProperty("conferencia").GetProperty("ok").GetBoolean());

        var nota = json.GetProperty("nota");
        Assert.Equal("35261147815236000140550010000041871739204157", nota.GetProperty("chave").GetString());
        Assert.Equal(3, nota.GetProperty("itens").GetArrayLength());
        Assert.Equal("100", nota.GetProperty("protocolo").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Nota_com_icms_errado_retorna_divergencias()
    {
        var json = await Enviar("04-icms-divergente.xml");

        var conf = json.GetProperty("conferencia");
        Assert.False(conf.GetProperty("ok").GetBoolean());
        Assert.Equal(5, conf.GetProperty("divergencias").GetArrayLength());
    }

    [Fact]
    public async Task Nota_fora_do_layout_nao_e_processada()
    {
        var json = await Enviar("05-fora-do-layout.xml");

        Assert.False(json.GetProperty("xsdValido").GetBoolean());
        Assert.True(json.GetProperty("errosXsd").GetArrayLength() > 0);
        Assert.Equal(JsonValueKind.Null, json.GetProperty("nota").ValueKind);
    }

    [Fact]
    public async Task Sem_arquivo_retorna_400()
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent("x"), "outroCampo");

        var resp = await _client.PostAsync("/api/nfe/validar", form);

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task Lista_e_baixa_exemplos()
    {
        var lista = await _client.GetFromJsonAsync<string[]>("/api/exemplos");
        Assert.NotNull(lista);
        Assert.Contains("03-simples-nacional.xml", lista);

        var xml = await _client.GetStringAsync("/api/exemplos/03-simples-nacional.xml");
        Assert.Contains("<CRT>1</CRT>", xml);

        var naoExiste = await _client.GetAsync("/api/exemplos/..%2F..%2Fappsettings.json");
        Assert.Equal(HttpStatusCode.NotFound, naoExiste.StatusCode);
    }
}
