# J# 0.6.0 · 敬語

[English](https://github.com/UGamerZ/JSharp/blob/v0.6.0/docs/guide.en.md#keigo) · [日本語](https://github.com/UGamerZ/JSharp/blob/v0.6.0/docs/guide.ja.md#keigo) · [Русский](https://github.com/UGamerZ/JSharp/blob/v0.6.0/docs/guide.ru.md#keigo)

```jsh
今日は
Boardroomと申します
stringのdirectorはnullでございます
stringのchairはdirectorさま ご不在なら "The office cat"でございます
コンソールで一行出力(chairさま + " will chair the meeting.")いたします
ありがとうございました
```

## English

The director is absent, so the office cat takes the chair. Run `Boardroom.jsh` to see who signs the minutes.

- Introduce yourself with `と申します`, address variables with `さま` and disagree with `お言葉ですが`.
- Take a tea break with `お茶にします`. It yields control with `await Task.Yield()`.
- `polish` still inserts the standard apology every 20 lines. Add `--keigo` for five increasingly elaborate apologies. By line 100 the program apologizes for the time it took to apologize.
- `check` with `--keigo en` issues an etiquette report without running the script. A three-line greeting, introduction and farewell now compile on their own.

## 日本語

部長がご不在のため、猫が議長を務めます。議事録に誰が判を押すかは `Boardroom.jsh` を実行してお確かめください。

- `と申します` で名乗り、変数には `さま` を付け、反論するときは `お言葉ですが` を使えます。
- `お茶にします` は `await Task.Yield()` でほかの処理に実行を譲ります。
- `polish` は従来どおり 20 行ごとにお詫びを挿入します。`--keigo` を付けると 5 段階で丁寧になり、100 行目にはお詫びにかかった時間までお詫びします。
- `check` に `--keigo ja` を付けると、スクリプトを実行せずに礼儀の報告書を発行します。あいさつ、自己紹介、お礼の 3 行だけでもコンパイルできます。

## Русский

Директор отсутствует, поэтому председательствует офисный кот. Запустите `Boardroom.jsh`, чтобы узнать, кто заверит протокол.

- Представляйтесь через `と申します`, обращайтесь к переменным через `さま` и вежливо возражайте через `お言葉ですが`.
- Команда `お茶にします` объявляет перерыв на чай и уступает управление через `await Task.Yield()`.
- Обычный `polish` по-прежнему вставляет извинения каждые 20 строк. С `--keigo` они проходят пять стадий. На сотой строке программа извиняется за время, потраченное на извинения.
- Команда `check` с флагом `--keigo ru` выдаёт отчёт об этикете без запуска скрипта. Теперь можно написать программу из приветствия, представления и благодарности.

### Windows · PowerShell

```powershell
.\jsharp.exe run examples\Boardroom.jsh
.\jsharp.exe check examples\Boardroom.jsh --keigo en
```

### Linux · macOS

```sh
./jsharp run examples/Boardroom.jsh
./jsharp check examples/Boardroom.jsh --keigo en
./jsharp polish examples/Kissa.jsh --keigo > Polite.jsh
```

| Platform | Intel / AMD | Arm / Apple silicon |
|---|---|---|
| Windows | `win-x64.zip` | `win-arm64.zip` |
| macOS | `osx-x64.tar.gz` | `osx-arm64.tar.gz` |
| Linux (glibc) | `linux-x64.tar.gz` | `linux-arm64.tar.gz` |

Extract the entire archive. Only run trusted scripts. Windows and macOS builds have no publisher signature or notarization. Diagnostics are mainly in Russian.

すべて展開し、信頼できるスクリプトだけを実行してください。Windows 版と macOS 版には発行元の署名や公証がありません。診断は主にロシア語です。

Распакуйте архив целиком. Запускайте только доверенные скрипты. У сборок Windows и macOS нет подписи издателя и нотариализации. Диагностика в основном на русском.
