#!/usr/bin/env bash
# Import and check the project in an already installed, licensed editor. Never builds an APK.
set -euo pipefail
: "${UNITY_EDITOR:?Set UNITY_EDITOR to the licensed Unity 6000.0.87f1 executable}"
cd "$(dirname "$0")/.."
python3 Tools/audit_dependencies.py "$PWD"
mkdir -p Logs
run=$(mktemp -d "$PWD/Logs/migration.XXXXXXXX")
echo "Migration log: $run/import.log"
TRAMIO_MIGRATION_MARKER="$run/complete" "$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$PWD" -executeMethod TramIO.Editor.MigrationCheck.Prepare -logFile "$run/import.log"
if [[ ! -f "$run/complete" ]] || [[ "$(cat "$run/complete")" != '6000.0.87f1' ]]; then
 echo 'Unity import did not produce the expected completion marker.' >&2; exit 1
fi
python3 Tools/audit_dependencies.py "$PWD" --strict
bash Tools/test_editmode.sh
echo 'Unity migration checks passed. Review and commit the actual lock and generated project assets; no APK built.'
