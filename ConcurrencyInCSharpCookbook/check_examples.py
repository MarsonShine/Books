"""Check the two introductory chapters with Python 3 and a modern .NET SDK."""

import os
import re
import subprocess
from pathlib import Path
from textwrap import dedent

BOOK = Path(__file__).resolve().parent
EXPECTED = {
    "03ParallerBasic": [
        "Parallel.Invoke: 2, 4, 6, 8",
        "Actions completed: 20",
        "Calls after cancellation: 20",
        "Parallel.ForEach: 10",
        "PLINQ Sum: 10",
        "PLINQ Aggregate: 10",
        "PLINQ ordered: 2, 4, 6, 8",
        "Attached children completed: 2",
    ],
    "04DataFlow": [
        "Sequential pipeline: 18, 18, 18, 18",
        "Source fault: input 1",
        "Propagated fault: input 1",
        "Parallel pipeline: 18, 20, 22, 24",
        "Available after unlink: 2",
        "Custom block: 11",
    ],
}


def check_snippets(chapter):
    readme = (chapter / "README.md").read_text(encoding="utf-8-sig")
    source = (chapter / "Program.cs").read_text(encoding="utf-8-sig").splitlines()
    blocks = list(re.finditer(
        r"^```(?:csharp|c#|cs)[ \t]*\n(.*?)^```[ \t]*$",
        readme, re.DOTALL | re.MULTILINE | re.IGNORECASE,
    ))
    if not blocks:
        raise SystemExit(f"{chapter.name}/README.md: no C# snippets found")
    for block in blocks:
        snippet = block.group(1).rstrip("\n")
        size = len(snippet.splitlines())
        if not snippet or not any(
            dedent("\n".join(source[i:i + size])) == snippet
            for i in range(len(source) - size + 1)
        ):
            line = readme.count("\n", 0, block.start()) + 1
            raise SystemExit(f"{chapter.name}/README.md:{line}: snippet differs from Program.cs")
    return len(blocks)


def main():
    for name, expected in EXPECTED.items():
        chapter = BOOK / name
        count = check_snippets(chapter)
        subprocess.run([
            "dotnet", "build", f"{name}.csproj", "-c", "Release", "--nologo",
            "-p:RestoreSources=https://api.nuget.org/v3/index.json",
        ], cwd=chapter, check=True)
        assembly = chapter / "bin" / "Release" / "netcoreapp2.1" / f"{name}.dll"
        try:
            # Keep stdin open and empty so a reintroduced ReadLine also times out in CI.
            read_fd, write_fd = os.pipe()
            with os.fdopen(read_fd, "rb") as stdin, os.fdopen(write_fd, "wb"):
                result = subprocess.run(
                    ["dotnet", "--roll-forward", "Major", str(assembly)], stdin=stdin,
                    check=True, stdout=subprocess.PIPE, text=True, timeout=15,
                )
        except subprocess.TimeoutExpired:
            raise SystemExit(f"{name}: default entry point did not finish within 15 seconds")
        if result.stdout.splitlines() != expected:
            raise SystemExit(f"{name}: unexpected output\n{result.stdout}")
        print(f"{name}: {count} snippets match, default output verified")


if __name__ == "__main__":
    main()
