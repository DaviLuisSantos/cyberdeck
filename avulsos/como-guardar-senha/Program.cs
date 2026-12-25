// Como um sistema guarda uma senha, do texto puro ate a chave publica.
// Vídeo avulso do canal Davi Dev. Codigo didatico: num app de verdade,
// use a biblioteca de login do teu framework.
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

const string Senha = "netrunner";

static string Sha(string texto) =>
    Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(texto)));

static string Curto(string hex) => hex[..16] + "...";

static double Ms(int vezes, Action acao)
{
    acao(); // aquecimento
    var relogio = Stopwatch.StartNew();
    for (int i = 0; i < vezes; i++) acao();
    return relogio.Elapsed.TotalMilliseconds / vezes;
}

Console.WriteLine("== 1. texto puro ==");
Console.WriteLine($"davi;{Senha}");
Console.WriteLine($"rebeca;{Senha}");

Console.WriteLine("\n== 2. hash SHA-256 ==");
Console.WriteLine($"davi;{Curto(Sha(Senha))}");
Console.WriteLine($"rebeca;{Curto(Sha(Senha))}");

Console.WriteLine("\n== 3. lista de senhas comuns contra o hash ==");
string roubado = Sha(Senha);
string[] comuns = ["123456", "password", "qwerty", "netrunner", "letmein"];
foreach (var chute in comuns)
{
    bool bateu = Sha(chute) == roubado;
    Console.WriteLine($"{chute,-10} {(bateu ? "BATEU" : "nao")}");
    if (bateu) break;
}

Console.WriteLine("\n== 4. sal ==");
foreach (var nome in new[] { "davi", "rebeca" })
{
    string sal = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
    Console.WriteLine($"{nome};{Curto(sal)};{Curto(Sha(sal + Senha))}");
}

Console.WriteLine("\n== 5. tempo de UM hash nesta maquina ==");
byte[] salBytes = RandomNumberGenerator.GetBytes(16);
byte[] senhaBytes = Encoding.UTF8.GetBytes(Senha);
double sha = Ms(100_000, () => SHA256.HashData(senhaBytes));
double pbkdf2 = Ms(5, () => Rfc2898DeriveBytes.Pbkdf2(
    senhaBytes, salBytes, 600_000, HashAlgorithmName.SHA256, 32));
double bcrypt = Ms(5, () => BCrypt.Net.BCrypt.HashPassword(Senha, 11));
double argon = Ms(5, () =>
{
    using var a = new Argon2id(senhaBytes)
    {
        Salt = salBytes,
        MemorySize = 19_456, // KiB = 19 MiB
        Iterations = 2,
        DegreeOfParallelism = 1
    };
    a.GetBytes(32);
});
Console.WriteLine($"SHA-256          {sha:F4} ms");
Console.WriteLine($"PBKDF2 600 mil   {pbkdf2:F0} ms");
Console.WriteLine($"bcrypt custo 11  {bcrypt:F0} ms");
Console.WriteLine($"Argon2id 19 MiB  {argon:F0} ms");

Console.WriteLine("\n== 6. bcrypt guarda o sal junto ==");
string guardado = BCrypt.Net.BCrypt.HashPassword(Senha, 11);
Console.WriteLine(guardado);
Console.WriteLine($"netrunner  {BCrypt.Net.BCrypt.Verify(Senha, guardado)}");
Console.WriteLine($"netrunner1 {BCrypt.Net.BCrypt.Verify("netrunner1", guardado)}");

Console.WriteLine("\n== 7. criptografar com RSA tem volta ==");
using var rsa = RSA.Create(2048);
byte[] cifrado = rsa.Encrypt(senhaBytes, RSAEncryptionPadding.OaepSHA256);
byte[] aberto = rsa.Decrypt(cifrado, RSAEncryptionPadding.OaepSHA256);
Console.WriteLine($"cifrado: {Curto(Convert.ToHexStringLower(cifrado))}");
Console.WriteLine($"aberto:  {Encoding.UTF8.GetString(aberto)}");

Console.WriteLine("\n== 8. chave publica: o site so confere ==");
using var aparelho = RSA.Create(2048); // chave privada fica aqui
using var site = RSA.Create();
site.ImportRSAPublicKey(aparelho.ExportRSAPublicKey(), out _);
byte[] desafio = RandomNumberGenerator.GetBytes(32);
byte[] assinatura = aparelho.SignData(
    desafio, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
bool vale = site.VerifyData(
    desafio, assinatura, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
bool valeDeNovo = site.VerifyData(
    RandomNumberGenerator.GetBytes(32), assinatura,
    HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
Console.WriteLine($"assinatura do desafio: {vale}");
Console.WriteLine($"mesma assinatura, outro desafio: {valeDeNovo}");
