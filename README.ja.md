# J#

[English](README.md) · **日本語** · [Русский](README.ru.md)

J# は日本語の文法を取り入れた C# 方言です。どんなに短いプログラムでも、あいさつをして名乗り、最後にお礼を言います。

[言語ガイド](docs/guide.ja.md) · [辞書（570 項目）](docs/dictionary.ja.md) · [サンプル 21 本](examples) · [オフライン版](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/reference.html) · [VS Code](.vscode/jsharp.code-snippets)

```jsh
今日は
TeaBreakと申します

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")いたします
}

ありがとうございました
```

Mia のカップが空なので `More tea?` と表示します。二つの `か` をどちらも `も` に替えると、**3 人全員**のカップが空のときだけ表示します。

型と波括弧は C# と同じです。`intのamyとleoとmiaは2と1と0です` では、`の` が型と名前をつなぎ、`と` が名前や値を並べ、`は` が左から順に値を割り当てます。

## 一つの比較でまとめて判定

名前を並べるときは `と`、すべてが条件を満たす場合は `も`、一つでも満たせばよい場合は `か` を使います。末尾の `さん` 一つで全員を呼べます。

| J# | C# |
|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` |
| `firstとsecondさんでSing()ます` | `first.Sing(); second.Sing();` |
| `xもyさん >= 0` | `x >= 0 && y >= 0` |
| `xかyさん == 0` | `x == 0 \|\| y == 0` |
| `codeさん == 200か201か204` | `code == 200 \|\| code == 201 \|\| code == 204` |

`Read() == 200か201か204` で `Read()` を呼ぶのは **1 回だけ**です。一致した時点で比較を終えます。[Checks.jsh](examples/Checks.jsh) と [Duet.jsh](examples/Duet.jsh) もお試しください。

## 主語を省く

日本語の会話と同じように、何について話しているか分かれば主語を省けます。次のループでは `でOwner` と `でTea` が処理中のカップのフィールドを指します。

```jsh
今日は
Refillです

classのCup{
    公開 stringのOwnerです
    公開 intのTeaは0です
}

varのfirstとsecondは新しいCup()です
firstとsecondさんでOwnerは"Amy"と"Leo"です
firstとsecondさんを一つずつ{
    でTea += 1です
    コンソールで一行出力(でOwner + " + " + でTea)ます
}
ありがとうございました
```

どちらのカップにもお茶が 1 杯ずつ入ります。ループの外では `firstさんについて{` で話題を指定し、`それさん` でそのオブジェクト自体を参照できます。内側のブロックを抜けると元の話題に戻ります。[主語の省略について](docs/guide.ja.md#topic)

## 一つの式で絞り込み、変換、順位付け

60 点以上の得点だけを残し、それぞれに 5 点を足して上位 3 件を取り出します。結果は `100, 85, 75` です。

```jsh
今日は
TopThreeです
int[]のscoresは[80, 45, 65, 95, 70]です
varのtopはscoresさんのうち(>= 60)だけを(+ 5)にしての上位3件です
コンソールで一行出力(stringで結合(", ", topさん))ます
ありがとうございました
```

`top` を定義する行は次の LINQ クエリに変換されます。

```csharp
var top = scores.Where(それ => それ >= 60)
                .Select(それ => それ + 5)
                .OrderDescending()
                .Take(3);
```

- [Grades](examples/Grades.jsh) は `ごとに` で得点を合格と再試験に分けます。
- [Leaderboard](examples/Leaderboard.jsh) は `を一緒に` で名前と得点を組にし、`に変換できたら` で数値に変換できたものだけを扱います。
- [Matcha](examples/Matcha.jsh) は `を2つずつ` でお客さんを 2 人ずつに分け、`帰りに` でブロックを抜けるときにあいさつします。

## 礼儀もコンパイラーが確認します

文末は `です`、単独の呼び出しは `ます` で締めます。かしこまった席では `でございます`、`いたします`、敬称の `さま` も使えます。[Boardroom.jsh](examples/Boardroom.jsh) の議長はオフィスの猫です。

| J# | 動作 |
|---|---|
| `directorさま ご不在なら "The office cat"` | 部長が不在（`null`）なら猫に任せます。 |
| `お言葉ですが(pさん){` | `if (!p)` で丁寧に反論します。 |
| `お茶にします` | `await Task.Yield()` でほかの処理に順番を譲ります。 |
| `次の方、お願いします` | `continue` で次の方をお呼びします。 |
| `本日はここまでです` | `break` で閉会します。 |

**20 行ごとにお詫びを。** 空行もコメントも数えます。`polish` はお詫びを自動で挿入します。`--keigo` を付けると、100 行目にはお詫びにかかった時間までお詫びします。`check` に `--keigo` を付けると、スクリプトを実行せずに報告書を発行します。

```text
㊞ Boardroom · 敬称 6 回 · お詫び 1 回 · お茶 1 回
コンパイラーにもお茶を一杯。お砂糖は結構です。
```

## 実行方法

[お使いの環境に合ったアーカイブ](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0)を展開し、そのフォルダーでターミナルを開きます。.NET ランタイムは同梱されています。利用者の権限で動作するため、信頼できるコードだけを実行してください。

表示言語の既定値は英語です。コマンドの前に `--lang ja` を付けると、コンパイラーと Roslyn の診断が日本語になります。環境変数 `JSHARP_LANG` に `ja`、`en`、`ru` のいずれかを設定すると、シェルの既定値を変更できます。

`emit` で Roslyn に渡される C# を確認できます。[5 段階のお詫び](docs/guide.ja.md#keigo)を試すには、`polish` の出力を別のファイルに保存してください。

**Windows · PowerShell**

```powershell
.\jsharp.exe run examples\Boardroom.jsh
.\jsharp.exe --lang ja check examples\Boardroom.jsh --keigo
.\jsharp.exe emit examples\Checks.jsh
.\jsharp.exe polish examples\Kissa.jsh --keigo > Polite.jsh
```

**macOS · Linux**

```sh
./jsharp run examples/Boardroom.jsh
./jsharp --lang ja check examples/Boardroom.jsh --keigo
./jsharp emit examples/Checks.jsh
./jsharp polish examples/Kissa.jsh --keigo > Polite.jsh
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
