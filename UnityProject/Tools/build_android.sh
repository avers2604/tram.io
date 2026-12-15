#!/usr/bin/env bash
set -euo pipefail
: "${UNITY_EDITOR:?Set UNITY_EDITOR to the Unity 6 editor executable}"
: "${ZIPALIGN:?Set ZIPALIGN}"
: "${APKSIGNER:?Set APKSIGNER}"
: "${APKANALYZER:?Set APKANALYZER}"
cd "$(dirname "$0")/.."
python3 Tools/audit_dependencies.py "$PWD" --strict
mkdir -p Logs Builds
stage_dir=$(mktemp -d "$PWD/Builds/.release.XXXXXXXX")
trap 'rm -rf -- "$stage_dir"' EXIT
staged="$stage_dir/TramIO-arm64.apk"
TRAMIO_STAGED_APK="$staged" "$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget Android -executeMethod TramIO.Editor.AndroidBuild.Build -logFile "$PWD/Logs/android-build.log"
test -f "$staged" && test -s "$staged" || exit 1
bash Tools/check_release.sh "$staged"
test ! -d Builds/TramIO-arm64.apk
mv -f -- "$staged" Builds/TramIO-arm64.apk
echo "Statically checked candidate promoted to Builds/TramIO-arm64.apk; signing and device acceptance still required."
