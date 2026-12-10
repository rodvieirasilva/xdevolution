#!/usr/bin/env bash
# Convert the Word documents in Documentação/ to Markdown next to the originals.
#
# Requirements: libreoffice (soffice)
# Usage: ./scripts/doc-to-md.sh

set -euo pipefail

ROOT=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
DOCS="$ROOT/Documentação"
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT

command -v soffice >/dev/null || { echo "missing soffice (libreoffice)" >&2; exit 1; }
shopt -s nullglob

for doc in "$DOCS"/*.doc; do
  name=$(basename "$doc")
  name=${name%.doc}
  name=${name%.doc_}
  echo "== $name"
  soffice --headless --convert-to md --outdir "$WORK" "$doc" >/dev/null
  mv "$WORK/$(basename "$doc" .doc).md" "$DOCS/$name.md"
  echo "   -> Documentação/$name.md"
done
