#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
printf 'fixture, not an APK' > "$tmp/test.apk"
cat > "$tmp/apkanalyzer" <<'MOCK'
#!/usr/bin/env bash
case "$2" in
 min-sdk) printf '%s\n' "${TEST_MIN_SDK:-30}";;
 application-id) printf '%s\n' "${TEST_APP_ID:-local.tramio.game}";;
 version-name) printf '%s\n' "${TEST_VERSION:-0.18.6}";;
 version-code) printf '%s\n' "${TEST_CODE:-18006}";;
 debuggable) printf '%s\n' "${TEST_DEBUG:-false}";;
 permissions) printf '%s\n' "${TEST_PERMISSIONS-android.permission.VIBRATE}";;
 *) exit 2;;
esac
MOCK
chmod +x "$tmp/apkanalyzer"
export APKANALYZER="$tmp/apkanalyzer"
check(){ bash Tools/check_apk.sh "$tmp/test.apk" >/dev/null 2>&1; }
reject(){ if env "$@" bash Tools/check_apk.sh "$tmp/test.apk" >/dev/null 2>&1; then echo "FAIL: accepted $*" >&2; exit 1; fi; }
check
TEST_PERMISSIONS='' check
TEST_PERMISSIONS=$'android.permission.VIBRATE\nandroid.permission.WAKE_LOCK\nlocal.tramio.game.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION' check
for sdk in 26 29 31 invalid; do reject "TEST_MIN_SDK=$sdk"; done
reject TEST_APP_ID=local.other.game
reject TEST_VERSION=0.18.5
reject TEST_CODE=18005
reject TEST_DEBUG=true
reject TEST_DEBUG=unknown
for permission in android.permission.INTERNET android.permission.ACCESS_NETWORK_STATE android.permission.READ_EXTERNAL_STORAGE android.permission.WRITE_EXTERNAL_STORAGE android.permission.MANAGE_EXTERNAL_STORAGE android.permission.READ_MEDIA_IMAGES android.permission.CAMERA android.permission.POST_NOTIFICATIONS com.google.android.gms.permission.AD_ID com.example.UNKNOWN; do
 reject "TEST_PERMISSIONS=$permission"
done
echo 'PASS: correct identity, version, non-debuggable manifest and minimal permissions; 19 invalid cases rejected (mock analyzer).'
