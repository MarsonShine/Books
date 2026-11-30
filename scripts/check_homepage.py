"""Check the article links and anchors on the built MkDocs homepage."""

import sys
from functools import lru_cache
from html.parser import HTMLParser
from pathlib import Path
from urllib.parse import unquote, urljoin, urlsplit


class Page(HTMLParser):
    def __init__(self, path):
        super().__init__()
        self.canonical = None
        self.links = []
        self.anchors = set()
        self.article_depth = 0
        self.feed(path.read_text(encoding="utf-8"))
        self.close()

    def handle_starttag(self, tag, attributes):
        attrs = dict(attributes)
        if "id" in attrs:
            self.anchors.add(attrs["id"])
        if tag == "link" and "canonical" in attrs.get("rel", "").split():
            self.canonical = attrs.get("href")
        if tag == "article":
            self.article_depth += 1
        if tag == "a" and self.article_depth and "href" in attrs:
            self.links.append(attrs["href"])

    def handle_endtag(self, tag):
        if tag == "article":
            self.article_depth -= 1


def check_homepage(site):
    site = site.resolve()
    home = Page(site / "index.html")
    if not home.canonical or not home.links:
        raise ValueError("Expected a canonical URL and article links on the homepage")
    base = urlsplit(home.canonical)
    mount = base.path.rstrip("/") + "/"
    read_page = lru_cache(maxsize=None)(Page)
    errors = []
    checked = 0
    linked_pages = set()
    for href in dict.fromkeys(home.links):
        url = urlsplit(urljoin(home.canonical, href))
        if url.scheme not in ("http", "https") or url.netloc != base.netloc:
            continue
        checked += 1
        if not url.path.startswith(mount):
            errors.append(f"{href} points outside {mount}")
            continue
        target = (site / unquote(url.path[len(mount):])).resolve()
        if target.is_dir():
            target = target / "index.html"
        if not target.is_relative_to(site) or not target.is_file():
            errors.append(f"{href} has no file in the built site")
        elif target.suffix.lower() in (".md", ".markdown"):
            errors.append(f"{href} points to Markdown instead of its rendered page")
        elif target.suffix == ".html":
            if target != site / "index.html":
                linked_pages.add(target)
            if url.fragment and unquote(url.fragment) not in read_page(target).anchors:
                errors.append(f"{href} has no matching anchor")
    if not linked_pages:
        errors.append("Expected at least one link to a local article beyond the homepage")
    if errors:
        raise ValueError("\n".join(errors))
    print(f"Homepage checked: {checked} local links and anchors, {len(linked_pages)} destination pages")


if __name__ == "__main__":
    try:
        check_homepage(Path(sys.argv[1] if len(sys.argv) > 1 else "site"))
    except (OSError, ValueError) as error:
        sys.exit(str(error))
