"""Exercise the same MkDocs build and live-server entry points used by readers."""
import os
import shutil
import socket
import subprocess
import sys
import tempfile
import time
import unittest
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import urlopen


HOOK = Path(__file__).resolve().parents[1] / "hooks" / "prepare_docs.py"
CATALOG = """# Books
<!-- topics:start -->
### Test subject

- [A book](Book/README.md)
<!-- topics:end -->
<!-- reader-guide:end -->
Private maintenance instructions.
"""


class ProjectionTests(unittest.TestCase):
    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name) / "repo"
        self.put("README.md", CATALOG)
        self.put("_mkdocs_docs/.gitignore", "*")
        self.put("docs/Book", "../Source")
        self.put("Source/README.md", "# Start\n\nA note.[^1]\n\n[^1]: [Code](<test example.cs>)")
        self.put("Source/test example.cs", "// download")
        self.put("Source/notes.md", "# Notes")
        self.put("mkdocs.yml", """site_name: Fixture
docs_dir: _mkdocs_docs
hooks: [hooks/prepare_docs.py]
markdown_extensions: [footnotes]
nav:
  - A book:
    - Start here: Book/README.md
    - Selected notes: Book/notes.md
""")
        (self.root / "hooks").mkdir()
        shutil.copy2(HOOK, self.root / "hooks")

    def put(self, relative, text):
        path = self.root / relative
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")
        return path

    def build(self):
        result = subprocess.run([sys.executable, "-m", "mkdocs", "build", "--strict"],
                                cwd=self.root, capture_output=True, text=True, encoding="utf-8",
                                errors="replace", timeout=30)
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertEqual(result.stderr.count("Prepared MkDocs docs directory"), 1)

    def test_published_files_and_aliases(self):
        for path in ["Source/bin/old.md", "Source/.git/notes.md", "Source/unused.cs",
                     "Source/books/unlinked.pdf", "Source/image.gch", "Source/AGENTS.md",
                     "docs/tasks/active.md", "Unlisted/README.md"]:
            self.put(path, "private")
        self.put("Source/cat.png", "image")
        self.build()  # Git's Windows checkout writes the symlink target as a text file.
        projected = self.root / "_mkdocs_docs"
        files = {p.relative_to(projected).as_posix() for p in projected.rglob("*") if p.is_file()}
        self.assertEqual(files, {".gitignore", "index.md", "Book/README.md", "Book/notes.md",
                                 "Book/test example.cs", "Book/cat.png"})
        self.assertNotIn("maintenance instructions", (projected / "index.md").read_text())
        self.assertIn("Selected notes", (self.root / "site" / "index.html").read_text(encoding="utf-8"))

    def test_real_symlink_alias(self):
        (self.root / "docs/Book").unlink()
        try:
            (self.root / "docs/Book").symlink_to("../Source", target_is_directory=True)
        except OSError as error:
            if getattr(error, "winerror", None) == 1314:
                self.skipTest("Windows requires developer mode or permission to create symlinks")
            raise
        private = self.root.parent / "private"
        private.mkdir()
        (private / "secret.md").write_text("private")
        (self.root / "Source/escape").symlink_to(private, target_is_directory=True)
        self.build()
        self.assertTrue((self.root / "site/Book/test example.cs").exists())
        self.assertFalse((self.root / "_mkdocs_docs/Book/escape").exists())

    def test_existing_output_link_cannot_touch_external_files(self):
        outside = self.root.parent / "outside"
        outside.mkdir()
        marker = outside / "keep.txt"
        marker.write_text("unchanged")
        link = self.root / "_mkdocs_docs/unexpected"
        if os.name == "nt":
            subprocess.run(["powershell", "-NoProfile", "-Command",
                            "New-Item -ItemType Junction -Path $env:TEST_LINK -Target $env:TEST_TARGET"],
                           env={**os.environ, "TEST_LINK": str(link), "TEST_TARGET": str(outside)},
                           check=True, capture_output=True)
        else:
            link.symlink_to(outside, target_is_directory=True)
        self.build()
        self.assertEqual(marker.read_text(), "unchanged")
        self.assertFalse(link.exists())

    def test_live_edits_additions_and_deletions(self):
        with socket.socket() as listener:
            listener.bind(("127.0.0.1", 0))
            port = listener.getsockname()[1]
        # Keep the server log outside the shallow README directory watch.
        log = self.root.parent / "serve.log"
        with log.open("wb") as output:
            process = subprocess.Popen([sys.executable, "-m", "mkdocs", "serve", "-a", f"127.0.0.1:{port}"],
                                       cwd=self.root, stdout=output, stderr=output)
            try:
                def wait_for(route, status, marker=""):
                    deadline = time.monotonic() + 15
                    while time.monotonic() < deadline:
                        try:
                            with urlopen(f"http://127.0.0.1:{port}/{route}", timeout=2) as response:
                                if response.status == status and marker in response.read().decode():
                                    return
                        except HTTPError as error:
                            if error.code == status:
                                return
                        except (URLError, TimeoutError):
                            pass
                        time.sleep(0.15)
                    self.fail(f"{route}: expected {status} {marker!r}\n{log.read_text(errors='replace')}")

                wait_for("Book/", 200, "Start")
                self.put("Source/README.md", "# New content")
                wait_for("Book/", 200, "New content")
                page = self.put("Source/new.md", "# Added chapter")
                wait_for("Book/new/", 200, "Added chapter")
                page.unlink()
                wait_for("Book/new/", 404)
                self.put("README.md", CATALOG.replace("Test subject", "Renamed subject"))
                wait_for("", 200, "Renamed subject")
                count = log.read_bytes().count(b"Prepared MkDocs docs directory")
                time.sleep(2)
                self.assertEqual(log.read_bytes().count(b"Prepared MkDocs docs directory"), count)
            finally:
                process.terminate()
                process.wait(timeout=10)
