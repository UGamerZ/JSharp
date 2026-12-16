using System.Text.RegularExpressions;

namespace JSharp;

sealed class LanguageError(int line, string message) : Exception(message)
{
    public int Line { get; } = line;
}

static class Etiquette
{
    public const string Apology = "お時間を頂戴し、申し訳ございません";
    const int Interval = 20;

    static string Phrase(string line) => line.Split("//", 2)[0].Trim().TrimEnd('。', '、');

    public static string Validate(string[] lines)
    {
        if (lines.Length == 0 || Phrase(lines[0]) != "今日は")
            throw new LanguageError(1, "Сначала поздоровайтесь. Первая строка — 今日は");
        if (lines.Length < 2 || !Regex.IsMatch(Phrase(lines[1]), @"^[\p{L}_][\p{L}\d_]*です$"))
            throw new LanguageError(2, "Представьтесь, например Sakuraです");
        for (int i = Interval; i <= lines.Length; i += Interval)
            if (Phrase(lines[i - 1]) != Apology)
                throw new LanguageError(i, $"Вы отняли ещё {Interval} строк. Пора извиниться — {Apology}");
        if (lines.Length < 3 || Phrase(lines[^1]) != "ありがとうございました")
            throw new LanguageError(Math.Max(lines.Length, 3), "В конце поблагодарите собеседника — ありがとうございました");
        return Phrase(lines[1])[..^2];
    }

    public static bool IsApology(string line) => Phrase(line) == Apology;

    // Recalculate from the original content, so repeated formatting is idempotent.
    public static IEnumerable<string> Polish(IEnumerable<string> lines)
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
                yield return line[..(line.Length - line.TrimStart().Length)] + Apology;
                next++;
            }
            yield return line;
            next++;
        }
    }
}
