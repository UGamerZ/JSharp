# J# 0.5.0 · 今日は

**English** · [Guide](https://github.com/UGamerZ/JSharp/blob/v0.5.0/README.en.md)

Try `も` for all, `か` for any and `と` for lists. The compiler translates J# to C# with Roslyn and enforces a formal apology every 20 lines. The archive includes .NET 10, 20 examples and a searchable offline reference with 555 entries.

**日本語** · [ガイド](https://github.com/UGamerZ/JSharp/blob/v0.5.0/README.ja.md)

`も` はすべて、`か` はいずれか、`と` は列挙を表します。J# は Roslyn で C# に変換され、20 行ごとにおわびが必要です。.NET 10、20 本のサンプル、555 項目を検索できるオフライン辞書を同梱しています。

**Русский** · [Руководство](https://github.com/UGamerZ/JSharp/blob/v0.5.0/README.ru.md)

`も` проверяет все значения, `か` ищет хотя бы одно совпадение, `と` объединяет имена. Компилятор переводит J# в C# через Roslyn и требует извинения каждые 20 строк. В каждом архиве есть .NET 10, 20 примеров и офлайн-справочник с поиском по 555 статьям.

| Platform | Intel / AMD | Arm / Apple silicon |
|---|---|---|
| Windows | `win-x64.zip` | `win-arm64.zip` |
| macOS | `osx-x64.tar.gz` | `osx-arm64.tar.gz` |
| Linux (glibc) | `linux-x64.tar.gz` | `linux-arm64.tar.gz` |

### Quick start · 実行方法 · Запуск

Extract the full archive and open a terminal there. See `START.md` for instructions.<br>
すべて展開し、展開先でターミナルを開きます。詳細は `START.md` をご覧ください。<br>
Распакуйте архив целиком и откройте терминал в полученной папке. Подробности в `START.md`.

**Windows**
```powershell
.\jsharp.exe run examples\Hello.jsh
```

**macOS · Linux**
```sh
./jsharp run examples/Hello.jsh
```

### Notes · 注意点 · Ограничения

- J# supports a line-oriented subset of C#. Diagnostics are mainly in Russian. Scripts run with your permissions. Only run trusted code.
- J# は行単位で C# の一部に対応します。診断は主にロシア語です。利用者の権限で動作するため、信頼できるコードだけを実行してください。
- J# поддерживает построчное подмножество C#. Диагностика в основном на русском. Запускайте только доверенный код, он выполняется с вашими правами.

[GitHub Actions · Windows / macOS / Linux × x64 / ARM64](https://github.com/UGamerZ/JSharp/actions/runs/49899917741)

All six packaged compilers ran `Hello.jsh` and `Checks.jsh` and validated `Kissa.jsh`. Windows and macOS builds have no publisher signature or notarization.<br>
全 6 環境で配布用のコンパイラーを使って `Hello.jsh` と `Checks.jsh` を実行し、`Kissa.jsh` を検査しました。Windows 版と macOS 版には発行元の署名や公証がありません。<br>
На всех шести платформах запустили `Hello.jsh` и `Checks.jsh` и проверили `Kissa.jsh` с помощью компилятора из архива. У сборок Windows и macOS нет подписи издателя и нотариализации.
