using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace JSharp;

static class Program
{
    const string Help = """
        jsharp --help [ru|en|ja]  ·  jsharp words [--ru|--en|--ja] [поиск]
        J# 0.6 · Компилятор вежливого C#
        jsharp run    файл.jsh [аргументы...]   Запустить
        jsharp words  [часть слова]            Найти слово в словаре J# и .NET
        jsharp check  файл.jsh                  Проверить грамматику и типы
        jsharp check  файл.jsh --keigo [ru|en|ja]   Отчёт отдела этикета
        jsharp emit   файл.jsh                  Показать C#
        jsharp polish файл.jsh [--keigo]        Извиняться каждые 20 строк, с --keigo всё сильнее
        """;

    static string Usage(string? language) => language switch
    {
        "en" => """
            J# 0.6 · A polite C# dialect
            jsharp run file.jsh [args...]     Compile and run
            jsharp check file.jsh             Check grammar, etiquette and types
            jsharp check file.jsh --keigo [en|ja|ru]   Etiquette report
            jsharp emit file.jsh              Print C# source
            jsharp polish file.jsh [--keigo]  Apologize every 20 lines, more earnestly with --keigo
            jsharp words [--en|--ja|--ru] [query]   Search the dictionary
            """,
        "ja" => """
            J# 0.6 · 礼儀正しい C# 方言
            jsharp run file.jsh [引数...]     コンパイルして実行
            jsharp check file.jsh             文法、礼儀、型を検査
            jsharp check file.jsh --keigo [ja|en|ru]   礼儀の報告書
            jsharp emit file.jsh              C# ソースを表示
            jsharp polish file.jsh [--keigo]  20 行ごとにおわびを挿入。--keigo で徐々に丁寧に
            jsharp words [--ja|--en|--ru] [語句]   辞書を検索
            """,
        _ => Help
    };

    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ru");
        if (args is ["--version"])
        {
            Console.WriteLine($"J# {typeof(Program).Assembly.GetName().Version!.ToString(3)}");
            return 0;
        }
        if (args.Length == 0 || args[0] is "--help" or "-h")
        {
            Console.WriteLine(Usage(args.ElementAtOrDefault(1)));
            return 0;
        }
        if (args[0] == "words")
        {
            string? lang = args.ElementAtOrDefault(1) is "--en" or "--ru" or "--ja" ? args[1][2..] : null;
            Vocabulary.Print(string.Join(" ", args.Skip(lang == null ? 1 : 2)), lang);
            return 0;
        }
        bool report = args is ["check", _, "--keigo"] or ["check", _, "--keigo", "ru" or "en" or "ja"];
        bool formal = args is ["polish", _, "--keigo"];
        if (!report && !formal && args is not (["run", _, ..] or ["check" or "emit" or "polish", _]))
        {
            Console.Error.WriteLine(Help);
            return 2;
        }
        string file = args[1];
        try
        {
            var lines = File.ReadAllLines(file, new UTF8Encoding(false, true));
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
                    ? Etiquette.Report(name, lines, args.ElementAtOrDefault(3) ?? "ru")
                    : $"{name} — проверка пройдена");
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
            Console.Error.WriteLine(e.InnerException);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or DecoderFallbackException)
        {
            Console.Error.WriteLine($"{file} — {e.Message}");
        }
        return 1;
    }

    static bool Errors(IEnumerable<Diagnostic> diagnostics)
    {
        bool any = false;
        foreach (var error in diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Take(8))
        {
            var pos = error.Location.GetMappedLineSpan();
            Console.Error.WriteLine($"{pos.Path}({pos.StartLinePosition.Line + 1}) {error.Id} — {error.GetMessage()}");
            any = true;
        }
        return any;
    }
}
