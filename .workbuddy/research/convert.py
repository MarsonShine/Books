import re, sys, os
from bs4 import BeautifulSoup, NavigableString
from urllib.parse import urlparse, parse_qs

BASE = 'https://www.aipatterns.io'
SLUGS = ['backlog','behavior-policy','gearbox','llm-gateway','loop-checkpoints']
TITLES = {'backlog':'Backlog','behavior-policy':'Behavior Policy','gearbox':'Gearbox','llm-gateway':'LLM Gateway','loop-checkpoints':'Loop Checkpoints'}

def norm(s):
    return re.sub(r'[ \t\r\n]+', ' ', s).strip()

def inline(node, suffix, block_br=False):
    parts = []
    for child in node.children:
        if isinstance(child, NavigableString):
            parts.append(str(child))
        elif child.name == 'code':
            parts.append('`' + child.get_text() + '`')
        elif child.name == 'a':
            href = child.get('href', '')
            text = norm(inline(child, suffix, block_br))
            m = re.fullmatch(r'/design-patterns/([a-z-]+)', href)
            if m and m.group(1) in SLUGS:
                href = f'{m.group(1)}.{suffix}.md'
            elif href.startswith('/'):
                href = BASE + href
            parts.append(f'[{text}]({href})')
        elif child.name == 'span':
            classes = ' '.join(child.get('class', []))
            if 'block' in classes.split() and 'font-mono' in classes:
                txt = '`' + norm(child.get_text()) + '`'
                parts.append(('<br>' if block_br else ' ') + txt)
            else:
                parts.append(inline(child, suffix, block_br))
        elif child.name in ('strong','b'):
            parts.append('**' + norm(inline(child, suffix, block_br)) + '**')
        elif child.name in ('em','i'):
            parts.append('*' + norm(inline(child, suffix, block_br)) + '*')
        elif child.name == 'br':
            parts.append('  \n')
        else:
            parts.append(inline(child, suffix, block_br))
    return ''.join(parts)

def para(node, suffix):
    return norm(inline(node, suffix))

def cell(node, suffix):
    return norm(inline(node, suffix, True)).replace('|', '\\|')

def convert(slug, suffix):
    html = open(f'.workbuddy/research/patterns/{slug}.html', encoding='utf-8').read()
    soup = BeautifulSoup(html, 'html.parser')
    art = soup.find('article')
    h1 = art.find('h1').get_text(' ', strip=True)
    badge = art.find('h1').find_next('span')
    badge_text = badge.get_text(' ', strip=True) if badge and 'rounded-full' in ' '.join(badge.get('class', [])) else ''
    sub_el = art.find('p', class_=lambda c: c and 'italic' in c)
    subtitle = para(sub_el, suffix) if sub_el else ''
    # top thumbnail figure (direct child of article, img)
    top_fig = art.find('figure', class_='mt-10')
    top_img = top_fig.find('img') if top_fig else None
    content = art.find('div', class_=lambda c: c and 'text-[15px]' in c and 'leading-relaxed' in c)
    out = []
    for el in content.find_all(recursive=False):
        name = el.name
        if name == 'h2':
            out.append('## ' + norm(el.get_text(' ', strip=True)))
        elif name == 'h3':
            out.append('### ' + norm(el.get_text(' ', strip=True)))
        elif name == 'p':
            out.append(para(el, suffix))
        elif name == 'ul':
            lines = []
            for li in el.find_all('li', recursive=False):
                lines.append('- ' + para(li, suffix))
            out.append('\n'.join(lines))
        elif name == 'ol':
            lines = []
            for i, li in enumerate(el.find_all('li', recursive=False), 1):
                lines.append(f'{i}. ' + para(li, suffix))
            out.append('\n'.join(lines))
        elif name == 'figure':
            img = el.find('img')
            if img:
                src = img.get('src', '')
                q = parse_qs(urlparse(src).query)
                raw = q.get('url', [''])[0]
                filename = os.path.basename(raw)
                out.append(f'![{norm(img.get("alt", ""))}](images/{slug}/{filename})')
        elif name == 'table':
            rows = []
            thead = el.find('thead')
            if thead:
                headers = [cell(th, suffix) for th in thead.find_all('th')]
                rows.append('| ' + ' | '.join(headers) + ' |')
                rows.append('| ' + ' | '.join(['---'] * len(headers)) + ' |')
            tbody = el.find('tbody')
            if tbody:
                for tr in tbody.find_all('tr', recursive=False):
                    cells = []
                    for c in tr.find_all(['th', 'td'], recursive=False):
                        txt = cell(c, suffix)
                        if c.name == 'th':
                            if '<br>' in txt:
                                first, rest = txt.split('<br>', 1)
                                txt = f'**{first}**<br>{rest}'
                            else:
                                txt = f'**{txt}**'
                        cells.append(txt)
                    rows.append('| ' + ' | '.join(cells) + ' |')
            out.append('\n'.join(rows))
        elif name == 'div':
            pre = el.find('pre')
            table = el.find('table')
            if pre:
                code = pre.find('code')
                lines = code.find_all('span', class_='line', recursive=False)
                txt = '\n'.join(l.get_text() for l in lines) if lines else code.get_text()
                out.append('```typescript\n' + txt + '\n```')
            elif table:
                rows = []
                thead = table.find('thead')
                if thead:
                    headers = [cell(th, suffix) for th in thead.find_all('th')]
                    rows.append('| ' + ' | '.join(headers) + ' |')
                    rows.append('| ' + ' | '.join(['---'] * len(headers)) + ' |')
                tbody = table.find('tbody')
                if tbody:
                    for tr in tbody.find_all('tr', recursive=False):
                        cells = []
                        for c in tr.find_all(['th', 'td'], recursive=False):
                            txt = cell(c, suffix)
                            if c.name == 'th':
                                if '<br>' in txt:
                                    first, rest = txt.split('<br>', 1)
                                    txt = f'**{first}**<br>{rest}'
                                else:
                                    txt = f'**{txt}**'
                            cells.append(txt)
                        rows.append('| ' + ' | '.join(cells) + ' |')
                out.append('\n'.join(rows))
        else:
            print('UNHANDLED', slug, name, file=sys.stderr)
    # metadata
    src_url = f'{BASE}/design-patterns/{slug}'
    header = []
    header.append(f'# {h1}')
    meta = [f'> **原文**：[{TITLES[slug]}]({src_url})']
    if badge_text:
        meta.append(f'> **标注**：{badge_text}') if suffix == 'zh' else meta.append(f'> **Badge**：{badge_text}')
    # Use neutral source metadata in English vs zh; handled after
    return art, content, h1, badge_text, subtitle, top_img, out, src_url

if __name__ == '__main__':
    for slug in SLUGS:
        for suffix in ['en','zh']:
            art, content, h1, badge, subtitle, top_img, blocks, src_url = convert(slug, suffix)
            with open(f'.workbuddy/research/out/{slug}.{suffix}.blocks.txt','w',encoding='utf-8') as f:
                f.write(f'H1: {h1}\nBADGE: {badge}\nSUB: {subtitle}\nSRC: {src_url}\nTOPIMG: {top_img.get("src") if top_img else ""}\nALT: {top_img.get("alt") if top_img else ""}\n\n')
                f.write('\n\n'.join(blocks))
            print(slug, suffix, 'blocks', len(blocks))
