#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.17.2 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(core/'Board.cs',[
 ('readonly bool[] playable;','readonly bool[] playable;readonly byte[] clearance;'),
 ('if(count>0)counts[0]=count;}','if(count>0)counts[0]=count;clearance=new byte[mask.Length];for(int y=0;y<Size;y++)for(int x=0;x<Size;x++){int c=0;if(Inside(x-1,y))c++;if(Inside(x+1,y))c++;if(Inside(x,y-1))c++;if(Inside(x,y+1))c++;clearance[I(x,y)]=(byte)c;}}'),
 ('  int I(int x,int y)=>','  public int Clearance(int x,int y)=>x>=0&&y>=0&&x<Size&&y<Size?clearance[I(x,y)]:0;\n  int I(int x,int y)=>')])
edit(core/'BotPlanner.cs',[
 ('if(b.Owner(sx,sy)==self)return true;','if(b.Owner(sx,sy)==self)return true;if(b.Count(self)==0)return false;'),
 ('if(!b.Inside(nx,ny)||b.TrailAt(nx,ny)==self)return;int n=ny*size+nx;if(seen[n]==stamp)return;','if((uint)nx>=(uint)size||(uint)ny>=(uint)size)return;int n=ny*size+nx;if(seen[n]==stamp||!b.Inside(nx,ny)||b.TrailAt(nx,ny)==self)return;'),
 ('int lastX=(int)sx,lastY=(int)sy,gain=0;','int lastX=(int)sx,lastY=(int)sy,gain=0,sampleX=int.MinValue,sampleY=int.MinValue,cellOwner=0;'),
 ('if(!b.Inside(cx,cy)||b.TrailAt(cx,cy)==self&&(cx!=(int)sx||cy!=(int)sy))break;','if(cx!=sampleX||cy!=sampleY){if(!b.Inside(cx,cy)||b.TrailAt(cx,cy)==self&&(cx!=(int)sx||cy!=(int)sy))break;sampleX=cx;sampleY=cy;cellOwner=b.Owner(cx,cy);}'),
 ('if(b.Owner(cx,cy)!=self)gain++;','if(cellOwner!=self)gain++;'),
 ('if(k<8||gain==0||b.Owner(cx,cy)==self)continue;','if(k<8||gain==0||cellOwner==self)continue;'),
 ('int clearance=0;if(b.Inside(cx-1,cy))clearance++;if(b.Inside(cx+1,cy))clearance++;if(b.Inside(cx,cy-1))clearance++;if(b.Inside(cx,cy+1))clearance++;','int clearance=b.Clearance(cx,cy);')])
edit(core/'BotIntercept.cs',[
 ('int rx=(int)Math.Floor(r.X),ry=(int)Math.Floor(r.Y);','int rx=(int)Math.Floor(r.X),ry=(int)Math.Floor(r.Y);if(b.Owner(rx,ry)==r.Id)return 0;'),
 ('best=Math.Min(best,Sq(dx)+Sq(dy));','best=Math.Min(best,Sq(dx)+Sq(dy));if(best==0)return 0;')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.17.2";','PlayerSettings.bundleVersion="0.17.3";')])
for target,source in [(tests/'BotOptimizationTests.cs','BotOptimizationTests.cs'),(root/'Tools/verify_bots.py','verify_bots.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.17.3 applied')
