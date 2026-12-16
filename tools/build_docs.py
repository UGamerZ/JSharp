"""Build all Markdown editions and the standalone, offline manual."""
from pathlib import Path
import json

root = Path(__file__).resolve().parents[1]
docs = root / "docs"
docs.mkdir(exist_ok=True)
locales = ("ru", "en", "ja")
names = ("Русский", "English", "日本語")
titles = ("Руководство", "Guide", "ガイド")
dictionaries = ("Словарь", "Dictionary", "辞書")
samples = ("Примеры", "Examples", "サンプル")
offline = ("Офлайн-справочник", "Offline reference", "オフラインリファレンス")
labels = {
    "keyword": ["Ключевые слова", "Keywords", "キーワード"],
    "access": ["Доступ", "Access", "アクセス"],
    "operator": ["Операторы", "Operators", "演算子"],
    "type": ["Типы и пространства имён .NET", ".NET types and namespaces", ".NET の型と名前空間"],
    "member": ["Методы и свойства .NET", ".NET methods and properties", ".NET のメソッドとプロパティ"],
    "syntax": ["Грамматика и конструкции", "Grammar and constructs", "文法と構文"],
}
meanings = ["Значение", "Meaning", "意味"]
examples = {p.stem: p.read_text(encoding="utf8").rstrip() for p in sorted((root/"examples").glob("*.jsh"))}
guide, groups = [], []


def triple(s, sep="¦"):
    result = s.split(sep)
    if len(result) != 3 or not all(x.strip() for x in result):
        raise ValueError(s)
    return result


for line in (root/"tools/guide.txt").read_text(encoding="utf8").splitlines():
    if line.startswith("#"):
        key, caption = line[1:].split(" ", 1)
        blocks = []
        guide.append(dict(id=key, title=triple(caption), blocks=blocks))
    elif line.startswith("@"):
        blocks.append(["example", line[1:]])
        assert line[1:] in examples
    elif line.startswith(("$", ">")):
        kind = "sh" if line.startswith("$") else "jsh"
        code = line[1:].removeprefix(" ")
        if blocks and blocks[-1][0] == kind:
            blocks[-1][1] += "\n" + code
        else:
            blocks.append([kind, code])
    elif line.strip():
        blocks.append(["p", triple(line)])

for line in (root/"src/Vocabulary.txt").read_text(encoding="utf8").splitlines():
    if line.startswith("["):
        key = line[1:-1]
        assert key in labels
    elif line.startswith("# "):
        if "\t" in line:
            rows = []
            groups.append(dict(section=key, title=triple(line[2:], "\t"), rows=rows))
    elif line.strip():
        term, cs, gloss = line.split("\t", 2)
        rows.append([term, cs, *triple(gloss, "\t")])

counts = {k: sum(len(g["rows"]) for g in groups if g["section"] == k) for k in labels}
assert all(counts.values())
total = sum(counts.values())
readmes = ["README.ru.md", "README.md", "README.ja.md"]
guides = [f"guide.{lang}.md" for lang in locales]
books = [f"dictionary.{lang}.md" for lang in locales]


def links(files):
    return " · ".join(f"[{lang}]({name})" for lang, name in zip(names, files))


def table(items, lang):
    lines = [f"| J# | C# / .NET | {meanings[lang]} |", "|---|---|---|"]
    for term, cs, *gloss in items:
        cells = [f"`{term}`", f"`{cs}`", gloss[lang]]
        lines.append("| " + " | ".join(cell.replace("|", r"\|") for cell in cells) + " |")
    return "\n".join(lines)


def write(path, sections):
    path.write_text("\n\n".join(sections) + "\n", encoding="utf8")


for i, lang in enumerate(locales):
    title = f"J# 0.6 · {guide[0]['title'][i]}"
    manual = [f"# {title}", f"[J#](../{readmes[i]}) · " + links(guides),
              f"[{offline[i]}](reference.html) · [{dictionaries[i]} ({total})]({books[i]}) · [{samples[i]}](#examples)",
              "\n".join(f"- [{g['title'][i]}](#{g['id']})" for g in guide)]
    for g in guide:
        manual.append(f"""<a id="{g['id']}"></a>\n\n## {g['title'][i]}""")
        for kind, value in g["blocks"]:
            if kind == "p":
                manual.append(value[i])
            elif kind == "example":
                manual.append(f"[`{value}.jsh`](../examples/{value}.jsh)\n\n```jsh\n{examples[value]}\n```")
            else:
                manual.append(f"```{kind}\n{value}\n```")
        if g["id"] == "names":
            common = "Console Math Random String DateTime TimeSpan List Dictionary HashSet Queue Stack File Task Exception".split()
            manual.append(table([r for h in groups if h["section"] == "type" for r in h["rows"] if r[1] in common], i))
        if g["id"] in ("names", "arithmetic", "flow"):
            k = {"names":"type", "arithmetic":"operator", "flow":"syntax"}[g["id"]]
            manual.append(f"[{labels[k][i]} ({counts[k]})]({books[i]}#{k})")
    manual += [f'<a id="examples"></a>\n\n## {samples[i]}',
               " · ".join(f"[{key}](../examples/{key}.jsh)" for key in examples)]
    write(docs/guides[i], manual)
    book = [f"# J# 0.6 · {dictionaries[i]} ({total})", links(books),
            f"[J#](../{readmes[i]}) · [{titles[i]}]({guides[i]}) · [{offline[i]}](reference.html)",
            "\n".join(f"- [{label[i]} ({counts[key]})](#{key})" for key, label in labels.items())]
    for key, label in labels.items():
        book.append(f'<a id="{key}"></a>\n\n## {label[i]}')
        for group in groups:
            if group["section"] == key:
                book.extend(["### " + group["title"][i], table(group["rows"], i)])
    write(docs/books[i], book)

data = dict(guide=guide, groups=groups, labels=labels, examples=examples, counts=counts,
            tabs=[titles, dictionaries, samples], meanings=meanings)
template = (root/"tools/reference.html").read_text(encoding="utf8")
blob = json.dumps(data, ensure_ascii=False, separators=(",", ":")).replace("</", "<\\/")
(docs/"reference.html").write_text(template.replace("__DATA__", blob), encoding="utf8")
print(f"J# 0.6 · {len(guide)} chapters · {total} entries · {len(examples)} examples · {', '.join(locales)}")
