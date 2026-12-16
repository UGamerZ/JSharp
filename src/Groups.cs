using Microsoft.CodeAnalysis.CSharp;

namespace JSharp;

sealed partial class Translator
{
    // xとyとzさん shares one honorific. Do this before splitting a list so
    // references still go through the regular symbol and politeness checks.
    static List<string> ShareHonorifics(List<string> tokens)
    {
        if (!tokens.Exists(s => s is "と" or "も" or "か")) return tokens;
        var shared = new bool[tokens.Count];
        for (int i = 1; i < tokens.Count; i++)
        {
            if (tokens[i] != "さん") continue;
            for (int j = i - 3; j >= 0 && tokens[j + 1] is "と" or "も" or "か"; j -= 2)
            {
                if (tokens[j] == "さん" || !SyntaxFacts.IsValidIdentifier(tokens[j])
                    || SyntaxFacts.GetKeywordKind(tokens[j]) != SyntaxKind.None) break;
                if (j == 0 || tokens[j - 1] != "で") shared[j] = true;
            }
        }
        List<string> result = [];
        for (int i = 0; i < tokens.Count; i++)
        {
            result.Add(tokens[i]);
            if (shared[i]) result.Add("さん");
        }
        return result;
    }

    // A と inside a nested call or array belongs to that call or array.
    List<List<string>> SplitGroup(List<string> tokens, bool parameters = false)
    {
        List<List<string>> groups = [];
        int start = 0, depth = 0, generic = 0;
        for (int i = 0; i < tokens.Count; i++)
        {
            string token = tokens[i];
            if (token is "(" or "[") depth++;
            if (token is ")" or "]") depth--;
            if (depth != 0) continue;
            if (parameters && token == "<") generic++;
            if (parameters && token is ">" or ">>") generic = Math.Max(0, generic - token.Length);
            if (token != "と" && !(parameters && token == "," && generic == 0)) continue;
            if (i == start) throw Error("В перечислении пропущен элемент перед " + token);
            groups.Add(tokens[start..i]);
            start = i + 1;
        }
        if (start == tokens.Count) throw Error("В конце перечисления пропущен элемент");
        groups.Add(tokens[start..]);
        return groups;
    }

    List<string> ExpandParameters(List<string> header)
    {
        if (header[^1] != ")" || !header.Contains("と")) return header;
        int open = header.Count - 1, depth = 1;
        while (--open >= 0)
        {
            if (header[open] == ")") depth++;
            if (header[open] == "(" && --depth == 0) break;
        }
        if (open < 0 || open == header.Count - 2) return header;
        List<string> expanded = header[..(open + 1)];
        List<string>? type = null;
        foreach (var param in SplitGroup(header[(open + 1)..^1], parameters: true))
        {
            if (expanded.Count > open + 1) expanded.Add(",");
            int separator = param.IndexOf("の");
            if (separator >= 0) type = param[..(separator + 1)];
            else if (param.Count == 1 && type != null) expanded.AddRange(type);
            expanded.AddRange(param);
        }
        expanded.Add(")");
        return expanded;
    }

    // Keep the expansion on one C# line so diagnostics point at the J# source.
    string? GroupedStatement(List<string> tokens, string end)
    {
        int op = -1, depth = 0;
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] is "(" or "[") depth++;
            if (tokens[i] is ")" or "]") depth--;
            if (depth == 0 && tokens[i] is "は" or "++" or "--" or "+=" or "-=" or "*=" or "/=" or "%=" or "&=" or "|=" or "^=" or "<<=" or ">>=" or ">>>=" or "??=")
            {
                op = i;
                break;
            }
        }
        var left = op < 0 ? tokens : tokens[..op];
        var names = SplitGroup(left);
        if (names.Count == 1)
        {
            if (op < 0 || tokens[op] != "は") return null;
            var items = SplitGroup(tokens[(op + 1)..]);
            if (items.Count == 1) return null;
            // intのxは1とyは2 and varのitemsはxとyさん
            if (items.Skip(1).Any(v => v.Contains("は")))
            {
                int split = left.IndexOf("の");
                if (end != "です" || split < 0 || items.Skip(1).Any(v => v is not [_, "は", _, ..]))
                    throw Error("Для отдельных значений пишите intのxは1とyは2です");
                var prefix = left[..(split + 1)];
                string first = $"{Expr(left)} = {Expr(items[0])};";
                return first + " " + string.Join(" ", items.Skip(1).Select(v => Expr([..prefix, ..v]) + ";"));
            }
            return $"{Expr(left)} = {Sequence(tokens[(op + 1)..])};/*{end}*/";
        }

        // aとbさんでGreet() and aとbさんでPrice share the same member.
        if (names[^1] is [_, "さん", "で", _, ..] && names.Take(names.Count - 1).All(n => n is [_, "さん"]))
        {
            var member = names[^1][2..];
            foreach (var receiver in names.Take(names.Count - 1)) receiver.AddRange(member);
            if (op < 0)
                return string.Join(" ", names.Select(n => $"{Expr(n)};/*{end}*/"));
        }
        if (end != "です") throw Error("Завершите групповое присваивание на です");

        int separator = names[0].IndexOf("の");
        bool declaration = separator >= 0;
        if (declaration)
        {
            var prefix = names[0][..(separator + 1)];
            for (int i = 1; i < names.Count; i++)
            {
                if (names[i].Count != 1) throw Error("После と укажите имя без типа и さん");
                names[i].InsertRange(0, prefix);
            }
        }
        string[] targets = names.Select(n => Expr(n)).ToArray();
        if (op < 0 && !declaration) throw Error("После перечисления переменных ожидается は");
        string operation = op < 0 ? "" : tokens[op];
        if (declaration && operation is not ("" or "は"))
            throw Error("Для объявления группы используйте は");
        if (operation is "" or "++" or "--")
        {
            if (op >= 0 && op != tokens.Count - 1) throw Error("Лишнее выражение после " + operation);
            return string.Join(" ", targets.Select(target => $"{target}{operation};"));
        }

        var values = SplitGroup(tokens[(op + 1)..]).Select(v => Expr(v)).ToArray();
        if (values.Length != 1 && values.Length != targets.Length)
            throw Error($"Имен в группе — {targets.Length}, значений — {values.Length}. Дайте одно общее значение или по одному для каждого имени");
        if (!declaration && operation == "は" && values.Length > 1)
        {
            // C# tuple assignment reads every source before writing any target.
            return $"({string.Join(", ", targets)}) = ({string.Join(", ", values)});";
        }
        string assign = operation == "は" ? "=" : operation;
        return string.Join(" ", targets.Select((target, i) =>
            $"{target} {assign} {values[values.Length == 1 ? 0 : i]};"));
    }

    string Sequence(List<string> tokens)
    {
        if (!tokens.Contains("と") || SplitGroup(tokens).Count == 1) return Expr(tokens);
        return $"new[] {{ {Expr(tokens)} }}";
    }

    string ParallelLoop(List<string> tokens, int marker, ref Topic topic)
    {
        var args = tokens[(marker + 1)..];
        if (args is not ["(", _, .., ")"]) throw Error("Укажите имена в скобках после " + tokens[marker]);
        var vars = SplitGroup(args[1..^1], parameters: true)
            .Select(p => p.Count == 1 ? Name(p[0]) : throw Error("В цикле нужны имена без さん")).ToArray();
        if (tokens[marker] == "を番号付きで")
        {
            if (vars.Length != 2) throw Error("Нужны индекс и элемент — を番号付きで(iとitem)");
            topic = new(vars[1]);
            return $"foreach (var ({vars[0]}, {vars[1]}) in Enumerable.Index({Sequence(tokens[..marker])}))";
        }
        var sources = SplitGroup(tokens[..marker]);
        if (sources.Count < 2) throw Error("Для совместного цикла нужны минимум две коллекции через と");
        if (sources.Count != vars.Length) throw Error("Для каждой коллекции в を一緒に нужно одно имя");
        string items = Expr(sources[0]), pattern = vars[0];
        for (int i = 1; i < sources.Count; i++)
        {
            items = $"Enumerable.Zip({items}, {Expr(sources[i])})";
            pattern = $"({pattern}, {vars[i]})";
        }
        topic = new(IsMultiple: true);
        return $"foreach (var {pattern} in {items})";
    }
}
