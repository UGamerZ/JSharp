using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace JSharp;

static class Program
{
    static string Usage => Messages.Text(
        """
        J# 0.7 · Компилятор вежливого C#
        jsharp [--lang en|ja|ru] команда       Язык CLI и ошибок. По умолчанию en, настройка JSHARP_LANG
        jsharp run файл.jsh [аргументы...]     Запустить скрипт
        jsharp check файл.jsh                  Проверить грамматику, этикет и типы
        jsharp check файл.jsh --keigo [язык]   Получить отчёт отдела этикета
        jsharp emit файл.jsh                   Показать C#
        jsharp polish файл.jsh [--keigo]       Вставить извинения каждые 20 строк, с --keigo всё торжественнее
        jsharp words [--en|--ja|--ru] [поиск]  Найти термин в словаре
        jsharp --help [en|ja|ru]               Показать справку
        jsharp --version                       Показать версию
        """,
        """
        J# 0.7 · A polite C# dialect
        jsharp [--lang en|ja|ru] command       Set the CLI and diagnostic language. Default en, configurable via JSHARP_LANG
        jsharp run file.jsh [args...]          Compile and run
        jsharp check file.jsh                  Check grammar, etiquette and types
        jsharp check file.jsh --keigo [lang]   Print an etiquette report
        jsharp emit file.jsh                   Print C# source
        jsharp polish file.jsh [--keigo]       Insert apologies every 20 lines, more earnestly with --keigo
        jsharp words [--en|--ja|--ru] [query]   Search the dictionary
        jsharp --help [en|ja|ru]               Show help
        jsharp --version                       Show version
        """,
        """
        J# 0.7 · 礼儀正しい C# 方言
        jsharp [--lang en|ja|ru] コマンド       表示と診断の言語を指定。既定は en。JSHARP_LANG でも設定可能
        jsharp run file.jsh [引数...]          コンパイルして実行
        jsharp check file.jsh                  文法、礼儀、型を検査
        jsharp check file.jsh --keigo [言語]   礼儀の報告書を表示
        jsharp emit file.jsh                   C# ソースを表示
        jsharp polish file.jsh [--keigo]       20 行ごとにお詫びを挿入。--keigo で徐々に丁寧に
        jsharp words [--en|--ja|--ru] [語句]   辞書を検索
        jsharp --help [en|ja|ru]               ヘルプを表示
        jsharp --version                       バージョンを表示
        """);

    static bool Supported(string? code) => code is "en" or "ru" or "ja";

    static int UsageError(string message)
    {
        Console.Error.WriteLine(message);
        Console.Error.WriteLine(Usage);
        return 2;
    }

    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var configured = Environment.GetEnvironmentVariable("JSHARP_LANG")?.Trim().ToLowerInvariant();
        bool hasLanguage = Supported(configured);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(hasLanguage ? configured! : "en");

        // Never consume an option after the run filename. It belongs to the script.
        var remaining = new List<string>();
        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            if (remaining is ["run", _])
            {
                remaining.AddRange(args[i..]);
                break;
            }
            if (arg == "--lang" || arg.StartsWith("--lang=", StringComparison.Ordinal))
            {
                var code = (arg == "--lang" ? args.ElementAtOrDefault(++i) : arg[7..])?.ToLowerInvariant();
                if (!Supported(code)) return UsageError(Messages.InvalidLanguage);
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(code!);
                hasLanguage = true;
            }
            else remaining.Add(arg);
        }
        args = remaining.ToArray();
        if (args is ["--version"])
        {
            Console.WriteLine($"J# {typeof(Program).Assembly.GetName().Version!.ToString(3)}");
            return 0;
        }
        if (args is [] or ["--help" or "-h", ..])
        {
            if (args.Length > 2) return UsageError(Messages.InvalidArguments);
            if (args.Length == 2)
            {
                if (!Supported(args[1])) return UsageError(Messages.InvalidLanguage);
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(args[1]);
            }
            Console.WriteLine(Usage);
            return 0;
        }
        if (args[0] == "words")
        {
            bool local = args.ElementAtOrDefault(1) is "--en" or "--ru" or "--ja";
            string? lang = local ? args[1][2..] : hasLanguage ? Messages.Language : null;
            Vocabulary.Print(string.Join(" ", args.Skip(local ? 2 : 1)), lang);
            return 0;
        }
        bool report = args is ["check", _, "--keigo"] or ["check", _, "--keigo", _];
        if (report && args.Length == 4)
        {
            if (!Supported(args[3])) return UsageError(Messages.InvalidLanguage);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(args[3]);
        }
        bool formal = args is ["polish", _, "--keigo"];
        if (!report && !formal && args is not (["run", _, ..] or ["check" or "emit" or "polish", _]))
            return UsageError(Messages.InvalidArguments);

        string file = args[1];
        string[] lines;
        try
        {
            lines = File.ReadAllLines(file, new UTF8Encoding(false, true));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Console.Error.WriteLine($"{file} — {Messages.ReadError(e)}");
            return 1;
        }
        try
        {
            if (args[0] == "polish")
            {
                foreach (string line in Etiquette.Polish(lines, formal)) Console.WriteLine(line);
                return 0;
            }
            var name = Etiquette.Validate(lines);
            string code = new Translator().Translate(lines);
            var tree = CSharpSyntaxTree.ParseText(code, path: file, encoding: Encoding.UTF8);
            if (Errors(tree.GetDiagnostics())) return 1;

            string runtime = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
            var refs = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
                .Split(Path.PathSeparator)
                .Where(path => Path.GetDirectoryName(path) == runtime)
                .Select(path => MetadataReference.CreateFromFile(path));
            var compilation = CSharpCompilation.Create(name, [tree], refs,
                new CSharpCompilationOptions(OutputKind.ConsoleApplication, allowUnsafe: true));
            compilation = Vocabulary.Bind(compilation);
            tree = compilation.SyntaxTrees.Single();
            var root = tree.GetRoot();
            new Grammar(compilation.GetSemanticModel(tree)).Visit(root);
            using var assembly = new MemoryStream();
            using var symbols = new MemoryStream();
            var result = compilation.Emit(assembly, symbols);
            if (Errors(result.Diagnostics)) return 1;
            if (args[0] == "check")
            {
                Console.WriteLine(report
                    ? Etiquette.Report(name, lines)
                    : $"{name} — {Messages.Passed}");
                return 0;
            }
            if (args[0] == "emit")
            {
                var clean = root.ReplaceTrivia(root.DescendantTrivia()
                    .Where(t => t.IsDirective || t.IsKind(SyntaxKind.MultiLineCommentTrivia)),
                    (_, _) => default);
                Console.WriteLine(clean.NormalizeWhitespace(eol: "\n").ToFullString());
                return 0;
            }

            assembly.Position = symbols.Position = 0;
            var entry = AssemblyLoadContext.Default.LoadFromStream(assembly, symbols).EntryPoint!;
            return entry.Invoke(null, new object[] { args[2..] }) is int status ? status : 0;
        }
        catch (LanguageError e)
        {
            Console.Error.WriteLine($"{file}({e.Line}) J# — {e.Message}");
        }
        catch (TargetInvocationException e)
        {
            Console.Error.WriteLine(Messages.ScriptFailed);
            Console.Error.WriteLine(e.InnerException);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or DecoderFallbackException)
        {
            Console.Error.WriteLine($"{file} — {Messages.Text("Ошибка ввода-вывода", "I/O error", "入出力エラー")} (0x{e.HResult:X8})");
        }
        return 1;
    }

    static bool Errors(IEnumerable<Diagnostic> diagnostics)
    {
        bool any = false;
        foreach (var error in diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Take(8))
        {
            var pos = error.Location.GetMappedLineSpan();
            Console.Error.WriteLine($"{pos.Path}({pos.StartLinePosition.Line + 1}) {error.Id} — {error.GetMessage(CultureInfo.CurrentUICulture)}");
            any = true;
        }
        return any;
    }
}
