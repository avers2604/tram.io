#!/usr/bin/env python3
"""Read-only device preflight. Does not install, launch, or test the app."""
import argparse,json,os,re,subprocess
def probe(adb='adb',serial=None,require_16k=False):
 report={'eligible':False,'api_level':None,'abis':[],'page_size':None,'require_16k':require_16k,'app_tested':False,'errors':[]}
 prefix=[adb]+(['-s',serial] if serial else [])
 def read(*args):
  return subprocess.run(prefix+list(args),check=True,capture_output=True,text=True,timeout=10).stdout.strip()
 try:
  if read('get-state')!='device':
   report['errors'].append('ADB device not ready');return report
  sdk=read('shell','getprop','ro.build.version.sdk')
  abi=read('shell','getprop','ro.product.cpu.abilist')
  page=read('shell','getconf','PAGE_SIZE')
 except (OSError,subprocess.SubprocessError):
  report['errors'].append('ADB query failed; select one authorized device and check the connection');return report
 if re.fullmatch(r'[0-9]{1,6}',sdk):report['api_level']=int(sdk)
 if re.fullmatch(r'[A-Za-z0-9_,-]+',abi):report['abis']=abi.split(',')
 if re.fullmatch(r'[0-9]{1,6}',page):report['page_size']=int(page)
 if report['api_level'] is None or report['api_level']<30:report['errors'].append('Expected Android API >=30')
 if 'arm64-v8a' not in report['abis']:report['errors'].append('ARM64 ABI unavailable')
 if report['page_size'] not in (4096,16384):report['errors'].append('Expected a 4 KiB or 16 KiB memory page size')
 if require_16k and report['page_size']!=16384:report['errors'].append('16 KiB environment required for this test')
 report['eligible']=not report['errors']
 return report
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--adb',default=os.environ.get('ADB','adb'));p.add_argument('--serial');p.add_argument('--require-16k',action='store_true');a=p.parse_args()
 r=probe(a.adb,a.serial,a.require_16k);print(json.dumps(r,indent=2));return int(not r['eligible'])
if __name__=='__main__':raise SystemExit(main())
