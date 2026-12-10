"""Extract screenshots from the TCC document into the media folder."""

import shutil
import sys
from pathlib import Path

# Figure captions in the document -> output file name.
FIGURES = {
    "Splash": "splash.png",
    "Tela Menu": "menu",
    "Tela Menu: Home": "home",
    "Tela Menu: Filmes": "filmes",
    "Tela Menu: Clientes": "clientes",
    "Cadastro de Categorias": "categorias",
}


def extract_figures(html_path: Path, out_dir: Path) -> None:
    lines = html_path.read_text(encoding="utf-8", errors="replace").splitlines()
    for caption, name in FIGURES.items():
        matches = [i for i, line in enumerate(lines) if f" - {caption}<" in line or line.rstrip().endswith(f" - {caption}")]
        if not matches:
            print(f"   ! figure not found: {caption}")
            continue
        src = None
        for i in range(matches[-1], max(matches[-1] - 30, 0), -1):
            marker = 'src="'
            if marker in lines[i]:
                src = lines[i].split(marker, 1)[1].split('"', 1)[0]
                break
        if src is None:
            print(f"   ! image not found for: {caption}")
            continue
        source = html_path.parent / src
        target = out_dir / name
        if not target.suffix:
            target = target.with_suffix(source.suffix)
        shutil.copyfile(source, target)
        print(f"   {caption} -> {target.name}")


def main() -> None:
    if len(sys.argv) != 3:
        raise SystemExit("usage: extract-media.py <PRINCIPAL.html> <output dir>")
    html_path, out_dir = (Path(arg) for arg in sys.argv[1:3])
    out_dir.mkdir(parents=True, exist_ok=True)
    extract_figures(html_path, out_dir)


if __name__ == "__main__":
    main()
