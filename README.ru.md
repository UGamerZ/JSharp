# J#

[English](README.md) · [日本語](README.ja.md) · **Русский**

J# — диалект C# с японской грамматикой. Даже самая короткая программа здоровается, представляется и благодарит собеседника.

[Руководство](docs/guide.ru.md) · [Словарь (570 статей)](docs/dictionary.ru.md) · [21 пример](examples) · [Офлайн-справочник](https://github.com/UGamerZ/JSharp/releases/download/v0.7.0/reference.html) · [VS Code](.vscode/jsharp.code-snippets)

```jsh
今日は
TeaBreakと申します

intのamyとleoとmiaは2と1と0です
(amyかleoかmiaさん == 0)だったら{
    コンソールで一行出力("More tea?")いたします
}

ありがとうございました
```

У Мии пустая чашка, поэтому программа печатает `More tea?`. Замените обе частицы `か` на `も`, и вопрос прозвучит, только если пусты **все три** чашки.

Типы и фигурные скобки знакомы по C#. В строке `intのamyとleoとmiaは2と1と0です` частица `の` связывает тип с именами, `と` перечисляет имена и значения, а `は` присваивает их по порядку.

## Одно сравнение на всех

Частица `と` перечисляет имена, `も` требует совпадения для всех, а `か` — хотя бы для одного. Одного обращения `さん` в конце хватает на всю группу.

| J# | C# |
|---|---|
| `intのxとyは0です` | `int x = 0, y = 0;` |
| `xとyさんはyとxさんです` | `(x, y) = (y, x);` |
| `firstとsecondさんでSing()ます` | `first.Sing(); second.Sing();` |
| `xもyさん >= 0` | `x >= 0 && y >= 0` |
| `xかyさん == 0` | `x == 0 \|\| y == 0` |
| `codeさん == 200か201か204` | `code == 200 \|\| code == 201 \|\| code == 204` |

В выражении `Read() == 200か201か204` функция `Read()` вызывается **один раз**. Сравнения прекращаются при первом совпадении. Попробуйте [Checks.jsh](examples/Checks.jsh) и [Duet.jsh](examples/Duet.jsh).

## Когда можно опустить подлежащее

Как и в японской речи, подлежащее можно опустить, если оно понятно из контекста. В этом цикле `でOwner` и `でTea` относятся к той чашке, до которой дошла очередь.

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

Каждую чашку наполнят один раз. Вне цикла тему можно задать через `firstさんについて{`, а к самому объекту обратиться через `それさん`. После выхода из вложенного блока возвращается прежняя тема. [Подробнее о контексте](docs/guide.ru.md#topic)

## Отбор, пересчёт и рейтинг в одном выражении

Оставим оценки от 60 баллов, прибавим к каждой по пять и возьмём три лучших результата. Получится `100, 85, 75`.

```jsh
今日は
TopThreeです
int[]のscoresは[80, 45, 65, 95, 70]です
varのtopはscoresさんのうち(>= 60)だけを(+ 5)にしての上位3件です
コンソールで一行出力(stringで結合(", ", topさん))ます
ありがとうございました
```

Строку с `top` компилятор переводит в такой запрос LINQ.

```csharp
var top = scores.Where(それ => それ >= 60)
                .Select(それ => それ + 5)
                .OrderDescending()
                .Take(3);
```

- [Grades](examples/Grades.jsh) с помощью `ごとに` делит результаты на зачёт и пересдачу.
- [Leaderboard](examples/Leaderboard.jsh) связывает имена и результаты по позиции через `を一緒に`. В блок `に変換できたら` попадают только успешно разобранные числа.
- [Matcha](examples/Matcha.jsh) рассаживает гостей по двое через `を2つずつ` и откладывает прощание до выхода из блока через `帰りに`.

## За вежливостью следит компилятор

Завершайте утверждения на `です`, а самостоятельные вызовы на `ます`. На деловой встрече уместны `でございます`, `いたします` и почтительное обращение `さま`. Заседание в [Boardroom.jsh](examples/Boardroom.jsh) ведёт офисный кот.

| J# | Что происходит |
|---|---|
| `directorさま ご不在なら "The office cat"` | Если директор отсутствует (`null`), его заменяет кот. |
| `お言葉ですが(pさん){` | Вежливо возразить через `if (!p)`. |
| `お茶にします` | Уступить управление через `await Task.Yield()` на время чаепития. |
| `次の方、お願いします` | Пригласить следующего докладчика через `continue`. |
| `本日はここまでです` | Закрыть заседание через `break`. |

**Каждые 20 строк нужно извиняться.** Пустые строки и комментарии тоже считаются. Команда `polish` расставит извинения автоматически. С флагом `--keigo` на сотой строке программа извинится за время, потраченное на извинения. Команда `check` с тем же флагом выдаст отчёт без запуска скрипта.

```text
㊞ Boardroom · Обращений — 6, извинений — 1, чаепитий — 1
Компилятору тоже чай, пожалуйста. Без сахара.
```

## Запуск

Распакуйте [архив для вашей платформы](https://github.com/UGamerZ/JSharp/releases/tag/v0.7.0) и откройте терминал в этой папке. Среда .NET уже внутри. Запускайте только доверенные скрипты, они выполняются с вашими правами.

По умолчанию компилятор отвечает на английском. Добавьте `--lang ru` перед командой для русских сообщений J# и Roslyn. Переменная окружения `JSHARP_LANG` задаёт язык для всей сессии. Доступны `en`, `ja` и `ru`.

Команда `emit` покажет код C#, который J# передаёт Roslyn. Чтобы попробовать [пять степеней извинения](docs/guide.ru.md#keigo), направьте вывод `polish` в новый файл.

**Windows · PowerShell**

```powershell
.\jsharp.exe run examples\Boardroom.jsh
.\jsharp.exe --lang ru check examples\Boardroom.jsh --keigo
.\jsharp.exe emit examples\Checks.jsh
.\jsharp.exe polish examples\Kissa.jsh --keigo > Polite.jsh
```

**macOS · Linux**

```sh
./jsharp run examples/Boardroom.jsh
./jsharp --lang ru check examples/Boardroom.jsh --keigo
./jsharp emit examples/Checks.jsh
./jsharp polish examples/Kissa.jsh --keigo > Polite.jsh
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
