#!/usr/bin/env bash
set -euo pipefail
: "${UNITY_EDITOR:?Set UNITY_EDITOR to the Unity 6 editor executable}"
cd "$(dirname "$0")/.."
mkdir -p Logs
rm -f -- Logs/editmode.xml
# Unity Test Framework exits after the test run; do not supply -quit.
"$UNITY_EDITOR" -batchmode -nographics -projectPath "$PWD" -runTests -testPlatform EditMode -testResults "$PWD/Logs/editmode.xml" -logFile "$PWD/Logs/editmode.log"
python3 - "$PWD/Logs/editmode.xml" <<'PY'
import sys, xml.etree.ElementTree as ET
r=ET.parse(sys.argv[1]).getroot()
if r.attrib.get('result')!='Passed' or int(r.attrib.get('failed','-1'))!=0 or int(r.attrib.get('total','0'))<=0 or int(r.attrib.get('passed','0'))<=0:
 raise SystemExit('EditMode unsuccessful: '+str(r.attrib))
print(r.attrib)
PY
