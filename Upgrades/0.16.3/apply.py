#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.16.2 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(core/'Replay.cs',[
 (' public sealed class ReplayData {',''' public readonly struct ReplayAppearance {
  public readonly int Model;public readonly uint Body;
  public ReplayAppearance(int model,uint body){Model=model;Body=body;}
 }
 public sealed class ReplayData {'''),
 ('public ReplayData(uint[] palette,ReplayFrame[] frames){Palette=palette;Frames=frames;}','''readonly ReplayAppearance[] appearance;
  public ReplayData(uint[] palette,ReplayFrame[] frames,ReplayAppearance[] appearance=null){Palette=palette;Frames=frames;if(appearance!=null){if(appearance.Length!=6)throw new InvalidDataException("Appearance count");foreach(var a in appearance)if(a.Model<1||a.Model>6)throw new InvalidDataException("Invalid tram model");this.appearance=(ReplayAppearance[])appearance.Clone();}}
  public bool HasAppearance=>appearance!=null;
  public ReplayAppearance AppearanceAt(int slot){if(slot<0||slot>=6)throw new ArgumentOutOfRangeException(nameof(slot));return HasAppearance?appearance[slot]:new ReplayAppearance(slot+1,Palette[slot+1]);}'''),
 ('const uint Magic=0x31524D54;','const uint Magic=0x31524D54, MagicV2=0x32524D54;'),
 ('public const int MaxBytes=Header+ReplayBuffer.Capacity*FrameBytes;','public const int HeaderV2=Header+6*5,MaxBytes=HeaderV2+ReplayBuffer.Capacity*FrameBytes;'),
 ('w.Write(Magic);w.Write(data.Frames.Length);foreach(uint c in data.Palette)w.Write(c);','w.Write(data.HasAppearance?MagicV2:Magic);w.Write(data.Frames.Length);foreach(uint c in data.Palette)w.Write(c);if(data.HasAppearance)for(int i=0;i<6;i++){var a=data.AppearanceAt(i);w.Write((byte)a.Model);w.Write(a.Body);}'),
 ('if(r.ReadUInt32()!=Magic)throw new InvalidDataException("Unknown replay format");','uint magic=r.ReadUInt32();if(magic!=Magic&&magic!=MagicV2)throw new InvalidDataException("Unknown replay format");bool v2=magic==MagicV2;'),
 ('if(stream.CanSeek&&stream.Length-stream.Position>MaxBytes-8)','if(stream.CanSeek&&stream.Length-stream.Position>(v2?HeaderV2:Header)-8+(long)count*FrameBytes)'),
 ('for(int i=0;i<7;i++)palette[i]=r.ReadUInt32();var frames=','for(int i=0;i<7;i++)palette[i]=r.ReadUInt32();ReplayAppearance[] appearance=null;if(v2){appearance=new ReplayAppearance[6];for(int i=0;i<6;i++){int model=r.ReadByte();if(model<1||model>6)throw new InvalidDataException("Invalid tram model");appearance[i]=new ReplayAppearance(model,r.ReadUInt32());}}var frames='),
 ('return new ReplayData(palette,frames);','return new ReplayData(palette,frames,appearance);')])
edit(runtime/'TramGame.Replay.cs',[
 ('ReplayBuffer recording; float nextReplaySample;','ReplayBuffer recording; ReplayAppearance[] recordedAppearance;uint[] recordedPalette;float nextReplaySample;'),
 ('void BeginRecording(){recording=Observer?null:new ReplayBuffer();nextReplaySample=0;CaptureReplay(true);}','void BeginRecording(){recording=Observer?null:new ReplayBuffer();recordedAppearance=null;recordedPalette=null;if(recording!=null){recordedAppearance=new ReplayAppearance[6];recordedPalette=new uint[7];for(int i=0;i<7;i++)recordedPalette[i]=Pack(Palette[i]);foreach(var r in riders)recordedAppearance[r.id-1]=new ReplayAppearance(r.variant,Pack(BodyColor(r.id)));}nextReplaySample=0;CaptureReplay(true);}'),
 ('try{var colors=new uint[7];for(int i=0;i<7;i++)colors[i]=Pack(Palette[i]);using(var stream=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){ReplayCodec.Write(stream,new ReplayData(colors,recording.Frames()));','try{using(var stream=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){ReplayCodec.Write(stream,new ReplayData(recordedPalette,recording.Frames(),recordedAppearance));'),
 ('finally{recording=null;','finally{recording=null;recordedAppearance=null;recordedPalette=null;')])
edit(runtime/'TramGame.Replay3D.cs',[('v.Build(TramCatalog.Get(i+1),color,Mat,color);','var appearance=replay.AppearanceAt(i);v.Build(TramCatalog.Get(appearance.Model),Unpack(appearance.Body),Mat,color);')])
edit(runtime/'TramGame.CanvasExtras.cs',[('three?"3D · модели вагонов условные":"Тактическая карта"','three?(replay.HasAppearance?"3D · модели из записи":"3D · модели вагонов условные"):"Тактическая карта"')])
edit(runtime/'TramGame.ReplayCamera.cs',[('$"Вагон {replayFollow+1}"+','(replay.HasAppearance?GarageSession.DisplayName(replay.AppearanceAt(replayFollow).Model):$"Вагон {replayFollow+1}")+')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.16.2";','PlayerSettings.bundleVersion="0.16.3";')])
for target,source in [(tests/'ReplayAppearanceTests.cs','ReplayAppearanceTests.cs'),(root/'Tools/verify_appearance.py','verify_appearance.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.16.3 applied')
