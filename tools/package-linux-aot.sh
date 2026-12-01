#!/usr/bin/env bash
set -euo pipefail

# Packages a .NET 8 NativeAOT Linux publish folder (AgyPet + *.so) into a
# single compressed self-extracting executable file so users can keep running:
#   chmod +x AgyPet-linux-x64 && ./AgyPet-linux-x64
PUBLISH_DIR="${1:?Publish directory required}"
OUT_BIN="${2:?Output executable path required}"

STAGE="$(mktemp -d)"
PAYLOAD="$(mktemp)"
trap 'rm -rf "$STAGE" "$PAYLOAD"' EXIT

cp -a "$PUBLISH_DIR/AgyPet" "$STAGE/AgyPet"
strip --strip-unneeded "$STAGE/AgyPet" 2>/dev/null || true
chmod +x "$STAGE/AgyPet"

for so in "$PUBLISH_DIR"/*.so*; do
  [ -e "$so" ] || continue
  cp -a "$so" "$STAGE/"
  strip --strip-unneeded "$STAGE/$(basename "$so")" 2>/dev/null || true
done

mkdir -p "$(dirname "$OUT_BIN")"
tar -C "$STAGE" -cf - . | gzip -9 > "$PAYLOAD"

cat > "$OUT_BIN" << 'EOF'
#!/bin/sh
set -e
SELF_DIR="$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)"
SELF_PATH="$SELF_DIR/$(basename -- "$0")"
SZ="$(wc -c < "$SELF_PATH" 2>/dev/null | tr -d ' ')"
CACHE="${XDG_CACHE_HOME:-$HOME/.cache}/agypet-aot/${SZ:-0}"
if [ ! -f "$CACHE/.ready" ] || [ ! -x "$CACHE/AgyPet" ]; then
  TMP="${CACHE}.tmp.$$"
  rm -rf "$TMP" && mkdir -p "$TMP"
  tail -n +18 "$SELF_PATH" | tar -xz -C "$TMP"
  chmod +x "$TMP/AgyPet"
  touch "$TMP/.ready"
  rm -rf "$CACHE" && mv "$TMP" "$CACHE"
fi
export AGYPET_SELF_PATH="$SELF_PATH"
exec "$CACHE/AgyPet" "$@"
__AGYPET_PAYLOAD__
EOF

# Verify stub line count matches tail -n +18 above cleanly
LINE_COUNT="$(wc -l < "$OUT_BIN" | tr -d ' ')"
if [ "$LINE_COUNT" -ne 17 ]; then
  echo "Unexpected launcher header line count: $LINE_COUNT (expected 17)" >&2
  exit 1
fi

cat "$PAYLOAD" >> "$OUT_BIN"
chmod +x "$OUT_BIN"
ls -lh "$OUT_BIN"
