using System;
using System.Collections.Generic;
using System.IO;
namespace TramIO {
 public readonly struct ReplayRider {
  public readonly float X,Y; public readonly bool Alive;
  public ReplayRider(float x,float y,bool alive){X=x;Y=y;Alive=alive;}
 }
 // Snapshot playback deliberately does not re-run the simulation or consume RNG.
 public sealed class ReplayFrame {
  public readonly float Time; public readonly byte[] Cells; public readonly ReplayRider[] Riders;
  public ReplayFrame(float time,byte[] cells,ReplayRider[] riders){Time=time;Cells=cells;Riders=riders;}
  public static int Owner(byte c)=>c&7;
  public static int Trail(byte c)=>(c>>3)&7;
  public static ReplayFrame Capture(float time,Board board,ReplayRider[] riders){
   if(board==null||riders==null||riders.Length!=6||float.IsNaN(time)||float.IsInfinity(time)||time<0)throw new ArgumentException("Invalid replay frame");
   int n=board.Size;var cells=new byte[n*n];FillCells(board,cells);return new ReplayFrame(time,cells,(ReplayRider[])riders.Clone());
  }
  internal static void FillCells(Board board,byte[] cells)=>board.CopyReplayCells(cells);
 }
 public sealed class ReplayBuffer {
  public const int Capacity=1201; public const float Interval=.25f;
  readonly ReplayFrame[] frames;int start,count;
  public ReplayBuffer(int capacity=Capacity){if(capacity<1||capacity>Capacity)throw new ArgumentOutOfRangeException(nameof(capacity));frames=new ReplayFrame[capacity];}
  public void Add(ReplayFrame f){if(f==null||float.IsNaN(f.Time)||float.IsInfinity(f.Time)||f.Time<0)throw new ArgumentException("Invalid frame");if(count>0){int last=(start+count-1)%frames.Length;if(f.Time<frames[last].Time)throw new ArgumentException("Time reversal");if(f.Time==frames[last].Time){frames[last]=f;return;}}
   if(count==frames.Length){frames[start]=f;start=(start+1)%frames.Length;}else{frames[(start+count)%frames.Length]=f;count++;}}
  public ReplayFrame[] Frames(){var result=new ReplayFrame[count];for(int i=0;i<count;i++)result[i]=frames[(start+i)%frames.Length];return result;}
 }
 public readonly struct ReplayAppearance {
  public readonly int Model;public readonly uint Body;
  public ReplayAppearance(int model,uint body){Model=model;Body=body;}
 }
 public sealed class ReplayData {
  public readonly uint[] Palette;public readonly ReplayFrame[] Frames;
  readonly ReplayAppearance[] appearance;
  public ReplayData(uint[] palette,ReplayFrame[] frames,ReplayAppearance[] appearance=null){Palette=palette;Frames=frames;if(appearance!=null){if(appearance.Length!=6)throw new InvalidDataException("Appearance count");foreach(var a in appearance)if(a.Model<1||a.Model>6)throw new InvalidDataException("Invalid tram model");this.appearance=(ReplayAppearance[])appearance.Clone();}}
  public bool HasAppearance=>appearance!=null;
  public ReplayAppearance AppearanceAt(int slot){if(slot<0||slot>=6)throw new ArgumentOutOfRangeException(nameof(slot));return HasAppearance?appearance[slot]:new ReplayAppearance(slot+1,Palette[slot+1]);}
  public static int IndexAt(ReplayFrame[] frames,float time){if(frames==null||frames.Length==0)throw new ArgumentException("Empty replay");int lo=0,hi=frames.Length-1;while(lo<hi){int m=lo+(hi-lo+1)/2;if(frames[m].Time<=time)lo=m;else hi=m-1;}return lo;}
 }
 public static class ReplayCodec {
  const uint Magic=0x31524D54, MagicV2=0x32524D54; // TMR1, little endian
  public const int Grid=96, Cells=Grid*Grid, Header=36, FrameBytes=4+Cells+6*9;
  public const int HeaderV2=Header+6*5,MaxBytes=HeaderV2+ReplayBuffer.Capacity*FrameBytes;
  static void Validate(ReplayFrame f,float previous){if(f==null||f.Cells==null||f.Cells.Length!=Cells||f.Riders==null||f.Riders.Length!=6||float.IsNaN(f.Time)||float.IsInfinity(f.Time)||f.Time<0||f.Time<=previous)throw new InvalidDataException("Invalid frame");foreach(byte c in f.Cells)if(c!=255&&(c>54||ReplayFrame.Owner(c)>6||ReplayFrame.Trail(c)>6))throw new InvalidDataException("Invalid cell");foreach(var r in f.Riders)if(float.IsNaN(r.X)||float.IsNaN(r.Y)||r.X<0||r.Y<0||r.X>Grid||r.Y>Grid)throw new InvalidDataException("Invalid rider");}
  public static void Write(Stream stream,ReplayData data){if(data==null||data.Palette==null||data.Palette.Length!=7||data.Frames==null||data.Frames.Length<1||data.Frames.Length>ReplayBuffer.Capacity)throw new InvalidDataException("Invalid replay");using(var w=new BinaryWriter(stream,System.Text.Encoding.UTF8,true)){w.Write(data.HasAppearance?MagicV2:Magic);w.Write(data.Frames.Length);foreach(uint c in data.Palette)w.Write(c);if(data.HasAppearance)for(int i=0;i<6;i++){var a=data.AppearanceAt(i);w.Write((byte)a.Model);w.Write(a.Body);}float prev=-1;foreach(var f in data.Frames){Validate(f,prev);prev=f.Time;w.Write(f.Time);w.Write(f.Cells);foreach(var r in f.Riders){w.Write(r.X);w.Write(r.Y);w.Write((byte)(r.Alive?1:0));}}}}
  public static ReplayData Read(Stream stream){using(var r=new BinaryReader(stream,System.Text.Encoding.UTF8,true)){uint magic=r.ReadUInt32();if(magic!=Magic&&magic!=MagicV2)throw new InvalidDataException("Unknown replay format");bool v2=magic==MagicV2;int count=r.ReadInt32();if(count<1||count>ReplayBuffer.Capacity)throw new InvalidDataException("Frame limit");if(stream.CanSeek&&stream.Length-stream.Position>(v2?HeaderV2:Header)-8+(long)count*FrameBytes)throw new InvalidDataException("File limit");var palette=new uint[7];for(int i=0;i<7;i++)palette[i]=r.ReadUInt32();ReplayAppearance[] appearance=null;if(v2){appearance=new ReplayAppearance[6];for(int i=0;i<6;i++){int model=r.ReadByte();if(model<1||model>6)throw new InvalidDataException("Invalid tram model");appearance[i]=new ReplayAppearance(model,r.ReadUInt32());}}var frames=new ReplayFrame[count];float prev=-1;for(int i=0;i<count;i++){float time=r.ReadSingle();var cells=r.ReadBytes(Cells);if(cells.Length!=Cells)throw new EndOfStreamException();var riders=new ReplayRider[6];for(int j=0;j<6;j++){float x=r.ReadSingle(),y=r.ReadSingle();byte flag=r.ReadByte();if(flag>1)throw new InvalidDataException("Invalid rider flag");riders[j]=new ReplayRider(x,y,flag==1);}var f=new ReplayFrame(time,cells,riders);Validate(f,prev);frames[i]=f;prev=time;}if(stream.ReadByte()!=-1)throw new InvalidDataException("Trailing data");return new ReplayData(palette,frames,appearance);}}
 }
}
