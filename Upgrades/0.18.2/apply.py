#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
 p=root/path;s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.18.1 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit('Assets/TramIO/Core/Board.cs',[
 ('  public int Count(int id)=>','''  // Synchronous snapshot on the simulation thread; no mutable backing arrays escape.
  public void CopyReplayCells(byte[] destination){if(destination==null||destination.Length!=owner.Length)throw new ArgumentException("Invalid replay buffer");for(int i=0;i<owner.Length;i++){if(!playable[i]){destination[i]=255;continue;}int o=owner[i],t=trail[i];if((uint)o>6u||(uint)t>6u)throw new ArgumentException("Invalid owner or trail");destination[i]=(byte)(o|(t<<3));}}
  public void CopyReplayInputs(int[] owners,int[] trails,byte[] mask){int n=owner.Length;if(owners==null||trails==null||mask==null||owners.Length!=n||trails.Length!=n||mask.Length!=n||ReferenceEquals(owners,trails))throw new ArgumentException("Invalid snapshot buffers");Array.Copy(owner,owners,n);Array.Copy(trail,trails,n);for(int i=0;i<n;i++)mask[i]=(byte)(playable[i]?1:0);}
  public int Count(int id)=>''')])
edit('Assets/TramIO/Core/Replay.cs',[
 ('''internal static void FillCells(Board board,byte[] cells){int n=board.Size;for(int y=0;y<n;y++)for(int x=0;x<n;x++){
    if(!board.Inside(x,y)){cells[y*n+x]=255;continue;}int o=board.Owner(x,y),t=board.TrailAt(x,y);if(o<0||o>6||t<0||t>6)throw new ArgumentException("Invalid owner or trail");cells[y*n+x]=(byte)(o|(t<<3));
   }
  }''','internal static void FillCells(Board board,byte[] cells)=>board.CopyReplayCells(cells);')])
edit('Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.18.1";','PlayerSettings.bundleVersion="0.18.2";')])
for target,source in [('Assets/TramIO/Tests/Editor/ReplayPackingTests.cs','ReplayPackingTests.cs'),('Tools/verify_jobs.py','verify_jobs.py')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.2 applied; managed runtime unchanged except direct snapshot packing')
