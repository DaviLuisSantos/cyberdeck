# Como um sistema guarda a tua senha

Código do vídeo avulso sobre senhas, do canal [Davi Dev](https://www.youtube.com/@DaviDevRj).

Mostra, na ordem: texto puro, hash SHA-256, ataque por lista de senhas comuns, sal,
o tempo de um hash (SHA-256, PBKDF2, bcrypt e Argon2id), RSA e assinatura com chave pública.

```bash
dotnet run -c Release
```

É código didático. Num app de verdade, use a biblioteca de login do teu framework.
