#!/usr/bin/env python3
"""
Generate-Course-Doc-Pdf.py
--------------------------
Compiles a single Hebrew RTL Markdown teaching guide or practical assignment into a
publication-ready PDF with:
  - Subtle repeating watermark on every page ("נוצר על ידי טל סימון tal.simon@gmail.com")
  - Syntax highlighting + colored highlight bands for newly added lines inside existing files
    (mark added lines with `// [+]` or `<!-- [+] -->` at the end of the line)
  - Embedded base64 images (live Android DevFlow screenshots / diagrams)
  - Strict anti-clipping print CSS (tables, code blocks, callouts, page breaks)
  - Automated Playwright layout & PDF validation (checks zero horizontal overflow,
    zero missing images, non-empty pages)

Usage:
    python Scripts/Generate-Course-Doc-Pdf.py --input Learning/Guides/01-Basic-Shapes-Guide.md --output Docs/01-Basic-Shapes-Guide.pdf --title "..." --subtitle "..."
"""

import os
import sys
import re
import json
import base64
import argparse
import importlib.util
from pathlib import Path

if sys.platform == "win32":
    try:
        sys.stdout.reconfigure(encoding="utf-8")
        sys.stderr.reconfigure(encoding="utf-8")
    except Exception:
        pass

DEFAULT_WATERMARK = "נכתב על ידי טל סימון tal.simon@gmail.com"


def highlight_code(code: str, name: str, attrs: str) -> str:
    """Syntax-highlights code and highlights lines ending with // [+] or <!-- [+] -->."""
    from pygments import highlight
    from pygments.lexers import get_lexer_by_name, TextLexer
    from pygments.formatters import HtmlFormatter

    lang = (name or "").strip().lower()
    if not lang:
        lang = "text"

    try:
        lexer = get_lexer_by_name(lang, stripall=False)
    except Exception:
        lexer = TextLexer()

    formatter = HtmlFormatter(nowrap=True, style="friendly")

    lines = code.splitlines()
    has_added = False
    rendered_lines = []

    add_marker_re = re.compile(r"(?:\s*//\s*\[\+\]\s*|\s*<!--\s*\[\+\]\s*-->\s*)$")

    for raw_line in lines:
        is_added = bool(add_marker_re.search(raw_line))
        clean_line = add_marker_re.sub("", raw_line) if is_added else raw_line
        if is_added:
            has_added = True
        hl = highlight(clean_line, lexer, formatter).rstrip("\r\n")
        if not hl:
            hl = "&nbsp;"
        if is_added:
            rendered_lines.append(
                f'<span class="code-line code-line-added"><span class="line-marker">+</span>{hl}</span>'
            )
        else:
            rendered_lines.append(
                f'<span class="code-line"><span class="line-marker"> </span>{hl}</span>'
            )

    legend = (
        '<span class="code-legend">שורות מודגשות בירוק (+) = תוספת לקובץ קיים</span>'
        if has_added
        else ""
    )
    body = "".join(rendered_lines)
    return (
        f'<div class="code-block" dir="ltr">'
        f'<div class="code-header"><span class="code-lang">{lang.upper()}</span>{legend}</div>'
        f'<pre class="highlight"><code>{body}</code></pre>'
        f'</div>'
    )


def transform_callouts(html_text: str) -> str:
    """Converts GitHub-style alerts into styled Hebrew RTL callout boxes."""
    mapping = [
        ("TIP", "callout-tip", "💡", "טיפ חשוב"),
        ("NOTE", "callout-note", "ℹ️", "הסבר / העמקה"),
        ("IMPORTANT", "callout-important", "📌", "נקודה חשובה"),
        ("WARNING", "callout-warning", "⚠️", "שימו לב"),
        ("CAUTION", "callout-caution", "🛑", "טעות נפוצה"),
    ]
    for tag, css_cls, icon, label in mapping:
        pattern = re.compile(
            rf"<blockquote>\s*<p>\s*\[!{tag}\]\s*(.*?)</p>",
            flags=re.DOTALL,
        )
        html_text = pattern.sub(
            rf'<div class="callout {css_cls}"><div class="callout-title">{icon} {label}</div><div class="callout-body"><p>\1</p>',
            html_text,
        )
    # Close callout divs that replaced blockquotes
    # Replace matching </blockquote> only when a callout was opened
    out = []
    idx = 0
    open_callouts = 0
    token_re = re.compile(r'(<div class="callout [^"]+">|<blockquote>|</blockquote>)')
    for m in token_re.finditer(html_text):
        out.append(html_text[idx:m.start()])
        tok = m.group(1)
        if tok.startswith('<div class="callout'):
            open_callouts += 1
            out.append(tok)
        elif tok == "</blockquote>" and open_callouts > 0:
            open_callouts -= 1
            out.append("</div></div>")
        else:
            out.append(tok)
        idx = m.end()
    out.append(html_text[idx:])
    return "".join(out)


def embed_images(html_text: str, input_dir: Path, project_root: Path, missing_images: list[str]) -> str:
    """Embeds local images as inline base64 data URIs."""
    def replace_img(match):
        src = match.group(1)
        alt = match.group(2)
        if src.startswith(("http://", "https://", "data:")):
            return match.group(0)

        clean_src = src.replace("\\", "/")
        candidates = [
            (input_dir / clean_src).resolve(),
            (project_root / clean_src).resolve(),
            (project_root / "Learning" / "Images" / Path(clean_src).name).resolve(),
            (project_root / "Learning" / clean_src.lstrip("./")).resolve(),
        ]
        found = next((c for c in candidates if c.exists() and c.is_file()), None)
        if not found:
            missing_images.append(src)
            return match.group(0)

        ext = found.suffix.lower().lstrip(".")
        if ext == "jpg":
            ext = "jpeg"
        b64 = base64.b64encode(found.read_bytes()).decode("ascii")
        return (
            f'<figure class="screenshot-figure">'
            f'<img src="data:image/{ext};base64,{b64}" class="embedded-img" alt="{alt}" />'
            f'<figcaption>{alt}</figcaption>'
            f'</figure>'
        )

    # Replace standalone paragraph-wrapped images cleanly
    html_text = re.sub(
        r'<p>\s*<img\s+src="([^"]+)"\s+alt="([^"]*)"\s*/?>\s*</p>',
        replace_img,
        html_text,
    )
    html_text = re.sub(
        r'<img\s+src="([^"]+)"\s+alt="([^"]*)"\s*/?>',
        replace_img,
        html_text,
    )
    return html_text


def wrap_tables(html_text: str) -> str:
    """Wraps HTML tables in a non-overflowing container."""
    html_text = html_text.replace("<table>", '<div class="table-wrap"><table>')
    html_text = html_text.replace("</table>", "</table></div>")
    return html_text


def build_html(
    md_text: str,
    title: str,
    subtitle: str,
    doc_type: str,
    watermark: str,
    input_dir: Path,
    project_root: Path,
    missing_images: list[str],
) -> str:
    from markdown_it import MarkdownIt
    from pygments.formatters import HtmlFormatter

    md = MarkdownIt("commonmark", {"html": True, "highlight": highlight_code}).enable("table")
    html_body = md.render(md_text)
    html_body = transform_callouts(html_body)
    html_body = embed_images(html_body, input_dir, project_root, missing_images)
    html_body = wrap_tables(html_body)

    pygments_css = HtmlFormatter(style="friendly").get_style_defs(".highlight")
    accent = "#1d4ed8" if doc_type == "guide" else "#0f766e"
    badge_text = "מדריך צעד-אחר-צעד | .NET MAUI Graphics & Canvas" if doc_type == "guide" else "משימה יישומית לתלמיד | .NET MAUI Graphics & Canvas"

    return f"""<!DOCTYPE html>
<html lang="he" dir="rtl">
<head>
<meta charset="UTF-8" />
<title>{title}</title>
<style>
  @page {{
    size: A4 portrait;
    margin: 18mm 14mm 18mm 14mm;
    @top-left {{
      content: "{watermark}";
      font-family: "Segoe UI", Arial, sans-serif;
      font-size: 7.5pt;
      color: #94a3b8;
    }}
    @top-right {{
      content: "{title}";
      font-family: "Segoe UI", Arial, sans-serif;
      font-size: 7.5pt;
      color: #64748b;
    }}
    @bottom-left {{
      content: "עמוד " counter(page) " מתוך " counter(pages);
      font-family: "Segoe UI", Arial, sans-serif;
      font-size: 8pt;
      color: #64748b;
    }}
    @bottom-right {{
      content: "{watermark}";
      font-family: "Segoe UI", Arial, sans-serif;
      font-size: 7.5pt;
      color: #94a3b8;
    }}
  }}

  @page :first {{
    @top-left {{ content: none; }}
    @top-right {{ content: none; }}
  }}

  * {{
    box-sizing: border-box;
  }}

  body {{
    font-family: "Segoe UI", "David", "Arial", sans-serif;
    font-size: 10.2pt;
    line-height: 1.55;
    color: #1e293b;
    margin: 0;
    padding: 0;
    direction: rtl;
    position: relative;
  }}

  /* Repeating diagonal watermark layer visible on every printed page */
  .watermark-overlay {{
    position: fixed;
    top: 46%;
    left: 50%;
    transform: translate(-50%, -50%) rotate(-32deg);
    font-size: 24pt;
    font-weight: 700;
    color: rgba(100, 116, 139, 0.085);
    white-space: nowrap;
    pointer-events: none;
    z-index: 9999;
    user-select: none;
    letter-spacing: 0.5px;
  }}

  .doc-header {{
    background: linear-gradient(135deg, {accent} 0%, #0f172a 100%);
    color: #ffffff;
    padding: 18px 22px;
    border-radius: 10px;
    margin-bottom: 18px;
    break-inside: avoid;
  }}
  .doc-badge {{
    display: inline-block;
    background: rgba(255, 255, 255, 0.18);
    padding: 3px 10px;
    border-radius: 999px;
    font-size: 8.5pt;
    font-weight: 600;
    margin-bottom: 8px;
  }}
  .doc-header h1 {{
    margin: 0 0 6px 0;
    font-size: 18.5pt;
    color: #ffffff;
    border: none;
    padding: 0;
  }}
  .doc-subtitle {{
    margin: 0 0 8px 0;
    font-size: 10.5pt;
    color: #e2e8f0;
  }}
  .doc-author-bar {{
    font-size: 8.5pt;
    color: #cbd5e1;
    border-top: 1px solid rgba(255,255,255,0.2);
    padding-top: 6px;
    margin-top: 6px;
  }}

  h1, h2, h3, h4 {{
    color: #0f172a;
    break-after: avoid;
    page-break-after: avoid;
  }}
  h2 {{
    font-size: 13.5pt;
    border-bottom: 2px solid {accent};
    padding-bottom: 4px;
    margin-top: 18px;
    margin-bottom: 8px;
  }}
  h3 {{
    font-size: 11.5pt;
    color: {accent};
    margin-top: 14px;
    margin-bottom: 6px;
  }}
  p {{
    margin: 6px 0 8px 0;
    orphans: 3;
    widows: 3;
  }}
  ul, ol {{
    margin: 6px 0 10px 0;
    padding-right: 20px;
  }}
  li {{
    margin-bottom: 4px;
    break-inside: avoid;
  }}

  code {{
    font-family: "Cascadia Code", "Consolas", "Courier New", monospace;
    font-size: 9pt;
    background: #f1f5f9;
    color: #0f172a;
    padding: 1px 4px;
    border-radius: 4px;
    direction: ltr;
    unicode-bidi: embed;
  }}

  .code-block {{
    margin: 8px 0 10px 0;
    border: 1px solid #cbd5e1;
    border-radius: 8px;
    overflow: hidden;
    background: #f8fafc;
    direction: ltr;
    text-align: left;
  }}
  .code-header {{
    display: flex;
    justify-content: space-between;
    align-items: center;
    background: #e2e8f0;
    padding: 4px 10px;
    font-size: 8pt;
    font-weight: 700;
    color: #334155;
    border-bottom: 1px solid #cbd5e1;
  }}
  .code-legend {{
    font-family: "Segoe UI", Arial, sans-serif;
    font-weight: 600;
    color: #166534;
    background: #dcfce7;
    padding: 1px 7px;
    border-radius: 999px;
    font-size: 7.5pt;
    direction: rtl;
  }}
  pre.highlight {{
    margin: 0;
    padding: 8px 0;
    font-family: "Cascadia Code", "Consolas", "Courier New", monospace;
    font-size: 8.2pt;
    line-height: 1.42;
    white-space: pre-wrap;
    word-break: break-word;
    overflow-wrap: anywhere;
    background: #f8fafc;
  }}
  pre.highlight code {{
    background: transparent;
    padding: 0;
    font-size: inherit;
    display: block;
  }}
  .code-line {{
    display: block;
    padding: 0 10px 0 6px;
  }}
  .code-line-added {{
    background-color: #dcfce7;
    border-left: 4px solid #16a34a;
    padding-left: 2px;
    font-weight: 500;
  }}
  .line-marker {{
    display: inline-block;
    width: 14px;
    color: #94a3b8;
    user-select: none;
  }}
  .code-line-added .line-marker {{
    color: #15803d;
    font-weight: 700;
  }}

  .table-wrap {{
    width: 100%;
    margin: 10px 0 14px 0;
    break-inside: avoid;
    page-break-inside: avoid;
  }}
  table {{
    width: 100%;
    max-width: 100%;
    border-collapse: collapse;
    table-layout: auto;
    font-size: 8.5pt;
    background: #ffffff;
    break-inside: avoid;
    page-break-inside: avoid;
  }}
  thead {{
    display: table-header-group;
  }}
  tr {{
    break-inside: avoid;
    page-break-inside: avoid;
  }}
  th {{
    background: #1e293b;
    color: #ffffff;
    font-weight: 600;
    text-align: right;
    padding: 5px 6px;
    border: 1px solid #334155;
    white-space: normal;
    word-break: normal;
    overflow-wrap: normal;
    hyphens: none;
  }}
  td {{
    padding: 5px 6px;
    border: 1px solid #cbd5e1;
    vertical-align: top;
    word-break: normal;
    overflow-wrap: normal;
    hyphens: none;
  }}
  table code,
  th.identifier-cell,
  td.identifier-cell {{
    font-size: 7.5pt;
    padding: 1px 4px;
    white-space: nowrap;
    word-break: keep-all;
    overflow-wrap: normal;
    direction: ltr;
    unicode-bidi: isolate;
  }}
  tbody tr:nth-child(even) {{
    background: #f8fafc;
  }}

  .callout {{
    border-radius: 8px;
    padding: 10px 14px;
    margin: 10px 0 12px 0;
    border-right: 4px solid {accent};
    background: #f8fafc;
    break-inside: avoid;
    page-break-inside: avoid;
  }}
  .callout-title {{
    font-weight: 700;
    font-size: 9.5pt;
    margin-bottom: 4px;
  }}
  .callout-tip {{ border-right-color: #16a34a; background: #f0fdf4; }}
  .callout-tip .callout-title {{ color: #166534; }}
  .callout-note {{ border-right-color: #2563eb; background: #eff6ff; }}
  .callout-note .callout-title {{ color: #1e40af; }}
  .callout-important {{ border-right-color: #7c3aed; background: #f5f3ff; }}
  .callout-important .callout-title {{ color: #5b21b6; }}
  .callout-warning {{ border-right-color: #d97706; background: #fffbeb; }}
  .callout-warning .callout-title {{ color: #92400e; }}
  .callout-caution {{ border-right-color: #dc2626; background: #fef2f2; }}
  .callout-caution .callout-title {{ color: #991b1b; }}

  .screenshot-figure {{
    margin: 12px auto;
    text-align: center;
    break-inside: avoid;
    page-break-inside: avoid;
  }}
  .embedded-img {{
    max-width: 100%;
    max-height: 145mm;
    width: auto;
    height: auto;
    border: 1px solid #cbd5e1;
    border-radius: 10px;
    box-shadow: 0 3px 10px rgba(15, 23, 42, 0.12);
    display: block;
    margin: 0 auto;
  }}
  figcaption {{
    margin-top: 6px;
    font-size: 8.5pt;
    color: #475569;
    font-style: italic;
  }}

  hr {{
    border: none;
    border-top: 1px solid #cbd5e1;
    margin: 14px 0;
  }}

  {pygments_css}
</style>
</head>
<body>
  <div class="watermark-overlay">{watermark}</div>
  <header class="doc-header">
    <div class="doc-badge">{badge_text}</div>
    <h1>{title}</h1>
    <p class="doc-subtitle">{subtitle}</p>
    <div class="doc-author-bar">{watermark}</div>
  </header>
  <main>
    {html_body}
  </main>
  <script>
    (function setupA4TableAutoFit() {{
      const A4_PRINT_WIDTH = 688;
      const identPattern = /^[A-Za-z_][A-Za-z0-9_.*<>()\\[\\],-]*$/;

      function fitTablesForA4Print() {{
        for (const table of document.querySelectorAll('table')) {{
          table.style.zoom = '';
          table.style.fontSize = '';

          for (const cell of table.querySelectorAll('th, td')) {{
            cell.style.padding = '';
            const raw = (cell.textContent || '').trim();
            if (raw && !/\\s/.test(raw) && identPattern.test(raw) && cell.children.length === 0) {{
              cell.classList.add('identifier-cell');
            }}
          }}
          for (const codeEl of table.querySelectorAll('code')) {{
            codeEl.style.fontSize = '';
            codeEl.style.padding = '';
          }}

          const parentWidth = table.parentElement ? table.parentElement.clientWidth : A4_PRINT_WIDTH;
          const maxWidth = Math.min(parentWidth || A4_PRINT_WIDTH, A4_PRINT_WIDTH);
          let measuredWidth = Math.max(table.scrollWidth, Math.ceil(table.getBoundingClientRect().width));

          if (measuredWidth > maxWidth) {{
            table.style.fontSize = '7.5pt';
            for (const cell of table.querySelectorAll('th, td')) {{
              cell.style.padding = '4px 4px';
            }}
            for (const codeEl of table.querySelectorAll('code')) {{
              codeEl.style.fontSize = '6.8pt';
              codeEl.style.padding = '1px 3px';
            }}
            measuredWidth = Math.max(table.scrollWidth, Math.ceil(table.getBoundingClientRect().width));
          }}

          if (measuredWidth > maxWidth) {{
            const scale = Math.max(0.45, (maxWidth - 6) / measuredWidth);
            table.style.zoom = scale.toFixed(3);
          }}
        }}
      }}

      fitTablesForA4Print();
      if (document.fonts && document.fonts.ready) {{
        document.fonts.ready.then(fitTablesForA4Print);
      }}
      window.addEventListener('load', fitTablesForA4Print);
      window.addEventListener('beforeprint', fitTablesForA4Print);
    }})();
  </script>
</body>
</html>
"""


def render_and_validate(html_path: Path, pdf_path: Path) -> dict:
    from playwright.sync_api import sync_playwright
    from pypdf import PdfReader

    report = {
        "pdf": str(pdf_path),
        "passed": False,
        "overflow_elements": [],
        "broken_images": [],
        "page_count": 0,
        "empty_pages": [],
    }

    with sync_playwright() as p:
        browser = p.chromium.launch()
        # Exact A4 printable width (210mm - 2 * 14mm margin = 182mm ~= 688px at 96 DPI)
        page = browser.new_page(viewport={"width": 688, "height": 1000}, device_scale_factor=1)
        page.goto(html_path.resolve().as_uri(), wait_until="networkidle")
        page.emulate_media(media="print")
        page.evaluate("() => (document.fonts && document.fonts.ready) ? document.fonts.ready : Promise.resolve()")
        page.evaluate("() => { window.dispatchEvent(new Event('beforeprint')); }")

        # Audit horizontal overflow, table column clipping, and unbroken identifiers inside table cells (v1.5.3 gate)
        overflows = page.evaluate(
            """() => {
                const issues = [];
                const viewportWidth = document.documentElement.clientWidth || 688;

                function countVisualLines(rectList) {
                    const lineTops = [];
                    for (const r of rectList) {
                        if (r.width < 0.5 || r.height < 0.5) continue;
                        if (!lineTops.some(top => Math.abs(top - r.top) <= 2.5)) {
                            lineTops.push(r.top);
                        }
                    }
                    return lineTops.length;
                }

                document.querySelectorAll('.code-block, pre').forEach((el, idx) => {
                    const rect = el.getBoundingClientRect();
                    if (el.scrollWidth > el.clientWidth + 2 || rect.width > viewportWidth + 2) {
                        issues.push({
                            kind: 'code-overflow',
                            tag: el.tagName,
                            index: idx,
                            scrollWidth: el.scrollWidth,
                            clientWidth: el.clientWidth
                        });
                    }
                });

                const reportedWraps = new Set();
                for (const table of document.querySelectorAll('table')) {
                    const tableRect = table.getBoundingClientRect();
                    if (tableRect.width > viewportWidth + 2 || tableRect.right > viewportWidth + 2 || tableRect.left < -2) {
                        issues.push({
                            kind: 'table-column-clipped',
                            message: `Table exceeds A4 printable width (${Math.round(tableRect.width)}px > ${viewportWidth}px)`
                        });
                    }

                    for (const cell of table.querySelectorAll('th, td')) {
                        const cellRect = cell.getBoundingClientRect();
                        const cellText = (cell.textContent || '').trim();
                        if (cell.scrollWidth > cell.clientWidth + 2 || cellRect.right > viewportWidth + 2 || cellRect.left < -2) {
                            issues.push({
                                kind: 'table-column-clipped',
                                message: `Table ${cell.tagName.toLowerCase()} clipped: '${cellText.slice(0, 60)}'`
                            });
                        }

                        for (const codeEl of cell.querySelectorAll('code')) {
                            const codeText = (codeEl.textContent || '').trim();
                            if (!codeText || /\\s/.test(codeText)) continue;
                            const range = document.createRange();
                            range.selectNodeContents(codeEl);
                            if (countVisualLines(range.getClientRects()) > 1) {
                                const key = 'code:' + codeText;
                                if (!reportedWraps.has(key)) {
                                    reportedWraps.add(key);
                                    issues.push({
                                        kind: 'broken-identifier-in-table',
                                        message: `Identifier '${codeText}' wrapped across multiple lines inside a table cell`
                                    });
                                }
                            }
                        }
                    }
                }
                return issues;
            }"""
        )
        broken_imgs = page.evaluate(
            """() => {
                const bad = [];
                document.querySelectorAll('img').forEach(img => {
                    if (!img.complete || img.naturalWidth === 0) {
                        bad.push(img.alt || img.src.slice(0, 60));
                    }
                });
                return bad;
            }"""
        )

        report["overflow_elements"] = overflows
        report["broken_images"] = broken_imgs

        pdf_path.parent.mkdir(parents=True, exist_ok=True)
        page.pdf(
            path=str(pdf_path),
            format="A4",
            print_background=True,
            display_header_footer=False,
            prefer_css_page_size=True,
        )
        browser.close()

    reader = PdfReader(str(pdf_path))
    report["page_count"] = len(reader.pages)
    for i, pg in enumerate(reader.pages, start=1):
        txt = (pg.extract_text() or "").strip()
        if len(txt) < 15:
            report["empty_pages"].append(i)

    report["passed"] = (
        len(report["overflow_elements"]) == 0
        and len(report["broken_images"]) == 0
        and report["page_count"] >= 1
        and len(report["empty_pages"]) == 0
    )
    return report


def main() -> int:
    parser = argparse.ArgumentParser(description="Generate and validate a Hebrew RTL course PDF.")
    parser.add_argument("--input", required=True, help="Input Markdown file path")
    parser.add_argument("--output", required=True, help="Output PDF file path")
    parser.add_argument("--title", required=True, help="Document title")
    parser.add_argument("--subtitle", default="", help="Document subtitle")
    parser.add_argument("--type", choices=["guide", "assignment"], default="guide")
    parser.add_argument("--watermark", default=DEFAULT_WATERMARK)
    args = parser.parse_args()

    project_root = Path.cwd().resolve()
    input_path = Path(args.input).resolve()
    output_pdf = Path(args.output).resolve()
    html_path = output_pdf.with_suffix(".html")

    if not input_path.exists():
        print(f"[ERROR] Input markdown not found: {input_path}", file=sys.stderr)
        return 1

    md_text = input_path.read_text(encoding="utf-8")
    missing_images: list[str] = []
    html_doc = build_html(
        md_text=md_text,
        title=args.title,
        subtitle=args.subtitle,
        doc_type=args.type,
        watermark=args.watermark,
        input_dir=input_path.parent,
        project_root=project_root,
        missing_images=missing_images,
    )
    html_path.parent.mkdir(parents=True, exist_ok=True)
    html_path.write_text(html_doc, encoding="utf-8")

    report = render_and_validate(html_path, output_pdf)
    report["missing_images"] = missing_images
    if missing_images:
        report["passed"] = False

    # Remove temporary HTML so Docs/ stays clean with PDFs only
    try:
        html_path.unlink(missing_ok=True)
    except Exception:
        pass

    print(json.dumps(report, ensure_ascii=False, indent=2))
    if not report["passed"]:
        print("[FAIL] PDF validation failed!", file=sys.stderr)
        return 2

    print(f"[OK] Generated and validated: {output_pdf} ({report['page_count']} pages)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
