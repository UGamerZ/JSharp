using System.Text.RegularExpressions;

namespace JSharp;

sealed class LanguageError(int line, string message) : Exception(message)
{
    public int Line { get; } = line;
}

static class Etiquette
{
    const int Interval = 20;
    static readonly string[] Apologies = [
        "お時間を頂戴し、申し訳ございません",
        "重ね重ね申し訳ございません",
        "長話になってしまい、申し訳ございません",
        "何度もお詫びしてしまい、申し訳ございません",
        "お詫びにまでお時間を頂戴し、誠に申し訳ございません"
    ];

    static string Phrase(string line) => line.Split("//", 2)[0].Trim().TrimEnd('。', '、');
    static string ApologyAt(int line) => Apologies[Math.Min(line / Interval, Apologies.Length) - 1];

    public static string Validate(string[] lines)
    {
        if (lines.Length == 0 || Phrase(lines[0]) != "今日は")
            throw new LanguageError(1, "Сначала поздоровайтесь. Первая строка — 今日は. Компилятор тоже человек. Почти.");
        var intro = Regex.Match(lines.Length < 2 ? "" : Phrase(lines[1]),
            @"^([\p{L}_][\p{L}\d_]*?)(です|と申します|でございます)$");
        if (!intro.Success)
            throw new LanguageError(2, "Представьтесь, например Sakuraです или Sakuraと申します. Визитку можно не прикладывать.");
        for (int i = Interval; i <= lines.Length; i += Interval)
        {
            if (IsApology(lines[i - 1])) continue;
            string hint = i switch
            {
                20 => "Собеседник впервые взглянул на часы.",
                40 => "Собеседник вежливо закрыл ноутбук.",
                60 => "У собеседника остыл чай.",
                80 => "Собеседник уже в пальто.",
                _ => "Собеседник ушёл. Извинитесь перед его креслом."
            };
            throw new LanguageError(i, $"{hint} Пора извиниться — {ApologyAt(i)}");
        }
        if (lines.Length < 3 || Phrase(lines[^1]) != "ありがとうございました")
            throw new LanguageError(Math.Max(lines.Length, 3), "В конце поблагодарите собеседника — ありがとうございました. Даже если он ушёл.");
        return intro.Groups[1].Value;
    }

    public static bool IsApology(string line) => Apologies.Contains(Phrase(line));

    // Recalculate from the original content, so repeated formatting is idempotent.
    public static IEnumerable<string> Polish(IEnumerable<string> lines, bool keigo = false)
    {
        int next = 1;
        foreach (var original in lines)
        {
            string line = original;
            if (IsApology(line))
            {
                int comment = line.IndexOf("//", StringComparison.Ordinal);
                if (comment < 0) continue;
                line = line[..(line.Length - line.TrimStart().Length)] + line[comment..];
            }
            if (next % Interval == 0)
            {
                yield return line[..(line.Length - line.TrimStart().Length)] + (keigo ? ApologyAt(next) : Apologies[0]);
                next++;
            }
            yield return line;
            next++;
        }
    }

    // Count source tokens only. Generated C#, string contents and comments have no manners.
    public static string Report(string name, string[] lines, string language)
    {
        int honorifics = 0, breaks = 0, apologies = 0;
        for (int i = 2; i < lines.Length - 1; i++)
        {
            if (IsApology(lines[i])) { apologies++; continue; }
            foreach (var token in Lexer.Scan(lines[i], i + 1))
            {
                if (token == "さん") honorifics++;
                if (token == "お茶にし") breaks++;
            }
        }
        string Text(string ru, string en, string ja) => language switch { "ja" => ja, "en" => en, _ => ru };
        var stamp = (apologies, breaks, honorifics) switch
        {
            (>= 5, _, _) => Text("Отдел извинений просит прощения за задержку с ответом.",
                "The Apologies Department apologizes for the late reply.", "お詫び課より、返信の遅れをお詫び申し上げます。"),
            (_, >= 2, _) => Text("Заседание перенесено в чайную.",
                "The meeting has moved to the tea room.", "会議の会場は茶室に変更となりました。"),
            (_, 1, _) => Text("Компилятору тоже чай, пожалуйста. Без сахара.",
                "The compiler would also like tea. No sugar, please.", "コンパイラーにもお茶を一杯。お砂糖は結構です。"),
            (_, _, 0) => Text("Ни одной переменной не побеспокоили.",
                "No variables were disturbed.", "変数の皆様にはご迷惑をおかけしませんでした。"),
            _ => Text("Все переменные поклонились в ответ.",
                "The variables bowed back.", "変数一同、お辞儀をお返ししました。")
        };
        return Text(
            $"㊞ {name} · Обращений — {honorifics}, извинений — {apologies}, чаепитий — {breaks}",
            $"㊞ {name} · Honorifics {honorifics} · Apologies {apologies} · Tea breaks {breaks}",
            $"㊞ {name} · 敬称 {honorifics} 回 · お詫び {apologies} 回 · お茶 {breaks} 回") + Environment.NewLine + stamp;
    }
}
