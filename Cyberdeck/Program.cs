Console.WriteLine("Cyberdeck v0.1 - aguardando instruções.");

// Avulso de Docker: conta os boots num arquivo
Directory.CreateDirectory("dados");
var log = "dados/boot.log";
File.AppendAllText(log, "boot\n");
int boots =
    File.ReadAllLines(log).Length;
Console.WriteLine(
    $"Boot número {boots}");

// Ep. 4 e 5: a ficha do netrunner, cada campo no tipo certo
string nome = "V";
int nivel = 1;
int energia = 8;
double temperatura = 36.5;
decimal saldo = 1500.75m;
bool conectado = true;

Console.WriteLine("Netrunner: " + nome);
Console.WriteLine("Nível: " + nivel);
Console.WriteLine("Energia: " + energia);
Console.WriteLine("Temp: " + temperatura);
Console.WriteLine("Saldo: " + saldo);
Console.WriteLine("Online: " + conectado);

// Ep. 6: painel de energia antes do ataque
int total = energia;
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

// Ep. 4: o ataque gasta Energia e sobe o nível
energia = energia - custo;
nivel = nivel + 1;

Console.WriteLine("Nível: " + nivel);
Console.WriteLine("Energia: " + energia);

// Ep. 7: o terminal reconhece um comando digitado torto
string entrada = "  SCAN   10.0.0.7  ";
var vazios = StringSplitOptions.RemoveEmptyEntries;
string[] partes = entrada.Trim().Split(' ', vazios);
bool ehScan = partes[0].Equals("scan", StringComparison.OrdinalIgnoreCase);
Console.WriteLine($"Scan: {ehScan} | Alvo: {partes[1]}");

// Ep. 8: o deck lê o comando digitado (converte na entrada, depois só int)
energia = total; // recarrega antes de ouvir o comando

Console.Write("comando> ");
string texto = (Console.ReadLine() ?? "").Trim().ToLower();

Console.Write("quantos> ");
bool entendi = int.TryParse(Console.ReadLine(), out int pedido);

// Ep. 9 e 10: o deck decide o que fazer com o pedido
bool vulneravel = true;
bool temIce = false; // ICE é o firewall do alvo

// Ep. 10: o texto vira Comando num lugar só
Comando comando = texto switch
{
    "ping" => Comando.Ping,
    "scan" => Comando.Scan,
    "status" => Comando.Status,
    "ajuda" or "?" => Comando.Ajuda,
    _ => Comando.Desconhecido
};

switch (comando)
{
    case Comando.Ping when temIce:
        Console.WriteLine("ICE detectado. Recuando.");
        break;

    case Comando.Ping:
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

// Os tipos ficam depois do código de topo
enum Comando { Desconhecido, Ping, Scan, Status, Ajuda }
