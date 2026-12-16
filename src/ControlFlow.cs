namespace JSharp;

sealed partial class Translator
{
    static bool TypeHeader(List<string> tokens) =>
        tokens.Any(s => s is "class" or "struct" or "record" or "interface" or "enum" or "delegate")
        && !tokens.Contains("は");

    // Return null for a normal expression statement.
    string? ControlStatement(List<string> t, string end)
    {
        if (t is ["本日はここまで"])
            return end == "です" ? "break;" : throw Error("Заседание закрывают словами 本日はここまでです");
        if (t is ["お茶にし"])
            return end == "ます" ? "await global::System.Threading.Tasks.Task.Yield();"
                : throw Error("Чай сам себя не заварит. Напишите お茶にします");
        if (t is ["それ以外"] or [_, .., "の場合"] or [_, "の場所"])
        {
            if (end != "です") throw Error("У метки должно быть окончание です");
            if (t[^1] == "の場所") return $"{Name(t[0])}:";
            if (t[^1] == "それ以外") return "default:";
            return $"case {Expr(t[..^1])}:";
        }
        if (t[^1] is "を返し" or "返し" or "お先に失礼し" or "を投げ" or "次へ進み" or "次の方、お願いし" or "抜け"
            or "を順に返し" or "列挙終了し" or "再送出し" or "へ移り" or "の場合へ移り" or "それ以外へ移り" or "を省略し")
        {
            if (end != "ます") throw Error("Здесь нужно окончание ます");
            return t switch
            {
                ["次へ進み" or "次の方、お願いし"] => "continue;",
                ["抜け"] => "break;",
                ["返し" or "お先に失礼し"] => "return;",
                [_, .., "を返し"] => $"return {Expr(t[..^1])};",
                [_, .., "を投げ"] => $"throw {Expr(t[..^1])};",
                ["再送出し"] => "throw;",
                [_, .., "を順に返し"] => $"yield return {Expr(t[..^1])};",
                ["列挙終了し"] => "yield break;",
                [_, "へ移り"] => $"goto {Name(t[0])};",
                [_, .., "の場合へ移り"] => $"goto case {Expr(t[..^1])};",
                ["それ以外へ移り"] => "goto default;",
                ["処理", "を省略し"] => ";",
                _ => throw Error("Проверьте форму команды")
            };
        }
        if (t is ["使用", ..] or ["await", "使用", ..])
        {
            if (end != "です") throw Error("Объявление ресурса требует です");
            return t[0] == "await" ? $"await using {Expr(t[2..])};" : $"using {Expr(t[1..])};";
        }
        if (t.Contains("「") && t[^1] == "」" && t.Any(s => s is "get" or "set" or "init" or "add" or "remove")
            && !t.Contains("は"))
        {
            if (end != "です") throw Error("Объявление свойства требует です");
            return Expr(t);
        }
        return null;
    }

    string? ControlHeader(List<string> t, ref Topic topic)
    {
        if (t is ["お言葉ですが", "(", .., ")"]) return $"if (!{Expr(t[1..])})";
        if (t is ["まず"]) return "do";
        if (t is ["試し", "ます"]) return "try";
        if (t is ["最後に"]) return "finally";
        if (t[0] == "失敗したら") return t.Count == 1 ? "catch" : "catch " + Expr(t[1..]);
        if (t is ["checked" or "unchecked" or "unsafe"]) return t[0];
        if (t is ["排他" or "使用" or "fixed" or "もし", "(", .., ")"])
        {
            string keyword = t[0] switch { "排他" => "lock", "使用" => "using", "もし" => "if", _ => "fixed" };
            return keyword + " " + Expr(t[1..]);
        }
        if (t is ["await", "使用", "(", .., ")"]) return "await using " + Expr(t[2..]);
        if (t is [_, .., "で分岐"]) return $"switch ({Expr(t[..^1])})";
        if (t[0] == "繰り返し")
        {
            if (t is not [_, "(", .., ")"] || t.Count(s => s == "、") != 2)
                throw Error("Ожидается 繰り返し(начало、условие、шаг){");
            var sections = t[2..^1];
            string Clause(List<string> clause) => clause.Count == 0 ? "" : Expr(clause);
            int i = sections.IndexOf("、"), j = sections.LastIndexOf("、");
            return $"for ({Clause(sections[..i])}; {Clause(sections[(i+1)..j])}; {Clause(sections[(j+1)..])})";
        }
        if (t is ["各" or "非同期各", "(", .., ")"])
        {
            int sep = t.IndexOf("in");
            if (sep < 4 || sep >= t.Count - 2) throw Error("Ожидается 各(varのitem 対象内 xsさん){");
            topic = new(Name(t[sep - 1]));
            return (t[0] == "各" ? "" : "await ") + "foreach " + Expr(t[1..]);
        }
        if (t is ["await", .., "の各", _, "について"])
        {
            topic = new(Name(t[^2]));
            return $"await foreach (var {topic.Name} in {Expr(t[1..^3])})";
        }
        if (t is [_, .., "を使って"]) return $"using ({Expr(t[..^1])})";
        return null;
    }
}
