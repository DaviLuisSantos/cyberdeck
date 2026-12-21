// Ep. 5 - O que são tipos de dados
// Rodar: dotnet run exemplos/ep05-tipos.cs

Console.WriteLine(8 + 8);          // 16
Console.WriteLine("8" + "8");      // 88
Console.WriteLine((char)65);       // A

int views = 2147483647;
views = views + 1;
Console.WriteLine(views);          // -2147483648 (estouro)

long total = 2147483647;
total = total + 1;
Console.WriteLine(total);          // 2147483648

Console.WriteLine(0.1 + 0.2);      // 0,30000000000000004
Console.WriteLine(0.1m + 0.2m);    // 0,3

double carga = 8.9;
Console.WriteLine((int)carga);     // 8 (corta, não arredonda)

// a ficha do deck com cada campo no tipo certo
string nome = "V";
int ram = 8;
double temperatura = 36.5;
decimal saldo = 1500.75m;
bool conectado = true;

Console.WriteLine("Nome: " + nome);
Console.WriteLine("RAM: " + ram);
Console.WriteLine("Temp: " + temperatura);
Console.WriteLine("Saldo: " + saldo);
Console.WriteLine("Online: " + conectado);
