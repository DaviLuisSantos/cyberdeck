// Ep. 4 - O que é uma variável
// Rodar: dotnet run exemplos/ep04-variavel.cs

string nome = "V";
int nivel = 1;
int ram = 8;

Console.WriteLine("Netrunner: " + nome);
Console.WriteLine("Nível: " + nivel);
Console.WriteLine("RAM: " + ram);

// o netrunner roda um quickhack que custa 3 de RAM
ram = ram - 3;
nivel = nivel + 1;

Console.WriteLine("Nível: " + nivel);
Console.WriteLine("RAM: " + ram);

// a pegadinha da cópia: backup não muda junto
int backup = 8;
int copia = backup;
backup = 5;
Console.WriteLine(copia);   // 8

// trocar dois valores precisa de um terceiro campo
string slot1 = "scan";
string slot2 = "ping";
string temp = slot1;
slot1 = slot2;
slot2 = temp;
Console.WriteLine(slot1 + " / " + slot2);   // ping / scan

// Tua vez: cria um campo vida, tira um pouco e mostra antes e depois.
