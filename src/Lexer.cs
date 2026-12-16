using System.Text.RegularExpressions;

namespace JSharp;

static class Lexer
{
    // Hiragana separates names even without whitespace. Match long particles first.
    static readonly string Words = string.Join("|", Vocabulary.Spellings
        .Where(w => w.Any(c => c is >= 'ぁ' and <= 'ゖ'))
        .OrderByDescending(w => w.Length).Select(Regex.Escape));
    static readonly Regex Token = new("""
        \G(?:
              \s+ | //.*
            | "(?:\\.|[^"\\])*" | '(?:\\.|[^'\\])*'
            | お言葉ですが | お茶にし | 本日はここまで | 次の方、お願いし
            | でございます | いたします | さま | あいにく | お帰りの際に
            | @WORDS@
            | でなければ | で分岐 | で選ぶ | だったら | のうち | つずつ | について | の各 | の間繰り返し | の間 | の初期化
            | から | まで | だけ | です | ます | さん | それ以外へ移り | それ以外 | それ | を返し | を投げ
            | 次へ進み | 抜け | 返し | 帰りに | お先に失礼し | 試し | 失敗したら | 最後に
            | を一緒に | を一つずつ | を番号付きで | に変換できたら | があれば
            | にして | ごとに | の上位 | の下位
            | の場合へ移り | の場合 | へ移り | の場所
            | を順に返し | 列挙終了し | 再送出し | を使って
            | 繰り返し | まず | もし | のとき | を省略し
            | の第 | を呼ぶ
            | [はのでを回とにもか「」、]
            | [\p{L}_-[ぁ-ゖ回]][\p{L}\p{Nd}_-[ぁ-ゖ回]]*
            | 0[xX][a-fA-F0-9_]+[uUlL]* | 0[bB][01_]+[uUlL]*
            | [0-9][0-9_]*(?:\.[0-9_]+)?(?:[eE][+-]?[0-9_]+)?[dDfFmMuUlL]*
            | >>>= | >>= | <<= | >>> | \.\. | :: | -> | \?で | \?\[ | \?\?= | \?\? | => | == | != | <= | >= | && | \|\| | \+\+ | --
            | [-+*/%&|^]= | << | >> | [()\[\]{},:?!+*/%~&|^<>-]
        )
        """.Replace("@WORDS@", Words), RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);

    static readonly HashSet<string> Replaced = [
        "if", "else", "while", "do", "for", "foreach", "return", "break", "continue",
        "try", "catch", "finally", "throw", "switch", "goto", "yield", "using", "namespace"
    ];

    public static List<string> Scan(string line, int number)
    {
        List<string> tokens = [];
        int fileIndex = -1;
        for (int i = 0; i < line.Length;)
        {
            var match = Token.Match(line, i);
            if (!match.Success)
                throw new LanguageError(number, line[i] switch
                {
                    '.' => "Обращайтесь к членам через で, например コンソールで一行出力",
                    '=' => "Для присваивания используйте は, для сравнения — ==",
                    ';' => "Вместо ; поставьте です или ます",
                    '"' or '\'' => "Незакрытая строка или символ",
                    _ => $"Неожиданный знак «{line[i]}» в столбце {i + 1}"
                });
            string value = match.Value;
            if (value.StartsWith("//")) break;
            i += match.Length;
            if (char.IsWhiteSpace(value[0])) continue;
            // "file" is contextual. A variable named file is still legal.
            if (value == "file") fileIndex = tokens.Count;
            else if (Vocabulary.Access.TryGetValue(value, out string? modifier))
                throw new LanguageError(number, $"Модификатор доступа «{value}» пишется «{modifier}»");
            if (value.StartsWith("__js", StringComparison.Ordinal) || Replaced.Contains(value))
                throw new LanguageError(number, $"«{value}» недоступно в J#. Проверьте таблицу синтаксиса");
            if (value is "さん" or "さま" && tokens.LastOrDefault() == "さん")
                throw new LanguageError(number, "Достаточно одного さん или さま. Переменная уже поклонилась.");
            tokens.Add(value switch
            {
                "?で" => "?.",
                "さま" => "さん",
                "でございます" => "です",
                "いたします" => "ます",
                "あいにく" => "でなければ",
                "お帰りの際に" => "帰りに",
                _ => Vocabulary.Keyword(value)
            });
        }
        if (fileIndex >= 0 && tokens.Skip(fileIndex + 1).Any(t =>
                t is "class" or "struct" or "interface" or "record" or "enum" or "delegate"))
            throw new LanguageError(number, $"Модификатор доступа «file» пишется «{Vocabulary.Access["file"]}»");
        return tokens;
    }
}
