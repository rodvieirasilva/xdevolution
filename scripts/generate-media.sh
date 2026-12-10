#!/usr/bin/env bash
# Regenerate the XDEvolution media (screenshots + splash GIF) from the original TCC document.
#
# Requirements: libreoffice (soffice), imagemagick (magick), python3
# Usage: ./scripts/generate-media.sh
# Output: media/ (splash.gif, splash.png, menu.jpg, home.jpg, filmes.jpg, clientes.jpg)

set -euo pipefail

ROOT=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
DOC="$ROOT/Documentação/PRINCIPAL.doc"
RESX="$ROOT/XDEvolution/XDEvolution/Sistema/frmSplash.resx"
OUT="$ROOT/media"
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT

for bin in soffice magick python3; do
  command -v "$bin" >/dev/null || { echo "missing $bin" >&2; exit 1; }
done
[[ -f "$DOC" ]] || { echo "missing $DOC" >&2; exit 1; }
[[ -f "$RESX" ]] || { echo "missing $RESX" >&2; exit 1; }

mkdir -p "$OUT" "$WORK/figs"

echo "== converting the TCC document to HTML"
soffice --headless --convert-to html --outdir "$WORK/figs" "$DOC" >/dev/null

echo "== extracting figures and the splash background"
python3 "$ROOT/scripts/extract-media.py" "$WORK/figs/PRINCIPAL.html" "$RESX" "$OUT"

echo "== rendering the splash GIF"
# frmSplash.cs slides the 380x266 window 12 px per timer tick until it leaves
# the screen (screen width + 500). 101 frames at a 30 ms delay keep it legible.
rm -rf "$WORK/frames"
mkdir -p "$WORK/frames"
i=0
for x in $(seq 322 12 1524); do
  magick -size 1024x768 xc:'#2b2b33' "$OUT/splash-bg.png" -geometry "+${x}+246" -composite \
    -resize 640x480 "$WORK/frames/frame_$(printf '%04d' "$i").png"
  i=$((i + 1))
done
magick -delay 3 -loop 0 "$WORK"/frames/frame_*.png -layers Optimize "$OUT/splash.gif"

rm -f "$OUT/splash-bg.png"
echo "== done: media written to $OUT"
