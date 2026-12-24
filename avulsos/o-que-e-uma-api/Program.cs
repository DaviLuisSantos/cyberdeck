using System.Text.Json;

var http = new HttpClient();

var rua = await BuscarRua("01001000");
Console.WriteLine(
    rua ?? "Não deu pra achar a rua");

async Task<string?> BuscarRua(string cep)
{
    var site = "https://viacep.com.br";
    var url = $"{site}/ws/{cep}/json/";
    using var resposta =
        await http.GetAsync(url);
    if (!resposta.IsSuccessStatusCode)
        return null;

    var texto = await resposta.Content
        .ReadAsStringAsync();
    using var json =
        JsonDocument.Parse(texto);
    var raiz = json.RootElement;
    if (raiz.TryGetProperty("erro", out _))
        return null;

    return raiz.GetProperty("logradouro")
        .GetString();
}
