#!/usr/bin/env python3
"""Run the restored project's complete source-only verification inventory."""
import argparse,json,subprocess,sys
from pathlib import Path
# Explicit arguments preserve the individual historical scripts' interfaces.
NO_ROOT=('verify_android.py','verify_device.py','verify_rc_preflight.py','verify_signing.py','verify_arenas.py','verify_atlas_view.py','verify_contours.py','verify_counts.py','verify_custom_arenas.py','verify_generated.py','verify_gestures.py','verify_replay_model.py','verify_respawn.py','verify_simultaneous.py','verify_wheel_motion.py','test_check_apk.sh','test_source_checks.py')
WITH_ROOT=('audit_project.py','verify_appearance.py','verify_bots.py','verify_camera.py','verify_countries.py','verify_dependencies.py','verify_diagnostics.py','verify_editor.py','verify_unity_lifecycle.py','verify_energy.py','verify_extra.py','verify_extras.py','verify_garage.py','verify_geometry.py','verify_input.py','verify_jobs.py','verify_layout.py','verify_memory.py','verify_notices.py','verify_motion.py','verify_panels.py','verify_quality.py','verify_relief.py','verify_replay3d.py','verify_timeline.py','verify_topdown.py','verify_typography.py','test_release_gate.py')
PLAN=tuple(sorted([(x,False) for x in NO_ROOT]+[(x,True) for x in WITH_ROOT]))
def verify(root,plan=PLAN,timeout=120):
 root=Path(root).resolve();tools=root/'Tools';checks=[];known={name for name,_ in plan};unlisted=sorted(p.name for p in tools.glob('verify_*.py') if p.name not in known)
 for name,with_root in plan:
  path=tools/name;item={'name':name,'status':'missing','exit_code':None,'output':''}
  if path.is_file():
   cmd=['bash' if path.suffix=='.sh' else sys.executable,str(path)]+([str(root)] if with_root else [])
   try:
    p=subprocess.run(cmd,cwd=root,capture_output=True,text=True,timeout=timeout);item.update(status='passed' if p.returncode==0 else 'failed',exit_code=p.returncode,output=p.stdout+p.stderr)
   except subprocess.TimeoutExpired as e:item.update(status='timeout',output=str(e))
   except OSError as e:item.update(status='failed',output=str(e))
  checks.append(item);print(name+': '+item['status'],file=sys.stderr,flush=True)
 passed=sum(c['status']=='passed' for c in checks);failed=len(checks)-passed
 return {'passed':passed,'failed':failed,'unlisted':unlisted,'checks':checks,'unity_compiled':False,'android_tested':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('project',type=Path);p.add_argument('--report',type=Path);p.add_argument('--timeout',type=int,default=120);a=p.parse_args()
 if a.timeout<1:p.error('timeout must be positive')
 report=verify(a.project,timeout=a.timeout);out=json.dumps(report,indent=2,ensure_ascii=False)+'\n'
 if a.report:a.report.write_text(out)
 else:print(out,end='')
 print('Passed:',report['passed'],'Failed:',report['failed'],'Unlisted:',len(report['unlisted']),file=sys.stderr)
 return int(bool(report['failed'] or report['unlisted']))
if __name__=='__main__':raise SystemExit(main())
