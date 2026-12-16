![J# — 今日は · A polite C# dialect](docs/banner.svg)

<p align="center">
  <a href="README.en.md"><strong>English</strong></a>　·　
  <a href="README.ja.md"><strong>日本語</strong></a>　·　
  <a href="README.ru.md"><strong>Русский</strong></a>　｜　
  <a href="https://github.com/UGamerZ/JSharp/releases/tag/v0.5.0"><strong>↓ v0.5.0</strong></a>
</p>

**J#** is a tiny C# dialect with Japanese grammar. Greet the reader, introduce your program and apologize every 20 lines. The compiler checks your manners.

**J#** は日本語の文法を取り入れた小さな C# 方言です。あいさつと自己紹介を忘れずに、20 行ごとにおわびを。礼儀もコンパイラーが確認します。

**J#** — диалект C# с японской грамматикой. Поздоровайтесь, представьтесь и извиняйтесь каждые 20 строк. За вежливостью следит компилятор.

```jsh
今日は
TeaBreakです

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")ます
}

ありがとうございました
```

| J# | C# | English · 日本語 · Русский |
|---|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` | Share a type · 型を共有 · Общий тип |
| `xもyさん >= 0` | `x >= 0 && y >= 0` | Both · 両方 · Оба |
| `xかyさん == 0` | `x == 0 \|\| y == 0` | Either · いずれか · Хотя бы один |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` | Swap · 交換 · Обмен |
| `xsさんのうち(>= 60)だけ` | `xs.Where(x => x >= 60)` | Filter · 絞り込み · Отбор |

## Download · ダウンロード · Скачать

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

## Explore · 学ぶ · Изучить

| | 17 | 555 |
|---|---|---|
| English | [Chapters](README.en.md) | [Dictionary entries](docs/dictionary.en.md) |
| 日本語 | [ガイド](README.ja.md) | [辞書](docs/dictionary.ja.md) |
| Русский | [Разделы руководства](README.ru.md) | [Статьи словаря](docs/dictionary.ru.md) |

[20 examples · サンプル · Примеры](examples)　·　[Offline HTML · オフライン版 · Справочник](https://github.com/UGamerZ/JSharp/releases/download/v0.5.0/reference.html)　·　[VS Code](.vscode/jsharp.code-snippets)

## From source · ソースから実行 · Из исходников

[.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) · Python 3.9+ (tests / テスト / тесты)

```sh
dotnet run --project src -- run examples/Hello.jsh
python3 tests/test_cli.py -v
python3 tools/build_docs.py
python3 tools/package.py --rid linux-x64
```

[Compiler · コンパイラー · Компилятор](src)　·　[Grammar · 文法 · Грамматика](tools/guide.txt)　·　[Lexicon · 語彙 · Лексика](src/Vocabulary.txt)
