# J#

**English** · [日本語](README.ja.md) · [Русский](README.ru.md)

J# is a C# dialect with Japanese grammar. Even the smallest program greets you, introduces itself and says thank you.

[Language guide](docs/guide.en.md) · [Dictionary (570 entries)](docs/dictionary.en.md) · [21 examples](examples) · [Offline reference](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/reference.html) · [VS Code](.vscode/jsharp.code-snippets)

```jsh
今日は
TeaBreakと申します

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")いたします
}

ありがとうございました
```

Mia’s cup is empty, so this prints `More tea?`. Change both `か` particles to `も` and the question appears only if **all three** cups are empty.

J# keeps C# types and braces. In `intのamyとleoとmiaは2と1と0です`, `の` connects the type to the names, `と` joins the lists and `は` assigns the values in order.

## One comparison, many names

Use `と` to list names, `も` to require every match and `か` to accept any match. A single `さん` at the end addresses the whole group.

| J# | C# |
|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` |
| `firstとsecondさんでSing()ます` | `first.Sing(); second.Sing();` |
| `xもyさん >= 0` | `x >= 0 && y >= 0` |
| `xかyさん == 0` | `x == 0 \|\| y == 0` |
| `codeさん == 200か201か204` | `code == 200 \|\| code == 201 \|\| code == 204` |

In `Read() == 200か201か204`, J# calls `Read()` **once**. Comparisons stop at the first match. Try [Checks.jsh](examples/Checks.jsh) or [Duet.jsh](examples/Duet.jsh).

## Drop the subject

J# borrows a habit from Japanese. Once the topic is clear, you can leave it out. In the loop below, `でOwner` and `でTea` refer to the current cup.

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

Each cup gets one refill. Outside a loop, set the topic with `firstさんについて{`. Use `それさん` for the object itself. Nested blocks restore the previous topic on exit. [More on context](docs/guide.en.md#topic)

## Filter, transform and rank in one expression

Keep scores of at least 60, add five points to each and take the top three. The result is `100, 85, 75`.

```jsh
今日は
TopThreeです
int[]のscoresは[80, 45, 65, 95, 70]です
varのtopはscoresさんのうち(>= 60)だけを(+ 5)にしての上位3件です
コンソールで一行出力(stringで結合(", ", topさん))ます
ありがとうございました
```

The compiler translates the line that defines `top` into this LINQ query.

```csharp
var top = scores.Where(それ => それ >= 60)
                .Select(それ => それ + 5)
                .OrderDescending()
                .Take(3);
```

- [Grades](examples/Grades.jsh) groups scores by pass or retry with `ごとに`.
- [Leaderboard](examples/Leaderboard.jsh) pairs names and scores with `を一緒に`, then uses `に変換できたら` to skip invalid numbers.
- [Matcha](examples/Matcha.jsh) pairs guests with `を2つずつ` and uses `帰りに` to defer the farewell until the block ends.

## The compiler checks your manners

End a statement with `です` and a standalone call with `ます`. For a formal meeting, use `でございます`, `いたします` and the honorific `さま`. In [Boardroom.jsh](examples/Boardroom.jsh), the office cat chairs the meeting.

| J# | What happens |
|---|---|
| `directorさま ご不在なら "The office cat"` | The cat takes over if the director is `null`. |
| `お言葉ですが(pさん){` | Politely disagree with `if (!p)`. |
| `お茶にします` | Take a tea break with `await Task.Yield()`. |
| `次の方、お願いします` | Call the next speaker with `continue`. |
| `本日はここまでです` | Adjourn with `break`. |

**Apologize every 20 lines.** Blank lines and comments count. `polish` inserts the apologies. With `--keigo`, by line 100 the program apologizes for the time spent apologizing. `check` with `--keigo` issues a report without running the script.

```text
㊞ Boardroom · Honorifics 6 · Apologies 1 · Tea breaks 1
The compiler would also like tea. No sugar, please.
```

## Run a program

Extract the [archive for your platform](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0) and open a terminal in that folder. The .NET runtime is included. Scripts run with your permissions, so only run code you trust.

English is the default. Put `--lang ja` or `--lang ru` before a command to switch the compiler and Roslyn diagnostics. Set `JSHARP_LANG` to `en`, `ja` or `ru` to choose a default for your shell.

Use `emit` to see the C# that J# sends to Roslyn. To try [the five levels of apology](docs/guide.en.md#keigo), redirect `polish` to a new file.

**Windows · PowerShell**

```powershell
.\jsharp.exe run examples\Boardroom.jsh
.\jsharp.exe --lang en check examples\Boardroom.jsh --keigo
.\jsharp.exe emit examples\Checks.jsh
.\jsharp.exe polish examples\Kissa.jsh --keigo > Polite.jsh
```

**macOS · Linux**

```sh
./jsharp run examples/Boardroom.jsh
./jsharp --lang en check examples/Boardroom.jsh --keigo
./jsharp emit examples/Checks.jsh
./jsharp polish examples/Kissa.jsh --keigo > Polite.jsh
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
