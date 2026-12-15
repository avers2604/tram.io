#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT
printf 'fake apk' > "$tmp/test.apk"
cat > "$tmp/apkanalyzer" <<'MOCK'
#!/usr/bin/env bash
case "$2" in
 min-sdk) printf '%s\n' "${TEST_MIN_SDK:-30}";;
 permissions) printf '%s\n' "${TEST_PERMISSIONS:-android.permission.VIBRATE}";;
 *) exit 2;;
esac
MOCK
chmod +x "$tmp/apkanalyzer"
export APKANALYZER="$tmp/apkanalyzer"
TEST_MIN_SDK=30 bash Tools/check_apk.sh "$tmp/test.apk" >/dev/null
for sdk in 26 29 31 invalid; do
 if TEST_MIN_SDK="$sdk" bash Tools/check_apk.sh "$tmp/test.apk" >/dev/null 2>&1; then echo "FAIL: accepted min SDK $sdk"; exit 1; fi
done
if TEST_PERMISSIONS=android.permission.INTERNET bash Tools/check_apk.sh "$tmp/test.apk" >/dev/null 2>&1; then echo 'FAIL: accepted INTERNET'; exit 1; fi
echo 'PASS: API 30 accepted; API 26/29/31/invalid and INTERNET rejected (mock analyzer).'
