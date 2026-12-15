"""Static lifecycle contracts and PlayMode runner regression tests; not Unity execution."""
import os,shutil,subprocess,sys,tempfile,unittest
from pathlib import Path
root=Path(sys.argv.pop(1)).resolve()
runtime=root/'Assets/TramIO/Runtime'
editor=root/'Assets/TramIO/Editor'
class UnityLifecycleTests(unittest.TestCase):
 def test_camera_ownership(self):
  ui=(runtime/'TramGame.UI.cs').read_text()
  self.assertIn('cameraLease=new SceneCameraLease(Camera.main)',ui)
  self.assertIn('cameraLease?.Dispose()',ui)
  self.assertIn('hudMeterBoard=null;',ui)
  self.assertIn('cameraLease.EnsureAudioListener()', (runtime/'TramGame.Feedback.cs').read_text())
  lease=(runtime/'SceneCameraLease.cs').read_text()
  self.assertIn('if(ownsCamera&&View)',lease)
  self.assertIn('else if(ownedListener)',lease)
 def test_urp_initialization(self):
  s=(editor/'RenderPipelineSetup.cs').read_text()
  self.assertIn('ResourceReloader.ReloadAllNullIn(data,UniversalRenderPipelineAsset.packagePath)',s)
  self.assertIn('EditorUtility.SetDirty(data)',s)
  s=(editor/'Setup.cs').read_text()
  self.assertIn('if(!EditorSceneManager.SaveScene(scene,ScenePath))',s)
  self.assertIn('if(!shader)throw new BuildFailedException',s)
 def test_playmode_runner_rejects_stale_or_failed_result(self):
  for mode in ('stale','failed','empty','valid'):
   with self.subTest(mode=mode),tempfile.TemporaryDirectory() as d:
    p=Path(d);(p/'Tools').mkdir();(p/'Logs').mkdir()
    shutil.copyfile(root/'Tools/test_playmode.sh',p/'Tools/test_playmode.sh')
    (p/'Logs/playmode.xml').write_text('<test-run result="Passed" failed="0" total="1" passed="1"/>')
    mock=p/'unity';mock.write_text('''#!/bin/bash
set -eu
while [[ "$1" != -testResults ]]; do shift; done
case "$MODE" in
 stale) ;;
 failed) printf '<test-run result="Failed" failed="1" total="1" passed="0"/>' > "$2";;
 empty) printf '<test-run result="Passed" failed="0" total="0" passed="0"/>' > "$2";;
 valid) printf '<test-run result="Passed" failed="0" total="2" passed="2"/>' > "$2";;
esac
''');mock.chmod(0o755)
    result=subprocess.run(['bash','Tools/test_playmode.sh'],cwd=p,env=dict(os.environ,UNITY_EDITOR=str(mock),MODE=mode),capture_output=True,text=True)
    self.assertEqual(result.returncode==0,mode=='valid',result.stdout+result.stderr)
if __name__=='__main__':unittest.main()
