# J# 0.7 · Polite C#

[J#](../README.md) · [Русский](guide.ru.md) · [English](guide.en.md) · [日本語](guide.ja.md)

[Offline reference](reference.html) · [Dictionary (570)](dictionary.en.md) · [Examples](#examples)

- [Polite C#](#start)
- [Compiler language](#language)
- [も and か · All or any](#checks)
- [Etiquette and lines](#etiquette)
- [The etiquette committee](#keigo)
- [Names, types and .NET](#names)
- [と · Lists of names](#groups)
- [When to omit the subject](#topic)
- [Access modifiers and classes](#access)
- [Operators and precedence](#arithmetic)
- [Conversions, calls and types](#types)
- [Branches and loops](#flow)
- [Patterns and switch expressions](#patterns)
- [Collection pipelines](#collections)
- [Zip, parse and lookup](#zip)
- [Functions, iterators and LINQ](#functions)
- [Errors and cleanup](#resources)
- [Asynchronous code](#async)
- [Compatibility and tooling](#limits)

<a id="start"></a>

## Polite C#

J# combines C# types, expressions and blocks with Japanese particles. A program greets the reader, introduces itself and says thank you. The compiler checks those three lines. Only explicit calls produce output.

[`Hello.jsh`](../examples/Hello.jsh)

```jsh
今日は
Helloです
stringのnameは"world"です
コンソールで一行出力("Hello, " + nameさん + "!")ます
ありがとうございました
```

The output is `Hello, world!`. For a binary release, extract the whole archive and run the first command in its directory. On Windows use `.\jsharp.exe` in place of `./jsharp`. Install .NET SDK 10 to build from source. The second command runs the example from source on any platform.

```sh
./jsharp run examples/Hello.jsh
dotnet run --project src -- run examples/Hello.jsh
./jsharp check examples/Checks.jsh
./jsharp emit examples/Flow.jsh
./jsharp polish examples/Kissa.jsh > Polite.jsh
./jsharp words --ru Dictionary
./jsharp words --en も
./jsharp words --ja WriteLine
```

`run` executes a script and puts extra arguments in `argsさん`. `check` validates etiquette, grammar and types without running it. `emit` prints C#. `polish` writes corrected text to standard output. Always redirect it to a different file.

The `words` command performs a substring search. A language flag includes descriptions in all three languages in the search. Use `--help ru`, `--help en` or `--help ja` for command help.

<a id="language"></a>

## Compiler language

J# defaults to English (`en`) regardless of the system language. Put `--lang ru` or `--lang ja` before a command to switch help, hints, J# and Roslyn diagnostics, file messages and the etiquette report. The form `--lang=ru` also works.

```sh
./jsharp check examples/Hello.jsh
./jsharp --lang ja check examples/Boardroom.jsh --keigo
./jsharp --lang ru words WriteLine
./jsharp --lang en run examples/Checks.jsh
```

In Bash or Zsh use `export JSHARP_LANG=ru`. In PowerShell use `$env:JSHARP_LANG = "ru"`. For Japanese replace `ru` with `ja`. A command line flag overrides the environment. The shortcuts `--help ja`, `words --ja` and `check file.jsh --keigo ja` override the global flag.

Without a language setting, `words` keeps its two J# and C# columns. Selecting a language adds a description. After the file name in `run`, every argument including `--lang` belongs to the script. Source code, program strings and custom exception text stay intact. Runtime messages can depend on the resources supplied by .NET.

<a id="checks"></a>

## も and か · All or any

Use `も` when every test must pass and `か` when any match is enough. Group the left side for several variables or the right side for several acceptable values. A single trailing `さん` covers a chain of simple names.

[`Checks.jsh`](../examples/Checks.jsh)

```jsh
今日は
Checksです

intのxとyとzは0と0と3です
(xもyもzさん >= 0)だったら{
    コンソールで一行出力("All nonnegative")ます
}
(xかyかzさん == 0)だったら{
    コンソールで一行出力("At least one zero")ます
}

intのcodeは201です
(codeさん == 200か201か204)だったら{
    コンソールで一行出力("OK")ます
}
ありがとうございました
```

```jsh
xもyもzさん == 0    ↔    x == 0 && y == 0 && z == 0
xかyかzさん < 0     ↔    x < 0 || y < 0 || z < 0
codeさん == 1か2   ↔    code == 1 || code == 2
nさん != 1も2      ↔    n != 1 && n != 2
okもpaidさん       ↔    ok && paid
(xもyさん >= 0) かつ (zさん == 1か2)
```

Tests run left to right and stop once the result is known. The shared expression runs once. `Read() == 1か2` reads once. In `A()もB() == Limit()`, A runs first, then Limit, then B only if the first comparison passes.

Use `== != < <= > >=`, Boolean values or multiple subjects before `型判定`. List only one side. Parenthesize different particles separately and connect groups with `かつ` or `または`. Use `!=` with `も` for “none of these”.

<a id="etiquette"></a>

## Etiquette and lines

Write `今日は` on line 1 and the assembly name followed by `です` on line 2. The file name may differ. End with `ありがとうございました`. Every twentieth line needs an apology. The standard form is `お時間を頂戴し、申し訳ございません`. Blank lines, comments and apologies all count. Move a farewell on line 20 to line 21.

Use one statement per line. Declarations, updates and assignments end in `です`, even with a call on the right. Standalone calls and verbal commands end in `ます`. Headers end in `{`. Closing `}` and `//` comments need no suffix.

<a id="keigo"></a>

## The etiquette committee

A three-line program can bow and leave. Introduce yourself on line two with `と申します` (“allow me to introduce myself”) or `でございます`. An empty program prints nothing.

```jsh
今日は
Bowと申します
ありがとうございました
```

Use `さま` in place of `さん`, including in groups like `xもyさま`. For extra ceremony use `でございます` in place of `です` and end a call with `いたします` instead of `ます`. One bow per variable, please.

[`Boardroom.jsh`](../examples/Boardroom.jsh)

```jsh
今日は
Boardroomと申します

stringのdirectorはnullでございます
stringのchairはdirectorさま ご不在なら "The office cat"でございます
コンソールで一行出力(chairさま + " will chair the meeting.")いたします
お帰りの際に コンソールで一行出力("Minutes approved by paw print.")いたします

boolのhasAgendaはfalseです
お言葉ですが(hasAgendaさま){
    コンソールで一行出力("We forgot the agenda.")いたします
    お茶にします
}

iは1から5まで{
    (iさん == 2)だったら{
        次の方、お願いします
    }
    (iさん == 4)だったら{
        お時間を頂戴し、申し訳ございません
        本日はここまでです
    }あいにく{
        コンソールで一行出力("Speaker " + iさん)ます
    }
}
ありがとうございました
```

If the director is absent, `ご不在なら` gives the chair to the cat. Its right operand runs only on null. `お言葉ですが(p){` politely objects when p is false. `あいにく` opens the else branch. `次の方、お願いします` skips the rest of this iteration. `本日はここまでです` ends the nearest loop or switch.

`お茶にします` expands to `await Task.Yield()`. Use it at the top level or in an async function. It queues the continuation with no fixed delay. Like `帰りに`, `お帰りの際に` defers a call until the block exits.

```sh
./jsharp check examples/Boardroom.jsh --keigo en
./jsharp check examples/Boardroom.jsh --keigo ja
./jsharp check examples/Boardroom.jsh --keigo ru
./jsharp polish examples/Kissa.jsh --keigo > Polite.jsh
```

`check --keigo` stamps the report after a successful check. The default language is English. It counts written honorifics, apologies and tea breaks. A shared `さま` counts once. The script never runs and strings and comments are ignored.

Plain `polish` repeats the first apology. With `--keigo` it follows this list and repeats the last phrase after line 100. Any of the five is valid on every twentieth line.

```jsh
 20   お時間を頂戴し、申し訳ございません
 40   重ね重ね申し訳ございません
 60   長話になってしまい、申し訳ございません
 80   何度もお詫びしてしまい、申し訳ございません
100   お詫びにまでお時間を頂戴し、誠に申し訳ございません
```

<a id="names"></a>

## Names, types and .NET

Write type, `の`, name, `は`, value. Declare names without `さん`. Add `さん` when reading or modifying a variable, parameter or unqualified field. After `で`, use the member name alone.

```jsh
intのcountは1です
countさんは数学で最大(3, 5)です
stringのtextはコンソールで一行入力()です
varのscoresは新しい辞書<string, int>()です
scoresさんで追加("Aki", 90)ます
コンソールで一行出力(scoresさんで件数)ます
```

Keyword aliases are optional, e.g. `int` and `整数`, `class` and `クラス`, `new Cat()` and `新しいCat()`. The older `newのCat()` also works. Choose your own class and method names. Listed .NET names require Japanese spelling. Unlisted .NET members retain their original names.

Separate word operators with spaces. Names can use Latin, Cyrillic, kanji and katakana. Hiragana, `回` and the prefix `__js` are reserved. String and character literals keep C# escapes and their original content.

| J# | C# / .NET | Meaning |
|---|---|---|
| `コンソール` | `Console` | Terminal input and output |
| `数学` | `Math` | Math functions |
| `乱数` | `Random` | Pseudo-random generator |
| `リスト` | `List` | Resizable list |
| `辞書` | `Dictionary` | Key-value dictionary |
| `集合` | `HashSet` | Hash-based set |
| `キュー` | `Queue` | First in, first out |
| `スタック` | `Stack` | Last in, first out |
| `日時` | `DateTime` | Date and time |
| `期間` | `TimeSpan` | Duration |
| `タスク` | `Task` | Asynchronous task |
| `ファイル` | `File` | File operations |
| `例外` | `Exception` | Base exception |

[.NET types and namespaces (120)](dictionary.en.md#type)

<a id="groups"></a>

## と · Lists of names

Share the type and the honorific. A common initializer runs once per name, left to right. The singers in `Duet.jsh` are separate objects. When assigning several values at once with `は`, all right-hand values are read before any target changes.

[`Trio.jsh`](../examples/Trio.jsh)

```jsh
今日は
Trioです

intのSum(intのaとbとc){
    (aさん + bさん + cさん)を返します
}

intのxとyとzは10と20と30です
xとyとzさんはzとxとyさんです
xとyとzさん += 1です

コンソールで一行出力(Sum(xとyとzさん))ます
xとyとzさんを一つずつ{
    コンソールで一行出力(それさん)ます
}
ありがとうございました
```

```jsh
intのaとbは0です
intのwidthは800とheightは600です
aとbさんはbとaさんです
varのvaluesはaとbさんです
int[]のpairは[aとbさん]です
varのfirstとsecondは新しいSinger()です
firstとsecondさんでNameは"Aki"と"Ren"です
firstとsecondさんでSing()ます
```

Supply one value for all names or one value per name. Compound assignments and calls run in order. In arguments and arrays, `と` works as a comma.

<a id="topic"></a>

## When to omit the subject

The block `miloさんについて` establishes a topic. Inside, `でName` is a field of that object and `それさん` is the object itself. The topic expression runs once. A reference stays a reference, a value type is copied. Use `があれば` if the value may be null.

[`Cat.jsh`](../examples/Cat.jsh)

```jsh
今日は
CatCafeです

classのCat{
    公開 stringのNameは"Tom"です

    公開 voidのGreet(){
        コンソールで一行出力("I'm " + Nameさん + ". Meow!")ます
    }
}

varのmiloは新しいCat()です
miloさんについて{
    でNameは"Milo"です
    でGreet()ます
}
ありがとうございました
```

An inner topic lasts until the block ends, then the outer one returns. An indexed loop uses the item as topic. A zipped loop has multiple subjects, so name one explicitly. An omitted receiver requires a topic.

<a id="access"></a>

## Access modifiers and classes

Write access modifiers in Japanese. The compiler suggests a replacement for English spellings. Examples use English names, comments and output. Language particles and translated library names stay in Japanese.

```jsh
public              公開
private             非公開
protected           保護
internal            内部
protected internal  保護 内部
private protected   非公開 保護
file                ファイル限定
```

`保護 内部` permits access from the same assembly or a derived type. With `非公開 保護`, derived types must be in the same assembly. The declaring type always has access. `ファイル限定` applies to top-level types. Omitted modifiers use C# defaults.

[`Access.jsh`](../examples/Access.jsh)

```jsh
今日は
AccessDemoです
ファイル限定 classのBase{
    非公開 intのseedは1です
    保護 intのStepは2です
    内部 intのOffsetは3です
    保護 内部 intのFactorは4です
    非公開 保護 intのBonusは5です
    公開 intのRead(){
        seedさんを返します
    }
}
ファイル限定 classのChild : Base{
    公開 intのTotal(){
        (Read() + Stepさん + Offsetさん + Factorさん + Bonusさん)を返します
    }
}
コンソールで一行出力(新しいChild()でTotal())ます
ありがとうございました
```

A method starts with `公開 intのRead(){`. Use `公開 Orderの初期化(intのprice){` for a constructor, `自分でPrice` for the current instance and `基底でRead()` for a base call. Use a colon for inheritance and `CafeでReceipt` for a nested type.

<a id="arithmetic"></a>

## Operators and precedence

Most C# symbols can be written directly or replaced by Japanese words. The dictionary groups them by operation. Substitution precedes C# parsing, preserving C# precedence, associativity, overload resolution, types and evaluation order. The grouping particles `も` and `か` have their own expansion rule.

[`Operators.jsh`](../examples/Operators.jsh)

```jsh
今日は
Operatorsです
intのxは3 足す 4 掛ける 2です
xさん 左移動代入 1です
intのmaskはxさん 論理積 7です
stringのwordはnullです
wordさん なければ代入 "Sakura"です
varのpartはwordさん[1 区間 末尾から 1]です
boolのokはmaskさん 等しい 6 かつ partさんで長さ 以上 4です
コンソールで一行出力(okさん ならば partさん そうでなければ "no")ます
ありがとうございました
```

Precedence

```jsh
() [] で  →  unary  →  ..  →  * / %  →  + -  →  << >> >>>
< <= > >= is as  →  == !=  →  &  →  ^  →  |  →  &&  →  ||
??  →  ? :  →  assignment / lambda
```

Read from tighter to looser binding. Parentheses set the order explicitly. Integer division truncates toward zero. `検査` enables integer overflow checks and `未検査` disables them. `&&` and `||` skip an unnecessary right operand. `&` and `|` evaluate both. `>>>` fills with zeroes.

```jsh
totalさん 足して代入 priceさん 掛ける countさんです
intのnは検査(xさん 足す 1)です
boolのvalidは否定 doneさん かつ countさん より大きい 0です
varのsizeはtextさん 安全参照 長さ なければ 0です
varのfirstはitemsさん 安全添字 0] なければ 0です
varのlastはitemsさん[末尾から 1]です
int[]のcopyは[区間 itemsさん, 99]です
```

`安全参照` and `安全添字` guard only against null. An invalid array index still throws. Postfix `非ヌル` suppresses a compiler warning without checking at runtime. In a slice `区間` excludes the upper bound. In a collection expression it spreads a sequence.

[Operators (60)](dictionary.en.md#operator)

<a id="types"></a>

## Conversions, calls and types

`型指定(T, valueさん)` is an explicit cast. `型変換` is `as` and `型判定` is `is`. Use `型情報(T)` for type metadata, `型の大きさ(T)` for byte size, `既定値(T)` for the default value and `名前取得(xさん)` for the symbol name. Indices start at zero.

[`Types.jsh`](../examples/Types.jsh)

```jsh
今日は
Typesです
構造体のPoint{
    公開 intのX「取得、設定、」です
}
intのDouble(intのv){
    (vさん 掛ける 2)を返します
}
int[]のvaluesは[4, 6, 8]です
varのpは新しいPoint()「XはDoubleを呼ぶ(valuesさんの第(1)番)」です
varのhalfは型指定(int, pさんでX 割る 2.0)です
コンソールで一行出力(halfさん)ます
ありがとうございました
```

Parentheses handle grouping, calls and tuples. Square brackets handle indexing, slices and collections. Use `「」` for inline initializers, properties and patterns. Inside these forms, `、` acts as a semicolon.

<a id="flow"></a>

## Branches and loops

Write a condition as `(pさん)だったら{` or `もし(pさん){`. Continue with `}でなければ(qさん)だったら{` and `}でなければ{`. Use `(pさん)の間{` for a pre-test loop. A `まず` loop runs at least once. Separate the three optional parts of `繰り返し` with `、`.

[`Flow.jsh`](../examples/Flow.jsh)

```jsh
今日は
Flowです
intのtotalは0です
繰り返し(intのiは1、iさん 以下 4、iさん増やす){
    totalさん 足して代入 iさんです
}
まず{
    totalさん減らすです
}(totalさん より大きい 8)の間繰り返します
totalさんで分岐{
    8の場合です
    コンソールで一行出力("eight")ます
    抜けます
    それ以外です
    コンソールで一行出力("other")ます
    抜けます
}
ありがとうございました
```

`抜けます` exits the nearest loop or switch. `次へ進みます` continues the loop. Jump to `doneの場所です` with `doneへ移ります`. Inside a switch use `1の場合へ移ります` or `それ以外へ移ります`. C# forbids implicit fall-through between nonempty cases.

[Grammar and constructs (89)](dictionary.en.md#syntax)

<a id="patterns"></a>

## Patterns and switch expressions

`で分岐` starts a statement. `で選ぶ` returns the result of the first matching pattern. `写す` separates a pattern from its result, and `_` matches anything. Use `のとき` for guards and `かつ型`, `または型`, `否定型` for pattern combinations.

[`Patterns.jsh`](../examples/Patterns.jsh)

```jsh
今日は
Patternsです
レコードのProduct(stringのName, intのPrice){
}
varのteaは新しいProduct("tea", 80)です
varのsaleはteaさん 複製変更「Priceは50」です
stringのtierはsaleさんでPriceで選ぶ「< 0 写す "bad", 以下 50 写す "cheap", _ 写す "high"」です
(saleさん 型判定「Price: 以上 0 かつ型 未満 100」)だったら{
    コンソールで一行出力(tierさん)ます
}
ありがとうございました
```

```jsh
valueさん 型判定 intのn
dataさん 型判定 [1, 区間, 9]
resultさん 型判定 否定型 ヌル
codeさんで選ぶ「200 または型 201 写す "OK", _ 写す "Other"」
```

<a id="collections"></a>

## Collection pipelines

The filter `のうち(>= 60)だけ` tests the current item. The projection `を(+ 5)にして` adds five to it. Finish the chain with `の上位3件` to take the three highest results in descending order. Use `の下位3件` for the three lowest in ascending order.

[`Grades.jsh`](../examples/Grades.jsh)

```jsh
今日は
Gradesです

int[]のscoresは[80, 45, 65, 95, 70]です
varのpassedはscoresさんのうち(>= 60)だけです
varのbonusはpassedさんを(+ 5)にしての上位3件です

コンソールで一行出力(stringで結合(", ", bonusさん))ます

scoresさんを(>= 60 ? "pass" : "retry")ごとにの各groupについて{
    コンソールで一行出力(でキー + " = " + で件数())ます
}
ありがとうございました
```

The expression before `ごとに` supplies the grouping key. Read a group with `でキー` and count it with `で件数()`. Chunking via `を2つずつ` keeps an incomplete final chunk. As in LINQ, enumerating a deferred query again can repeat its work.

```jsh
varのselectedはitemsさんのうち(== 1か3)だけを2つずつです
```

<a id="zip"></a>

## Zip, parse and lookup

`3回{` repeats a block three times. `iは5から1まで{` counts down from 5 through 1, inclusive. Swap the bounds to count up. `を番号付きで` gives a zero-based index. `を一緒に` pairs items by position until the shortest sequence ends.

[`Leaderboard.jsh`](../examples/Leaderboard.jsh)

```jsh
今日は
Leaderboardです

string[]のplayersは["Aki", "Ren", "Yui", "Hana"]です
string[]のresultsは["78", "no score", "94", "81"]です
varのscoresは新しい辞書<string, int>()です

playersとresultsさんを一緒に(playerとtext){
    textさんをintに変換できたら(points){
        scoresさん[playerさん]はpointsさんです
    }
}

scoresさんに("Yui")があれば(score){
    コンソールで一行出力("Yui = " + scoreさん)ます
}

varのtopはscoresさんで値一覧の上位2件です
topさんを番号付きで(iとvalue){
    お時間を頂戴し、申し訳ございません
    コンソールで一行出力("#" + (iさん + 1) + " - " + valueさん)ます
}

argsさんで先頭又既定()があれば(guest){
    コンソールで一行出力("Welcome, " + guestさん)ます
}
ありがとうございました
```

`に変換できたら` calls TryParse. The keyed form calls TryGetValue. Plain `があれば` evaluates the expression once and tests it for null. Each block receives a value only on success.

<a id="functions"></a>

## Functions, iterators and LINQ

Write the return type, `の`, the function name and its parameters. `xさんを返します` returns a value. `返します` exits without one. In an iterator, `を順に返します` produces one item and suspends execution until the next request. `列挙終了します` ends the sequence.

[`Iterator.jsh`](../examples/Iterator.jsh)

```jsh
今日は
Iteratorです
列挙可能<int>のNumbers(){
    iは1から5まで{
        (iさん == 4)だったら{
            列挙終了します
        }
        iさんを順に返します
    }
}
各(varのn 対象内 Numbers()){
    コンソールで出力(nさん)ます
}
コンソールで一行出力()ます
ありがとうございました
```

In a lambda, `写す` is the C# arrow. A LINQ query starts with `取得元`, filters with `条件抽出`, sorts with `順序` and projects with `射影`. The example returns the squares of even numbers in descending order.

[`Query.jsh`](../examples/Query.jsh)

```jsh
今日は
Queryです
int[]のitemsは[3, 4, 5, 6]です
varのevensは取得元 x 対象内 itemsさん 条件抽出 xさん 余り 2 等しい 0 順序 xさん 大順 射影 xさんです
関数<int, int>のsquareはn 写す nさん 掛ける nさんです
コンソールで一行出力(stringで結合(",", evensさんで選択(squareさん)))ます
ありがとうございました
```

<a id="resources"></a>

## Errors and cleanup

`使用` disposes a resource on exit. `排他` holds a lock for the block. `失敗したら` catches an exception and `のとき` adds a filter. Inside a handler, `再送出します` rethrows the original exception. `最後に` runs even on failure.

[`Resources.jsh`](../examples/Resources.jsh)

```jsh
今日は
Resourcesです
varのgateは新しいobject()です
使用(varのreaderは新しい文字列読取("abc")){
    排他(gateさん){
        コンソールで一行出力(readerさんで終端読込())ます
    }
}
試します{
    新しい引数例外("bad")を投げます
}失敗したら(引数例外のe)のとき(eさんでメッセージ 等しい "bad"){
    コンソールで一行出力("caught")ます
}最後に{
    コンソールで一行出力("done")ます
}
ありがとうございました
```

`帰りに` defers a call until the block exits, including early return via `お先に失礼します` and exceptions. The last deferred call runs first. Variables are read when the call runs.

[`Matcha.jsh`](../examples/Matcha.jsh)

```jsh
今日は
Matchaです

string[]のguestsは["Amy", "Ben", "Leo", "Mia", "Sam", "Eva"]です
stringのlateは"Ben"です
帰りに コンソールで一行出力("Tea time is over.")ます

guestsさんのうち(それさん != lateさん)だけを2つずつの各pairについて{
    コンソールで一行出力("🍵 " + stringで結合(" and ", pairさん))ます
}
ありがとうございました
```

<a id="async"></a>

## Asynchronous code

`非同期` marks an async function. `待機` awaits completion. `非同期各` consumes items as they arrive. `待機 使用` awaits resource disposal. C# disallows awaiting inside `排他`.

[`Async.jsh`](../examples/Async.jsh)

```jsh
今日は
AsyncDemoです
非同期 非同期列挙可能<int>のGenerate(){
    待機 タスクで遅延(1)ます
    42を順に返します
}
非同期各(varのn 対象内 Generate()){
    コンソールで一行出力(nさん)ます
}
待機 使用(varのstreamは新しいメモリストリーム()){
    コンソールで一行出力(streamさんで長さ)ます
}
ありがとうございました
```

<a id="limits"></a>

## Compatibility and tooling

J# 0.7 translates one UTF-8 file to C# and validates it with Roslyn from .NET SDK 10. The dialect is line-oriented. Multiline expressions, string interpolation, preprocessor directives and package imports are unsupported. The dictionary covers a subset of .NET.

Run only trusted scripts. `run` executes them in the compiler process with your permissions. Blocks marked `非安全` allow pointers and `固定` pins an object in memory. Use `emit` to inspect generated code without running it.

Open the project folder in VS Code. Use Insert Snippet for templates such as `jstart`, `jall`, `jany` and `jpublic`. The compiler and reference share `src/Vocabulary.txt`. Rebuilding the docs and running tests require Python 3.

```sh
python3 tools/build_docs.py
python3 tests/test_cli.py -v
```

For self-contained builds, use Python 3.9+ and .NET SDK 10 on Linux or macOS. The command downloads Roslyn and .NET runtime packs from NuGet and writes the archives and checksums to `dist`. To select one target, append a flag such as `--rid linux-x64`.

```sh
python3 tools/package.py
```

<a id="examples"></a>

## Examples

[Access](../examples/Access.jsh) · [Async](../examples/Async.jsh) · [Boardroom](../examples/Boardroom.jsh) · [Cat](../examples/Cat.jsh) · [Checks](../examples/Checks.jsh) · [Context](../examples/Context.jsh) · [Duet](../examples/Duet.jsh) · [FizzBuzz](../examples/FizzBuzz.jsh) · [Flow](../examples/Flow.jsh) · [Grades](../examples/Grades.jsh) · [Hello](../examples/Hello.jsh) · [Iterator](../examples/Iterator.jsh) · [Kissa](../examples/Kissa.jsh) · [Leaderboard](../examples/Leaderboard.jsh) · [Matcha](../examples/Matcha.jsh) · [Operators](../examples/Operators.jsh) · [Patterns](../examples/Patterns.jsh) · [Query](../examples/Query.jsh) · [Resources](../examples/Resources.jsh) · [Trio](../examples/Trio.jsh) · [Types](../examples/Types.jsh)
