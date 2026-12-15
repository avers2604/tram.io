#!/usr/bin/env bash
set -euo pipefail
: "${APKANALYZER:?Set APKANALYZER to Android SDK apkanalyzer executable}"
apk="${1:-Builds/TramIO-arm64.apk}"
test -s "$apk"
min_sdk=$("$APKANALYZER" manifest min-sdk "$apk")
if [[ "$min_sdk" != 30 ]]; then
  echo "Expected minimum SDK 30 (Android 11), got: $min_sdk" >&2; exit 1
fi
printf 'Minimum SDK: %s\n' "$min_sdk"
permissions=$("$APKANALYZER" manifest permissions "$apk")
printf '%s\n' "$permissions"
if grep -Eq 'android.permission.(INTERNET|ACCESS_NETWORK_STATE|READ_EXTERNAL_STORAGE|WRITE_EXTERNAL_STORAGE|MANAGE_EXTERNAL_STORAGE)|com.google.android.gms.permission.AD_ID' <<< "$permissions"; then
  echo 'Unexpected network, storage or advertising permission' >&2; exit 1
fi
