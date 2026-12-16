# J# 0.7 · Dictionary (570)

[Русский](dictionary.ru.md) · [English](dictionary.en.md) · [日本語](dictionary.ja.md)

[J#](../README.md) · [Guide](guide.en.md) · [Offline reference](reference.html)

- [Keywords (83)](#keyword)
- [Access (5)](#access)
- [Operators (60)](#operator)
- [.NET types and namespaces (120)](#type)
- [.NET methods and properties (213)](#member)
- [Grammar and constructs (89)](#syntax)

<a id="keyword"></a>

## Keywords

### Built-in types

| J# | C# / .NET | Meaning |
|---|---|---|
| `整数` | `int` | 32-bit integer |
| `符号無整数` | `uint` | Unsigned 32-bit integer |
| `長整数` | `long` | 64-bit integer |
| `符号無長整数` | `ulong` | Unsigned 64-bit integer |
| `短整数` | `short` | 16-bit integer |
| `符号無短整数` | `ushort` | Unsigned 16-bit integer |
| `バイト` | `byte` | Unsigned byte |
| `符号付バイト` | `sbyte` | Signed byte |
| `機械整数` | `nint` | Native signed integer |
| `符号無機械整数` | `nuint` | Native unsigned integer |
| `単精度` | `float` | Single precision |
| `実数` | `double` | Double precision |
| `十進数` | `decimal` | Decimal number |
| `文字` | `char` | UTF-16 code unit |
| `文字列` | `string` | Text string |
| `真偽値` | `bool` | Boolean |
| `オブジェクト` | `object` | Root object type |
| `空` | `void` | No return value |
| `自動` | `var` | Infer local type |
| `動的` | `dynamic` | Runtime binding |

### Literals, classes and modifiers

| J# | C# / .NET | Meaning |
|---|---|---|
| `真` | `true` | True |
| `偽` | `false` | False |
| `ヌル` | `null` | Null reference or value |
| `クラス` | `class` | Declare a class |
| `新しい` | `new` | Create an instance |
| `自分` | `this` | Current instance |
| `基底` | `base` | Base class |
| `静的` | `static` | Static member |
| `定数` | `const` | Compile-time constant |
| `読取専用` | `readonly` | Read-only |
| `抽象` | `abstract` | Abstract member or type |
| `仮想` | `virtual` | Allow overriding |
| `オーバーライド` | `override` | Override implementation |
| `封印` | `sealed` | Seal a type or override |
| `部分` | `partial` | Partial declaration |
| `非同期` | `async` | Async method |
| `待機` | `await` | Await completion |
| `参照` | `ref` | Pass by reference |
| `出力先` | `out` | Output parameter |
| `可変引数` | `params` | Variable arguments |
| `型判定` | `is` | Test a type or pattern |
| `型変換` | `as` | Cast or return null |
| `型情報` | `typeof` | Get a type object |
| `既定値` | `default` | Default value |
| `名前取得` | `nameof` | Symbol name |
| `起動引数` | `args` | Script arguments |

### Declarations, generics and references

| J# | C# / .NET | Meaning |
|---|---|---|
| `構造体` | `struct` | Value type |
| `インターフェース` | `interface` | Type contract |
| `列挙型` | `enum` | Enumeration |
| `レコード` | `record` | Record with value equality |
| `デリゲート` | `delegate` | Delegate type |
| `型制約` | `where` | Type parameter constraint |
| `入力参照` | `in` | Read-only reference |
| `範囲限定` | `scoped` | Limit reference lifetime |
| `外部` | `extern` | External implementation |
| `揮発性` | `volatile` | Volatile field |
| `必須` | `required` | Required initialization |
| `演算子` | `operator` | Operator overload |
| `暗黙` | `implicit` | Implicit conversion |
| `明示` | `explicit` | Explicit conversion |
| `取得` | `get` | Getter |
| `設定` | `set` | Setter |
| `初期設定` | `init` | Init-only setter |
| `イベント` | `event` | Event declaration |
| `購読` | `add` | Event add accessor |
| `解除` | `remove` | Event remove accessor |
| `大域` | `global` | Global namespace |
| `非管理` | `unmanaged` | Unmanaged type constraint |
| `非ヌル型` | `notnull` | Non-null type constraint |

### LINQ queries

| J# | C# / .NET | Meaning |
|---|---|---|
| `取得元` | `from` | Introduce a range variable |
| `対象内` | `in` | Sequence source |
| `条件抽出` | `where` | Filter elements |
| `一時定義` | `let` | Bind intermediate result |
| `内部結合` | `join` | Join sequences |
| `結合元` | `on` | Left join key |
| `結合一致` | `equals` | Right join key |
| `順序` | `orderby` | Order by key |
| `小順` | `ascending` | Ascending |
| `大順` | `descending` | Descending |
| `射影` | `select` | Project a result |
| `集約` | `group` | Group elements |
| `分類基準` | `by` | Group key |
| `続行先` | `into` | Continue query |

<a id="access"></a>

## Access

### Access to types and members

| J# | C# / .NET | Meaning |
|---|---|---|
| `公開` | `public` | Public access |
| `非公開` | `private` | Private access |
| `保護` | `protected` | Protected access |
| `内部` | `internal` | Assembly access |
| `ファイル限定` | `file` | Type visible in this file only |

<a id="operator"></a>

## Operators

### Arithmetic and assignment

| J# | C# / .NET | Meaning |
|---|---|---|
| `足す` | `+` | Add, concatenate or unary plus |
| `引く` | `-` | Subtract or negate |
| `掛ける` | `*` | Multiply |
| `割る` | `/` | Divide |
| `余り` | `%` | Remainder |
| `増やす` | `++` | Increment |
| `減らす` | `--` | Decrement |
| `足して代入` | `+=` | Add and assign |
| `引いて代入` | `-=` | Subtract and assign |
| `掛けて代入` | `*=` | Multiply and assign |
| `割って代入` | `/=` | Divide and assign |
| `余り代入` | `%=` | Assign remainder |

### Comparison, choice and logic

| J# | C# / .NET | Meaning |
|---|---|---|
| `等しい` | `==` | Equal |
| `異なる` | `!=` | Not equal |
| `未満` | `<` | Less than |
| `以下` | `<=` | Less than or equal |
| `より大きい` | `>` | Greater than |
| `以上` | `>=` | Greater than or equal |
| `かつ` | `&&` | Short-circuit AND |
| `または` | `\|\|` | Short-circuit OR |
| `否定` | `!` | Logical NOT |
| `ならば` | `?` | True branch |
| `そうでなければ` | `:` | False branch |

### Bits and shifts

| J# | C# / .NET | Meaning |
|---|---|---|
| `論理積` | `&` | Bitwise or eager AND |
| `論理和` | `\|` | Bitwise or eager OR |
| `排他和` | `^` | Exclusive OR |
| `ビット反転` | `~` | Bitwise complement |
| `左移動` | `<<` | Left shift |
| `右移動` | `>>` | Right shift |
| `符号無右移動` | `>>>` | Zero-fill right shift |
| `積代入` | `&=` | AND and assign |
| `和代入` | `\|=` | OR and assign |
| `排他和代入` | `^=` | XOR and assign |
| `左移動代入` | `<<=` | Left shift and assign |
| `右移動代入` | `>>=` | Right shift and assign |
| `符号無右移動代入` | `>>>=` | Zero-fill shift and assign |

### Access, null, ranges and functions

| J# | C# / .NET | Meaning |
|---|---|---|
| `ご不在なら` | `??` | Use a fallback if the addressee is absent |
| `なければ` | `??` | Fallback for null |
| `なければ代入` | `??=` | Assign only if null |
| `安全参照` | `?.` | Null-conditional member access |
| `安全添字` | `?[` | Null-conditional indexing |
| `非ヌル` | `!` | Null-forgiving postfix |
| `末尾から` | `^` | Index from end |
| `区間` | `..` | Half-open range |
| `写す` | `=>` | Lambda or switch arm |
| `別名参照` | `::` | Qualify alias |
| `複製変更` | `with` | Copy with changes |
| `型の大きさ` | `sizeof` | Size in bytes |
| `検査` | `checked` | Check overflow |
| `未検査` | `unchecked` | Unchecked arithmetic |
| `例外送出` | `throw` | Throw expression |

### Patterns

| J# | C# / .NET | Meaning |
|---|---|---|
| `かつ型` | `and` | Both patterns |
| `または型` | `or` | Either pattern |
| `否定型` | `not` | Negated pattern |

### Unsafe code

| J# | C# / .NET | Meaning |
|---|---|---|
| `非安全` | `unsafe` | Unsafe context |
| `固定` | `fixed` | Pin an object |
| `スタック確保` | `stackalloc` | Stack allocation |
| `アドレス` | `&` | Address of a variable |
| `間接参照` | `*` | Dereference a pointer |
| `ポインタ参照` | `->` | Pointer member access |

<a id="type"></a>

## .NET types and namespaces

### Namespaces, console, numbers and strings

| J# | C# / .NET | Meaning |
|---|---|---|
| `システム` | `System` | Core namespace |
| `入出力` | `IO` | Input/output namespace |
| `テキスト` | `Text` | Text namespace |
| `コレクション` | `Collections` | Collections namespace |
| `ジェネリック` | `Generic` | Generic collections namespace |
| `コンソール` | `Console` | Terminal input and output |
| `コンソール色` | `ConsoleColor` | Console color |
| `数学` | `Math` | Math functions |
| `単精度数学` | `MathF` | Single-precision math |
| `乱数` | `Random` | Pseudo-random generator |
| `変換` | `Convert` | Type conversion |
| `配列` | `Array` | Array operations |
| `ビット変換` | `BitConverter` | Numbers and bytes |
| `文字列ビルダー` | `StringBuilder` | Mutable text buffer |
| `文字コード` | `Encoding` | Text encoding |
| `環境` | `Environment` | Runtime environment |
| `型` | `Type` | Type metadata |
| `識別子` | `Guid` | Unique identifier |
| `比較方法` | `StringComparison` | String comparison mode |
| `文字列比較` | `StringComparer` | String comparer |

### Collections and LINQ

| J# | C# / .NET | Meaning |
|---|---|---|
| `リスト` | `List` | Resizable list |
| `辞書` | `Dictionary` | Key-value dictionary |
| `集合` | `HashSet` | Hash-based set |
| `整列集合` | `SortedSet` | Sorted set |
| `整列辞書` | `SortedDictionary` | Key-sorted dictionary |
| `キュー` | `Queue` | First in, first out |
| `スタック` | `Stack` | Last in, first out |
| `連結リスト` | `LinkedList` | Doubly linked list |
| `キー値組` | `KeyValuePair` | Key-value pair |
| `列挙` | `Enumerable` | LINQ operators |
| `列挙可能` | `IEnumerable` | Enumerable sequence |
| `リスト型` | `IList` | List interface |
| `辞書型` | `IDictionary` | Dictionary interface |
| `集合型` | `ISet` | Set interface |
| `関数` | `Func` | Function with result |
| `操作` | `Action` | Action without result |
| `述語` | `Predicate` | Boolean test |
| `比較器` | `Comparer` | Ordering comparer |
| `等値比較器` | `EqualityComparer` | Equality comparer |

### Time, tasks and files

| J# | C# / .NET | Meaning |
|---|---|---|
| `日時` | `DateTime` | Date and time |
| `日付型` | `DateOnly` | Date only |
| `時刻型` | `TimeOnly` | Time only |
| `期間` | `TimeSpan` | Duration |
| `時差付日時` | `DateTimeOffset` | Timestamp with UTC offset |
| `タスク` | `Task` | Asynchronous task |
| `ファイル` | `File` | File operations |
| `フォルダ` | `Directory` | Directory operations |
| `パス` | `Path` | Path components |
| `読取ストリーム` | `StreamReader` | Read text from a stream |
| `書込ストリーム` | `StreamWriter` | Write text to a stream |
| `メモリストリーム` | `MemoryStream` | In-memory stream |

### Exceptions

| J# | C# / .NET | Meaning |
|---|---|---|
| `例外` | `Exception` | Base exception |
| `引数例外` | `ArgumentException` | Invalid argument |
| `引数範囲外例外` | `ArgumentOutOfRangeException` | Argument out of range |
| `引数ヌル例外` | `ArgumentNullException` | Null argument |
| `無効操作例外` | `InvalidOperationException` | Invalid operation |
| `形式例外` | `FormatException` | Invalid format |
| `範囲外例外` | `IndexOutOfRangeException` | Index out of bounds |
| `ゼロ除算例外` | `DivideByZeroException` | Division by zero |
| `入出力例外` | `IOException` | Input/output error |
| `未実装例外` | `NotImplementedException` | Missing implementation |
| `オーバーフロー例外` | `OverflowException` | Overflow |

### More .NET types and interfaces

| J# | C# / .NET | Meaning |
|---|---|---|
| `比較可能` | `IComparable` | Ordering contract |
| `等値判定型` | `IEquatable` | Equality contract |
| `破棄可能` | `IDisposable` | Disposable resource |
| `非同期破棄可能` | `IAsyncDisposable` | Async disposal |
| `非同期列挙可能` | `IAsyncEnumerable` | Async sequence |
| `読取リスト` | `IReadOnlyList` | Read-only list |
| `読取辞書` | `IReadOnlyDictionary` | Read-only dictionary |
| `読取集合` | `IReadOnlySet` | Read-only set |
| `読取コレクション` | `IReadOnlyCollection` | Read-only collection |
| `コレクション型` | `ICollection` | Collection contract |
| `列挙子` | `IEnumerator` | Enumerator |
| `配列区間` | `ArraySegment` | Array segment |
| `スパン` | `Span` | View over contiguous memory |
| `読取スパン` | `ReadOnlySpan` | Read-only span |
| `メモリ` | `Memory` | Memory buffer |
| `読取メモリ` | `ReadOnlyMemory` | Read-only memory |
| `範囲型` | `Range` | Range of indices |
| `索引型` | `Index` | Index from either end |
| `タプル` | `Tuple` | Reference tuple |
| `値タプル` | `ValueTuple` | Value tuple |
| `ヌル許容` | `Nullable` | Nullable value type |
| `半精度` | `Half` | Half-precision number |
| `大整数` | `BigInteger` | Arbitrary-precision integer |
| `複素数` | `Complex` | Complex number |
| `優先キュー` | `PriorityQueue` | Priority queue |
| `遅延型` | `Lazy` | Lazy initialization |
| `弱参照` | `WeakReference` | Weak reference |
| `文字列読取` | `StringReader` | Reader over a string |
| `文字列書込` | `StringWriter` | Writer to a string |
| `ストリーム` | `Stream` | Byte stream |
| `テキスト読取` | `TextReader` | Text reader |
| `テキスト書込` | `TextWriter` | Text writer |
| `ファイル情報` | `FileInfo` | File metadata |
| `フォルダ情報` | `DirectoryInfo` | Directory metadata |
| `ファイルストリーム` | `FileStream` | File stream |
| `ファイルモード` | `FileMode` | File open mode |
| `正規表現` | `Regex` | Regular expression |
| `一致結果` | `Match` | Regex match result |
| `経過時計` | `Stopwatch` | Elapsed time measurement |
| `書式文化` | `CultureInfo` | Culture settings |
| `数値書式` | `NumberStyles` | Number parsing styles |
| `経路識別子` | `Uri` | Resource identifier |
| `同期ロック` | `Lock` | Mutual exclusion lock |
| `スレッド` | `Thread` | Execution thread |
| `取消通知` | `CancellationToken` | Cancellation token |
| `取消元` | `CancellationTokenSource` | Cancellation source |
| `軽量セマフォ` | `SemaphoreSlim` | Lightweight semaphore |
| `値タスク` | `ValueTask` | Value-type task |
| `並列` | `Parallel` | Parallel operations |
| `並行辞書` | `ConcurrentDictionary` | Concurrent dictionary |
| `並行キュー` | `ConcurrentQueue` | Concurrent queue |
| `並行バッグ` | `ConcurrentBag` | Concurrent unordered bag |
| `キー不在例外` | `KeyNotFoundException` | Missing key |
| `未対応例外` | `NotSupportedException` | Unsupported operation |
| `時間切れ例外` | `TimeoutException` | Timeout |
| `取消例外` | `OperationCanceledException` | Operation canceled |
| `ファイル不在例外` | `FileNotFoundException` | File not found |
| `ヌル参照例外` | `NullReferenceException` | Null reference |

<a id="member"></a>

## .NET methods and properties

### Console and common operations

| J# | C# / .NET | Meaning |
|---|---|---|
| `一行出力` | `WriteLine` | Write a line |
| `出力` | `Write` | Write without newline |
| `一行入力` | `ReadLine` | Read a line |
| `入力` | `Read` | Read a character or data |
| `キー入力` | `ReadKey` | Read keypress |
| `消去` | `Clear` | Clear contents |
| `文字色` | `ForegroundColor` | Text color |
| `背景色` | `BackgroundColor` | Background color |
| `色初期化` | `ResetColor` | Reset colors |
| `文字列化` | `ToString` | Convert to string |
| `等価` | `Equals` | Test equality |
| `型取得` | `GetType` | Get runtime type |
| `ハッシュ値取得` | `GetHashCode` | Get hash code |
| `比較` | `Compare` | Compare values |
| `比較対象` | `CompareTo` | Compare to another object |
| `解析` | `Parse` | Parse text |
| `解析試行` | `TryParse` | Try to parse |
| `メッセージ` | `Message` | Exception message |
| `内部例外` | `InnerException` | Inner exception |
| `コマンドライン引数取得` | `GetCommandLineArgs` | Process arguments |
| `改行` | `NewLine` | Platform newline |
| `終了` | `Exit` | Exit process |
| `整数化` | `ToInt32` | Convert to int |
| `長整数化` | `ToInt64` | Convert to long |
| `実数化` | `ToDouble` | Convert to double |
| `真偽値化` | `ToBoolean` | Convert to bool |
| `文字化` | `ToChar` | Convert to char |
| `十進数化` | `ToDecimal` | Convert to decimal |
| `新規識別子` | `NewGuid` | Generate GUID |
| `値` | `Value` | Stored value |
| `値有無` | `HasValue` | Has a value |
| `名前` | `Name` | Object name |

### Math and random numbers

| J# | C# / .NET | Meaning |
|---|---|---|
| `絶対値` | `Abs` | Absolute value |
| `平方根` | `Sqrt` | Square root |
| `累乗` | `Pow` | Raise to a power |
| `最小` | `Min` | Minimum |
| `最大` | `Max` | Maximum |
| `最小値` | `MinValue` | Type minimum |
| `最大値` | `MaxValue` | Type maximum |
| `円周率` | `PI` | Pi |
| `自然対数底` | `E` | Euler’s number |
| `正弦` | `Sin` | Sine |
| `余弦` | `Cos` | Cosine |
| `正接` | `Tan` | Tangent |
| `対数` | `Log` | Logarithm |
| `常用対数` | `Log10` | Base-10 logarithm |
| `指数` | `Exp` | Exponential |
| `符号` | `Sign` | Sign of a number |
| `丸め` | `Round` | Round |
| `切上` | `Ceiling` | Ceiling |
| `切下` | `Floor` | Floor |
| `切捨` | `Truncate` | Truncate toward zero |
| `範囲制限` | `Clamp` | Clamp to range |
| `共有` | `Shared` | Shared instance |
| `次` | `Next` | Random integer |
| `次実数` | `NextDouble` | Random double in [0,1) |

### Strings and arrays

| J# | C# / .NET | Meaning |
|---|---|---|
| `長さ` | `Length` | Length |
| `結合` | `Join` | Join with separator |
| `連結` | `Concat` | Concatenate |
| `分割` | `Split` | Split a string |
| `部分文字列` | `Substring` | Extract substring |
| `置換` | `Replace` | Replace |
| `空白除去` | `Trim` | Trim both ends |
| `大文字化` | `ToUpper` | Uppercase |
| `小文字化` | `ToLower` | Lowercase |
| `前方一致` | `StartsWith` | Check prefix |
| `後方一致` | `EndsWith` | Check suffix |
| `空判定` | `IsNullOrEmpty` | Null or empty |
| `空白判定` | `IsNullOrWhiteSpace` | Null, empty or whitespace |
| `文字配列化` | `ToCharArray` | Character array |
| `位置` | `IndexOf` | First position |
| `最終位置` | `LastIndexOf` | Last position |
| `複製` | `Clone` | Clone |
| `複写` | `Copy` | Copy data |
| `整列` | `Sort` | Sort |
| `反転` | `Reverse` | Reverse order |
| `追記` | `Append` | Append |
| `一行追記` | `AppendLine` | Append a line |

### Collections and queries

| J# | C# / .NET | Meaning |
|---|---|---|
| `件数` | `Count` | Item count |
| `容量` | `Capacity` | Capacity |
| `追加` | `Add` | Add item |
| `一括追加` | `AddRange` | Add a range |
| `挿入` | `Insert` | Insert |
| `削除` | `Remove` | Remove |
| `位置削除` | `RemoveAt` | Remove by index |
| `包含` | `Contains` | Contains value |
| `キー包含` | `ContainsKey` | Contains key |
| `キー一覧` | `Keys` | All keys |
| `値一覧` | `Values` | All values |
| `キー` | `Key` | Key |
| `値取得試行` | `TryGetValue` | Try lookup by key |
| `末尾追加` | `Enqueue` | Enqueue |
| `先頭取出` | `Dequeue` | Dequeue |
| `積上` | `Push` | Push onto stack |
| `取出` | `Pop` | Pop from stack |
| `参照先頭` | `Peek` | Peek without removal |
| `合計` | `Sum` | Sum |
| `平均` | `Average` | Average |
| `先頭` | `First` | First item |
| `先頭又既定` | `FirstOrDefault` | First or default |
| `末尾` | `Last` | Last item |
| `末尾又既定` | `LastOrDefault` | Last or default |
| `選択` | `Select` | Project elements |
| `抽出` | `Where` | Filter elements |
| `存在` | `Any` | Any match |
| `全件一致` | `All` | All match |
| `先頭取得` | `Take` | Take from start |
| `読飛` | `Skip` | Skip from start |
| `重複除去` | `Distinct` | Remove duplicates |
| `昇順` | `OrderBy` | Order by key ascending |
| `降順` | `OrderByDescending` | Order by key descending |
| `範囲` | `Range` | Integer sequence |
| `反復` | `Repeat` | Repeat value |
| `分割列` | `Chunk` | Split into chunks |
| `組合` | `Zip` | Zip by position |
| `番号付` | `Index` | Attach indices |
| `自然昇順` | `Order` | Natural order |
| `自然降順` | `OrderDescending` | Descending order |
| `分類` | `GroupBy` | Group by key |
| `配列化` | `ToArray` | Materialize array |
| `リスト化` | `ToList` | Materialize list |
| `辞書化` | `ToDictionary` | Build dictionary |

### Time, tasks and files

| J# | C# / .NET | Meaning |
|---|---|---|
| `現在` | `Now` | Local time |
| `世界時` | `UtcNow` | UTC time |
| `本日` | `Today` | Today’s date |
| `年` | `Year` | Year |
| `月` | `Month` | Month |
| `日` | `Day` | Day of month |
| `時` | `Hour` | Hour |
| `分` | `Minute` | Minute |
| `秒` | `Second` | Second |
| `曜日` | `DayOfWeek` | Weekday |
| `日数加算` | `AddDays` | Add days |
| `時間加算` | `AddHours` | Add hours |
| `総秒数` | `TotalSeconds` | Total seconds |
| `総日数` | `TotalDays` | Total days |
| `秒指定` | `FromSeconds` | Duration from seconds |
| `遅延` | `Delay` | Async delay |
| `実行` | `Run` | Run task |
| `全完了` | `WhenAll` | When all complete |
| `結果` | `Result` | Task result |
| `全行読込` | `ReadAllLines` | Read all lines |
| `全文読込` | `ReadAllText` | Read all text |
| `全行書込` | `WriteAllLines` | Write all lines |
| `全文書込` | `WriteAllText` | Write all text |
| `全文追記` | `AppendAllText` | Append text |
| `存在確認` | `Exists` | Check existence |
| `ファイル削除` | `Delete` | Delete file or directory |
| `作成` | `Create` | Create |
| `フォルダ作成` | `CreateDirectory` | Create directory |
| `ファイル一覧` | `GetFiles` | List files |
| `パス結合` | `Combine` | Combine paths |
| `ファイル名取得` | `GetFileName` | Get file name |

### Sequences and collections

| J# | C# / .NET | Meaning |
|---|---|---|
| `単一` | `Single` | Exactly one element |
| `単一又既定` | `SingleOrDefault` | Single or default |
| `末尾取得` | `TakeLast` | Take last items |
| `末尾読飛` | `SkipLast` | Skip last items |
| `条件取得` | `TakeWhile` | Take while true |
| `条件読飛` | `SkipWhile` | Skip while true |
| `走査` | `Aggregate` | Fold sequence |
| `平坦化` | `SelectMany` | Map and flatten |
| `追加昇順` | `ThenBy` | Next key ascending |
| `追加降順` | `ThenByDescending` | Next key descending |
| `集合和` | `Union` | Set union |
| `共通部分` | `Intersect` | Set intersection |
| `差集合` | `Except` | Set difference |
| `連続一致` | `SequenceEqual` | Sequence equality |
| `集合化` | `ToHashSet` | Build set |
| `要素取得` | `ElementAt` | Element at index |
| `要素又既定` | `ElementAtOrDefault` | Element or default |
| `型抽出` | `OfType` | Filter by type |
| `要素変換` | `Cast` | Cast elements |
| `検索` | `Find` | Find first |
| `全検索` | `FindAll` | Find all |
| `全削除` | `RemoveAll` | Remove all matches |
| `全件処理` | `ForEach` | Apply to each |
| `追加試行` | `TryAdd` | Try to add |
| `空列` | `Empty` | Empty sequence |
| `空列補完` | `DefaultIfEmpty` | Fallback for empty sequence |
| `型指定比較` | `Default` | Default instance |

### Input, strings and resources

| J# | C# / .NET | Meaning |
|---|---|---|
| `終端読込` | `ReadToEnd` | Read to end |
| `一致判定` | `IsMatch` | Test regex match |
| `一致検索` | `Match` | First match |
| `一致一覧` | `Matches` | All matches |
| `左詰` | `PadRight` | Pad on right |
| `右詰` | `PadLeft` | Pad on left |
| `書式化` | `Format` | Format string |
| `作業場所取得` | `GetCurrentDirectory` | Working directory |
| `一時場所取得` | `GetTempPath` | Temporary path |
| `書出` | `Flush` | Flush buffer |
| `破棄` | `Dispose` | Dispose resources |
| `閉鎖` | `Close` | Close |
| `開く` | `Open` | Open |
| `新規計測` | `StartNew` | Start timing |
| `計測時間` | `Elapsed` | Elapsed time |
| `経過ミリ秒` | `ElapsedMilliseconds` | Elapsed milliseconds |
| `開始` | `Start` | Start |
| `停止` | `Stop` | Stop |
| `再開` | `Restart` | Restart |
| `完了済` | `CompletedTask` | Completed task |
| `完了判定` | `IsCompleted` | Completion status |
| `結果生成` | `FromResult` | Task from result |
| `最初完了` | `WhenAny` | When any completes |
| `待合` | `Wait` | Block until ready |
| `中止` | `Cancel` | Request cancellation |
| `通知` | `Token` | Cancellation token |
| `中止要求` | `IsCancellationRequested` | Cancellation requested |
| `不変文化` | `InvariantCulture` | Invariant culture |
| `既定文化` | `CurrentCulture` | Current culture |
| `識別番号` | `Id` | Identifier |
| `項目一` | `Item1` | First component |
| `項目二` | `Item2` | Second component |
| `項目三` | `Item3` | Third component |

<a id="syntax"></a>

## Grammar and constructs

### Combined modifiers

| J# | C# / .NET | Meaning |
|---|---|---|
| `保護 内部` | `protected internal` | Same assembly or a derived type |
| `非公開 保護` | `private protected` | Derived type in the same assembly |

### Etiquette and references

| J# | C# / .NET | Meaning |
|---|---|---|
| `今日は` | `start` | Greeting on line 1 |
| `Demoです` | `assembly name` | Program name on line 2 |
| `お時間を頂戴し、申し訳ございません` | `every 20 lines` | Apology on every 20th line |
| `ありがとうございました` | `end` | Last line |
| `です` | `;` | End a statement |
| `ます` | `call();` | End a call or command |
| `Tのx` | `T x` | Declare a variable |
| `xさん` | `x` | Refer to a variable |
| `は` | `=` | Assign |
| `で` | `.` | Member access |
| `と` | `,` | List names or arguments |
| `も` | `&&` | All tests pass |
| `か` | `\|\|` | Any test passes |
| `xさんについて{` | `scope` | Bind the current topic |
| `それさん` | `current item` | Current topic |
| `の初期化` | `constructor` | Instance constructor |
| `fを呼ぶ(xさん)` | `f(x)` | Invoke function |
| `xsさんの第(iさん)番` | `xs[i]` | Zero-based element access |
| `型指定(int, xさん)` | `(int)x` | Explicit cast |
| `「…」` | `{…}` | Inline braces |
| `、` | `;` | Internal separator |

### Business etiquette

| J# | C# / .NET | Meaning |
|---|---|---|
| `Demoと申します` | `assembly name` | Introduce the script humbly on line two |
| `でございます` | `;` | Formal です, also for introductions |
| `いたします` | `call();` | Humble ます for a call |
| `xさま` | `x` | Extra respect in place of さん |
| `お言葉ですが(p){` | `if (!(p))` | Politely disagree when the condition is false |
| `あいにく{` | `else` | Unfortunately, take the other branch |
| `次の方、お願いします` | `continue` | Invite the next person |
| `本日はここまでです` | `break` | End the meeting |
| `お茶にします` | `await Task.Yield()` | Yield for a tea break |
| `お帰りの際に F()ます` | `defer` | See a guest out on scope exit |
| `重ね重ね申し訳ございません` | `apology` | Apologize once again |
| `長話になってしまい、申し訳ございません` | `apology` | Apologize for talking too long |
| `何度もお詫びしてしまい、申し訳ございません` | `apology` | Apologize for repeated apologies |
| `お詫びにまでお時間を頂戴し、誠に申し訳ございません` | `apology` | Apologize for the time taken by apologies |

### Selection and guards

| J# | C# / .NET | Meaning |
|---|---|---|
| `(p)だったら{` | `if (p)` | Run when true |
| `もし(p){` | `if (p)` | Alternative condition form |
| `でなければ(p)だったら{` | `else if` | Test next branch |
| `でなければ{` | `else` | Otherwise |
| `vさんで分岐{` | `switch` | Select a branch |
| `1の場合です` | `case 1:` | Case label |
| `それ以外です` | `default:` | Default label |
| `のとき` | `when` | Pattern guard or exception filter |
| `vさんで選ぶ「…」` | `switch expression` | Choose a value by pattern |
| `vさんがあれば(x){` | `is {} x` | Bind a non-null value |
| `dさんに(kさん)があれば(v){` | `TryGetValue` | Look up a key |
| `sさんをintに変換できたら(n){` | `int.TryParse` | Parse without throwing |

### Loops and sequences

| J# | C# / .NET | Meaning |
|---|---|---|
| `(p)の間{` | `while` | While true |
| `まず{ … }(p)の間繰り返します` | `do … while` | Test after the body |
| `繰り返し(a、p、s){` | `for` | Initializer, condition, step |
| `各(varのx 対象内 xsさん){` | `foreach` | Named iteration |
| `非同期各(varのx 対象内 xsさん){` | `await foreach` | Async iteration |
| `xsさんの各xについて{` | `foreach` | Use item as topic |
| `xsさんを一つずつ{` | `foreach` | Unnamed iteration |
| `xsさんを番号付きで(iとx){` | `Index` | Zero-based index |
| `aとbさんを一緒に(xとy){` | `Zip` | Stop at the shortest input |
| `iは1から5まで{` | `inclusive range` | Both endpoints included |
| `3回{` | `repeat` | Repeat three times |
| `のうち(p)だけ` | `Where` | Filter |
| `を(e)にして` | `Select` | Map each item |
| `を(k)ごとに` | `GroupBy` | Group by key |
| `を2つずつ` | `Chunk` | Chunks of two |
| `の上位3件` | `OrderDescending().Take(3)` | Top three |
| `の下位3件` | `Order().Take(3)` | Bottom three |

### Control transfers

| J# | C# / .NET | Meaning |
|---|---|---|
| `抜けます` | `break` | Leave loop or switch |
| `次へ進みます` | `continue` | Continue to next iteration |
| `xさんを返します` | `return x` | Return a value |
| `返します` | `return` | Return without a value |
| `お先に失礼します` | `return` | Polite early return |
| `xさんを順に返します` | `yield return` | Yield one item |
| `列挙終了します` | `yield break` | End iterator |
| `labelの場所です` | `label:` | Define a label |
| `labelへ移ります` | `goto label` | Jump to label |
| `1の場合へ移ります` | `goto case 1` | Jump to case |
| `それ以外へ移ります` | `goto default` | Jump to default |
| `処理を省略します` | `;` | Empty statement |

### Exceptions and resources

| J# | C# / .NET | Meaning |
|---|---|---|
| `試します{` | `try` | Protected block |
| `失敗したら(例外のe){` | `catch` | Catch an exception |
| `最後に{` | `finally` | Always run on exit |
| `eさんを投げます` | `throw e` | Throw an exception |
| `再送出します` | `throw;` | Rethrow |
| `帰りに F()ます` | `defer` | Call on scope exit |
| `使用(varのrはOpen()){` | `using` | Dispose at block end |
| `rさんを使って{` | `using (r)` | Scope an existing resource |
| `使用 varのrはOpen()です` | `using declaration` | Dispose on scope exit |
| `待機 使用(rさん){` | `await using` | Dispose asynchronously |
| `排他(gateさん){` | `lock` | Mutual exclusion |
