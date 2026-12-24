// Ep. 8 - Lendo o que o usuário digita (e por que Parse quebra)
// Rodar: dotnet run exemplos/ep08-entrada.cs
using System.Globalization;

// 1. Tudo que vem do teclado é texto
Console.Write("um número com vírgula ou ponto> ");
string texto = Console.ReadLine() ?? "";

// 2. Parse derruba o programa se o texto não for um número:
// int quantos = int.Parse("tres");   // FormatException

// 3. TryParse responde se deu certo, mas segue o idioma do computador
bool ok = double.TryParse(texto, out double local);
Console.WriteLine($"idioma do computador: {ok} {local}");   // pt-BR: "36.5" vira 365

// 4. Dizendo a regra: ponto ou vírgula, sem separador de milhar
bool certo = double.TryParse(
    texto.Replace(",", "."),
    NumberStyles.Float,
    CultureInfo.InvariantCulture,
    out double valor);
Console.WriteLine($"cultura invariante: {certo} {valor}");

// 5. Data com formato definido
bool dataOk = DateOnly.TryParseExact(
    "31/02/2027", "dd/MM/yyyy",
    CultureInfo.InvariantCulture,
    DateTimeStyles.None,
    out DateOnly data);
Console.WriteLine($"31/02 existe? {dataOk}");

// 6. O deck lê o comando: converte na entrada, depois só int
int energia = 8;
int ping = 1;
int cabem = energia / ping;

Console.Write("comando> ");
string comando = (Console.ReadLine() ?? "").Trim().ToLower();

Console.Write("quantos> ");
bool entendi = int.TryParse(Console.ReadLine(), out int pedido);

bool valido = entendi && pedido > 0;
int quantos = Math.Clamp(pedido, 0, cabem);
energia -= quantos * ping;

Console.WriteLine($"{comando} x{quantos} | pedido ok: {valido} | energia: {energia}");

// Tua vez: tenta quebrar com Enter vazio, -3, 99 e letras no meio.
