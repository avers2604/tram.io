#!/usr/bin/env python3
"""Install pinned, hash-verified Clipper2 sources into an editor-only Unity assembly."""
from pathlib import Path
import hashlib,json,sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
PIN='21ebba05db8894f0c7217ad35ea518080f324946'
FILES={'Clipper.Core.cs':'69f1df2b80809d24e4d7f72d416ef055c237e9c4','Clipper.Engine.cs':'2dad383466a5b3ca921ca12042910a87e4cac905','Clipper.Minkowski.cs':'6cc8c7a3df017378c3c63510cf43444b12121820','Clipper.Offset.cs':'cb277169fbf1cddb3cc288e31cc8a6a93c1b5911','Clipper.RectClip.cs':'cbd81376247820fde499878d93e410ce1a7ef9f2','Clipper.Triangulation.cs':'b032f5d2b7c8c3b518dc43e32177d2933a9d8d40','Clipper.cs':'192b3b1ae23c1e816d8bf30f255cbd8557d5244f','HashCode.cs':'801d2f9581fdf48a25288499938fd13421dd4d15','PooledList.cs':'3388ffb3e60a0a1c25098a7c3de66685b2ac79db','LICENSE':'36b7cd93cdfbac762f5be4c6ce276df2ea6305c2'}
def blob(data):return hashlib.sha1(('blob %d\0'%len(data)).encode()+data).hexdigest()
if not (root/'Assets/TramIO/Core/TramIO.Core.asmdef').is_file():raise SystemExit('Missing Unity project')
dest=root/'Assets/TramIO/GeometryPilot/Editor'
if dest.exists():raise SystemExit('Pilot already exists; refusing overwrite')
verified={}
for name,sha in FILES.items():
 p=here/'vendor'/name
 if not p.is_file():raise SystemExit('Missing pinned vendor file: '+name)
 data=p.read_bytes()
 if blob(data)!=sha:raise SystemExit('Vendor hash mismatch: '+name)
 verified[name]=data
verified['ClipperPilot.cs']=(here/'ClipperPilot.cs').read_bytes()
verified['TramIO.GeometryPilot.asmdef']=json.dumps({'name':'TramIO.GeometryPilot','references':['TramIO.Core'],'includePlatforms':['Editor']},indent=2).encode()
dest.mkdir(parents=True)
for name,data in verified.items():(dest/name).write_bytes(data)
print('Editor-only Clipper2 pilot installed:',PIN)
