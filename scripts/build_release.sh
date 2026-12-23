#!/usr/bin/env bash
# Build the LhNative release variant, write the deterministic asset + sha256 sidecar and keep
# librehaptics-mod.json in sync with it.
#   EVENTFORGE_GAME_DIR=<game install dir> ./scripts/build_release.sh [version]
# Env: DOTNET (default: dotnet), VARIANTS (default: "LhNative"; legacy variants optional: "LhNative LibreHaptics TrueGear")
set -euo pipefail
cd "$(dirname "$0")/.."
: "${EVENTFORGE_GAME_DIR:?set EVENTFORGE_GAME_DIR to the game install directory (the folder containing BepInEx/)}"
DOTNET="${DOTNET:-dotnet}"
VERSION="${1:-$(python -c "import json;print(json.load(open('librehaptics-mod.json'))['version'])")}"
CSProj="$(ls src/*.csproj | head -1)"
ASSEMBLY="$(basename "$CSProj" .csproj)"
ASSET="${ASSEMBLY}-${VERSION}.zip"
mkdir -p dist build
STAGE="build/stage"
rm -rf build; mkdir -p "$STAGE/pkg"
trap 'rm -rf build' EXIT
for VARIANT in ${VARIANTS:-LhNative}; do
  "$DOTNET" build "$CSProj" -c Release -p:GameDir="$EVENTFORGE_GAME_DIR" -p:Variant="$VARIANT" -v:minimal
done
cp "src/dist/LhNative/${ASSEMBLY}.dll" "$STAGE/pkg/"
python - "$STAGE/pkg" "dist/$ASSET" <<'PY'
import os, sys, zipfile
src, dst = sys.argv[1], sys.argv[2]
if os.path.exists(dst): os.remove(dst)
with zipfile.ZipFile(dst, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
    for name in sorted(os.listdir(src)):
        info = zipfile.ZipInfo(name, date_time=(1980, 1, 1, 0, 0, 0))
        info.compress_type = zipfile.ZIP_DEFLATED
        info.external_attr = 0o644 << 16
        zf.writestr(info, open(os.path.join(src, name), "rb").read())
print("zipped", dst)
PY
( cd dist && sha256sum "$ASSET" > "$ASSET.sha256" )
python - "$VERSION" "$ASSET" "dist/$ASSET.sha256" <<'PY'
import json, sys, re, pathlib
version, asset, sidecar = sys.argv[1], sys.argv[2], sys.argv[3]
sha = open(sidecar, encoding="utf-8").read().split()[0]
p = pathlib.Path("librehaptics-mod.json")
cat = json.loads(p.read_text(encoding="utf-8"))
cat["version"] = version
for t in cat["targets"].values():
    for st in (t.get("install") or {}).get("steps", []):
        st["version"] = version
        if st["kind"] == "mod_zip":
            st["fileName"] = asset
        st["downloadUrl"] = re.sub(r"/download/v[^/]+/[^/]+$", f"/download/v{version}/{st['fileName']}", st.get("downloadUrl", ""))
        st["sha256"] = sha
p.write_text(json.dumps(cat, indent=2) + "\n", encoding="utf-8")
print(f"entry updated: {p} version={version} sha256={sha[:16]}...")
PY
echo "asset : dist/$ASSET ($(stat -c %s "dist/$ASSET") bytes)"
echo "sha256: $(cut -d' ' -f1 "dist/$ASSET.sha256")"
