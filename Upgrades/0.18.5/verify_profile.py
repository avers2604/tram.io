"""Independent ring reference and integration fixture (not Unity execution)."""
from pathlib import Path
import collections, json, random, subprocess, sys, tempfile, unittest
HERE=Path(__file__).resolve().parent
FIXTURE={
 'Assets/TramIO/Runtime/TramGame.Diagnostics.cs': '''void ResetDiagnostics(){diagnostics.Reset();
 diagnosticsEnabled=!diagnosticsEnabled;PlayerPrefs.SetInt("tram.diagnostics",diagnosticsEnabled?1:0);
 void TickDiagnostics(){LoadDiagnostics();if(!diagnosticsEnabled)return;int budget=Application.targetFrameRate;
 if(!diagnostics.Sample(Time.unscaledDeltaTime,out var report))return;
 lastCollections=gc;diagnosticReport=$"{report.Fps:F1}/{budget} FPS · {report.MeanMs:F1} мс · пик {report.MaxMs:F1}\\nUnity {DiagnosticMemory(Profiler.GetTotalAllocatedMemoryLong())} · C# {DiagnosticMemory(GC.GetTotalMemory(false))}\\nGC0 {delta} · кадры >33 мс: {report.SlowFrames} · тепло: {ThermalLabel(thermalStatus)}";}
 HudPlace(diagnosticsText.rectTransform,8,2,374,60);
 HudPlace(diagnosticsPanel,(w-390)*.5f,h-HudLayout.BottomReserved-68,390,64);''',
 'Assets/TramIO/Runtime/TramGame.CanvasPanels.cs': 'PanelButton("Replay",r,"Повтор последнего матча",OpenReplay,26,553,378,37);',
 'Assets/TramIO/Editor/Setup.cs': 'PlayerSettings.bundleVersion="0.18.4";'
}
class ProfileTests(unittest.TestCase):
 def test_patch_fixture(self):
  with tempfile.TemporaryDirectory() as d:
   root=Path(d)
   for name,value in FIXTURE.items():
    p=root/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_text(value)
   for sub in ['Assets/TramIO/Core','Assets/TramIO/Tests/Editor','Packages','Tools']:(root/sub).mkdir(parents=True,exist_ok=True)
   cmd=[sys.executable,str(HERE/'apply.py'),str(root)];subprocess.run(cmd,check=True,capture_output=True)
   s=(root/'Assets/TramIO/Runtime/TramGame.Diagnostics.cs').read_text();self.assertIn('CaptureProfileTiming()',s);self.assertIn('StoreProfileSample(',s);self.assertIn('ResetProfileTiming()',s)
   self.assertIn('CopyProfileReport', (root/'Assets/TramIO/Runtime/TramGame.CanvasPanels.cs').read_text())
   before={p:p.read_bytes() for p in root.rglob('*') if p.is_file()};self.assertNotEqual(subprocess.run(cmd,capture_output=True).returncode,0);self.assertEqual(before,{p:p.read_bytes() for p in root.rglob('*') if p.is_file()})
   manifest=root/'Packages/manifest.json';manifest.write_text('{"dependencies":{"com.unity.ugui":"2.0.0"}}');original=manifest.read_bytes()
   pilot=[sys.executable,str(HERE/'install_profiler_pilot.py'),str(root),'--pilot-copy'];subprocess.run(pilot,check=True,capture_output=True)
   self.assertEqual((root/'Packages/manifest.before-profiler-pilot.json').read_bytes(),original);self.assertEqual(len(json.loads(manifest.read_text())['dependencies']),5);self.assertNotEqual(subprocess.run(pilot,capture_output=True).returncode,0)
 def test_ring_reference(self):
  rng=random.Random(185)
  for n in [1,2,7,300]:
   slots=[None]*n;start=count=0;q=collections.deque(maxlen=n)
   for i in range(5000):
    if i%701==0:slots=[None]*n;start=count=0;q.clear()
    v=(i,rng.randrange(100));slots[(start+count)%n]=v
    if count==n:start=(start+1)%n
    else:count+=1
    q.append(v);self.assertEqual([slots[(start+j)%n] for j in range(count)],list(q))
 def test_timing_validity(self):
  import math
  valid=lambda v: math.isfinite(v) and v>0
  for v in [0,-1,float('nan'),float('inf'),-float('inf')]:self.assertFalse(valid(v))
  self.assertTrue(valid(.001));self.assertTrue(valid(16.7))
  timestamps=[0,5,5,6,4,9,9,10];last=0;accepted=[]
  for t in timestamps:
   if t>last:accepted.append(t);last=t
  self.assertEqual(accepted,[5,6,9,10])
 def test_contract(self):
  c=(HERE/'ProfileHistory.cs').read_text();r=(HERE/'TramGame.Profile.cs').read_text()
  for token in ['Capacity=300','CultureInfo.InvariantCulture','double.IsNaN','double.IsInfinity','n/a']:self.assertIn(token,c)
  for token in ['FrameTimingManager.IsFeatureEnabled','CaptureFrameTimings','GetLatestTimings','frameStartTimestamp','GUIUtility.systemCopyBuffer','session.IsRunning']:self.assertIn(token,r)
if __name__=='__main__':unittest.main()
