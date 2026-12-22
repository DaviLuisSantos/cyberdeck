Console.WriteLine("Cyberdeck v0.1 - aguardando instruções.");

// A ficha do deck: cada variável é um campo com nome.
string nome = "V";
int nivel = 1;
int ram = 8;

Console.WriteLine("Netrunner: " + nome);
Console.WriteLine("Nível: " + nivel);
Console.WriteLine("RAM: " + ram);

// Um quickhack custa 3 de RAM e, se funciona, sobe o nível.
ram = ram - 3;
nivel = nivel + 1;

Console.WriteLine("Nível: " + nivel);
Console.WriteLine("RAM: " + ram);
