# StandardPlugins

Plugin de comandos básicos para o [Jarvis](https://github.com/), feito com o SDK `Jarvis.PluginLibrary`.

## Comandos

Todos são somente leitura e não pedem confirmação.

| Comando | O que faz |
|---|---|
| `data_hora` | Data e hora atuais, com o dia da semana. |
| `espaco_em_disco` | Espaço livre e total dos discos. |
| `info_rede` | Estado da conexão e endereços IP locais. |
| `info_sistema` | Sistema operacional, nome da máquina, processadores, memória usada pelo Jarvis e tempo ligado. |

## Requisitos

- .NET 10 SDK
- `Jarvis.PluginLibrary` 1.0.0 (SDK versão 1)

## Compilar

```bash
dotnet publish -c Release -o out
```

A saída deve conter `StandardPlugins.dll` na raiz. O `PluginLibrary.dll` não vai junto: ele é fornecido pelo Jarvis (`ExcludeAssets="runtime"`).

## Publicar uma versão

O workflow `.github/workflows/release.yml` roda ao enviar uma tag `v*`:

```bash
git tag v1.0.0
git push origin v1.0.0
```

Ele compila, gera `StandardPlugins.zip`, cria o Release no GitHub e imprime o `manifest.json`, que deve ser enviado por PR ao registro `jarvis-plugins` em `plugins/StandardPlugins/manifest.json`.

## Licença

[MIT](LICENSE)
