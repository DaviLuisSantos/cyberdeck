// Ep. 6 - O que são operadores e como o código faz conta
// Rodar: dotnet run exemplos/ep06-operadores.cs

Console.WriteLine(7 / 2);          // 3
Console.WriteLine(7 % 2);          // 1
Console.WriteLine(7 / 2.0);        // 3,5

int usada = 6;
int total = 8;
Console.WriteLine(usada / total * 100);   // 0 (a tela errada)
Console.WriteLine(usada * 100 / total);   // 75 (a tela certa)

// o painel do deck
int ping = 1;
int choque = 3;

int custo = ping * 2 + choque;
int livre = total - custo;
int uso = custo * 100 / total;
int cabem = livre / ping;

Console.WriteLine("Custo: " + custo);
Console.WriteLine("Livre: " + livre);
Console.WriteLine("Uso: " + uso + "%");
Console.WriteLine("Cabem: " + cabem);

// Tua vez: faz a linha do uso mostrar 62,5.
