# J#

[English](README.md) · **日本語** · [Русский](README.ru.md)

J# は日本語の文法を取り入れた C# 方言です。どんなに短いプログラムでも、あいさつをして名乗り、最後にお礼を言います。

```jsh
今日は
TeaBreakと申します

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")いたします
}

ありがとうございました
```

誰か一人でもお茶がなくなると、`More tea?` と尋ねます。助詞 `か` を使うと、3 人分の比較を一度に書けます。

## 助詞

| J# | C# | 意味 |
|---|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` | 型と初期値を共有 |
| `xもyさま >= 0` | `x >= 0 && y >= 0` | 両方が成立 |
| `xかyさん == 0` | `x == 0 \|\| y == 0` | いずれかが成立 |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` | 値を交換 |
| `xsさんのうち(>= 60)だけ` | `xs.Where(x => x >= 60)` | 絞り込み |

## 礼儀

変数には `さん`、さらに丁寧に呼ぶ場合は `さま` を付けます。空行やコメントを含めて 20 行ごとにお詫びが必要です。`polish` に `--keigo` を付けると、100 行目にはお詫びにかかった時間までお詫びします。

[Boardroom.jsh](examples/Boardroom.jsh) では部長が不在なので、`ご不在なら` で猫に議長を任せます。反論するときは `お言葉ですが(p){`、ひと息入れたいときは `お茶にします` をどうぞ。

[言語ガイド](docs/guide.ja.md) · [辞書（570 項目）](docs/dictionary.ja.md) · [サンプル 21 本](examples) · [オフライン版](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/reference.html) · [VS Code](.vscode/jsharp.code-snippets)

## 実行方法

[お使いの環境に合ったアーカイブ](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0)を展開し、そのフォルダーでターミナルを開きます。.NET ランタイムは同梱されています。利用者の権限で動作するため、信頼できるコードだけを実行してください。

表示言語の既定値は英語です。コマンドの前に `--lang ja` を付けると、コンパイラーと Roslyn の診断が日本語になります。環境変数 `JSHARP_LANG` に `ja`、`en`、`ru` のいずれかを設定すると、シェルの既定値を変更できます。

**Windows · PowerShell**

```powershell
.\jsharp.exe run examples\Boardroom.jsh
.\jsharp.exe --lang ja check examples\Boardroom.jsh --keigo
```

**macOS · Linux**

```sh
./jsharp run examples/Boardroom.jsh
./jsharp --lang ja check examples/Boardroom.jsh --keigo
```

ソースから実行する場合は [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) をインストールし、リポジトリのルートで実行します。

```sh
dotnet run --project src -- run examples/Boardroom.jsh
```

## [J# 0.7.0](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0)

| 環境 | Intel / AMD (x64) | ARM64 |
|---|---|---|
| Windows | [ZIP](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-win-x64.zip) | [ZIP](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-win-arm64.zip) |
| macOS | [Intel](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-osx-x64.tar.gz) | [Apple silicon](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-osx-arm64.tar.gz) |
| Linux · glibc | [tar.gz](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-linux-x64.tar.gz) | [tar.gz](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-linux-arm64.tar.gz) |

[SHA-256](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/SHA256SUMS.txt) · [リリースノート](RELEASE.md) · [コンパイラー](src) · [テスト](tests/test_cli.py)
