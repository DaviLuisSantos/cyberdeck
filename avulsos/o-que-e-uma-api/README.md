# O que é uma API

Código do vídeo avulso do canal [Davi Dev](https://www.youtube.com/@DaviDevRj): consulta de CEP no [ViaCEP](https://viacep.com.br/).

Precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download). Nesta pasta:

```bash
dotnet run
```

Para testar os erros, troque o CEP na chamada de `BuscarRua`:

| Teste | Resultado |
|---|---|
| `01001000` | mostra a rua |
| `99999999` (não existe) | `Não deu pra achar a rua` |
| `0100100A` (com letra) | `Não deu pra achar a rua` |
| sem internet | o programa para com um erro |
