# J#

[English](README.md) · [日本語](README.ja.md) · **Русский**

J# — диалект C# с японской грамматикой. Даже самая короткая программа здоровается, представляется и благодарит собеседника.

```jsh
今日は
TeaBreakと申します

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")いたします
}

ありがとうございました
```

Программа спросит `More tea?`, если хотя бы у одного гостя закончился чай. Благодаря частице `か` одно сравнение относится ко всем трём именам.

## Частицы

| J# | C# | Значение |
|---|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` | Общие тип и начальное значение |
| `xもyさま >= 0` | `x >= 0 && y >= 0` | Выполнено для обоих |
| `xかyさん == 0` | `x == 0 \|\| y == 0` | Выполнено хотя бы для одного |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` | Обмен значениями |
| `xsさんのうち(>= 60)だけ` | `xs.Where(x => x >= 60)` | Отбор элементов |

## Этикет

Обращайтесь к переменным через `さん` или более почтительное `さま`. Извиняйтесь каждые 20 строк, считая пустые строки и комментарии. С `polish --keigo` к сотой строке вы будете извиняться за время, потраченное на извинения.

В [Boardroom.jsh](examples/Boardroom.jsh) директор отсутствует. Оператор `ご不在なら` передаёт председательство офисному коту. Чтобы вежливо возразить, напишите `お言葉ですが(p){`, а для перерыва на чай — `お茶にします`.

[Руководство](docs/guide.ru.md) · [Словарь (570 статей)](docs/dictionary.ru.md) · [21 пример](examples) · [Офлайн-справочник](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/reference.html) · [VS Code](.vscode/jsharp.code-snippets)

## Запуск

Распакуйте [архив для вашей платформы](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0) и откройте терминал в этой папке. Среда .NET уже внутри. Запускайте только доверенные скрипты, они выполняются с вашими правами.

По умолчанию компилятор отвечает на английском. Добавьте `--lang ru` перед командой для русских сообщений J# и Roslyn. Переменная окружения `JSHARP_LANG` задаёт язык для всей сессии. Доступны `en`, `ja` и `ru`.

**Windows · PowerShell**

```powershell
.\jsharp.exe run examples\Boardroom.jsh
.\jsharp.exe --lang ru check examples\Boardroom.jsh --keigo
```

**macOS · Linux**

```sh
./jsharp run examples/Boardroom.jsh
./jsharp --lang ru check examples/Boardroom.jsh --keigo
```

Для запуска из исходников установите [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) и выполните команду в корне репозитория.

```sh
dotnet run --project src -- run examples/Boardroom.jsh
```

## [J# 0.7.0](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0)

| Платформа | Intel / AMD (x64) | ARM64 |
|---|---|---|
| Windows | [ZIP](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-win-x64.zip) | [ZIP](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-win-arm64.zip) |
| macOS | [Intel](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-osx-x64.tar.gz) | [Apple silicon](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-osx-arm64.tar.gz) |
| Linux · glibc | [tar.gz](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-linux-x64.tar.gz) | [tar.gz](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/JSharp-0.7.0-linux-arm64.tar.gz) |

[SHA-256](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/SHA256SUMS.txt) · [О релизе](RELEASE.md) · [Компилятор](src) · [Тесты](tests/test_cli.py)
