using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;

var site = "http://localhost:5080";
var total = 200;
using var http = new HttpClient { BaseAddress = new Uri(site) };

if (args.Contains("pedido"))
{
    var relogio = Stopwatch.StartNew();
    var resposta = await http.PostAsJsonAsync("/pedidos",
        new { item = "Suco", email = "cliente@exemplo.com" });
    Console.WriteLine($"{(int)resposta.StatusCode} em {relogio.ElapsedMilliseconds} ms");
    return;
}

await http.GetStringAsync("/saude");
// "quente": um pedido antes da rajada, para o cache já ter a cópia.
if (args.Contains("quente"))
    await http.GetStringAsync("/cardapio");

var antes = int.Parse(await http.GetStringAsync("/consultas"));
var rajada = await Task.WhenAll(Enumerable.Range(0, total).Select(async _ =>
{
    var relogio = Stopwatch.StartNew();
    using var resposta = await http.GetAsync("/cardapio");
    return (resposta.StatusCode, Ms: relogio.Elapsed.TotalMilliseconds);
}));
var depois = int.Parse(await http.GetStringAsync("/consultas"));

var boas = rajada.Where(r => r.StatusCode == HttpStatusCode.OK).ToArray();
var barradas = rajada.Count(r => r.StatusCode == HttpStatusCode.TooManyRequests);
Console.WriteLine($"pedidos disparados:  {total}");
Console.WriteLine($"respostas boas:      {boas.Length}");
Console.WriteLine($"barradas no limite:  {barradas}");
Console.WriteLine($"idas ao banco:       {depois - antes}");
if (boas.Length > 0)
{
    Console.WriteLine($"tempo médio (boas):  {boas.Average(r => r.Ms):F0} ms");
    Console.WriteLine($"a mais lenta:        {boas.Max(r => r.Ms):F0} ms");
}
