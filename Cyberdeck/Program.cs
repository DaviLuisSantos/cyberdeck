Console.WriteLine("Cyberdeck v0.1 - aguardando instruções.");

// Ep. 4 e 5: a ficha do netrunner, cada campo no tipo certo
string nome = "V";
int nivel = 1;
int ram = 8;
double temperatura = 36.5;
decimal saldo = 1500.75m;
bool conectado = true;

Console.WriteLine("Netrunner: " + nome);
Console.WriteLine("Nível: " + nivel);
Console.WriteLine("RAM: " + ram);
Console.WriteLine("Temp: " + temperatura);
Console.WriteLine("Saldo: " + saldo);
Console.WriteLine("Online: " + conectado);

// Ep. 6: painel de RAM antes do ataque
int total = ram;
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

// Ep. 4: o ataque gasta RAM e sobe o nível
ram = ram - custo;
nivel = nivel + 1;

Console.WriteLine("Nível: " + nivel);
Console.WriteLine("RAM: " + ram);

// Ep. 7: o terminal reconhece um comando digitado torto
string entrada = "  SCAN   10.0.0.7  ";
var vazios = StringSplitOptions.RemoveEmptyEntries;
string[] partes = entrada.Trim().Split(' ', vazios);
bool ehScan = partes[0].Equals("scan", StringComparison.OrdinalIgnoreCase);
Console.WriteLine($"Scan: {ehScan} | Alvo: {partes[1]}");
