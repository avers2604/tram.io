#!/usr/bin/env python3
"""Import and test with an already licensed Unity editor on Windows/Linux/macOS; no APK."""
import argparse,json,os,subprocess,sys,tempfile
import xml.etree.ElementTree as ET
from pathlib import Path
EDITOR='6000.0.87f1'
def passed_count(path):
 try:r=ET.parse(path).getroot()
 except ET.ParseError as e:raise ValueError('Invalid Unity test XML') from e
 total=int(r.get('total','0'));passed=int(r.get('passed','0'))
 if r.tag!='test-run' or r.get('result')!='Passed' or int(r.get('failed','-1'))!=0 or total<=0 or passed!=total:
  raise ValueError('Unity tests did not all pass: '+str(r.attrib))
 return passed
def preflight(root,unity):
 root=Path(root).resolve();unity=Path(unity).resolve()
 if not unity.is_file():raise FileNotFoundError('Unity executable not found: '+str(unity))
 logs=root/'Logs';logs.mkdir(exist_ok=True)
 run=Path(tempfile.mkdtemp(prefix='rc-preflight.',dir=logs))
 print('Fresh preflight logs:',run,flush=True)
 def execute(args,env=None):
  subprocess.run([str(x) for x in args],cwd=root,env=env,check=True,timeout=1800)
 audit=[sys.executable,root/'Tools/audit_dependencies.py',root]
 execute(audit)
 marker=run/'import.complete'
 base=[unity,'-batchmode','-projectPath',root]
 execute(base+['-nographics','-quit','-executeMethod','TramIO.Editor.MigrationCheck.Prepare','-logFile',run/'import.log'],env=dict(os.environ,TRAMIO_MIGRATION_MARKER=str(marker)))
 if not marker.is_file() or marker.read_text().strip()!=EDITOR:raise RuntimeError('No fresh import completion marker for '+EDITOR)
 execute(audit+['--strict'])
 counts={}
 for mode in ('EditMode','PlayMode'):
  path=run/(mode.lower()+'.xml')
  args=base+(['-nographics'] if mode=='EditMode' else [])
  execute(args+['-runTests','-testPlatform',mode,'-testResults',path,'-logFile',run/(mode.lower()+'.log')])
  counts[mode]=passed_count(path)
 execute(audit+['--strict'])
 execute([sys.executable,root/'Tools/check_notices.py',root])
 report={'editor':EDITOR,'editmode_passed':counts['EditMode'],'playmode_passed':counts['PlayMode'],'apk_built':False,'android_tested':False}
 (run/'preflight.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
 return report
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--unity',default=os.environ.get('UNITY_EDITOR'));p.add_argument('--project',type=Path,default=Path(__file__).resolve().parents[1]);a=p.parse_args()
 if not a.unity:p.error('Supply --unity or UNITY_EDITOR (installed, activated Unity executable)')
 try:report=preflight(a.project,a.unity)
 except (OSError,ValueError,RuntimeError,subprocess.SubprocessError) as e:
  print('RC preflight failed:',e,file=sys.stderr);return 1
 print(json.dumps(report,indent=2));return 0
if __name__=='__main__':raise SystemExit(main())
