#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
 p=root/path;s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.18.0 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit('Assets/TramIO/Runtime/TerritoryRenderer.cs',[
 ('  static int Sample(Board b,int x,int z,bool arena)=>arena?(b.Inside(x,z)?1:0):b.Owner(x,z);','''  int[] samples;int stride;
  void PrepareSamples(Board board,bool arena){int n=board.Size;stride=n+2;if(samples==null||samples.Length!=stride*stride)samples=new int[stride*stride];for(int z=0;z<n;z++)for(int x=0;x<n;x++)samples[(z+1)*stride+x+1]=arena?(board.Inside(x,z)?1:0):board.Owner(x,z);}
  int Sample(int x,int z)=>samples[(z+1)*stride+x+1];'''),
 ('public void Rebuild(Board board,bool arena=false){vertices.Clear();','public void Rebuild(Board board,bool arena=false){PrepareSamples(board,arena);vertices.Clear();'),
 ('Sample(board,x,z,arena),b=Sample(board,x,z+1,arena),c=Sample(board,x+1,z+1,arena),d=Sample(board,x+1,z,arena)','Sample(x,z),b=Sample(x,z+1),c=Sample(x+1,z+1),d=Sample(x+1,z)'),
 ('Sample(board,end+1,z,arena)==a&&Sample(board,end+1,z+1,arena)==a','Sample(end+1,z)==a&&Sample(end+1,z+1)==a')])
edit('Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.18.0";','PlayerSettings.bundleVersion="0.18.1";')])
p=root/'Tools/verify_geometry.py'
if p.exists():raise SystemExit('Conflict: '+str(p))
changes[p]=(here/'verify_geometry.py').read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.1 applied; Clipper2 editor pilot is optional')
