"""Regression checks for the release signer policy, using mock SDK tools."""
import os,subprocess,tempfile,unittest
from pathlib import Path
from verify_release_signer import certificate_matches
PIN='a'*64
OTHER='b'*64
class SigningTests(unittest.TestCase):
 def test_single_expected_signer(self):
  self.assertTrue(certificate_matches('Signer #1 certificate SHA-256 digest: '+PIN+'\n',PIN.upper()))
 def test_wrong_missing_or_multiple_signers(self):
  for output in ('', 'Signer #1 certificate SHA-256 digest: '+OTHER,
                 'Signer #1 certificate SHA-256 digest: '+PIN+'\nSigner #2 certificate SHA-256 digest: '+OTHER,
                 'Signer #1 certificate SHA-256 digest: '+PIN+'\nSigner #1 certificate SHA-256 digest: '+PIN):
   self.assertFalse(certificate_matches(output,PIN))
 def test_invalid_expected_digest(self):
  for pin in ('','a'*63,'g'*64,'aa:bb'):
   self.assertFalse(certificate_matches('Signer #1 certificate SHA-256 digest: '+PIN,pin))
 def test_staged_signing_and_preservation(self):
  import shutil
  source=Path(__file__).resolve().parent
  for mode in ('good','wrong','failed','empty','missing-pin'):
   with self.subTest(mode=mode), tempfile.TemporaryDirectory() as d:
    p=Path(d);(p/'Tools').mkdir();(p/'Builds/Release').mkdir(parents=True)
    for name in ('sign_release.sh','verify_release_signer.py'):
     shutil.copyfile(source/name,p/'Tools'/name)
    (p/'Tools/check_release.sh').write_text('#!/bin/bash\nset -eu\ntest -s "$1"\n')
    candidate=p/'Builds/TramIO-arm64.apk';candidate.write_text('candidate fixture')
    previous=p/'Builds/Release/TramIO-arm64.apk';previous.write_text('previous fixture')
    key=p/'key.fixture';key.write_text('not a real key')
    signer=p/'signer';signer.write_text('''#!/bin/bash
set -eu
if [[ "$1" == verify ]]; then
 if [[ "$MODE" == wrong ]]; then printf 'Signer #1 certificate SHA-256 digest: %s\\n' "$OTHER"; else printf 'Signer #1 certificate SHA-256 digest: %s\\n' "$PIN"; fi
 exit 0
fi
[[ "$1" == sign && "$MODE" != failed ]]
while [[ "$1" != --out ]]; do shift; done
if [[ "$MODE" == empty ]]; then touch "$2"; else printf 'signed fixture' > "$2"; fi
''');signer.chmod(0o755)
    env=dict(os.environ,APKSIGNER=str(signer),ZIPALIGN='mock',APKANALYZER='mock',TRAMIO_RELEASE_KEYSTORE=str(key),TRAMIO_RELEASE_ALIAS='fixture',TRAMIO_KS_PASSWORD='fixture',TRAMIO_KEY_PASSWORD='fixture',TRAMIO_RELEASE_CERT_SHA256='' if mode=='missing-pin' else PIN,PIN=PIN,OTHER=OTHER,MODE=mode)
    r=subprocess.run(['bash','Tools/sign_release.sh',str(candidate)],cwd=p,env=env,capture_output=True,text=True)
    self.assertEqual(r.returncode==0,mode=='good',r.stdout+r.stderr)
    self.assertEqual(previous.read_text(),'signed fixture' if mode=='good' else 'previous fixture')
    self.assertEqual(candidate.read_text(),'candidate fixture')
    self.assertFalse(list((p/'Builds/Release').glob('.sign.*')))
if __name__=='__main__':unittest.main()
