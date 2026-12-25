// Ep. 10 - Quando trocar o if pelo switch
// Rodar: dotnet run exemplos/ep10-switch.cs

int energia = 8;
int ping = 1;
bool vulneravel = true;
bool temIce = false; // ICE é o firewall do alvo

Console.Write("comando> ");
string texto = (Console.ReadLine() ?? "").Trim().ToLower();

// 1. O texto vira Comando num lugar só
Comando comando = texto switch
{
    "ping" => Comando.Ping,
    "scan" => Comando.Scan,
    "status" => Comando.Status,
    "ajuda" or "?" => Comando.Ajuda,
    _ => Comando.Desconhecido
};

// 2. Daqui pra baixo o deck só conhece nomes da lista
switch (comando)
{
    case Comando.Ping when temIce:
        Console.WriteLine("ICE detectado. Recuando.");
        break;

    case Comando.Ping:
        Console.Write("quantos> ");
        bool entendi = int.TryParse(Console.ReadLine(), out int pedido);

        if (!entendi || pedido <= 0)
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
        break;

    case Comando.Scan:
        Console.WriteLine($"Alvo vulnerável: {vulneravel}");
        break;

    case Comando.Status:
        // 3. Faixas de valor com padrão relacional
        string faixa = energia switch
        {
            >= 5 => "cheia",
            > 0 => "baixa",
            _ => "vazia"
        };
        Console.WriteLine($"Energia: {energia} ({faixa})");
        break;

    case Comando.Ajuda:
        Console.WriteLine("ping  scan  status  ajuda");
        break;

    default:
        Console.WriteLine("Comando desconhecido.");
        break;
}

// Tua vez: cria o comando "recarregar" e vê quantos lugares tu muda.
enum Comando { Desconhecido, Ping, Scan, Status, Ajuda }
