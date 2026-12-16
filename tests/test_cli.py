"""End-to-end checks against the actual J# command line and Roslyn."""
import os
from pathlib import Path
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[1]
SDK = ROOT / ".dotnet"
DOTNET = SDK / ("dotnet.exe" if os.name == "nt" else "dotnet")
DLL = ROOT / "src/bin/Release/net10.0/jsharp.dll"
SORRY = "お時間を頂戴し、申し訳ございません"


def script(body):
    return f"今日は\nTestです\n{body}\nありがとうございました\n"


class Compiler(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        # Make default-language checks independent of the developer's shell.
        old_language = os.environ.pop("JSHARP_LANG", None)
        if old_language is not None:
            cls.addClassCleanup(os.environ.__setitem__, "JSHARP_LANG", old_language)
        if os.environ.get("JSHARP_BIN"):
            cls.command = [str(Path(os.environ["JSHARP_BIN"]).resolve())]
            return
        cls.dotnet = str(DOTNET) if DOTNET.is_file() else "dotnet"
        env = os.environ.copy()
        if DOTNET.is_file():
            env.update(HOME=str(SDK / "home"), DOTNET_CLI_HOME=str(SDK / "home"))
        subprocess.run([cls.dotnet, "build", "src", "-c", "Release", "-v:q"],
                       cwd=ROOT, env=env, check=True)
        cls.command = [cls.dotnet, DLL]

    def invoke(self, *args, lang=None, status=0):
        env = os.environ.copy()
        if lang:
            env["JSHARP_LANG"] = lang
        result = subprocess.run([*self.command, *args], cwd=ROOT, env=env, capture_output=True,
                                encoding="utf-8", timeout=30)
        self.assertEqual(result.returncode, status, result.stderr or result.stdout)
        return result.stderr if status else result.stdout

    def test_english_default_and_precedence(self):
        self.assertIn("Compile and run", self.invoke("--help"))
        self.assertIn("Hello — check passed", self.invoke("check", "examples/Hello.jsh"))
        self.assertIn("Honorifics", self.invoke("check", "examples/Hello.jsh", "--keigo"))
        self.assertIn("検査に合格", self.invoke("check", "examples/Hello.jsh", lang="ja"))
        self.assertIn("проверка пройдена", self.invoke("--lang", "ru", "check", "examples/Hello.jsh", lang="ja"))
        self.assertIn("Tea breaks", self.invoke("--lang=ja", "check", "examples/Boardroom.jsh",
                                               "--keigo", "en", lang="ru"))
        self.assertIn("команд", self.invoke("unknown", lang="ru", status=2))
        self.assertIn("言語コード", self.invoke("--lang", "zz", lang="ja", status=2))
        self.assertIn("language code", self.invoke("--lang", status=2))
        self.assertIn("改行", self.invoke("--lang", "ja", "words", "WriteLine"))
        self.assertIn("WriteLine", self.invoke("words", "--en", "WriteLine", lang="ja"))

    def test_three_language_diagnostics(self):
        for language, grammar, roslyn, apology, expected in [
            ("en", "Please say", "Cannot implicitly convert", "clock", "File not found"),
            ("ru", "Обратитесь вежливо", "неявно", "на часы", "Файл не найден"),
            ("ja", "お呼びください", "暗黙的に変換", "時計", "見つかりません"),
        ]:
            with self.subTest(language=language):
                def check(src):
                    return self.cli(src, "check", "--lang", language, fail=True)
                error = check(script("intのcostは1です\nコンソールで出力(cost)ます"))
                self.assertIn("(4) J#", error)
                self.assertIn("costさん", error)
                self.assertIn(grammar, error)
                error = check(script('intのcostは"expensive"です'))
                self.assertIn("(3) CS0029", error)
                self.assertIn(roslyn, error)
                self.assertIn(apology, check(script("//\n" * 20)))
                self.assertIn(expected, self.invoke("--lang", language, "check", "missing.jsh", status=1))

    def test_localized_scripts_and_arguments(self):
        code = script('コンソールで出力(stringで結合(",", argsさん))ます')
        self.assertEqual(self.cli(code, "run", "--lang", "ja", "--lang=ru"), "--lang,ja,--lang=ru")
        emitted = {self.cli(code, "emit", "--lang", lang) for lang in ("en", "ru", "ja")}
        self.assertEqual(len(emitted), 1)
        with tempfile.TemporaryDirectory(dir=ROOT/"tests") as folder:
            file = Path(folder)/"bad.jsh"
            file.write_bytes(b"\xff\x80")
            for lang, message in [("ru", "кодировке"), ("en", "Expected"), ("ja", "必要")]:
                self.assertIn(message, self.invoke("--lang", lang, "check", file, status=1))

    def test_version(self):
        self.assertEqual(subprocess.check_output([*self.command, "--version"], encoding="utf8").strip(), "J# 0.7.0")

    def cli(self, source, command="run", *args, fail=False):
        with tempfile.TemporaryDirectory(dir=ROOT / "tests") as folder:
            path = Path(folder) / "試験.jsh"
            path.write_text(source, encoding="utf-8")
            p = subprocess.run([*self.command, command, path, *args], capture_output=True,
                               encoding="utf-8", timeout=20)
        self.assertEqual(p.returncode, 1 if fail else 0, p.stderr or p.stdout)
        return p.stderr if fail else p.stdout

    def polished(self, code):
        return self.cli(script(code), "polish")

    def test_examples(self):
        for name, output in {
            "Boardroom": "The office cat will chair the meeting.\nWe forgot the agenda.\nSpeaker 1\nSpeaker 3\nMinutes approved by paw print.",
            "Access": "15",
            "Trio": "63\n31\n11\n21",
            "Duet": "Aki ♪\nRen ♪",
            "Types": "6",
            "Checks": "All nonnegative\nAt least one zero\nOK",
            "Flow": "eight",
            "Patterns": "cheap",
            "Operators": "akur",
            "Query": "36,16",
            "Resources": "abc\ncaught\ndone",
            "Async": "42\n0",
            "Iterator": "123",
            "Cat": "I'm Milo. Meow!",
            "Grades": "100, 85, 75\npass = 4\nretry = 1",
            "Context": "Matcha = 450\nLatte = 350\nTotal = 800",
            "Leaderboard": "Yui = 94\n#1 - 94\n#2 - 81",
            "Hello": "Hello, world!",
            "FizzBuzz": "1 2 Fizz 4 Buzz Fizz 7 8 Fizz Buzz 11 Fizz 13 14 FizzBuzz".replace(" ", "\n"),
            "Matcha": "🍵 Amy and Leo\n🍵 Mia and Sam\n🍵 Eva\nTea time is over.",
            "Kissa": "Receipt #1 - 900 JPY\nOrder at least one cup\nReceipt #2 - 450 JPY\nDaily revenue: 1350 JPY",
        }.items():
            with self.subTest(name=name):
                code = (ROOT / f"examples/{name}.jsh").read_text(encoding="utf-8")
                self.assertEqual(self.cli(code), output + "\n")

    def test_shared_initializers_and_assignments(self):
        code = """intのxとyとzは0です
xとyとzさん++です
xとyとzさん += 2です
intのaはxさんとbはyさん * 2とcはzさん * 3です
aとbさんはbとaさんです
varのallはaとbとcさんです
コンソールで一行出力(stringで結合(","とallさん))ます
aとbとcさんは0です
コンソールで出力(aさん + bさん + cさん)ます"""
        self.assertEqual(self.cli(script(code)), "6,3,9\n0")

    def test_grouped_fields_parameters_and_nested_arguments(self):
        code = """classのPoint{
    公開 intのXとYです
    公開 Pointの初期化(intのxとy){
        XとYさんはxとyさんです
    }
}
intのSum(intのaとb){
    (aさん + bさん)を返します
}
stringのShow(stringのlabelとintのaとb){
    (labelさん + Sum(aとbさん))を返します
}
varのpは新しいPoint(Sum(1と2)とSum(3と4))です
コンソールで出力(Show("AとB="とpさんでXとpさんでY))ます"""
        self.assertEqual(self.cli(script(code)), "AとB=10")

    def test_grouped_zip_and_index(self):
        code = """string[]のaとbとcは["a"と"b"]と["c"と"d"]と["e"]です
aとbとcさんを一緒に(xとyとz){
    コンソールで出力(xさん + yさん + zさん)ます
}
intのfirstとlastは6と9です
firstとlastさんを番号付きで(iとitem){
    コンソールで出力(iさん + itemさん)ます
}"""
        self.assertEqual(self.cli(script(code)), "ace610")

    def test_grouped_value_evaluation(self):
        code = """intのcountは0です
intのNext(){
    countさん++です
    countさんを返します
}
varのaとbとcはNext()です
int[]のvaluesは[aとbとcさん]です
コンソールで出力(stringで結合(","とvaluesさん))ます"""
        self.assertEqual(self.cli(script(code)), "1,2,3")

    def test_group_diagnostics(self):
        for body, line, expected in [
            ("intのxとyとzは1と2です", 3, "значений"),
            ("intのxとyは1ます", 3, "です"),
            ("intのxととyは1です", 3, "пропущен"),
            ("intのxとyは1です\nxとyは2です", 4, "xさん"),
            ("intのxとyは1です\nxとyさんは1と2と3です", 4, "значений"),
            ('intのxとyは1と"bad"です', 3, "CS0029"),
            ("argsとargsとargsさんを一緒に(xとy){\n}", 3, "коллекции"),
        ]:
            with self.subTest(body=body):
                error = self.cli(script(body), "check", "--lang", "ru", fail=True)
                self.assertIn(f"({line})", error)
                self.assertIn(expected, error)

    def test_any_all(self):
        code = """intのxとyとzは1と2と3です
boolのaとbは真と偽です
コンソールで一行出力(xもyもzさん 以上 1)ます
コンソールで一行出力(xさんもyさんも 等しい 1)ます
コンソールで一行出力(xかyかzさん == 2)ます
コンソールで一行出力(zさん 等しい 2か3か5)ます
コンソールで一行出力(zさん != 2も4)ます
コンソールで一行出力((aかbさん) かつ 否定 (aもbさん))ます
コンソールで一行出力("もか" == "も"か"か")ます
コンソールで一行出力((xもyさん) < 3 && zさん == (2か3))ます
stringのsとtはヌルです
コンソールで一行出力(sもtさん == null)ます
コンソールで一行出力(xもyさん 型判定 int)ます"""
        self.assertEqual(self.cli(script(code)).splitlines(), "True False True True True True False True True True".split())

    def test_short_circuit_and_order(self):
        code = """intのGet(intのv){
    コンソールで出力(vさん)ます
    vさんを返します
}
boolのpはGet(0)もGet(2)もGet(3) == Get(1)です
boolのqはGet(1) == 1かGet(0)です
boolのrはGet(2)かGet(4)かGet(5) == Get(4)です
int[]のnumsは[1,2,3,4]です
コンソールで出力(numsさんのうち(== 1か3)だけで合計())ます"""
        self.assertEqual(self.cli(script(code)), "0112444")

    def test_boolean_argument_is_not_a_grouped_operand(self):
        code = """boolのEcho(boolのv){
    vさんを返します
}
boolのaとbはtrueとfalseです
コンソールで出力(Echo(aもbさん) == false)ます
コンソールで出力(Echo(aかbさん) == true)ます"""
        self.assertEqual(self.cli(script(code)), "TrueTrue")

    def test_invalid_particles(self):
        for value in ["xもyかzさん == 1", "1かか2 == 3", "1も2 == 3も4", "trueか"]:
            with self.subTest(value=value):
                self.assertIn("(3) J#", self.cli(script(f"boolのbは{value}です"), "check", fail=True))

    def test_operator_families(self):
        code = """intのaは2です
aさん 掛けて代入 4です
aさん 割って代入 2です
aさん 積代入 7です
aさん 和代入 8です
aさん 排他和代入 1です
aさん 符号無右移動代入 1です
aさん 余り代入 5です
コンソールで出力(aさん)ます
コンソールで出力(ビット反転 0)ます
stringのsはnullです
コンソールで出力(sさん 安全参照 長さ なければ 7)ます
int[]のnumsは[3, 4]です
コンソールで出力(numsさん 安全添字 0] なければ 0)ます
コンソールで出力(未検査(intで最大値 足す 1) 未満 0)ます
コンソールで出力(型の大きさ(int))ます"""
        self.assertEqual(self.cli(script(code)), "1-173True4")

    def test_jumps_and_rethrow(self):
        code = """startへ移ります
コンソールで出力(0)ます
startの場所です
1で分岐{
    1の場合です
    2の場合へ移ります
    2の場合です
    それ以外へ移ります
    それ以外です
    コンソールで出力(1)ます
    抜けます
}
試します{
    試します{
        新しい例外()を投げます
    }失敗したら{
        再送出します
    }
}失敗したら{
    コンソールで出力(2)ます
}"""
        self.assertEqual(self.cli(self.polished(code)), "12")

    def test_resource_declaration_and_records(self):
        code = """構造体のPair{
    公開 整数のX「取得、設定、」です
}
列挙型のColor「Red, Blue」です
使用 varのreaderは新しい文字列読取("a")です
varのpは新しいPair()「Xは8」です
コンソールで出力(pさんでX)ます
コンソールで出力(ColorでBlue)ます
コンソールで出力(readerさんで一行入力())ます"""
        self.assertEqual(self.cli(script(code)), "8Bluea")

    def test_stack_and_fixed(self):
        code = """非安全{
    int[]のnumsは[4]です
    固定(int*のpはnumsさん){
        intのvは間接参照 pさんです
        コンソールで出力(vさん)ます
    }
    int*のbufferはスタック確保 int[1]です
    bufferさん[0]は5です
    コンソールで出力(bufferさん[0])ます
}"""
        self.assertEqual(self.cli(script(code)), "45")

    def test_keigo_apology_ladder(self):
        raw = script("// agenda\n" * 116 + 'コンソールで出力("OK")いたします')
        formal = self.cli(raw, "polish", "--keigo")
        phrases = [SORRY, "重ね重ね申し訳ございません", "長話になってしまい、申し訳ございません",
                   "何度もお詫びしてしまい、申し訳ございません",
                   "お詫びにまでお時間を頂戴し、誠に申し訳ございません"]
        self.assertEqual(formal.splitlines()[19::20], phrases + phrases[-1:])
        self.assertEqual(self.cli(formal, "polish", "--keigo"), formal)
        self.assertEqual(self.cli(formal, "polish"), self.cli(raw, "polish"))
        self.assertEqual(self.cli(formal), "OK")
        self.assertIn("Отдел извинений", self.cli(formal, "check", "--keigo", "ru"))
        for index, phrase in enumerate(phrases, 1):
            broken = formal.replace(phrase, "// " + phrase, 1)
            error = self.cli(broken, "check", fail=True)
            self.assertIn(f"({20 * index})", error)
            self.assertIn(phrase, error)

    def test_keigo_report_is_static_and_localized(self):
        body = """// お茶にします directorさま
stringのtextは"お茶にします さま さん"でございます
intのaとbは1です
(aもbさま == 1)だったら{
    新しい例外("must not run")を投げます
}
2回{
    お茶にします
}"""
        for locale, text in [("ru", "Обращений — 1, извинений — 0, чаепитий — 1"),
                             ("en", "Honorifics 1 · Apologies 0 · Tea breaks 1"),
                             ("ja", "敬称 1 回 · お詫び 0 回 · お茶 1 回")]:
            out = self.cli(script(body), "check", "--keigo", locale)
            self.assertIn(text, out)
            self.assertIn("㊞ Test", out)
        self.assertNotIn("㊞", self.cli(script(body), "check"))
        self.assertEqual(self.cli(script("コンソールで出力(argsさん[0])ます"), "run", "--keigo"), "--keigo")

    def test_keigo_shortcuts(self):
        code = """stringのFallback(){
    コンソールで出力("F")いたします
    "x"を返します
}
stringのtitleは"CEO"でございます
コンソールで出力(titleさま ご不在なら Fallback())いたします
intのaとbは1と0でございます
お言葉ですが(aもbさま == 1){
    コンソールで出力("!")いたします
}あいにく{
    コンソールで出力("?")ます
}
お言葉ですが(aかbさま == 1){
    コンソールで出力("!")ます
}あいにく{
    コンソールで出力("OK")ます
}"""
        for ending in ("と申します", "でございます"):
            source = self.polished(code).replace("Testです", "Test" + ending + "。 // name")
            self.assertEqual(self.cli(source), "CEO!OK")
            self.assertIn("㊞ Test ·", self.cli(source, "check", "--keigo"))

    def test_tea_and_defer(self):
        body = """お帰りの際に コンソールで出力("C")いたします
コンソールで出力("A")ます
お茶にします
お帰りの際に コンソールで出力("B")ます
お先に失礼します"""
        self.assertEqual(self.cli(script(body)), "ABC")
        self.assertIn("Task.Yield()", self.cli(script(body), "emit"))
        self.assertIn("茶室", self.cli(script("お茶にします\nお茶にします"), "check", "--keigo", "ja"))

    def test_manners_diagnostics(self):
        for line, hint in [("コンソールで出力(xさんさま)ます", "уже поклонилась"),
                           ("コンソールで出力(xさまさま)ます", "уже поклонилась"),
                           ("コンソールで出力(x)ます", "xさん"), ("お茶にしです", "お茶にします"),
                           ("本日はここまでます", "本日はここまでです")]:
            error = self.cli(script("intのxは1です\n" + line), "check", "--lang", "ru", fail=True)
            self.assertIn("(4)", error)
            self.assertIn(hint, error)
        self.assertEqual(self.cli("今日は\nBowと申します\nありがとうございました"), "")
        self.assertIn("No variables were disturbed", self.cli(script("// Hi"), "check", "--keigo", "en"))

    def test_boundaries(self):
        raw = script("//\n" * 96 + 'コンソールで一行出力("OK")ます')
        self.assertIn("(20)", self.cli(raw, "check", fail=True))
        formatted = self.cli(raw, "polish")
        lines = formatted.splitlines()
        self.assertEqual([i for i, line in enumerate(lines, 1) if line == SORRY], [20, 40, 60, 80, 100])
        self.assertEqual(formatted, self.cli(formatted, "polish"))
        self.assertEqual("OK\n", self.cli(formatted))
        self.assertNotEqual(lines[49], SORRY)
        broken = lines.copy()
        broken[39] = "// " + SORRY
        self.assertIn("(40)", self.cli("\n".join(broken), "check", fail=True))
        lines[99] = "// " + SORRY
        self.assertIn("(100)", self.cli("\n".join(lines), "check", fail=True))

    def test_footer_on_line_20(self):
        source = script("//\n" * 16 + "// end")
        self.assertEqual(20, len(source.splitlines()))
        self.assertEqual(self.cli(source, "polish").splitlines()[-2:], [SORRY, "ありがとうございました"])

    def test_etiquette(self):
        for broken, expected in [
            ("こんばんは\nTestです\nありがとうございました", "今日は"),
            ("今日は\nTest\nありがとうございました", "Sakuraです"),
            ("今日は\nTestです\n// bye", "ありがとうございました")
        ]:
            with self.subTest(expected=expected):
                self.assertIn(expected, self.cli(broken, "check", fail=True))

    def test_diagnostics(self):
        for body, line, expected in [
            ("整数のxは1", 3, "です"),
            ("整数のxは1ます", 3, "です"),
            ("コンソールで一行出力(1)です", 3, "ます"),
            ("整数のxは1です\nコンソールで一行出力(x)ます", 4, "xさん"),
            ("コンソールで一行出力(1さん)ます", 3, "さん"),
            ("整数 xは1です", 3, "の"),
            ("整数ののxは1です", 3, "の"),
            ("整数のxは1のです", 3, "の"),
            ("整数のxは1です\n帰りに xさんは数学で絶対値(-1)ます", 4, "帰りに"),
            ("整数のx=1です", 3, "は"),
            ("コンソール.一行出力(1)ます", 3, "で"),
            ('クラスのBox{\n公開 整数のxは"bad"です\n}\nコンソールで一行出力(1)ます', 4, "CS0029"),
            ("3回{", 4, "}"),
            ("}", 3, "Лишняя"),
            ("整数のxは1です\nxさん++です\nxさんは2です\nxさん++ます", 6, "です")
        ]:
            with self.subTest(body=body):
                error = self.cli(script(body), "check", "--lang", "ru", fail=True)
                self.assertIn(f"({line})", error)
                self.assertIn(expected, error)

    def test_loops_and_args(self):
        code = """整数のiは0です
(iさん < 3)の間{
    iさん++です
    (iさん == 1)だったら{
        次へ進みます
    }
    (iさん == 3)だったら{
        抜けます
    }
    コンソールで出力(iさん)ます
}
nは2から0まで{
    コンソールで出力(nさん)ます
}
2回{
    コンソールで出力(起動引数さん[0])ます
}"""
        self.assertEqual(self.cli(self.polished(code), "run", "!"), "2210!!")

    def test_defer(self):
        code = """空のLeave(真偽値のearly){
    整数のxは1です
    帰りに コンソールで出力(xさん)ます
    帰りに コンソールで出力("B")ます
    (earlyさん)だったら{
        お先に失礼します
    }
    xさんは2です
    新しい例外()を投げます
}
Leave(真)ます
試します{
    Leave(偽)ます
}失敗したら(例外){
    コンソールで出力("C")ます
}最後に{
    コンソールで出力("D")ます
}"""
        self.assertEqual(self.cli(self.polished(code)), "B1B2CD")

    def test_strings_and_comments(self):
        code = r'''文字列の名前は"// ますはです \"さん\" { }"です // 42です
コンソールで一行出力(名前さん)ます'''
        self.assertEqual(self.cli(script(code)), '// ますはです "さん" { }\n')

    def test_filter_and_chunk(self):
        code = """整数[]のxsは[1, 2, 3, 4, 5, 6]です
整数のnは2です
xsさんのうち((それさん % 2) == 0)だけを(nさん)つずつの各groupについて{
    コンソールで出力(groupさんで合計())ます
}"""
        self.assertEqual(self.cli(script(code)), "66")
        cs = self.cli(script(code), "emit")
        self.assertIn(".Where(", cs)
        self.assertIn(".Chunk(", cs)
        self.assertNotIn("/*", cs)
        self.assertNotIn("#line", cs)

    def test_japanese_api(self):
        code = """自動の表は新しい辞書<文字列, 整数>()です
表さんで追加("a", 整数で解析("42"))ます
コンソールで一行出力(表さんで値一覧で合計())ます
コンソールで一行出力(数学で平方根(81))ます
コンソールで一行出力("  Test  "で空白除去()で大文字化()で長さ)ます
日時の時点は新しい日時(2025, 12, 31)です
コンソールで一行出力(時点さんで日数加算(1)で年)ます
コンソールで一行出力(システムで数学で絶対値(-10))ます
コンソールで一行出力(新しい文字列ビルダー()で追記("a")で追記("b")で文字列化())ます
コンソールで一行出力(変換で整数化(真))ます
コンソールで一行出力(列挙で範囲(1, 4)で合計())ます"""
        self.assertEqual(self.cli(script(code)), "42\n9\n4\n2026\n10\nab\n1\n10\n")

    def test_user_names_and_strings_are_preserved(self):
        code = """クラスの箱{
    公開 整数の合計は7です
    公開 整数のAdd(整数のx){
        (合計さん + xさん)を返します
    }
}
自動の箱一覧は新しいリスト<箱>()です
箱一覧さんで追加(新しい箱())ます
コンソールで一行出力(箱一覧さんで先頭()で合計)ます
コンソールで一行出力(箱一覧さんで先頭()でAdd(2))ます
コンソールで一行出力("int new Console WriteLine 整数 新しい")ます"""
        self.assertEqual(self.cli(script(code)), "7\n9\nint new Console WriteLine 整数 新しい\n")

    def test_modifiers_and_operators(self):
        code = """クラスの動物{
    公開 仮想 文字列の声(){
        "?"を返します
    }
}
封印 クラスの猫 : 動物{
    公開 オーバーライド 文字列の声(){
        "にゃあ"を返します
    }
}
オブジェクトのペットは新しい猫()です
真偽値の判定はペットさん 型判定 猫です
(判定さん)だったら{
    自動のミケはペットさん 型変換 猫です
    コンソールで一行出力(ミケさんで声())ます
}"""
        self.assertEqual(self.cli(script(code)), "にゃあ\n")

    def test_mixed_vocabulary(self):
        code = """classのBox{
    公開 intのValueは3です
}
varのaは新しいBox()です
自動のbはnewのBox()です
整数のxは数学で最大(aさんでValue, bさんでValue)です
varのitemsはnew リスト<整数>()です
itemsさんで追加(xさん)ます
コンソールで一行出力(itemsさんで合計())ます
コンソールで一行出力(argsさんで長さ)ます"""
        self.assertEqual(self.cli(script(code)), "3\n0\n")

    def test_nested_topics_restore_and_evaluate_once(self):
        code = """intのcallsは0です
リスト<string>のGetList(){
    callsさん++です
    new リスト<string>()を返します
}
GetList()について{
    で追加("Mika")ます
    で追加("Ren")ます
    で先頭()について{
        コンソールで出力(で大文字化())ます
    }
    で末尾()があれば(last){
        コンソールで出力(で長さ)ます
    }
    コンソールで出力(で件数)ます
}
コンソールで出力(callsさん)ます"""
        self.assertEqual(self.cli(self.polished(code)), "MIKA321")

    def test_unnamed_loop(self):
        code = """string[]のnamesは["Aki", "Bo", "Yuki"]です
namesさんを一つずつ{
    (で長さ >= 3)だったら{
        コンソールで出力(で大文字化())ます
    }でなければ{
        コンソールで出力(それさん)ます
    }
}"""
        self.assertEqual(self.cli(script(code)), "AKIBoYUKI")

    def test_context_diagnostics(self):
        for body, line, expected in [
            ("で消去()ます", 3, "тема"),
            ('"A"について{\n}\nコンソールで出力(で長さ)ます', 5, "тема"),
            ("argsさんとargsさんを一緒に(a,b){\nで空白除去()ます\n}", 4, "несколько"),
            ("varのxはargsさんの上位3です", 3, "件"),
            ("argsさんを一緒に(a,b){\n}", 3, "две коллекции"),
            ("argsさんの各xについて{\nコンソールで出力(x)ます\n}", 4, "xさん"),
        ]:
            with self.subTest(body=body):
                error = self.cli(script(body), "check", "--lang", "ru", fail=True)
                self.assertIn(f"({line})", error)
                self.assertIn(expected, error)

    def test_ranking_and_projection(self):
        code = """int[]のxsは[5, 4, 2, 5, 1]です
intのkは2です
varのsmallはxsさんの下位(kさん)件です
コンソールで一行出力(stringで結合(",", smallさん))ます
コンソールで一行出力(xsさんのうち(>= 4)だけを(* 2)にしての上位2件で合計())ます
コンソールで一行出力(xsさんのうち(> 10)だけの上位3件で件数())ます
コンソールで一行出力(xsさんの上位0件で件数())ます
xsさんを(% 2)ごとにの各groupについて{
    コンソールで一行出力(でキー + "=" + で合計())ます
}"""
        self.assertEqual(self.cli(script(code)), "1,2\n20\n0\n0\n1=11\n0=6\n")

    def test_pairs_and_index(self):
        code = """int[]のxsは[5, 7, 8]です
string[]のnamesは["ab","cd"]です
xsさんとnamesさんを一緒に(x, name){
    nameさんについて{
        コンソールで出力(で大文字化() + xさん)ます
    }
}
namesさんを番号付きで(i, name){
    コンソールで出力(iさん + で長さ)ます
}"""
        self.assertEqual(self.cli(script(code)), "AB5CD723")

    def test_conditional_bindings(self):
        code = """varのdictは新しい辞書<string, int>()です
dictさんに("none")があれば(n){
    コンソールで出力("wrong")ます
}でなければ{
    コンソールで出力("A")ます
}
stringのsはnullです
sさんがあれば(text){
    コンソールで出力("wrong")ます
}でなければ{
    コンソールで出力("B")ます
}
"bad"をintに変換できたら(num){
    コンソールで出力("wrong")ます
}でなければ{
    コンソールで出力("C")ます
}
"42"を整数に変換できたら(value){
    (>= 40)だったら{
        コンソールで出力(それさん)ます
    }
}"""
        self.assertEqual(self.cli(self.polished(code)), "ABC42")

    def test_local_topic_inside_projection(self):
        code = """string[]のnamesは["Aki","Bo","Yuki"]です
namesさんについて{
    varのshortNamesはそれさんのうち(で長さ < 4)だけを(で大文字化())にしてです
    コンソールで出力(stringで結合(",", shortNamesさん))ます
    コンソールで出力(で長さ)ます
}"""
        self.assertEqual(self.cli(script(code)), "AKI,BO3")

    def test_system_names_are_japanese(self):
        for body, jp in [
            ("Consoleで一行出力(1)ます", "コンソール"),
            ("コンソールでWriteLine(1)ます", "一行出力"),
            ("varのvは数学でSqrt(9)です", "平方根"),
            ("varのxsはnew List<int>()です", "リスト"),
            ("varのnはargsさんでLengthです", "長さ"),
            ("varのxはnew リスト<int>()です\nxさんについて{\nでAdd(5)ます\n}", "追加"),
        ]:
            with self.subTest(body=body):
                self.assertIn(jp, self.cli(script(body), "check", fail=True))

    def test_access_modifiers(self):
        for en, jp in [("public", "公開"), ("private", "非公開"), ("protected", "保護"),
                       ("internal", "内部"), ("file", "ファイル限定")]:
            with self.subTest(en=en):
                self.assertIn(jp, self.cli(script(en + " classのBase{\n}"), "check", fail=True))
        self.assertEqual(self.cli(script("intのfileは1です\nfile さん++です\nコンソールで出力(fileさん)ます")), "2")

        self.assertIn("ファイル限定", self.cli(script("static file classのLocal{\n}"), "check", fail=True))

    def test_translated_reference(self):
        for language, word in [("en","Compile"), ("ja","実行"), ("ru","Запустить")]:
            out = subprocess.check_output([*self.command, "--help", language], encoding="utf-8")
            self.assertIn(word, out)
            out = subprocess.check_output([*self.command, "words", "--"+language], encoding="utf-8")
            rows = [line.split("\t") for line in out.splitlines()]
            self.assertGreaterEqual(len(rows), 570)
            self.assertTrue(all(len(row) == 3 and row[2].strip() for row in rows))
            self.assertIn(["非公開", "private"], [row[:2] for row in rows])

    def test_dictionary(self):
        out = subprocess.check_output([*self.command, "words", "WriteLine"], encoding="utf-8")
        self.assertEqual(out, "一行出力\tWriteLine\n")

    def test_check_never_runs_program(self):
        source = script('新しい例外("oops")を投げます')
        self.assertIn("Test", self.cli(source, "check"))
        error = self.cli(source, fail=True)
        self.assertIn("oops", error)
        self.assertIn("試験.jsh", error)


if __name__ == "__main__":
    unittest.main()
