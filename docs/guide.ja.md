# J# 0.7 · 礼儀正しい C#

[J#](../README.ja.md) · [Русский](guide.ru.md) · [English](guide.en.md) · [日本語](guide.ja.md)

[オフラインリファレンス](reference.html) · [辞書 (570)](dictionary.ja.md) · [サンプル](#examples)

- [礼儀正しい C#](#start)
- [コンパイラーの表示言語](#language)
- [も・か · 全部か、いずれか](#checks)
- [礼儀と行の規則](#etiquette)
- [礼儀委員会の会議](#keigo)
- [名前、型、.NET](#names)
- [と・名前の列挙](#groups)
- [主語の省略](#topic)
- [アクセス修飾子とクラス](#access)
- [演算子と優先順位](#arithmetic)
- [型変換、呼び出し、型](#types)
- [分岐と繰り返し](#flow)
- [パターンと switch 式](#patterns)
- [コレクションの連続処理](#collections)
- [並行した走査と値の確認](#zip)
- [関数、イテレーター、LINQ](#functions)
- [例外とリソースの解放](#resources)
- [非同期処理](#async)
- [互換性とツール](#limits)

<a id="start"></a>

## 礼儀正しい C#

J# は C# の型、式、ブロックに日本語の助詞を組み合わせた言語です。プログラムはあいさつ、自己紹介、お礼の順で進みます。この 3 行はコンパイラーが確認します。画面に表示されるのは明示的に出力した内容だけです。

[`Hello.jsh`](../examples/Hello.jsh)

```jsh
今日は
Helloです
stringのnameは"world"です
コンソールで一行出力("Hello, " + nameさん + "!")ます
ありがとうございました
```

出力は `Hello, world!` です。バイナリ版ではアーカイブ全体を展開し、そのフォルダーで最初のコマンドを実行します。Windows では `./jsharp` を `.\jsharp.exe` に置き換えます。ソースからビルドする場合は .NET SDK 10 をインストールしてください。2 番目のコマンドはどの環境でもソースから実行できます。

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

`run` は実行用で、追加の引数は `argsさん` に入ります。`check` は実行せずに礼儀、文法、型を検査します。`emit` は C# を表示します。`polish` は修正結果を標準出力に書き出します。必ず元とは別のファイルに保存してください。

`words` は部分一致で検索します。言語を指定すると 3 言語の説明も検索対象になります。コマンドの説明は `--help ru`、`--help en`、`--help ja` で表示できます。

<a id="language"></a>

## コンパイラーの表示言語

OS の言語にかかわらず、既定の表示言語は英語（`en`）です。コマンドの前に `--lang ja` または `--lang ru` を指定すると、ヘルプ、ヒント、J# と Roslyn の診断、ファイル関連のメッセージ、礼儀の報告書が切り替わります。`--lang=ja` 形式も使用できます。

```sh
./jsharp check examples/Hello.jsh
./jsharp --lang ja check examples/Boardroom.jsh --keigo
./jsharp --lang ru words WriteLine
./jsharp --lang en run examples/Checks.jsh
```

Bash や Zsh では `export JSHARP_LANG=ja`、PowerShell では `$env:JSHARP_LANG = "ja"` と設定します。ロシア語の場合は `ja` を `ru` に変更してください。環境変数よりコマンドラインの指定が優先されます。`--help ja`、`words --ja`、`check file.jsh --keigo ja` は共通の言語指定より優先されます。

言語を指定しなければ `words` は従来どおり J# と C# の 2 列を表示し、指定すると説明を追加します。`run` のファイル名より後ろは `--lang` も含めてスクリプトに渡されます。コード、文字列、独自の例外メッセージは変わりません。ランタイムのメッセージは .NET のリソースに依存する場合があります。

<a id="checks"></a>

## も・か · 全部か、いずれか

全条件を満たす場合は `も`、一つでも満たす場合は `か` を使います。複数の変数をまとめるときは左辺に、候補となる値を並べるときは右辺に置きます。単純な変数名の列では、末尾の `さん` を共有できます。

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

左から順に評価し、結果が決まった時点で終了します。共通の式は 1 回だけ評価します。`Read() == 1か2` の読み取りは 1 回です。`A()もB() == Limit()` では A、Limit の順に呼び、最初の比較が真の場合だけ B を呼びます。

`== != < <= > >=`、真偽値、`型判定` の左辺に対応します。列挙は片側だけにします。助詞を使い分ける場合はグループごとに括弧で囲み、`かつ` または `または` でつなぎます。「どれでもない」は `!=` と `も` で表します。

<a id="etiquette"></a>

## 礼儀と行の規則

1 行目に `今日は`、2 行目にアセンブリ名と `です` を書き、最後の行を `ありがとうございました` にします。ファイル名は別でも構いません。20、40、60 行目と、以後 20 行ごとに、基本形では `お時間を頂戴し、申し訳ございません` と書きます。空行、コメント、おわび自体も数えます。お礼が 20 行目に来たら 21 行目へ移します。

1 行に 1 文を書きます。宣言、更新、代入は右辺が呼び出しでも `です` で終えます。単独の呼び出しや動詞の命令は `ます` で終えます。ブロックの開始は `{` です。閉じる `}` や `//` コメントに語尾は不要です。

<a id="keigo"></a>

## 礼儀委員会の会議

3 行だけで、お辞儀をして帰るプログラムが書けます。2 行目では `と申します` や `でございます` で丁寧に名乗れます。本文が空なら何も出力しません。

```jsh
今日は
Bowと申します
ありがとうございました
```

`さん` は `さま` に置き換えられます。`xもyさま` のような列挙でも使えます。`です` は `でございます`、呼び出しの `ます` は `いたします` にできます。敬称の重ね付けはご遠慮ください。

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

部長がご不在なら、`ご不在なら` で猫に議長を任せます。右辺を評価するのは左辺が null のときだけです。`お言葉ですが(p){` は p が偽のときに反論し、`あいにく` は else 節を開きます。`次の方、お願いします` は次の反復へ進み、`本日はここまでです` は最も内側のループまたは switch を終了します。

`お茶にします` は `await Task.Yield()` に展開されます。トップレベルまたは非同期関数で使えます。継続処理をキューに入れ、待ち時間は指定しません。`お帰りの際に` は `帰りに` と同じく、ブロックを抜けるときまで呼び出しを保留します。

```sh
./jsharp check examples/Boardroom.jsh --keigo en
./jsharp check examples/Boardroom.jsh --keigo ja
./jsharp check examples/Boardroom.jsh --keigo ru
./jsharp polish examples/Kissa.jsh --keigo > Polite.jsh
```

`check --keigo` は検査が通ると報告書に押印します。既定の言語は英語です。ソースに書かれた敬称、お詫び、お茶の回数を数えます。共有した `さま` は 1 回です。プログラムは実行せず、文字列とコメントは数えません。

通常の `polish` は最初のお詫びを繰り返します。`--keigo` を付けると次の順番で挿入し、100 行目以降は最後の文を繰り返します。どの 20 行目にも 5 種類のいずれかを使えます。

```jsh
 20   お時間を頂戴し、申し訳ございません
 40   重ね重ね申し訳ございません
 60   長話になってしまい、申し訳ございません
 80   何度もお詫びしてしまい、申し訳ございません
100   お詫びにまでお時間を頂戴し、誠に申し訳ございません
```

<a id="names"></a>

## 名前、型、.NET

型、`の`、名前、`は`、値の順です。宣言時には `さん` を付けません。変数、引数、単独のフィールド名を読み書きするときは `さん` を付けます。`で` の後はメンバー名だけで構いません。

```jsh
intのcountは1です
countさんは数学で最大(3, 5)です
stringのtextはコンソールで一行入力()です
varのscoresは新しい辞書<string, int>()です
scoresさんで追加("Aki", 90)ます
コンソールで一行出力(scoresさんで件数)ます
```

キーワードには `int` と `整数`、`class` と `クラス`、`new Cat()` と `新しいCat()` の両方を使えます。従来の `newのCat()` も使えます。自作のクラスやメソッドは自由に命名できます。辞書に載っている .NET の名前には日本語表記を使います。未収録のメンバーには元の名前を使えます。

単語の演算子は空白で区切ります。名前にはラテン文字、キリル文字、漢字、カタカナが使えます。ひらがな、`回`、接頭辞 `__js` は予約済みです。文字列と文字リテラルでは C# のエスケープが使え、内容は翻訳されません。

| J# | C# / .NET | 意味 |
|---|---|---|
| `コンソール` | `Console` | コンソール入出力 |
| `数学` | `Math` | 数学関数 |
| `乱数` | `Random` | 疑似乱数生成器 |
| `リスト` | `List` | 可変長リスト |
| `辞書` | `Dictionary` | キーと値の辞書 |
| `集合` | `HashSet` | 重複のない集合 |
| `キュー` | `Queue` | 先入れ先出し |
| `スタック` | `Stack` | 後入れ先出し |
| `日時` | `DateTime` | 日付と時刻 |
| `期間` | `TimeSpan` | 時間の長さ |
| `タスク` | `Task` | 非同期処理 |
| `ファイル` | `File` | ファイル操作 |
| `例外` | `Exception` | 例外の基底型 |

[.NET の型と名前空間 (120)](dictionary.ja.md#type)

<a id="groups"></a>

## と・名前の列挙

型と敬称を共有できます。共通の初期化式は左から各名前について 1 回ずつ評価します。`Duet.jsh` の歌手は別々のオブジェクトです。`は` で複数の値を同時に代入する場合は、右辺をすべて評価してから代入します。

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

値は共通の一つか、名前と同じ数だけ指定します。複合代入や呼び出しは順番に実行します。引数や配列では `と` をコンマの代わりに使えます。

<a id="topic"></a>

## 主語の省略

`miloさんについて` で話題を指定します。内側で `でName` はそのオブジェクトのフィールド、`それさん` は本体を表します。話題の式は 1 回評価します。参照型なら参照を保持し、値型ならコピーします。null の可能性があれば `があれば` を使います。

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

内側の話題はそのブロック内だけ有効で、終了すると外側の話題に戻ります。添字付きループの話題は要素です。同時に複数の列をたどる場合は対象の名前を明示してください。話題がない場所では対象を省略できません。

<a id="access"></a>

## アクセス修飾子とクラス

アクセス修飾子は日本語で書きます。英語表記を使うと、コンパイラーが対応する表記を示します。サンプルの識別子、コメント、出力は英語、助詞と標準ライブラリの訳語は日本語です。

```jsh
public              公開
private             非公開
protected           保護
internal            内部
protected internal  保護 内部
private protected   非公開 保護
file                ファイル限定
```

`保護 内部` は同じアセンブリ内または派生型からアクセスできます。`非公開 保護` の場合、派生型は同じアセンブリ内に限られます。宣言した型自身からは常にアクセスできます。`ファイル限定` は最上位の型に使います。省略時は C# の既定値が適用されます。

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

メソッドは `公開 intのRead(){` のように宣言します。コンストラクターは `公開 Orderの初期化(intのprice){`、現在のインスタンスは `自分でPrice`、基底クラスの呼び出しは `基底でRead()` です。継承にはコロン、入れ子の型には `CafeでReceipt` を使います。

<a id="arithmetic"></a>

## 演算子と優先順位

多くの C# 演算子は記号でも日本語でも書けます。辞書では機能別に分類しています。日本語を置換した後で C# として解析するため、優先順位、結合規則、オーバーロード、型、評価順は C# に従います。`も` と `か` のグループは別の規則で展開します。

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

優先順位

```jsh
() [] で  →  unary  →  ..  →  * / %  →  + -  →  << >> >>>
< <= > >= is as  →  == !=  →  &  →  ^  →  |  →  &&  →  ||
??  →  ? :  →  assignment / lambda
```

強く結合するものから順に示しています。括弧で順序を指定できます。整数の除算は 0 方向に丸めます。`検査` は整数のオーバーフロー検査を有効にし、`未検査` は無効にします。`&&` と `||` は不要な右辺を評価しません。`&` と `|` は両辺を評価します。`>>>` はゼロ埋めです。

```jsh
totalさん 足して代入 priceさん 掛ける countさんです
intのnは検査(xさん 足す 1)です
boolのvalidは否定 doneさん かつ countさん より大きい 0です
varのsizeはtextさん 安全参照 長さ なければ 0です
varのfirstはitemsさん 安全添字 0] なければ 0です
varのlastはitemsさん[末尾から 1]です
int[]のcopyは[区間 itemsさん, 99]です
```

`安全参照` と `安全添字` が確認するのは null だけです。不正な添字では例外が発生します。後置の `非ヌル` はコンパイラーの警告を抑制するだけで実行時の検査は行いません。`区間` はスライスでは終端を除外し、コレクション式では要素を展開します。

[演算子 (60)](dictionary.ja.md#operator)

<a id="types"></a>

## 型変換、呼び出し、型

`型指定(T, valueさん)` は明示的なキャストです。`型変換` は `as`、`型判定` は `is` に対応します。`型情報(T)` は型情報、`型の大きさ(T)` はバイト数、`既定値(T)` は既定値、`名前取得(xさん)` はシンボル名を返します。添字は 0 から始まります。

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

丸括弧はグループ化、呼び出し、タプル、角括弧は添字、スライス、コレクションに使います。行内の初期化子、プロパティ、パターンには `「」` を使い、その中の `、` はセミコロンとして扱います。

<a id="flow"></a>

## 分岐と繰り返し

条件は `(pさん)だったら{` または `もし(pさん){` と書きます。`}でなければ(qさん)だったら{` と `}でなければ{` で分岐を続けます。前判定ループは `(pさん)の間{`、最低 1 回実行する後判定ループは `まず` です。`繰り返し` の三つの部分は `、` で区切り、それぞれ省略できます。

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

`抜けます` で最も内側のループか分岐を終了し、`次へ進みます` で次の反復に進みます。`doneへ移ります` で `doneの場所です` に移動します。分岐内では `1の場合へ移ります` と `それ以外へ移ります` が使えます。処理のある分岐から次の分岐への暗黙の移動はできません。

[文法と構文 (89)](dictionary.ja.md#syntax)

<a id="patterns"></a>

## パターンと switch 式

`で分岐` は文を開始し、`で選ぶ` は最初に一致したパターンの結果を返します。`写す` はパターンと結果の区切り、`_` はすべてに一致します。条件の追加には `のとき`、パターンの組み合わせには `かつ型`、`または型`、`否定型` を使います。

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

## コレクションの連続処理

`のうち(>= 60)だけ` は現在の要素を判定し、`を(+ 5)にして` は各要素に 5 を足します。最後に `の上位3件` を付けると大きい順に 3 件まで、`の下位3件` なら小さい順に 3 件まで取得できます。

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

`ごとに` の直前の式でグループのキーを決めます。`でキー` はキー、`で件数()` はグループ内の件数です。`を2つずつ` は最後の端数も残します。LINQ と同様、遅延実行されるクエリは列挙するたびに再実行されることがあります。

```jsh
varのselectedはitemsさんのうち(== 1か3)だけを2つずつです
```

<a id="zip"></a>

## 並行した走査と値の確認

`3回{` はブロックを 3 回実行します。`iは5から1まで{` は 5 から 1 まで両端を含めて降順に進みます。範囲を逆にすると昇順になります。`を番号付きで` の添字は 0 から始まります。`を一緒に` は同じ位置の要素を取り出し、最短の列が終わると終了します。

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

`に変換できたら` は TryParse、キーを指定した形は TryGetValue を呼びます。単独の `があれば` は式を一度だけ評価し、null かどうかを調べます。いずれも成功時だけブロックに値を渡します。

<a id="functions"></a>

## 関数、イテレーター、LINQ

戻り値の型、`の`、関数名、引数の順に書きます。`xさんを返します` は値を返し、`返します` は値を返さずに終了します。イテレーターで `を順に返します` を使うと、要素を一つ返して次の要求まで処理を中断します。`列挙終了します` で列挙を終了します。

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

ラムダ式の `写す` は C# の矢印に相当します。LINQ のクエリでは `取得元` で入力を指定し、`条件抽出` で絞り込み、`順序` で並べ替え、`射影` で結果を選びます。次の例では偶数の二乗を降順に返します。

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

## 例外とリソースの解放

`使用` は終了時にリソースを解放し、`排他` はブロック内でロックを保持します。`失敗したら` は例外を捕捉し、`のとき` は条件を追加します。ハンドラー内の `再送出します` は元の例外を再びスローします。`最後に` は失敗時も実行されます。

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

`帰りに` を付けた呼び出しは、`お先に失礼します` による早期リターンや例外を含め、ブロックを抜けるときに実行されます。最後に登録した呼び出しから順に実行し、その時点で変数の値を読み取ります。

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

## 非同期処理

`非同期` は非同期関数を宣言し、`待機` は処理の完了を待ちます。`非同期各` は要素が届くたびに処理し、`待機 使用` はリソースの解放を待ちます。C# の規則により `排他` の中で待機はできません。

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

## 互換性とツール

J# 0.7 は UTF-8 のファイル一つを C# に変換し、.NET SDK 10 の Roslyn で検査します。行単位で処理するため、複数行の式、文字列補間、プリプロセッサ指令、パッケージの追加には対応していません。辞書は .NET の一部を収録しています。

信頼できるスクリプトだけを実行してください。`run` は利用者の権限でコンパイラーのプロセス内で動作します。`非安全` ブロックはポインターを許可し、`固定` はオブジェクトをメモリ上に固定します。実行せずに変換結果を見るには `emit` を使います。

VS Code でプロジェクトのフォルダーを開き、Insert Snippet から `jstart`、`jall`、`jany`、`jpublic` などを挿入できます。コンパイラーとリファレンスは `src/Vocabulary.txt` を共有します。文書の再生成とテストには Python 3 が必要です。

```sh
python3 tools/build_docs.py
python3 tests/test_cli.py -v
```

自己完結型のビルドには Linux または macOS で Python 3.9 以降と .NET SDK 10 を使います。次のコマンドは NuGet から Roslyn と .NET ランタイムを取得し、アーカイブとチェックサムを `dist` に出力します。対象を絞る場合は `--rid linux-x64` などを追加します。

```sh
python3 tools/package.py
```

<a id="examples"></a>

## サンプル

[Access](../examples/Access.jsh) · [Async](../examples/Async.jsh) · [Boardroom](../examples/Boardroom.jsh) · [Cat](../examples/Cat.jsh) · [Checks](../examples/Checks.jsh) · [Context](../examples/Context.jsh) · [Duet](../examples/Duet.jsh) · [FizzBuzz](../examples/FizzBuzz.jsh) · [Flow](../examples/Flow.jsh) · [Grades](../examples/Grades.jsh) · [Hello](../examples/Hello.jsh) · [Iterator](../examples/Iterator.jsh) · [Kissa](../examples/Kissa.jsh) · [Leaderboard](../examples/Leaderboard.jsh) · [Matcha](../examples/Matcha.jsh) · [Operators](../examples/Operators.jsh) · [Patterns](../examples/Patterns.jsh) · [Query](../examples/Query.jsh) · [Resources](../examples/Resources.jsh) · [Trio](../examples/Trio.jsh) · [Types](../examples/Types.jsh)
