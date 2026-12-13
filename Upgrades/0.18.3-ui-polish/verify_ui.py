#!/usr/bin/env python3
"""Independent presentation checks and patch preflight fixture; not C# execution."""
from pathlib import Path
import subprocess,sys,tempfile,unittest
HERE=Path(__file__).resolve().parent
FIXTURE={
 'Assets/TramIO/Runtime/TramGame.CanvasHud.cs': '''if(!hudFont)hudFont=ChooseHudFont();
t.fontSize=size;t.color=color;
b.navigation=nav;b.onClick.AddListener(()=>click());
label.rectTransform.offsetMin=label.rectTransform.offsetMax=Vector2.zero;''',
 'Assets/TramIO/Runtime/TramGame.CanvasGarage.cs': '''garageFade.alpha=GarageMotion.Opacity(garageMenuAge);
previewPivot.localScale=Vector3.one*GarageMotion.Scale(garagePreviewAge);previewPivot.Rotate(Vector3.up,22f*dt,Space.World);''',
 'Assets/TramIO/Runtime/TramGame.CanvasPanels.cs': '''diagnosticsButton=PanelButton("Diagnostics",r,DiagnosticsLabel(),ToggleDiagnostics,26,650,378,44).GetComponentInChildren<UiText>();
HudSet(diagnosticsButton,DiagnosticsLabel());''',
 'Assets/TramIO/Runtime/TramGame.Typography.cs': 'bool snap=!wasActive||hudMeterBoard!=board;',
 'Assets/TramIO/Editor/Setup.cs': 'PlayerSettings.bundleVersion="0.18.3";'
}
class Presentation(unittest.TestCase):
 def test_patch_fixture(self):
  with tempfile.TemporaryDirectory() as d:
   root=Path(d)
   for name,value in FIXTURE.items():
    p=root/name;p.parent.mkdir(parents=True,exist_ok=True);p.write_text(value)
   for directory in ['Assets/TramIO/Core','Assets/TramIO/Tests/Editor']:(root/directory).mkdir(parents=True,exist_ok=True)
   cmd=[sys.executable,str(HERE/'apply.py'),str(root)]
   subprocess.run(cmd,check=True,capture_output=True)
   self.assertIn('ChooseHudFont()', (root/'Assets/TramIO/Runtime/TramGame.CanvasHud.cs').read_text())
   self.assertIn('UiMotionReduced', (root/'Assets/TramIO/Runtime/TramGame.CanvasGarage.cs').read_text())
   self.assertIn('ToggleUiMotion', (root/'Assets/TramIO/Runtime/TramGame.CanvasPanels.cs').read_text())
   self.assertIn('bool snap=UiMotionReduced||', (root/'Assets/TramIO/Runtime/TramGame.Typography.cs').read_text())
   before={p:p.read_bytes() for p in root.rglob('*') if p.is_file()}
   self.assertNotEqual(subprocess.run(cmd,capture_output=True).returncode,0)
   self.assertEqual(before,{p:p.read_bytes() for p in root.rglob('*') if p.is_file()})
 def test_motion_reference(self):
  def ease(x):x=max(0,min(1,x));return x*x*(3-2*x)
  for reduced in (True,False):
   last=0
   for i in range(1001):
    age=i/1000;opacity=1 if reduced else ease(age/.18);scale=1 if reduced else .82+.18*ease(age/.32)
    self.assertTrue(last<=opacity<=1);self.assertTrue(.82<=scale<=1);last=opacity
    if reduced:self.assertEqual((opacity,scale,0),(1,1,0))
   self.assertEqual(last,1)
 def test_settings_layout(self):
  for h in [780,800,900,1200]:
   self.assertLessEqual(26+186,218);self.assertLessEqual(218+186,430-26);self.assertLessEqual(650+44,704);self.assertLessEqual(704+48,h)
 def test_policy_contract(self):
  s=(HERE/'UiPresentation.cs').read_text();self.assertIn('size>=22',s);self.assertIn('reduced?0f:.08f',s)
  s=(HERE/'TramGame.UiMotion.cs').read_text();self.assertIn('tram.reduceMotion',s);self.assertIn('GetComponentsInChildren<Button>(true)',s)
if __name__=='__main__':unittest.main()
