"""Build self-contained J# archives. Run from a .NET 10 SDK environment."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tarfile
import tempfile
import xml.etree.ElementTree as ET
import zipfile

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "src/JSharp.csproj"
VERSION = ET.parse(PROJECT).findtext("PropertyGroup/Version")
TARGETS = ["linux-x64", "linux-arm64", "win-x64", "win-arm64", "osx-x64", "osx-arm64"]
DIST = ROOT / "dist"


def notices(folder, packages, rid):
    metadata = json.loads((folder / "jsharp.runtimeconfig.json").read_text(encoding="utf8"))
    runtime = metadata["runtimeOptions"]["includedFrameworks"][0]["version"]
    pack = packages / ("microsoft.netcore.app.runtime." + rid) / runtime
    dest = folder / "notices"
    dest.mkdir()
    shutil.copyfile(pack / "LICENSE.TXT", dest / "dotnet-LICENSE.txt")
    shutil.copyfile(pack / "THIRD-PARTY-NOTICES.TXT", dest / "dotnet-NOTICES.txt")
    deps = json.loads((folder / "jsharp.deps.json").read_text(encoding="utf8"))
    if not deps["runtimeTarget"]["name"].endswith("/" + rid):
        raise ValueError("Unexpected target")
    for key in deps["libraries"]:
        if key.startswith("Microsoft.CodeAnalysis."):
            name, version = key.split("/")
            shutil.copyfile(packages / name.lower() / version / "ThirdPartyNotices.rtf", dest / (name + ".rtf"))
    license_text = (pack / "LICENSE.TXT").read_text(encoding="utf-8-sig")
    (dest / "Roslyn-LICENSE.txt").write_text(
        "Microsoft.CodeAnalysis.Common and Microsoft.CodeAnalysis.CSharp\n"
        "Copyright (c) Microsoft Corporation. All rights reserved.\n\n" + license_text, encoding="utf8")


def package(rid, packages):
    stem = f"JSharp-{VERSION}-{rid}"
    windows = rid.startswith("win-")
    target = DIST / (stem + (".zip" if windows else ".tar.gz"))
    with tempfile.TemporaryDirectory(dir=ROOT / "artifacts") as temp:
        folder = Path(temp) / stem
        subprocess.run(["dotnet", "publish", PROJECT, "-c", "Release", "-r", rid,
                        "--self-contained", "true", "-o", folder, "-p:DebugType=None",
                        "-p:PublishReadyToRun=false",
                        "-p:PublishTrimmed=false"], check=True, cwd=ROOT)
        exe = folder / ("jsharp.exe" if windows else "jsharp")
        if not exe.is_file():
            raise FileNotFoundError(exe)
        for lang in ("ja", "ru"):
            for assembly in ("Microsoft.CodeAnalysis", "Microsoft.CodeAnalysis.CSharp"):
                resource = folder / lang / (assembly + ".resources.dll")
                if not resource.is_file():
                    raise FileNotFoundError(resource)
        notices(folder, packages, rid)
        shutil.copyfile(ROOT / "tools/START.md.in", folder / "START.md")
        shutil.copyfile(ROOT / "docs/reference.html", folder / "reference.html")
        (folder / "examples").mkdir()
        for path in (ROOT / "examples").glob("*.jsh"):
            shutil.copyfile(path, folder / "examples" / path.name)
        files = sorted(p for p in folder.rglob("*") if p.is_file())
        if windows:
            with zipfile.ZipFile(target, "w", zipfile.ZIP_DEFLATED) as archive:
                for path in files:
                    archive.write(path, path.relative_to(temp))
        else:
            def attributes(info):
                info.uid = info.gid = info.mtime = 0
                info.uname = info.gname = ""
                info.mode = 0o755 if info.isdir() or info.name.endswith(("/jsharp", "/createdump")) else 0o644
                return info
            with tarfile.open(target, "w:gz", compresslevel=6) as archive:
                archive.add(folder, arcname=stem, filter=attributes)
    return target


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rid", choices=TARGETS, action="append")
    args = parser.parse_args()
    DIST.mkdir(exist_ok=True)
    (ROOT / "artifacts").mkdir(exist_ok=True)
    folder = subprocess.check_output(["dotnet", "nuget", "locals", "global-packages",
                                      "--list", "--force-english-output"], text=True)
    packages = Path(folder.strip().split("global-packages: ")[-1])
    assets = [package(rid, packages) for rid in args.rid or TARGETS]
    lines = [hashlib.sha256(p.read_bytes()).hexdigest() + "  " + p.name for p in assets]
    (DIST / "SHA256SUMS.txt").write_bytes(("\n".join(lines) + "\n").encode("ascii"))
    print("\n".join(lines))


if __name__ == "__main__":
    main()
