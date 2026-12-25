using System.Threading.Channels;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Chaves do teste: dotnet run -- --cache=false --limite=false
var usaCache = builder.Configuration.GetValue("cache", true);
var usaLimite = builder.Configuration.GetValue("limite", true);

builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<BancoSimulado>();
builder.Services.AddSingleton(Channel.CreateUnbounded<Pedido>());
builder.Services.AddHostedService<WorkerDeEmail>();

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddFixedWindowLimiter("pedidos", l =>
    {
        l.PermitLimit = 100;
        l.Window = TimeSpan.FromMinutes(1);
    });
    // Diz ao cliente quando tentar de novo.
    o.OnRejected = (contexto, _) =>
    {
        if (contexto.Lease.TryGetMetadata(MetadataName.RetryAfter, out var espera))
            contexto.HttpContext.Response.Headers.RetryAfter =
                ((int)espera.TotalSeconds).ToString();
        return ValueTask.CompletedTask;
    };
});

var app = builder.Build();
app.UseRateLimiter();

var cardapio = app.MapGet("/cardapio", async (IMemoryCache cache, BancoSimulado banco) =>
{
    if (!usaCache)
        return await banco.BuscarCardapioAsync();

    return await cache.GetOrCreateAsync("cardapio", async e =>
    {
        e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        return await banco.BuscarCardapioAsync();
    });
});

var pedidos = app.MapPost("/pedidos", async (Pedido pedido, BancoSimulado banco, Channel<Pedido> fila) =>
{
    await banco.GravarAsync();
    await fila.Writer.WriteAsync(pedido);
    return Results.Accepted();
});

if (usaLimite)
{
    cardapio.RequireRateLimiting("pedidos");
    pedidos.RequireRateLimiting("pedidos");
}

app.MapGet("/saude", () => "ok");
app.MapGet("/consultas", (BancoSimulado banco) => banco.Consultas);

app.Run();

record Item(string Nome, decimal Preco);
record Pedido(string Item, string Email);

// Não é um banco de verdade: 10 conexões e 100 ms por operação.
class BancoSimulado
{
    private readonly SemaphoreSlim _conexoes = new(10);
    private int _consultas;

    public int Consultas => _consultas;

    public async Task<Item[]> BuscarCardapioAsync()
    {
        Interlocked.Increment(ref _consultas);
        await GravarAsync();
        return [new("Suco", 8m), new("Prato do dia", 32m)];
    }

    public async Task GravarAsync()
    {
        await _conexoes.WaitAsync();
        try { await Task.Delay(100); }
        finally { _conexoes.Release(); }
    }
}

// O e-mail também é simulado: 5 segundos de espera.
class WorkerDeEmail(Channel<Pedido> fila) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken parar)
    {
        await foreach (var pedido in fila.Reader.ReadAllAsync(parar))
        {
            await Task.Delay(TimeSpan.FromSeconds(5), parar);
            Console.WriteLine($"e-mail enviado para {pedido.Email}");
        }
    }
}
