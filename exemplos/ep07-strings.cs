// Ep. 7: o terminal do deck entende o comando, mesmo digitado torto
// Rodar: dotnet run exemplos/ep07-strings.cs
// Na prática este texto vem do teclado (ep. 8). Aqui ele já chega torto.
string entrada = "  SCAN   10.0.0.7  ";

// 1. Limpa na entrada
string linha = entrada.Trim();
var vazios = StringSplitOptions.RemoveEmptyEntries;
string[] partes = linha.Split(' ', vazios);

// 2. Compara dizendo a regra
bool ehScan = partes[0].Equals("scan", StringComparison.OrdinalIgnoreCase);

// 3. Monta o texto só na saída
string alvo = partes[1];
Console.WriteLine($"Scan: {ehScan} | Alvo: {alvo}");
