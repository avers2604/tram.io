#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
if not (root/'Tools/pilot_guard.py').is_file():raise SystemExit('Apply 0.19.2 first')
runtime=root/'Assets/TramIO/Runtime/TramGame.Replay.cs';s=runtime.read_text()
old='''void SaveReplay(){if(recording==null)return;CaptureReplay(true);string path=ReplayPath,tmp=path+".tmp",bak=path+".bak";
   try{using(var stream=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){ReplayCodec.Write(stream,new ReplayData(recordedPalette,recording.Finish(),recordedAppearance));stream.Flush();}
    // Keep an old valid copy until the new file has been renamed; recover it on the next read after interrupted writes.
    if(File.Exists(path)){if(File.Exists(bak))File.Delete(bak);File.Move(path,bak);}File.Move(tmp,path);if(File.Exists(bak))File.Delete(bak);replayNotice="Последний матч сохранён";
   }catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is InvalidDataException){replayNotice="Не удалось сохранить повтор";Debug.LogWarning("Tram.io replay: "+e.Message);}
   finally{recording=null;recordedAppearance=null;recordedPalette=null;try{if(File.Exists(tmp))File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
  }'''
new='''void SaveReplay(){if(recording==null)return;string path=ReplayPath;
   try{CaptureReplay(true);ReplayFileStore.Save(path,new ReplayData(recordedPalette,recording.Finish(),recordedAppearance));replayNotice="Последний матч сохранён";}
   catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is InvalidDataException||e is ArgumentException){replayNotice="Не удалось сохранить повтор";Debug.LogWarning("Tram.io replay: "+e.Message);}
   finally{recording=null;recordedAppearance=null;recordedPalette=null;}
  }'''
if s.count(old)!=1:raise SystemExit('Unexpected 0.18.6 SaveReplay baseline')
changes={runtime:s.replace(old,new,1)}
for target,source in [('Assets/TramIO/Core/ReplayFileStore.cs','ReplayFileStore.cs'),('Assets/TramIO/Tests/Editor/ReplayFileStoreTests.cs','ReplayFileStoreTests.cs')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,value in changes.items():p.write_text(value)
print('0.19.3 replay persistence fix applied; app version unchanged')
