#!/usr/bin/env bash
# Build the release (non-dev) mod and zip it for a GitHub Release, with everything the Steam
# Workshop update needs:
#   FinanceOverhaul/   the mod (what goes into the Workshop item's Content/ folder)
#   Steam/             preview, the six Workshop images in upload order, and the paste-ready text
#                      (title, descriptions, change note, announcement, tags)
#   Guide/             the player guide (docs/client) as Markdown, with its pictures
#   RELEASE-NOTES.md   this version's CHANGELOG.md section (also the GitHub release notes)
# Usage: scripts/package-release.sh            -> dist/FinanceOverhaul-<package.json version>.zip
# Then:  gh release create v<version> dist/FinanceOverhaul-<version>.zip --notes-file <notes>
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
VERSION="$(node -p "require('$ROOT/package.json').version")"
BIN="$ROOT/mod/bin/Release/net35"
OUT="$ROOT/dist"
STAGE="$(mktemp -d)"
trap 'rm -rf "$STAGE"' EXIT

# Release build (no --dev), deployed into a scratch Mods folder: a copy in the game's own Mods folder
# shows as a local mod with Share, and Share publishes a second Workshop item instead of updating.
CITIES_MODS="$STAGE/mods" bash "$ROOT/scripts/install-mod-local.sh" >/dev/null

mkdir -p "$STAGE/FinanceOverhaul" "$OUT"
for f in FinanceOverhaul.dll FinanceOverhaul.Core.dll CitiesHarmony.API.dll; do
  [[ -f "$BIN/$f" ]] || { echo "Missing $BIN/$f" >&2; exit 1; }
  cp "$BIN/$f" "$STAGE/FinanceOverhaul/"
done
cp "$ROOT/mod/PreviewImage.png" "$STAGE/FinanceOverhaul/"

node "$ROOT/scripts/release-texts.mjs" "$VERSION" "$STAGE"
mkdir -p "$STAGE/Steam/images" "$STAGE/Guide"
cp "$ROOT/mod/PreviewImage.png" "$STAGE/Steam/"
cp "$ROOT"/docs/developer/img/workshop/*.jpg "$STAGE/Steam/images/"
cp "$ROOT"/docs/client/*.md "$STAGE/Guide/"
cp -R "$ROOT/docs/client/img" "$STAGE/Guide/img"

ZIP="$OUT/FinanceOverhaul-$VERSION.zip"
rm -f "$ZIP"
(cd "$STAGE" && zip -qr "$ZIP" FinanceOverhaul Steam Guide RELEASE-NOTES.md)
echo "Packaged $ZIP"
unzip -l "$ZIP"
