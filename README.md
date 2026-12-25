# Cyberdeck

App de terminal em C# construído ao longo da playlist **Do zero ao cyberdeck**, do canal [Davi Dev](https://www.youtube.com/@DaviDevRj).

Cada episódio acrescenta um módulo ao deck. Os episódios 1 e 2 são de conceito; o código começa no episódio 3.

## Como rodar

Precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download).

```bash
cd Cyberdeck
dotnet run
```

O código mostrado em cada vídeo fica em `exemplos/`, um arquivo por episódio. Para rodar um deles, da raiz do repo:

```bash
dotnet run exemplos/ep04-variavel.cs
```

## Com Docker

Código do vídeo avulso sobre Docker. Não precisa do SDK do .NET, só do Docker. De dentro de `Cyberdeck/`:

```bash
docker compose run --rm deck
```

A contagem de boots fica num volume, então sobrevive ao container apagado. `docker compose down -v` apaga o volume junto.

## Episódios

| Ep. | Vídeo | O que entrou no deck |
|---|---|---|
| 1 | [O que é programar, de verdade](https://youtu.be/7QjNabvuvyU) | (conceito) |
| 2 | [Como o computador entende o seu código](https://youtu.be/nLxMULti6ts) | (conceito) |
| 3 | Seu primeiro programa em C# | tela de boot |
| 4 | O que é uma variável em programação | ficha do netrunner (nome, nível, RAM) e o ataque que gasta RAM |
| 5 | O que são tipos de dados | cada campo no tipo certo (temperatura, saldo, conectado) |
| 6 | O que são operadores e como o código faz conta | painel de RAM (custo, sobra, uso, quantos cabem) |
| 7 | O que é uma string e como o código trabalha com texto | o terminal reconhece comando digitado torto (limpar, comparar, montar) |
| 8 | Lendo o que o usuário digita (e por que `Parse` quebra) | o deck lê o comando digitado |
| 9 | Como o código toma decisões com `if` e `else` | o deck recusa pedido ruim, recua diante do ICE e só ataca quando pode |
| 10 | Quando trocar o `if` pelo `switch` | `enum` dá nome aos comandos e o `switch` é o menu do deck |
