#!/usr/bin/env bash
# Baut SQLLab-Windows.zip (portabel, für das Auto-Update) und SQLLab-Setup.exe samt .sha256.
# Aufruf aus dem Projektordner:  installer/release-bauen.sh <Ausgabeordner>
# Benötigt: .NET 10 SDK (App wird self-contained gebaut, Nutzer brauchen keine Runtime), NSIS (makensis), python3.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$(mkdir -p "${1:-$ROOT/release}" && cd "${1:-$ROOT/release}" && pwd)"
VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$ROOT/src/SQLLab/SQLLab.csproj")"
PUB="$OUT/publish"; rm -rf "$PUB"
dotnet publish "$ROOT/src/SQLLab/SQLLab.csproj" -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:EnableWindowsTargeting=true -o "$PUB"
rm -f "$PUB"/*.pdb
cp "$ROOT/installer/LIESMICH-App.txt" "$PUB/LIESMICH.txt"
cp "$ROOT/LICENSE" "$ROOT/THIRD-PARTY-NOTICES.txt" "$PUB/"
if python3 -c "import sys" >/dev/null 2>&1; then PY=python3
elif python -c "import sys" >/dev/null 2>&1; then PY=python
else echo "python3 fehlt" >&2; exit 1; fi
"$PY" - "$PUB" "$OUT" <<'PY'
import sys, zipfile, os
pub, out = sys.argv[1], sys.argv[2]
with zipfile.ZipFile(os.path.join(out, 'SQLLab-Windows.zip'), 'w', zipfile.ZIP_DEFLATED, compresslevel=9) as z:
    for f in ['SQLLab.exe', 'LIESMICH.txt', 'LICENSE', 'THIRD-PARTY-NOTICES.txt']:
        z.write(os.path.join(pub, f), 'SQLLab/' + f)
lic = open(os.path.join(pub, 'LICENSE'), encoding='utf-8').read().replace('\r\n', '\n').replace('\n', '\r\n')
open(os.path.join(pub, 'LICENSE-crlf.txt'), 'w', encoding='utf-8', newline='').write(lic)
PY
cp "$ROOT/src/SQLLab/Ressourcen/app.ico" "$PUB/"
makensis -WX -V2 -DVERSION="$VERSION" -DSRC="$PUB" -DOUT="$OUT/SQLLab-Setup.exe" "$ROOT/installer/SQLLab.nsi"
cd "$OUT"
for f in SQLLab-Windows.zip SQLLab-Setup.exe; do sha256sum "$f" > "$f.sha256"; done
cat ./*.sha256
