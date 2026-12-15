#!/usr/bin/env bash
# Sign an existing candidate locally. No build, key generation, or publication.
set +x
set -euo pipefail
: "${APKSIGNER:?Set Android SDK apksigner}"
: "${ZIPALIGN:?Set Android SDK zipalign}"
: "${APKANALYZER:?Set Android SDK apkanalyzer}"
: "${TRAMIO_RELEASE_KEYSTORE:?Set path to your existing local release keystore}"
: "${TRAMIO_RELEASE_ALIAS:?Set your release key alias}"
: "${TRAMIO_KS_PASSWORD:?Supply keystore password locally via environment}"
: "${TRAMIO_KEY_PASSWORD:?Supply key password locally via environment}"
: "${TRAMIO_RELEASE_CERT_SHA256:?Set independently verified release certificate SHA-256}"
[[ "$TRAMIO_RELEASE_CERT_SHA256" =~ ^[0-9a-fA-F]{64}$ ]] || { echo 'Invalid certificate SHA-256 pin' >&2; exit 1; }
root=$(cd "$(dirname "$0")/.." && pwd)
candidate=$(python3 -c 'import sys; from pathlib import Path; print(Path(sys.argv[1]).resolve())' "${1:-$root/Builds/TramIO-arm64.apk}")
keystore=$(python3 -c 'import sys; from pathlib import Path; print(Path(sys.argv[1]).resolve())' "$TRAMIO_RELEASE_KEYSTORE")
cd "$(dirname "$0")/.."
test -f "$candidate" && test -s "$candidate" && test -f "$keystore"
mkdir -p Builds/Release
final="$PWD/Builds/Release/TramIO-arm64.apk"
test ! -d "$final"
if [[ -e "$final" && "$candidate" -ef "$final" ]]; then echo 'Input must not be the signed output' >&2; exit 1; fi
# Candidate was already aligned by the build pipeline. Verify before and after signing.
bash Tools/check_release.sh "$candidate"
stage=$(mktemp -d "$PWD/Builds/Release/.sign.XXXXXXXX")
trap 'rm -rf -- "$stage"' EXIT
signed="$stage/TramIO-arm64.apk"
"$APKSIGNER" sign --ks "$keystore" --ks-key-alias "$TRAMIO_RELEASE_ALIAS" --ks-pass env:TRAMIO_KS_PASSWORD --key-pass env:TRAMIO_KEY_PASSWORD --v4-signing-enabled false --out "$signed" "$candidate"
test -f "$signed" && test -s "$signed"
bash Tools/check_release.sh "$signed"
python3 Tools/check_release_signer.py "$signed"
mv -f -- "$signed" "$final"
echo 'Signed candidate promoted. Device acceptance is still required.'
