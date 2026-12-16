using System.Globalization;

namespace JSharp;

// Built into every distribution. All three translations are required at the call site.
static class Messages
{
    public static string Language => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    public static string Text(string ru, string en, string ja) => Language switch
    {
        "ru" => ru,
        "ja" => ja,
        _ => en
    };

    // Etiquette
    public static string Greeting => Text(
        "Сначала поздоровайтесь. Первая строка — 今日は. Компилятор тоже человек. Почти.",
        "Say hello first. Write 今日は on line 1. The compiler is a person too. Almost.",
        "まずはごあいさつを。1 行目に 今日は と書いてください。コンパイラーも一応、人の子です。");
    public static string Introduction => Text(
        "Представьтесь, например Sakuraです или Sakuraと申します. Визитку можно не прикладывать.",
        "Introduce yourself with Sakuraです or Sakuraと申します. A business card is optional.",
        "Sakuraです または Sakuraと申します のようにお名乗りください。名刺は結構です。");
    public static string Watch => Text(
        "Собеседник впервые взглянул на часы.",
        "Your listener just glanced at the clock.",
        "お相手がちらりと時計をご覧になりました。");
    public static string Laptop => Text(
        "Собеседник вежливо закрыл ноутбук.",
        "Your listener has politely closed their laptop.",
        "お相手がそっとノートパソコンを閉じられました。");
    public static string ColdTea => Text(
        "У собеседника остыл чай.",
        "Your listener’s tea has gone cold.",
        "お相手のお茶が冷めてしまいました。");
    public static string Coat => Text(
        "Собеседник уже в пальто.",
        "Your listener already has their coat on.",
        "お相手はもうコートをお召しです。");
    public static string Chair => Text(
        "Собеседник ушёл. Извинитесь перед его креслом.",
        "Your listener has left. Apologize to the empty chair.",
        "お相手はお帰りになりました。空いた椅子にお詫びしましょう。");
    public static string Apologize(string hint, string apology) => Text(
        $"{hint} Пора извиниться — {apology}",
        $"{hint} Time to apologize — {apology}",
        $"{hint} そろそろお詫びを。{apology}");
    public static string Farewell => Text(
        "В конце поблагодарите собеседника — ありがとうございました. Даже если он ушёл.",
        "Thank your listener with ありがとうございました at the end. Even if they have left.",
        "最後は ありがとうございました で締めくくりましょう。お相手がお帰りになった後でも。");

    // Conditions
    public static string ParticleParens => Text(
        "Проверьте скобки около も или か",
        "Check the parentheses around も or か.",
        "も または か の前後の括弧を確認してください。");
    public static string MixedParticles => Text(
        "В одной группе смешаны も и か. Разделите условия скобками",
        "This group mixes も and か. Put each condition in its own parentheses.",
        "同じグループに も と か が混在しています。条件ごとに括弧で囲んでください。");
    public static string BothSides => Text(
        "Поставьте перечисление только с одной стороны сравнения",
        "Use a list on only one side of the comparison.",
        "列挙できるのは比較の片側だけです。");
    public static string PatternAlternatives => Text(
        "Для альтернативных образцов после 型判定 используйте または型",
        "Use または型 for alternative patterns after 型判定.",
        "型判定 の後で複数のパターンを並べるには または型 を使ってください。");
    public static string MissingValue(string particle) => Text(
        $"Пропущено значение рядом с {particle}",
        $"Missing value next to {particle}.",
        $"{particle} の前後に値が足りません。");
    public static string SharedComparison => Text(
        "Для も и か укажите одно общее сравнение или отдельные условия в скобках",
        "Use one shared comparison for も or か, or put separate conditions in parentheses.",
        "も や か では比較を一つ共有するか、個々の条件を括弧で囲んでください。");
    public static string ComparisonValue => Text(
        "Пропущено значение после сравнения",
        "Expected a value after the comparison operator.",
        "比較演算子の後に値が必要です。");

    // ControlFlow
    public static string Adjourn => Text(
        "Заседание закрывают словами 本日はここまでです",
        "Close the meeting with 本日はここまでです.",
        "会議を終えるときは 本日はここまでです と書いてください。");
    public static string TeaBreak => Text(
        "Чай сам себя не заварит. Напишите お茶にします",
        "Tea won’t brew itself. Write お茶にします.",
        "お茶は勝手には入りません。お茶にします と書いてください。");
    public static string LabelEnding => Text(
        "У метки должно быть окончание です",
        "End a label with です.",
        "ラベルは です で終えてください。");
    public static string MasuEnding => Text(
        "Здесь нужно окончание ます",
        "Use the ending ます here.",
        "ここでは語尾に ます が必要です。");
    public static string CommandForm => Text(
        "Проверьте форму команды",
        "Check the form of the command.",
        "命令の書き方を確認してください。");
    public static string ResourceEnding => Text(
        "Объявление ресурса требует です",
        "End a resource declaration with です.",
        "リソースの宣言は です で終えてください。");
    public static string PropertyEnding => Text(
        "Объявление свойства требует です",
        "End a property declaration with です.",
        "プロパティの宣言は です で終えてください。");
    public static string ForSyntax => Text(
        "Ожидается 繰り返し(начало、условие、шаг){",
        "Expected 繰り返し(start、condition、step){",
        "繰り返し(初期化、条件、更新){ の形で書いてください。");
    public static string ForeachSyntax => Text(
        "Ожидается 各(varのitem 対象内 xsさん){",
        "Expected 各(varのitem 対象内 xsさん){",
        "各(varのitem 対象内 xsさん){ の形で書いてください。");

    // Grammar
    public static string MissingNo(string name) => Text(
        $"Перед именем «{name}» пропущено の",
        $"Missing の before the name “{name}”.",
        $"名前「{name}」の前に の が必要です。");
    public static string DeclarationHonorific => Text(
        "При знакомстве さん не требуется",
        "No need for さん when introducing a variable.",
        "自己紹介に さん は不要です。");
    public static string HonorificPosition => Text(
        "Ставьте さん только после имени переменной",
        "Place さん only after a variable name.",
        "さん は変数名の後にだけ付けてください。");
    public static string DeclarationParticle => Text(
        "Частица の отделяет тип от имени в объявлении",
        "Use の between the type and the name in a declaration.",
        "宣言では型と名前の間に の を入れてください。");
    public static string ConstructorOnly => Text(
        "の初期化 используется при объявлении конструктора",
        "Use の初期化 only when declaring a constructor.",
        "の初期化 はコンストラクターの宣言でのみ使えます。");
    public static string ConstructorDeclaration => Text(
        "Объявите конструктор через の初期化",
        "Declare a constructor with の初期化.",
        "コンストラクターは の初期化 で宣言してください。");
    public static string DeferredMethod => Text(
        "После 帰りに нужен вызов метода",
        "A method call must follow 帰りに.",
        "帰りに の後にメソッド呼び出しが必要です。");
    public static string CallEnding => Text(
        "Вызов должен заканчиваться на ます",
        "End a call with ます.",
        "呼び出しは ます で終えてください。");
    public static string DesuEnding => Text(
        "Здесь нужно окончание です",
        "Use the ending です here.",
        "ここでは語尾に です が必要です。");
    public static string FieldEnding => Text(
        "Поле объявляется с окончанием です",
        "End a field declaration with です.",
        "フィールドの宣言は です で終えてください。");
    public static string NotVariable(string id) => Text(
        $"«{id}» не переменная. Уберите さん",
        $"“{id}” is not a variable. Remove さん.",
        $"「{id}」は変数ではありません。さん を外してください。");
    public static string MissingHonorific(string id) => Text(
        $"«{id}» и вы ещё не на ты. Обратитесь вежливо — {id}さん",
        $"You and “{id}” aren’t that close yet. Please say {id}さん.",
        $"「{id}」とはまだ呼び捨てにする仲ではありません。{id}さん とお呼びください。");

    // Groups
    public static string MissingItem(string token) => Text(
        $"В перечислении пропущен элемент перед {token}",
        $"Missing list item before {token}.",
        $"{token} の前に列挙する要素がありません。");
    public static string MissingLastItem => Text(
        "В конце перечисления пропущен элемент",
        "Missing item at the end of the list.",
        "列挙の末尾に要素がありません。");
    public static string IndividualValues => Text(
        "Для отдельных значений пишите intのxは1とyは2です",
        "For separate initializers, write intのxは1とyは2です.",
        "初期値を別々に指定するには intのxは1とyは2です と書いてください。");
    public static string GroupEnding => Text(
        "Завершите групповое присваивание на です",
        "End a group assignment with です.",
        "一括代入は です で終えてください。");
    public static string NameAfterTo => Text(
        "После と укажите имя без типа и さん",
        "After と, give just the name, without the type or さん.",
        "と の後は型も さん も付けずに名前だけを書いてください。");
    public static string AssignmentParticle => Text(
        "После перечисления переменных ожидается は",
        "Expected は after the list of variables.",
        "変数の列挙の後に は が必要です。");
    public static string GroupDeclaration => Text(
        "Для объявления группы используйте は",
        "Use は to declare a group.",
        "複数の変数をまとめて宣言するには は を使ってください。");
    public static string ExtraOperand(string operation) => Text(
        $"Лишнее выражение после {operation}",
        $"Unexpected expression after {operation}.",
        $"{operation} の後に余分な式があります。");
    public static string GroupSize(int names, int values) => Text(
        $"Имен в группе — {names}, значений — {values}. Дайте одно общее значение или по одному для каждого имени",
        $"The group has {names} names and {values} values. Give one shared value or one value per name.",
        $"名前は {names} 個、値は {values} 個です。共通の値を一つ、または名前ごとに一つずつ指定してください。");
    public static string LoopNames(string marker) => Text(
        $"Укажите имена в скобках после {marker}",
        $"Put the names in parentheses after {marker}.",
        $"{marker} の後に名前を括弧で囲んで書いてください。");
    public static string LoopHonorific => Text(
        "В цикле нужны имена без さん",
        "Declare loop variables without さん.",
        "ループ変数の宣言には さん を付けないでください。");
    public static string IndexAndItem => Text(
        "Нужны индекс и элемент — を番号付きで(iとitem)",
        "Supply an index and an item — を番号付きで(iとitem).",
        "添字と要素の名前を を番号付きで(iとitem) の形で指定してください。");
    public static string ZipSources => Text(
        "Для совместного цикла нужны минимум две коллекции через と",
        "A combined loop requires at least two collections joined by と.",
        "同時に走査するには、二つ以上のコレクションを と でつないでください。");
    public static string ZipNames => Text(
        "Для каждой коллекции в を一緒に нужно одно имя",
        "Give one name per collection in を一緒に.",
        "を一緒に ではコレクションごとに名前を一つずつ指定してください。");

    // Lexer
    public static string MemberAccess => Text(
        "Обращайтесь к членам через で, например コンソールで一行出力",
        "Use で to access members, as in コンソールで一行出力.",
        "メンバーにアクセスするには コンソールで一行出力 のように で を使ってください。");
    public static string Assignment => Text(
        "Для присваивания используйте は, для сравнения — ==",
        "Use は for assignment and == for comparison.",
        "代入には は、比較には == を使ってください。");
    public static string Semicolon => Text(
        "Вместо ; поставьте です или ます",
        "Replace ; with です or ます.",
        "; の代わりに です または ます を使ってください。");
    public static string UnclosedLiteral => Text(
        "Незакрытая строка или символ",
        "Unterminated string or character literal.",
        "文字列または文字リテラルが閉じられていません。");
    public static string UnexpectedCharacter(char character, int column) => Text(
        $"Неожиданный знак «{character}» в столбце {column}",
        $"Unexpected character “{character}” in column {column}.",
        $"{column} 列目に予期しない文字「{character}」があります。");
    public static string AccessModifier(string value, string modifier) => Text(
        $"Модификатор доступа «{value}» пишется «{modifier}»",
        $"Write the access modifier “{value}” as “{modifier}”.",
        $"アクセス修飾子「{value}」は「{modifier}」と書いてください。");
    public static string ReservedName(string value) => Text(
        $"«{value}» недоступно в J#. Проверьте таблицу синтаксиса",
        $"“{value}” is unavailable in J#. Check the syntax table.",
        $"J# では「{value}」は使えません。構文一覧を確認してください。");
    public static string DoubleHonorific => Text(
        "Достаточно одного さん или さま. Переменная уже поклонилась.",
        "One さん or さま is enough. The variable has already bowed.",
        "さん か さま は一度で十分です。変数はもうお辞儀を済ませました。");

    // Translator
    public static string ExtraBrace => Text(
        "Лишняя закрывающая скобка",
        "Unexpected closing brace.",
        "閉じ波括弧が余分です。");
    public static string UnclosedBlock => Text(
        "Перед благодарностью закройте блок знаком }",
        "Close the block with } before saying thank you.",
        "お礼を言う前に } でブロックを閉じてください。");
    public static string BlockHeader => Text(
        "Проверьте заголовок блока",
        "Check the block header.",
        "ブロックの先頭行を確認してください。");
    public static string BracePosition => Text(
        "Скобки блока требуют отдельной строки",
        "Put each block boundary on its own line.",
        "ブロックの区切りごとに改行してください。");
    public static string StatementEnding => Text(
        "Не обрывайте фразу на полуслове. Завершите строку на です или вызов на ます",
        "Please finish your sentence. End a statement with です or a call with ます.",
        "どうぞ最後までお話しください。文は です、呼び出しは ます で終えてください。");
    public static string EmptyStatement => Text(
        "Перед окончанием нужна инструкция",
        "Expected a statement before the ending.",
        "語尾の前に文が必要です。");
    public static string DeferredCall => Text(
        "После 帰りに нужен вызов с окончанием ます",
        "After 帰りに, write a call ending in ます.",
        "帰りに の後に ます で終わる呼び出しを書いてください。");
    public static string ParseSyntax => Text(
        "Укажите тип и имя результата — textさんをintに変換できたら(value){",
        "Supply the result type and name — textさんをintに変換できたら(value){",
        "結果の型と名前を textさんをintに変換できたら(value){ の形で指定してください。");
    public static string LookupSyntax => Text(
        "Ключ словаря пишется в скобках — pricesさんに(keyさん)があれば(price){",
        "Enclose the dictionary key in parentheses — pricesさんに(keyさん)があれば(price){",
        "辞書のキーは pricesさんに(keyさん)があれば(price){ のように括弧で囲んでください。");
    public static string ConditionParens => Text(
        "Условие должно стоять в скобках",
        "Enclose the condition in parentheses.",
        "条件を括弧で囲んでください。");
    public static string RangeSyntax => Text(
        "Диапазон записывается iは1から10まで{",
        "Write a range as iは1から10まで{",
        "範囲は iは1から10まで{ の形で書いてください。");
    public static string UnknownHeader => Text(
        "Неизвестный заголовок блока. Для условия используйте (…)だったら{",
        "Unknown block header. For a condition, use (…)だったら{",
        "ブロックの先頭行を解釈できません。条件分岐には (…)だったら{ を使ってください。");
    public static string VariableName(string token) => Text(
        $"Ожидается имя переменной вместо «{token}»",
        $"Expected a variable name instead of “{token}”.",
        $"「{token}」の位置に変数名が必要です。");
    public static string MultipleTopics => Text(
        "В совместном цикле несколько возможных адресатов. Укажите имя с さん или задайте тему через について",
        "This loop has several possible subjects. Use a name with さん or set the topic with について.",
        "同時に走査するループには主語の候補が複数あります。名前に さん を付けるか、について で話題を指定してください。");
    public static string MissingTopic => Text(
        "Не задана тема. Укажите имя с さん или откройте блок itemさんについて{",
        "No current topic. Use a name with さん or open an itemさんについて{ block.",
        "話題が未指定です。名前に さん を付けるか、itemさんについて{ でブロックを始めてください。");
    public static string MissingExpression => Text(
        "Пропущено выражение",
        "Missing expression.",
        "式がありません。");
    public static string TypeBeforeNo => Text(
        "Перед の нужен тип",
        "Expected a type before の.",
        "の の前に型が必要です。");
    public static string NameBeforeSan => Text(
        "Перед さん нужно имя",
        "Expected a name before さん.",
        "さん の前に名前が必要です。");
    public static string CallSyntax => Text(
        "Ожидается имяを呼ぶ(аргументы)",
        "Expected nameを呼ぶ(arguments).",
        "nameを呼ぶ(arguments) の形で書いてください。");
    public static string IndexSyntax => Text(
        "Ожидается xsさんの第(iさん)番",
        "Expected xsさんの第(iさん)番.",
        "xsさんの第(iさん)番 の形で書いてください。");
    public static string IndexEnd => Text(
        "После индекса требуется 番",
        "Expected 番 after the index.",
        "添字の後に 番 が必要です。");
    public static string CastSyntax => Text(
        "Ожидается 型指定(тип, значение)",
        "Expected 型指定(type, value).",
        "型指定(型, 値) の形で書いてください。");
    public static string TypeParticle(string s) => Text(
        $"После {s} нужна частица の",
        $"Expected の after {s}.",
        $"{s} の後に助詞 の が必要です。");
    public static string FilterSyntax => Text(
        "Ожидается のうち(условие)だけ",
        "Expected のうち(condition)だけ.",
        "のうち(条件)だけ の形で書いてください。");
    public static string FilterEnd => Text(
        "После условия отбора нужно だけ",
        "Expected だけ after the filter condition.",
        "絞り込み条件の後に だけ が必要です。");
    public static string ProjectionSyntax => Text(
        "Ожидается を(выражение)にして, を(ключ)ごとに или を2つずつ",
        "Expected を(expression)にして, を(key)ごとに or を2つずつ.",
        "を(式)にして、を(キー)ごとに、または を2つずつ の形で書いてください。");
    public static string ItemCount(string s) => Text(
        $"Укажите число элементов — {s}3件 или {s}(nさん)件",
        $"Specify the item count — {s}3件 or {s}(nさん)件.",
        $"件数を {s}3件 または {s}(nさん)件 の形で指定してください。");
    public static string UnexpectedToken(string s) => Text(
        $"Лишнее «{s}» внутри выражения",
        $"Unexpected “{s}” in the expression.",
        $"式の中に余分な「{s}」があります。");
    public static string MissingParen => Text(
        "Не хватает закрывающей скобки )",
        "Missing closing parenthesis ).",
        "閉じ括弧 ) が足りません。");

    // Vocabulary
    public static string SystemName(string id, string jp) => Text(
        $"В библиотеке J# «{id}» пишется «{jp}»",
        $"In the J# library, write “{id}” as “{jp}”.",
        $"J# のライブラリでは「{id}」を「{jp}」と書いてください。");

    // Command line
    public static string InvalidLanguage => Text(
        "Выберите язык en, ja или ru.",
        "Choose a language code from en, ja or ru.",
        "言語コードは en、ja、ru のいずれかを指定してください。");
    public static string InvalidArguments => Text(
        "Проверьте команду и её аргументы.",
        "Check the command and its arguments.",
        "コマンドと引数を確認してください。");
    public static string Passed => Text("проверка пройдена", "check passed", "検査に合格しました");
    public static string ScriptFailed => Text(
        "Скрипт завершился с исключением.",
        "The script threw an exception.",
        "スクリプトで例外が発生しました。");
    public static string ReadError(Exception error) => error switch
    {
        FileNotFoundException or DirectoryNotFoundException => Text(
            "Файл не найден.", "File not found.", "ファイルが見つかりません。"),
        UnauthorizedAccessException => Text(
            "Нет доступа к файлу.", "Access denied.", "ファイルへのアクセスが拒否されました。"),
        System.Text.DecoderFallbackException => Text(
            "Ожидается текст в кодировке UTF-8.", "Expected UTF-8 text.", "UTF-8 のテキストが必要です。"),
        PathTooLongException => Text(
            "Слишком длинный путь.", "The path is too long.", "パスが長すぎます。"),
        ArgumentException or NotSupportedException => Text(
            "Некорректный путь к файлу.", "Invalid file path.", "ファイルのパスが無効です。"),
        _ => Text("Не удалось прочитать файл.", "Could not read the file.", "ファイルを読み込めませんでした。")
    };
}
