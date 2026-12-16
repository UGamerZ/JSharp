# J#

[English](README.en.md) · [日本語](README.ja.md) · [Русский](README.ru.md)

A C# dialect with Japanese grammar.<br>
日本語の文法を取り入れた C# 方言です。<br>
Диалект C# с японской грамматикой.

```jsh
今日は
TeaBreakです

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")ます
}

ありがとうございました
```

The program prints `More tea?` if anyone has an empty cup.<br>
誰か一人でもお茶がなくなると、`More tea?` と表示します。<br>
Если хотя бы у одного гостя закончился чай, программа выведет `More tea?`.

## Particles · 助詞 · Частицы

| J# | C# | English · 日本語 · Русский |
|---|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` | Share a type · 型を共有 · Общий тип |
| `xもyさん >= 0` | `x >= 0 && y >= 0` | Both · 両方 · Оба |
| `xかyさん == 0` | `x == 0 \|\| y == 0` | Either · いずれか · Хотя бы один |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` | Swap · 交換 · Обмен |
| `xsさんのうち(>= 60)だけ` | `xs.Where(x => x >= 60)` | Filter · 絞り込み · Отбор |

## Grammar · 文法 · Грамматика

Start with `今日は`, introduce the program with `です` and close with `ありがとうございました`. The compiler expects an apology every 20 lines.<br>
`今日は` で始め、`です` で名乗り、最後に `ありがとうございました` と書きます。20 行ごとにおわびが必要です。<br>
Начните с `今日は`, представьтесь через `です` и завершите программу словом `ありがとうございました`. Каждые 20 строк компилятор ждёт извинения.

| | Grammar · 文法 · Грамматика | Dictionary · 辞書 · Словарь |
|---|---|---|
| English | [17 chapters](README.en.md) | [555 entries](docs/dictionary.en.md) |
| 日本語 | [全 17 章](README.ja.md) | [555 項目](docs/dictionary.ja.md) |
| Русский | [17 разделов](README.ru.md) | [555 статей](docs/dictionary.ru.md) |

[20 examples · サンプル · Примеры](examples)　·　[Offline HTML · オフライン版 · Справочник](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/reference.html)　·　[VS Code](.vscode/jsharp.code-snippets)

## [J# 0.5.0](https://github.com/UGamerZ/JSharp/releases/tag/v0.5.0)

| Platform | x64 | ARM64 |
|---|---|---|
| Windows | [ZIP · Intel / AMD](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/JSharp-0.5.0-win-x64.zip) | [ZIP · Arm](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/JSharp-0.5.0-win-arm64.zip) |
| macOS | [tar.gz · Intel](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/JSharp-0.5.0-osx-x64.tar.gz) | [tar.gz · Apple silicon](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/JSharp-0.5.0-osx-arm64.tar.gz) |
| Linux · glibc | [tar.gz · Intel / AMD](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/JSharp-0.5.0-linux-x64.tar.gz) | [tar.gz · Arm](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/JSharp-0.5.0-linux-arm64.tar.gz) |

[SHA-256](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/SHA256SUMS.txt)　·　[Release notes · リリースノート · О релизе](RELEASE.md)

Extract the entire archive. The runtime is included. Run only trusted scripts.<br>
すべて展開してください。ランタイムは同梱されています。信頼できるスクリプトのみ実行してください。<br>
Распакуйте архив целиком. Среда выполнения уже внутри. Запускайте только доверенные скрипты.

**Windows · PowerShell**

```powershell
.\jsharp.exe run examples\Hello.jsh
.\jsharp.exe words --en WriteLine
```

**macOS · Linux**

```sh
./jsharp run examples/Hello.jsh
./jsharp emit examples/Checks.jsh
```

## From source · ソースから実行 · Из исходников

[.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) · Python 3.9+ (tests / テスト / тесты)

```sh
dotnet run --project src -- run examples/Hello.jsh
python3 tests/test_cli.py -v
python3 tools/build_docs.py
python3 tools/package.py --rid linux-x64
```

[Compiler · コンパイラー · Компилятор](src)　·　[Grammar · 文法 · Грамматика](tools/guide.txt)　·　[Lexicon · 語彙 · Лексика](src/Vocabulary.txt)
