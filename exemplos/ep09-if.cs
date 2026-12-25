// Ep. 9 - Como o código toma decisões com if e else
// Rodar: dotnet run exemplos/ep09-if.cs

int energia = 8;
int ping = 1;
bool vulneravel = true;
bool temIce = false;

Console.Write("comando> ");
string comando = (Console.ReadLine() ?? "").Trim().ToLower();

Console.Write("quantos> ");
bool entendi = int.TryParse(Console.ReadLine(), out int pedido);

bool desconhecido = comando != "ping" && comando != "scan";

if (desconhecido)
{
    Console.WriteLine("Comando desconhecido.");
}
else if (temIce)
{
    Console.WriteLine("ICE detectado. Recuando.");
}
else if (comando == "scan")
{
    Console.WriteLine($"Alvo vulnerável: {vulneravel}");
}
else if (!entendi || pedido <= 0)
{
    Console.WriteLine("Pedido inválido.");
}
else if (vulneravel && pedido <= energia / ping)
{
    energia = energia - pedido * ping;
    Console.WriteLine($"Ataque feito. Energia: {energia}");
}
else
{
    Console.WriteLine("Ataque cancelado.");
}

// Tua vez: liga o temIce e roda de novo. Depois pede 99 pings.
