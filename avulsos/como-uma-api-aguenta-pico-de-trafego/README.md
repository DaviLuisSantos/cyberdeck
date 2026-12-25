# Como uma API aguenta pico de tráfego

Código do vídeo avulso do canal [Davi Dev](https://www.youtube.com/@DaviDevRj): uma API de pedidos com cache, rate limiter e fila em memória.

O banco e o e-mail são **simulados** (esperas com `Task.Delay`). O teste mostra o comportamento sob carga, não quanto uma API real aguenta.

Precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download). Nesta pasta, num terminal:

```bash
dotnet run -c Release --project api --urls http://localhost:5080
```

Em outro:

```bash
dotnet run -c Release --project carga             # 200 pedidos, cache vazio
dotnet run -c Release --project carga -- quente   # 200 pedidos, cache já preenchido
dotnet run -c Release --project carga -- pedido   # faz um pedido (202, e-mail depois)
```

Reinicie a API antes de cada teste, para zerar o cache e o limite. Para desligar as peças, acrescente `-- --cache=false --limite=false` ao comando da API.

## Medido em 25/12/2026

Máquina de 4 núcleos, API e teste nela mesma, três rodadas. Os tempos mudam de máquina para máquina.

| Cenário | Respostas boas | Barradas (429) | Idas ao banco | Tempo médio |
|---|---|---|---|---|
| Sem cache, sem limite | 200 | 0 | 200 | ~1,1 s |
| Cache preenchido, sem limite | 200 | 0 | 0 | ~30 ms |
| Cache preenchido e limite | 99 | 101 | 0 | 8 a 33 ms |
| Cache **vazio** e limite | 100 | 100 | 100 | ~0,6 s |

No cenário com cache preenchido, o pedido que preenche o cache também conta no limite.

A última linha: `GetOrCreateAsync` não segura os pedidos que chegam juntos, então todos os que passaram do limite foram ao banco.
