namespace JSharp;

sealed partial class Translator
{
    int tempId;

    static bool Particle(string t) => t is "も" or "か";
    static bool Comparison(string t) => t is "==" or "!=" or "<" or ">" or "<=" or ">=" or "is";
    static bool Boundary(string t) => t is "は" or "&&" or "||" or "," or "と" or "?" or ":" or "=>" or "、" or "when";

    // A particle binds more tightly than && and ||. Work from the innermost
    // group outwards, keeping ordinary call arguments and string tokens intact.
    List<string> ExpandTests(List<string> input)
    {
        if (!input.Exists(Particle)) return input;
        var t = new List<string>(input);
        while (true)
        {
            int pivot = -1, depth = 0, deepest = -1;
            for (int i = 0; i < t.Count; i++)
            {
                if (t[i] is "(" or "[" or "「") depth++;
                if (t[i] is ")" or "]" or "」") depth--;
                if (Particle(t[i]) && depth > deepest) (pivot, deepest) = (i, depth);
            }
            if (pivot < 0) return t;
            int left = Edge(t, pivot, -1) + 1, right = Edge(t, pivot, 1);
            var part = t[left..right];
            var positions = TopLevel(part, Comparison);
            var separators = TopLevel(part, Particle);
            if (separators.Count == 0) throw Error("Проверьте скобки около も или か");
            if (positions.Count == 0 && left > 0 && right < t.Count && t[left - 1] == "(" && t[right] == ")"
                && (left > 1 && Comparison(t[left - 2]) ||
                    right + 1 < t.Count && Comparison(t[right + 1]) &&
                    (left == 1 || OperandExpected(t[left - 2]) || Boundary(t[left - 2]))))
            {
                // (xもyさん) == 0 and xさん == (1か2)
                t.RemoveAt(right);
                t.RemoveAt(left - 1);
                continue;
            }
            var replacement = Test(part, positions, separators);
            t.RemoveRange(left, right - left);
            t.InsertRange(left, replacement);
        }
    }

    static int Edge(List<string> t, int at, int direction)
    {
        int nesting = 0, i = at;
        for (; i >= 0 && i < t.Count; i += direction)
        {
            if (t[i] is "(" or "[" or "「") nesting += direction;
            if (t[i] is ")" or "]" or "」") nesting -= direction;
            if (nesting < 0 || nesting == 0 && Boundary(t[i])) break;
        }
        return i;
    }

    static List<int> TopLevel(List<string> tokens, Predicate<string> match)
    {
        int depth = 0;
        List<int> indices = [];
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] is "(" or "[" or "「") depth++;
            if (tokens[i] is ")" or "]" or "」") depth--;
            if (depth == 0 && match(tokens[i])) indices.Add(i);
        }
        return indices;
    }

    List<string> Test(List<string> t, List<int> comparisons, List<int> separators)
    {
        string particle = t[separators[0]];
        if (separators.Any(i => t[i] != particle))
            throw Error("В одной группе смешаны も и か. Разделите условия скобками");
        string join = particle == "も" ? "&&" : "||";
        int op = comparisons.Count == 1 ? comparisons[0] : -1;
        bool manyLeft = op >= 0 && separators[0] < op;
        if (manyLeft && separators[^1] > op)
            throw Error("Поставьте перечисление только с одной стороны сравнения");
        if (op >= 0 && t[op] == "is" && !manyLeft)
            throw Error("Для альтернативных образцов после 型判定 используйте または型");

        var list = op < 0 ? t : manyLeft ? t[..op] : t[(op + 1)..];
        if (list.Count > 0 && list[^1] == particle && separators.Count > 1) list = list[..^1];
        List<List<string>> values = [];
        int start = 0;
        foreach (int i in TopLevel(list, Particle).Append(list.Count))
        {
            if (i == start) throw Error($"Пропущено значение рядом с {particle}");
            values.Add(list[start..i]);
            start = i + 1;
        }
        if (values.Count < 2 || comparisons.Count > 1 && values.Any(v => !v.Exists(Comparison)))
            throw Error("Для も и か укажите одно общее сравнение или отдельные условия в скобках");

        List<string> result = ["("];
        var common = op < 0 ? [] : manyLeft ? t[(op + 1)..] : t[..op];
        if (op >= 0 && common.Count == 0)
        {
            if (manyLeft) throw Error("Пропущено значение после сравнения");
            common = ["それ", "さん"];
        }

        // 'is var' always matches, including null. Capture in evaluation order.
        // Keep literal constants inline for target typing, e.g. byte == 1.
        static bool Literal(List<string> value) => value is [var one] &&
            (char.IsDigit(one[0]) || one[0] is '"' or '\'' || one is "null" or "true" or "false" or "default");

        List<string> Capture(List<string> operand)
        {
            if (Literal(operand)) return operand;
            string local = $"__jsTest{++tempId}";
            result.AddRange(["(", "(", ..operand, ")", "is", "var", local, ")", "&&"]);
            return [local, "さん"];
        }
        if (op >= 0 && t[op] != "is")
        {
            if (manyLeft && !Literal(common))
                values[0] = Capture(values[0]);
            common = Capture(common);
        }
        result.Add("(");
        for (int i = 0; i < values.Count; i++)
        {
            if (i > 0) result.Add(join);
            result.Add("(");
            if (op >= 0 && !manyLeft) result.AddRange([..common, t[op]]);
            result.AddRange(values[i]);
            if (manyLeft) result.AddRange([t[op], ..common]);
            result.Add(")");
        }
        result.AddRange([")", ")"]);
        return result;
    }
}
