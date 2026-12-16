# J# 0.7.0 · English / 日本語 / Русский

[English](https://github.com/UGamerZ/JSharp/blob/v0.7.0/docs/guide.en.md#language) · [日本語](https://github.com/UGamerZ/JSharp/blob/v0.7.0/docs/guide.ja.md#language) · [Русский](https://github.com/UGamerZ/JSharp/blob/v0.7.0/docs/guide.ru.md#language)

## English

J# now speaks English by default. Choose Japanese or Russian for help, J# diagnostics, Roslyn errors, file messages, dictionary descriptions and etiquette reports.

Use `--lang en`, `--lang ja` or `--lang ru` before the command. Set `JSHARP_LANG` to choose a shell default. Arguments after the file name in `run` still belong to the script. The compiler preserves identifiers, source locations, error codes and program output.

## 日本語

J# の既定の表示言語は英語になりました。ヘルプ、J# と Roslyn の診断、ファイル関連のメッセージ、辞書の説明、礼儀の報告書を日本語またはロシア語で表示できます。

コマンドの前に `--lang ja`、`--lang en`、`--lang ru` のいずれかを指定してください。環境変数 `JSHARP_LANG` でシェルの既定値を設定できます。`run` のファイル名より後ろはスクリプトに渡されます。識別子、行番号、エラーコード、プログラムの出力は変わりません。

## Русский

По умолчанию J# теперь отвечает на английском. На русский и японский переведены справка, диагностика J# и Roslyn, сообщения о файлах, пояснения словаря и отчёты отдела этикета.

Поставьте `--lang ru`, `--lang ja` или `--lang en` перед командой. Переменная `JSHARP_LANG` задаёт язык для сессии. Аргументы после имени файла в `run` по-прежнему получает скрипт. Идентификаторы, номера строк, коды ошибок и вывод самой программы сохраняются.

### Windows · PowerShell

```powershell
.\jsharp.exe check examples\Hello.jsh
.\jsharp.exe --lang ja check examples\Boardroom.jsh --keigo
$env:JSHARP_LANG = "ru"
.\jsharp.exe --help
```

### Linux · macOS

```sh
./jsharp check examples/Hello.jsh
./jsharp --lang ja check examples/Boardroom.jsh --keigo
export JSHARP_LANG=ru
./jsharp --help
```

| Platform | Intel / AMD | Arm / Apple silicon |
|---|---|---|
| Windows | `win-x64.zip` | `win-arm64.zip` |
| macOS | `osx-x64.tar.gz` | `osx-arm64.tar.gz` |
| Linux (glibc) | `linux-x64.tar.gz` | `linux-arm64.tar.gz` |

Extract the entire archive, including the `ja` and `ru` folders. Windows and macOS builds have no publisher signature or notarization. Only run trusted scripts. Exceptions from scripts and .NET itself may use their own language.

`ja` と `ru` フォルダーを含めてすべて展開してください。Windows 版と macOS 版には発行元の署名や公証がありません。信頼できるスクリプトだけを実行してください。スクリプトや .NET 自体の例外は別の言語で表示される場合があります。

Распакуйте архив целиком, включая папки `ja` и `ru`. У сборок Windows и macOS нет подписи издателя и нотариализации. Запускайте только доверенные скрипты. Сообщения исключений из скриптов и самой среды .NET могут быть на другом языке.
