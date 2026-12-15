#!/usr/bin/env bash
set -euo pipefail
: "${ZIPALIGN:?Set ZIPALIGN to SDK Build-Tools 35.0.0+ zipalign}"
: "${APKSIGNER:?Set APKSIGNER to Android SDK apksigner}"
: "${APKANALYZER:?Set APKANALYZER to Android SDK apkanalyzer}"
cd "$(dirname "$0")/.."
apk="${1:-Builds/TramIO-arm64.apk}"
bash Tools/check_apk.sh "$apk"
target=$("$APKANALYZER" manifest target-sdk "$apk")
if [[ ! "$target" =~ ^[0-9]+$ ]] || (( target < 35 )); then
  echo "Expected target SDK >=35, got: $target" >&2; exit 1
fi
python3 Tools/check_native.py "$apk"
python3 Tools/check_notices.py "$PWD" --apk "$apk"
"$ZIPALIGN" -c -P 16 -v 4 "$apk"
"$APKSIGNER" verify --verbose --print-certs "$apk"
echo 'Static candidate checks passed. Approved signer and device tests are still required.'
