using System.Text;
using ValidadorNfe.Api.Servicos;

var builder = WebApplication.CreateBuilder(args);

var origens = builder.Configuration.GetSection("Cors:Origens").Get<string[]>() ?? ["http://localhost:3000"];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origens).AllowAnyHeader().AllowAnyMethod()));

var caminhoXsd = Path.Combine(AppContext.BaseDirectory, "Schemas", "nfe_v4.00_simplificado.xsd");
builder.Services.AddSingleton(new ValidadorXsd(caminhoXsd));
builder.Services.AddSingleton<LeitorNfe>();
builder.Services.AddSingleton<CalculadoraImpostos>();
builder.Services.AddSingleton<ProcessadorNfe>();

var app = builder.Build();

app.UseCors();

var pastaExemplos = Path.Combine(AppContext.BaseDirectory, "exemplos");
const long tamanhoMaximo = 2 * 1024 * 1024;

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/nfe/validar", async (IFormFile? arquivo, ProcessadorNfe processador) =>
{
    if (arquivo == null || arquivo.Length == 0)
        return Results.BadRequest(new { erro = "Envie o XML no campo 'arquivo'" });

    if (arquivo.Length > tamanhoMaximo)
        return Results.BadRequest(new { erro = "Arquivo maior que 2 MB" });

    using var reader = new StreamReader(arquivo.OpenReadStream(), Encoding.UTF8);
    var xml = await reader.ReadToEndAsync();

    return Results.Ok(processador.Processar(xml, arquivo.FileName));
}).DisableAntiforgery();

app.MapGet("/api/exemplos", () =>
{
    if (!Directory.Exists(pastaExemplos))
        return Results.Ok(Array.Empty<string>());

    var arquivos = Directory.GetFiles(pastaExemplos, "*.xml").Select(Path.GetFileName).Order();
    return Results.Ok(arquivos);
});

app.MapGet("/api/exemplos/{nome}", (string nome) =>
{
    var caminho = Path.Combine(pastaExemplos, Path.GetFileName(nome));
    return File.Exists(caminho)
        ? Results.File(caminho, "application/xml", Path.GetFileName(caminho))
        : Results.NotFound();
});

app.Run();

public partial class Program;
