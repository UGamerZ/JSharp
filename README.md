# J#

**English** · [日本語](README.ja.md) · [Русский](README.ru.md)

J# is a C# dialect with Japanese grammar. Even the smallest program greets you, introduces itself and says thank you.

```jsh
今日は
TeaBreakと申します

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")いたします
}

ありがとうございました
```

The program asks `More tea?` if anyone has an empty cup. The particle `か` lets all three names share one comparison.

## Particles

| J# | C# | Meaning |
|---|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` | Share a type and initializer |
| `xもyさま >= 0` | `x >= 0 && y >= 0` | Both pass |
| `xかyさん == 0` | `x == 0 \|\| y == 0` | Either passes |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` | Swap values |
| `xsさんのうち(>= 60)だけ` | `xs.Where(x => x >= 60)` | Filter a sequence |

## Etiquette

Address variables with `さん` or the more respectful `さま`. Apologize every 20 lines, including blank lines and comments. Run `polish` with `--keigo` and by line 100 you’ll be apologizing for the time spent apologizing.

In [Boardroom.jsh](examples/Boardroom.jsh), the director is absent. The operator `ご不在なら` gives the chair to the office cat. Try `お言葉ですが(p){` to disagree politely or `お茶にします` to yield for tea.

[Language guide](docs/guide.en.md) · [Dictionary (570 entries)](docs/dictionary.en.md) · [21 examples](examples) · [Offline reference](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/reference.html) · [VS Code](.vscode/jsharp.code-snippets)

## Run a program

Extract the [archive for your platform](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0) and open a terminal in that folder. The .NET runtime is included. Scripts run with your permissions, so only run code you trust.

English is the default. Put `--lang ja` or `--lang ru` before a command to switch the compiler and Roslyn diagnostics. Set `JSHARP_LANG` to `en`, `ja` or `ru` to choose a default for your shell.

**Windows · PowerShell**

```powershell
.\jsharp.exe run examples\Boardroom.jsh
.\jsharp.exe --lang en check examples\Boardroom.jsh --keigo
```

**macOS · Linux**

```sh
./jsharp run examples/Boardroom.jsh
./jsharp --lang en check examples/Boardroom.jsh --keigo
```

To run from source, install [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) and use the repository root.

```sh
dotnet run --project src -- run examples/Boardroom.jsh
```

## [J# 0.7.0](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0)

| Platform | Intel / AMD (x64) | ARM64 |
|---|---|---|
| Windows | [ZIP](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-win-x64.zip) | [ZIP](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-win-arm64.zip) |
| macOS | [Intel](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-osx-x64.tar.gz) | [Apple silicon](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-osx-arm64.tar.gz) |
| Linux · glibc | [tar.gz](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-linux-x64.tar.gz) | [tar.gz](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-linux-arm64.tar.gz) |

[SHA-256](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/SHA256SUMS.txt) · [Release notes](RELEASE.md) · [Compiler](src) · [Tests](tests/test_cli.py)
