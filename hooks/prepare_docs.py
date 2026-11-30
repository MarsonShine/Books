from __future__ import annotations

import logging
import os
import posixpath
import re
import shutil
import stat
from collections import defaultdict
from html.parser import HTMLParser
from pathlib import Path, PurePosixPath
from urllib.parse import unquote, urlsplit

from markdown import Markdown
from mkdocs.exceptions import ConfigurationError
from mkdocs.utils import is_markdown_file


log = logging.getLogger("mkdocs")
ROOT = Path(__file__).resolve().parent.parent
PROJECTED = ROOT / "_mkdocs_docs"

IGNORED_DIRS = {
    "__pycache__", "bin", "build", "debug", "dist", "node_modules", "obj",
    "packages", "release", "target", "vendor", "wwwroot",
}
INTERNAL_FILES = {"agents.md", "claude.md", "license.md", "copilot-instructions.md"}
IMAGE_TYPES = {".avif", ".gif", ".jpeg", ".jpg", ".png", ".svg", ".webp"}
# Downloadable examples and attachments are public only when linked from an article.
ATTACHMENT_TYPES = {
    ".c", ".cc", ".cpp", ".cs", ".csproj", ".csv", ".go", ".h", ".hpp", ".java",
    ".js", ".json", ".linq", ".pdf", ".ps1", ".py", ".sh", ".sln", ".slnx", ".sql",
    ".ts", ".txt", ".xml", ".yaml", ".yml",
}
ATTACHMENT_MENTION = re.compile(
    r"\.(?:" + "|".join(sorted(ext[1:] for ext in ATTACHMENT_TYPES)) + r")\b", re.I
)

_server = None
_watched_topics: set[Path] = set()


def _catalog(readme: str):
    """Read the reader-facing part and its ordered sections from the same Markdown."""
    home, end, _ = readme.partition("<!-- reader-guide:end -->")
    before, start, rest = home.partition("<!-- topics:start -->")
    topics, stop, _ = rest.partition("<!-- topics:end -->")
    if not (start and stop and end):
        raise ConfigurationError("README.md must contain the topics and reader-guide markers in order")

    sections = {}
    seen_roots = set()
    books = None
    for lineno, line in enumerate(topics.splitlines(), before.count("\n") + 1):
        if line.startswith("### "):
            title = line[4:].strip()
            if not title or title in sections:
                raise ConfigurationError(f"README.md:{lineno}: missing or duplicate subject heading")
            books = sections[title] = {}
        elif line.startswith("- ["):
            match = re.fullmatch(r"- \[([^\]]+)\]\((.+)\)\s*", line)
            if books is None or not match:
                raise ConfigurationError(f"README.md:{lineno}: expected a subject and a linked book")
            title, target = match.groups()
            url = urlsplit(target.removeprefix("<").removesuffix(">"))
            path = PurePosixPath(unquote(url.path))
            if (url.scheme or url.netloc or url.fragment or url.query or "\\" in str(path)
                    or path.is_absolute() or len(path.parts) < 2 or ".." in path.parts
                    or not is_markdown_file(path.as_posix())):
                raise ConfigurationError(f"README.md:{lineno}: expected a local Markdown article: {target}")
            name = path.parts[0]
            if (name.casefold() in seen_roots or name.startswith((".", "_"))
                    or name.casefold() in {"docs", "hooks", "site"}):
                raise ConfigurationError(f"README.md:{lineno}: duplicate or reserved content root: {name}")
            seen_roots.add(name.casefold())
            books[name] = (title, path.as_posix())
    if not sections or not all(sections.values()):
        raise ConfigurationError("Every subject in README.md needs at least one book")
    return home.rstrip() + "\n", sections


def _source_root(name: str) -> Path:
    alias = ROOT / "docs" / name
    if alias.is_symlink():
        source = alias.resolve()
    elif alias.is_file():
        # Git with core.symlinks=false checks out a link as a file containing its target.
        source = (alias.parent / alias.read_text(encoding="utf-8").strip()).resolve()
    elif alias.is_dir() and not _is_link(alias):
        return alias
    else:
        source = (ROOT / name).resolve()
    if (source.parent != ROOT or not source.is_dir() or source.name.startswith((".", "_"))
            or source.name.casefold() in {"docs", "hooks", "site"}):
        raise ConfigurationError(f"{name}: expected a book directory directly inside the repository")
    return source


def _is_link(path):
    if os.name == "nt":
        return bool(path.lstat().st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT)
    return path.is_symlink()


class _AttachmentLinks(HTMLParser):
    def __init__(self):
        super().__init__()
        self.paths = set()

    def handle_starttag(self, tag, attrs):
        if tag not in {"a", "img"}:
            return
        target = dict(attrs).get("href" if tag == "a" else "src")
        if target:
            url = urlsplit(target)
            if not url.scheme and not url.netloc and not url.path.startswith("/"):
                self.paths.add(unquote(url.path))


def _attachments(text: str, page: str):
    if ATTACHMENT_MENTION.search(text):
        # Use the Markdown parser for spaces, balanced parentheses and reference-style links.
        parser = _AttachmentLinks()
        parser.feed(Markdown(extensions=["fenced_code", "footnotes"]).convert(text))
        for target in parser.paths:
            yield posixpath.normpath(posixpath.join(posixpath.dirname(page), target))


def _discover(roots, home):
    public = {}
    candidates = {}
    linked = set(_attachments(home, "index.md"))
    for name, source in roots.items():
        for directory, folders, filenames in os.walk(source):
            base = Path(directory)
            folders[:] = [folder for folder in folders if not folder.startswith(".")
                          and folder.casefold() not in IGNORED_DIRS and not _is_link(base / folder)]
            for filename in filenames:
                path = base / filename
                if filename.startswith(".") or filename.casefold() in INTERNAL_FILES or _is_link(path):
                    continue
                uri = (PurePosixPath(name) / path.relative_to(source)).as_posix()
                suffix = path.suffix.lower()
                if is_markdown_file(uri):
                    public[uri] = path
                    linked.update(_attachments(path.read_text(encoding="utf-8-sig"), uri))
                elif suffix in IMAGE_TYPES or suffix == ".md":
                    # Preserve old case-sensitive raw URLs such as PostgreSQL's README.MD.
                    public[uri] = path
                elif suffix in ATTACHMENT_TYPES:
                    candidates[uri] = path
    for uri in linked & candidates.keys():
        public[uri] = candidates[uri]
    return public


def _project(public, home):
    if PROJECTED.resolve() != ROOT / "_mkdocs_docs":
        raise ConfigurationError(f"Unsafe generated directory: {PROJECTED}")
    PROJECTED.mkdir(exist_ok=True)
    expected = set(public) | {"index.md", ".gitignore"}
    # Remove stale output and refuse to follow links in a previously generated tree.
    visited = []
    for directory, folders, filenames in os.walk(PROJECTED):
        base = Path(directory)
        visited.append(base)
        for folder in folders.copy():
            path = base / folder
            if _is_link(path):
                folders.remove(folder)
                if path.is_symlink():
                    path.unlink()
                else:
                    path.rmdir()  # Windows junction; never traverse its target.
        for filename in filenames:
            path = base / filename
            if _is_link(path) or path.relative_to(PROJECTED).as_posix() not in expected:
                path.unlink()
    for folder in reversed(visited[1:]):
        if not any(folder.iterdir()):
            folder.rmdir()
    (PROJECTED / "index.md").write_text(home, encoding="utf-8")
    for uri, source in public.items():
        output = PROJECTED / uri
        if output.is_file():
            old, new = output.stat(), source.stat()
            if old.st_size == new.st_size and old.st_mtime_ns == new.st_mtime_ns:
                continue
        output.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(source, output)
    log.info("Prepared MkDocs docs directory at %s", PROJECTED)


def _nav_paths(node):
    if isinstance(node, str):
        yield node
    elif isinstance(node, list):
        for child in node:
            yield from _nav_paths(child)
    elif isinstance(node, dict):
        for child in node.values():
            yield from _nav_paths(child)


def _natural_key(value):
    return [int(part) if part.isdecimal() else part.casefold() for part in re.split(r"(\d+)", value)]


def _directory_nav(paths, depth=1):
    """Append unlisted pages under their folders. MkDocs derives their article titles."""
    entries = []
    folders = defaultdict(list)
    for path in sorted(paths, key=_natural_key):
        parts = PurePosixPath(path).parts
        if len(parts) == depth + 1:
            entries.append(path)
        else:
            folders[parts[depth]].append(path)
    entries.extend({folder: _directory_nav(children, depth + 1)} for folder, children in folders.items())
    return entries


def _navigation(sections, previous, public):
    chapters = {}
    for item in previous or []:
        if not isinstance(item, dict):
            continue
        for value in item.values():
            paths = list(_nav_paths(value))
            roots = {p.split("/", 1)[0] for p in paths if "/" in p}
            if len(roots) == 1:
                chapters[roots.pop()] = value
    pages = defaultdict(set)
    for path in public:
        if is_markdown_file(path):
            pages[path.split("/", 1)[0]].add(path)
    nav = [{"首页": "index.md"}]
    for subject, books in sections.items():
        book_nav = []
        for name, (title, entry) in books.items():
            if entry not in pages[name]:
                raise ConfigurationError(f"README.md: entry page is missing or unpublished: {entry}")
            ordered = chapters.get(name, [])
            if isinstance(ordered, str):
                ordered = [] if ordered == entry else [ordered]
            seen = set(_nav_paths(ordered))
            items = list(ordered)
            if entry not in seen:
                items.insert(0, {"概述": entry})
            items.extend(_directory_nav(pages[name] - seen - {entry}))
            book_nav.append({title: items if len(items) > 1 else entry})
        nav.append({subject: book_nav})
    return nav


def _watch_topics(roots):
    if _server is None:
        return
    desired = set(roots.values())
    for path in _watched_topics - desired:
        _server.unwatch(str(path))
    for path in desired - _watched_topics:
        _server.watch(str(path))
    _watched_topics.clear()
    _watched_topics.update(desired)


def on_config(config, **kwargs):
    home, sections = _catalog((ROOT / "README.md").read_text(encoding="utf-8-sig"))
    roots = {name: _source_root(name) for books in sections.values() for name in books}
    public = _discover(roots, home)
    config["nav"] = _navigation(sections, config.get("nav"), public)
    _project(public, home)
    _watch_topics(roots)
    return config


def on_serve(server, config, **kwargs):
    global _server
    _server = server
    server.unwatch(config["docs_dir"])
    # A shallow root watch also catches atomic replacements of README.md by an editor.
    server.watch(str(ROOT), recursive=False)
    _, sections = _catalog((ROOT / "README.md").read_text(encoding="utf-8-sig"))
    _watch_topics({name: _source_root(name) for books in sections.values() for name in books})
    return server


def on_shutdown(**kwargs):
    global _server
    _server = None
    _watched_topics.clear()
