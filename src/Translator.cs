using System.Text;

namespace JSharp;

// One physical line is one statement or block boundary. Preserve its source
// location even when a class must move below C# top-level statements.
sealed partial class Translator
{
    readonly List<(int Line, string Code)> body = [], types = [];
    // A block inherits the enclosing topic unless its header supplies a new one.
    readonly record struct Topic(string? Name = null, bool IsMultiple = false);
    readonly Stack<Topic> scopes = new();
    Topic Current => scopes.TryPeek(out var topic) ? topic : default;
    int line;
    bool inType, range, deferred;

    LanguageError Error(string message) => new(line, message);

    public string Translate(string[] lines)
    {
        for (line = 3; line < lines.Length; line++)
        {
            string source = lines[line - 1];
            if (Etiquette.IsApology(source)) continue;
            var tokens = ShareHonorifics(Lexer.Scan(source, line));
            if (tokens.Count == 0) continue;

            if (tokens[0] == "}" && !scopes.TryPop(out _)) throw Error("Лишняя закрывающая скобка");
            if (scopes.Count == 0 && TypeHeader(tokens)) inType = true;
            string code = Statement(tokens);
            (inType ? types : body).Add((line, code));
            if (scopes.Count == 0) inType = false;
        }
        if (scopes.Count != 0) throw Error("Перед благодарностью закройте блок знаком }");

        var cs = new StringBuilder("""
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.IO;
            using System.Text;
            using System.Threading.Tasks;
            using System.Threading;
            using System.Diagnostics;
            using System.Text.RegularExpressions;
            using System.Globalization;
            using System.Numerics;
            using System.Collections.Concurrent;

            """);
        // A greeting and a thank-you are a complete, silent program.
        if (body.Count == 0) cs.AppendLine("return;");
        int previous = -1;
        foreach (var (n, code) in body.Concat(types))
        {
            if (n != previous + 1) cs.AppendLine($"#line {n}");
            cs.AppendLine(code);
            previous = n;
        }
        cs.AppendLine("#line default");
        if (range) cs.AppendLine(RangeHelper);
        if (deferred) cs.AppendLine(DeferHelper);
        return cs.ToString();
    }

    string Statement(List<string> t)
    {
        if (t is ["}"]) return "}";
        if (t is ["}", "(", .., ")", "の間繰り返し", "ます"])
            return "} while " + Expr(t[1..^2]) + ";";
        if (t[^1] == "{")
        {
            t.RemoveAt(t.Count - 1);
            string prefix = t.Count > 0 && t[0] == "}" ? "} " : "";
            if (prefix.Length > 0) t.RemoveAt(0);
            if (t.Count == 0 || t.Contains("}") || t.Contains("{"))
                throw Error("Проверьте заголовок блока");
            if (t[^1] == "について" && !t.Contains("の各"))
            {
                // Evaluate once, in the outer context, even if the target is a call.
                string target = Expr(t[..^1]);
                string local = $"__jsTopic{line}";
                scopes.Push(new(local));
                return $"{prefix}{{ var {local} = {target};";
            }
            Topic topic = Current;
            var header = Header(t, ref topic);
            scopes.Push(topic);
            return prefix + header + " {";
        }
        if (t.Contains("{") || t.Contains("}")) throw Error("Скобки блока требуют отдельной строки");
        string end = t[^1];
        if (end is not ("です" or "ます"))
            throw Error("Не обрывайте фразу на полуслове. Завершите строку на です или вызов на ます");
        t.RemoveAt(t.Count - 1);
        if (t.Count == 0) throw Error("Перед окончанием нужна инструкция");
        if (ControlStatement(t, end) is { } control) return control;
        if (t[0] == "帰りに")
        {
            if (end != "ます" || t[^1] != ")") throw Error("После 帰りに нужен вызов с окончанием ます");
            deferred = true;
            return $"using var __jsExit{line} = new __jsExit(() => {Expr(t[1..])});";
        }
        if (t.Contains("と") && GroupedStatement(t, end) is { } group) return group;
        return $"{Expr(t)};/*{end}*/";
    }

    string Header(List<string> t, ref Topic topic)
    {
        if (t is ["でなければ"]) return "else";
        if (ControlHeader(t, ref topic) is { } control) return control;
        if (t[^1] == "を一つずつ")
        {
            topic = new($"__jsItem{line}");
            return $"foreach (var {topic.Name} in {Sequence(t[..^1])})";
        }
        if (t is [.., "に変換できたら", "(", _, ")"])
        {
            if (t.Count < 7 || t[^6] != "を")
                throw Error("Укажите тип и имя результата — textさんをintに変換できたら(value){");
            topic = new(Name(t[^2]));
            return $"if ({Vocabulary.MarkOriginal(t[^5])}.TryParse({Expr(t[..^6])}, out var {topic.Name}))";
        }
        if (t is [.., "があれば", "(", _, ")"])
        {
            var source = t[..^4];
            string name = Name(t[^2]);
            topic = new(name);
            int key = source.IndexOf("に");
            if (key < 0) return $"if (({Expr(source)}) is {{ }} {name})";
            if (source[(key + 1)..] is not ["(", _, .., ")"])
                throw Error("Ключ словаря пишется в скобках — pricesさんに(keyさん)があれば(price){");
            return $"if (({Expr(source[..key])}).TryGetValue({Expr(source[(key + 2)..^1])}, out var {name}))";
        }
        int loop = t.FindIndex(s => s is "を一緒に" or "を番号付きで");
        if (loop >= 0) return ParallelLoop(t, loop, ref topic);
        if (t[^1] is "だったら" or "の間")
        {
            bool alt = t[0] == "でなければ";
            var condition = t[(alt ? 1 : 0)..^1];
            if (condition is not ["(", .., ")"] || (alt && t[^1] == "の間"))
                throw Error("Условие должно стоять в скобках");
            return (alt ? "else if " : t[^1] == "の間" ? "while " : "if ") + Expr(condition);
        }
        if (t[^1] == "回")
            return $"foreach (var __jsIndex{line} in Enumerable.Range(0, {Expr(t[..^1])}))";
        if (t[^1] == "まで")
        {
            int sep = t.IndexOf("から");
            if (t.Count < 6 || t[1] != "は" || sep < 3)
                throw Error("Диапазон записывается iは1から10まで{");
            range = true;
            topic = new(Name(t[0]));
            return $"foreach (var {topic.Name} in __jsRange.Inclusive({Expr(t[2..sep])}, {Expr(t[(sep + 1)..^1])}))";
        }
        if (t is [_, .., "の各", _, "について"])
        {
            topic = new(Name(t[^2]));
            return $"foreach (var {topic.Name} in {Sequence(t[..^3])})";
        }
        if (TypeHeader(t) || t.Contains("の初期化") || t.Contains("の") && t.Contains(")"))
            return Expr(ExpandParameters(t));
        throw Error("Неизвестный заголовок блока. Для условия используйте (…)だったら{");
    }

    string Name(string token) => Microsoft.CodeAnalysis.CSharp.SyntaxFacts.IsValidIdentifier(token)
        ? token : throw Error($"Ожидается имя переменной вместо «{token}»");

    string Subject(Topic topic) => topic.Name ?? throw Error(topic.IsMultiple
        ? "В совместном цикле несколько возможных адресатов. Укажите имя с さん или задайте тему через について"
        : "Не задана тема. Укажите имя с さん или откройте блок itemさんについて{");

    // Only fill a syntactically missing operand. Never replace an explicit receiver.
    static bool OperandExpected(string previous) => previous is
        "(" or "[" or "," or "は" or "!" or "&&" or "||" or ":" or "??" or "=>"
        or "==" or "!=" or ">" or "<" or ">=" or "<=" or "+" or "-" or "*" or "/" or "%"
        or "+=" or "-=" or "*=" or "/=" or "%=" or "??=" or "await" or "is" or "when" or "&" or "|" or "^";

    string Selector(List<string> tokens)
    {
        if (tokens.Count > 0 && tokens[0] is "+" or "-" or "*" or "/" or "%")
            tokens.InsertRange(0, ["それ", "さん"]);
        return Expr(tokens, new Topic("それ"));
    }

    // Trivia markers survive parsing and let the semantic pass distinguish
    // Japanese declarations and honorifics from plain C# identifiers.
    string Expr(List<string> tokens, Topic? scope = null)
    {
        if (tokens.Count == 0) throw Error("Пропущено выражение");
        tokens = ExpandTests(tokens);
        Topic topic = scope ?? Current;
        List<string> parts = [];
        for (int i = 0; i < tokens.Count; i++)
        {
            string s = tokens[i];
            bool omittedReceiver = s == "で" && (i == 0 || OperandExpected(tokens[i - 1]));
            bool shortComparison = (i == 0 || tokens[i - 1] == "(")
                && s is "==" or "!=" or ">=" or "<=" or ">" or "<";
            if (omittedReceiver || shortComparison)
                parts.Add(Subject(topic) + "/*さん*/");
            switch (s)
            {
                case "それ" when i + 1 < tokens.Count && tokens[i + 1] == "さん":
                    parts.Add(Subject(topic));
                    break;
                case "の":
                    if (i == 0 || tokens[i - 1] == "の") throw Error("Перед の нужен тип");
                    if (tokens[i - 1] != "new" && !(tokens[i - 1] == "var" && tokens.ElementAtOrDefault(i + 1) == "("))
                        parts.Add("/*の*/");
                    break;
                case "さん":
                    if (i == 0 || tokens[i - 1] == "さん") throw Error("Перед さん нужно имя");
                    parts.Add("/*さん*/");
                    break;
                case "を呼ぶ":
                    if (tokens.ElementAtOrDefault(i + 1) != "(") throw Error("Ожидается имяを呼ぶ(аргументы)");
                    break;
                case "の第":
                    if (tokens.ElementAtOrDefault(i + 1) != "(") throw Error("Ожидается xsさんの第(iさん)番");
                    int indexEnd = ClosingParen(tokens, i + 1);
                    if (tokens.ElementAtOrDefault(indexEnd + 1) != "番") throw Error("После индекса требуется 番");
                    parts.Add($"[{Expr(tokens[(i+2)..indexEnd], topic)}]");
                    i = indexEnd + 1;
                    break;
                case "型指定" when tokens.ElementAtOrDefault(i + 1) == "(":
                    int castEnd = ClosingParen(tokens, i + 1);
                    var cast = tokens[(i+2)..castEnd];
                    int comma = TopLevel(cast, token => token == ",").LastOrDefault(-1);
                    if (comma < 0) throw Error("Ожидается 型指定(тип, значение)");
                    parts.Add($"(({Expr(cast[..comma], topic)})({Expr(cast[(comma+1)..], topic)}))");
                    i = castEnd;
                    break;
                case "「": parts.Add("{"); break;
                case "」": parts.Add("}"); break;
                case "、": parts.Add(";"); break;
                case "で選ぶ": parts.Add("switch"); break;
                case "のとき": parts.Add("when"); break;
                case "と": parts.Add(","); break;
                case "で": parts.Add("."); break;
                case "は": parts.Add("="); break;
                case "の初期化": parts.Add("/*初期化*/"); break;
                case "class" or "struct" or "interface" or "enum" or "record":
                    if (i + 1 == tokens.Count || tokens[i + 1] != "の" && tokens[i + 1] is not ("struct" or "class") && !tokens.Contains("where"))
                        throw Error($"После {s} нужна частица の");
                    parts.Add(s);
                    break;
                case "のうち":
                    if (++i == tokens.Count || tokens[i] != "(")
                        throw Error("Ожидается のうち(условие)だけ");
                    int close = ClosingParen(tokens, i);
                    if (close + 1 >= tokens.Count || tokens[close + 1] != "だけ")
                        throw Error("После условия отбора нужно だけ");
                    parts.Add($".Where(それ => {Selector(tokens[(i + 1)..close])})");
                    i = close + 1;
                    break;
                case "を" or "の上位" or "の下位":
                    int start = ++i;
                    bool parens = i < tokens.Count && tokens[i] == "(";
                    if (parens) i = ClosingParen(tokens, i);
                    string? suffix = tokens.ElementAtOrDefault(i + 1);
                    if (s == "を" && parens && suffix is "にして" or "ごとに")
                    {
                        string operation = suffix == "にして" ? "Select" : "GroupBy";
                        parts.Add($".{operation}(それ => {Selector(tokens[(start + 1)..i])})");
                    }
                    else if (s == "を" && suffix == "つずつ")
                        parts.Add($".Chunk({Expr(tokens[start..(i + 1)], topic)})");
                    else if (s != "を" && suffix == "件")
                    {
                        string order = s == "の上位" ? "OrderDescending" : "Order";
                        parts.Add($".{order}().Take({Expr(tokens[start..(i + 1)], topic)})");
                    }
                    else throw Error(s == "を"
                        ? "Ожидается を(выражение)にして, を(ключ)ごとに или を2つずつ"
                        : $"Укажите число элементов — {s}3件 или {s}(nさん)件");
                    i++;
                    break;
                case "です" or "ます" or "だけ" or "つずつ" or "にして" or "ごとに":
                    throw Error($"Лишнее «{s}» внутри выражения");
                default: parts.Add(Vocabulary.MarkOriginal(s)); break;
            }
        }
        return string.Join(" ", parts);
    }

    int ClosingParen(List<string> tokens, int open)
    {
        int nesting = 0;
        for (int i = open; i < tokens.Count; i++)
        {
            if (tokens[i] == "(") nesting++;
            if (tokens[i] == ")" && --nesting == 0) return i;
        }
        throw Error("Не хватает закрывающей скобки )");
    }

    const string RangeHelper = """
        static class __jsRange
        {
            public static IEnumerable<int> Inclusive(int start, int end)
            {
                int step = start <= end ? 1 : -1;
                for (int i = start; ; i += step)
                {
                    yield return i;
                    if (i == end) yield break;
                }
            }
        }
        """;

    const string DeferHelper = """
        sealed class __jsExit(Action action) : IDisposable
        {
            public void Dispose() => action();
        }
        """;
}
