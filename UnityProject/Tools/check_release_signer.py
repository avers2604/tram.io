#!/usr/bin/env python3
"""Verify a single APK signer against an independently supplied SHA-256 pin."""
import argparse, os, re, subprocess
DIGEST=re.compile(r'[0-9a-fA-F]{64}')
LINE=re.compile(r'Signer #1 certificate SHA-256 digest:\s*([0-9a-fA-F]{64})')
def certificate_matches(output,expected):
 if not DIGEST.fullmatch(expected):return False
 lines=[s.strip() for s in output.splitlines() if re.match(r'\s*Signer #\d+ certificate SHA-256 digest:',s)]
 if len(lines)!=1:return False
 m=LINE.fullmatch(lines[0])
 return m is not None and m.group(1).lower()==expected.lower()
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('apk');a=p.parse_args()
 expected=os.environ.get('TRAMIO_RELEASE_CERT_SHA256','')
 if not DIGEST.fullmatch(expected):
  print('Expected a 64-digit release certificate SHA-256 pin');return 1
 try:
  result=subprocess.run([os.environ['APKSIGNER'],'verify','--verbose','--print-certs',a.apk],check=True,capture_output=True,text=True,timeout=120,env=dict(os.environ,LC_ALL='C'))
 except (KeyError,OSError,subprocess.SubprocessError):
  print('APK signature verification failed');return 1
 if not certificate_matches(result.stdout,expected):
  print('APK signer does not match the single approved certificate');return 1
 print('APK signature valid; release certificate pin matched');return 0
if __name__=='__main__':raise SystemExit(main())
