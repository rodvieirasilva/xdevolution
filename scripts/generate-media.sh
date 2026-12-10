#!/usr/bin/env bash
# Regenerate the XDEvolution media (screenshots + splash GIF) from the original TCC document.
#
# Requirements: libreoffice (soffice), imagemagick (magick), python3
# Usage: ./scripts/generate-media.sh
# Output: media/ (splash.gif, splash.png, menu.jpg, home.jpg, filmes.jpg, clientes.jpg)

set -euo pipefail

ROOT=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
DOC="$ROOT/Documentação/PRINCIPAL.doc"

OUT="$ROOT/media"
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
# Optional desktop background for the splash GIF (e.g. a Windows 7 wallpaper).
BACKGROUND_IMAGE=${BACKGROUND_IMAGE:-}

for bin in soffice magick python3; do
  command -v "$bin" >/dev/null || { echo "missing $bin" >&2; exit 1; }
done
[[ -f "$DOC" ]] || { echo "missing $DOC" >&2; exit 1; }


mkdir -p "$OUT" "$WORK/figs"

echo "== converting the TCC document to HTML"
soffice --headless --convert-to html --outdir "$WORK/figs" "$DOC" >/dev/null

echo "== extracting figures"
python3 "$ROOT/scripts/extract-media.py" "$WORK/figs/PRINCIPAL.html" "$OUT" "$ROOT/XDEvolution/XDEvolution/Sistema/frmSplash.resx"

# The Windows taskbar (with the clock) from the bottom of the "Cadastro de Categorias" print.
magick "$OUT/categorias.png" -gravity south -crop 1024x40+0+0 +repage "$OUT/taskbar.png"

echo "== rendering the splash GIF"
# frmSplash.cs slides the 380x266 window 12 px per timer tick until it leaves
# the screen (screen width + 500). The GIF holds the first frame for ~0.6 s
# before starting to move, and plays at a 30 ms delay to stay legible.
rm -rf "$WORK/frames"
mkdir -p "$WORK/frames"
if [[ -n "$BACKGROUND_IMAGE" && -f "$BACKGROUND_IMAGE" ]]; then
  echo "   desktop background: $BACKGROUND_IMAGE"
  magick "$BACKGROUND_IMAGE" -resize '1024x768^' -gravity center -extent 1024x768 "$WORK/desktop-base.png"
  desktop=("$WORK/desktop-base.png")
else
  desktop=(-size 1024x768 xc:white)
fi
i=0
hold_frames=20
for x in $(seq 322 12 1524); do
  # One process per frame: a white base saved to disk comes back Gray and
  # flattens the taskbar colors, so base + taskbar + splash are composed together.
  magick "${desktop[@]}" "$OUT/taskbar.png" -gravity south -composite \
    -gravity northwest "$OUT/splash-bg.png" -geometry "+${x}+246" -composite \
    -resize 640x480 "$WORK/frames/frame_$(printf '%04d' "$i").png"
  i=$((i + 1))
  if (( x == 322 )); then
    for _ in $(seq 1 $((hold_frames - 1))); do
      cp "$WORK/frames/frame_0000.png" "$WORK/frames/frame_$(printf '%04d' "$i").png"
      i=$((i + 1))
    done
  fi
done
magick -delay 3 -loop 0 "$WORK"/frames/frame_*.png -layers Optimize "$OUT/splash.gif"

# Project cover: the transparent splash on white.
magick -size 1200x630 xc:white \( "$OUT/splash-bg.png" -resize 818x552 \) -gravity center -composite -depth 8 "$OUT/cover.png"

rm -f "$OUT/splash-bg.png"
echo "== done: media written to $OUT"
