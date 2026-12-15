#!/usr/bin/env bash
set -euo pipefail
: "${APKANALYZER:?Set APKANALYZER to Android SDK apkanalyzer executable}"
root=$(cd "$(dirname "$0")/.." && pwd)
apk="${1:-Builds/TramIO-arm64.apk}"
test -s "$apk"
identity=$(python3 - "$root/Assets/TramIO/Editor/Setup.cs" <<'PY'
import re,sys
from pathlib import Path
versions=re.findall(r'\bPlayerSettings\.bundleVersion\s*=\s*"([0-9]+\.[0-9]+\.[0-9]+)"',Path(sys.argv[1]).read_text())
if len(versions)!=1:raise SystemExit('Expected exactly one app version in Setup.cs')
major,minor,patch=map(int,versions[0].split('.'))
code=major*1000000+minor*1000+patch
if minor>999 or patch>999 or not 1<=code<=2100000000:raise SystemExit('Invalid Android version code')
print(versions[0],code)
PY
)
read -r expected_version expected_code <<< "$identity"
expect(){
  local field="$1" expected="$2" actual
  actual=$("$APKANALYZER" manifest "$field" "$apk")
  if [[ "$actual" != "$expected" ]]; then
    printf 'Unexpected manifest %s: expected %s, got %s\n' "$field" "$expected" "$actual" >&2
    exit 1
  fi
  printf '%s: %s\n' "$field" "$actual"
}
expect min-sdk 30
expect application-id local.tramio.game
expect version-name "$expected_version"
expect version-code "$expected_code"
expect debuggable false
permissions=$("$APKANALYZER" manifest permissions "$apk")
while IFS= read -r permission; do
  case "$permission" in
    ''|android.permission.VIBRATE|android.permission.WAKE_LOCK|local.tramio.game.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION) ;;
    *) printf 'Unapproved manifest permission: %s\n' "$permission" >&2; exit 1;;
  esac
done <<< "$permissions"
printf 'Approved permissions:\n%s\n' "$permissions"
