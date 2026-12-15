using System;
using System.IO;
using NUnit.Framework;
namespace TramIO {
 public class ReplayTests {
  static ReplayFrame Frame(float time,Board b){return ReplayFrame.Capture(time,b,new ReplayRider[6]);}
  [Test] public void SnapshotPreservesOwnerTrailAndBoundary(){var b=new Board(3,new[]{true,true,false,true,true,true,true,true,true});b.Seed(2,0,0,0);b.Trail(0,0,3);var f=Frame(0,b);Assert.AreEqual(2,ReplayFrame.Owner(f.Cells[0]));Assert.AreEqual(3,ReplayFrame.Trail(f.Cells[0]));Assert.AreEqual(255,f.Cells[2]);b.Remove(2);Assert.AreEqual(2,ReplayFrame.Owner(f.Cells[0]));}
  [Test] public void BufferReplacesSameTimestampAndKeepsBound(){var b=new Board(3);var r=new ReplayBuffer(2);r.Add(Frame(0,b));r.Add(Frame(1,b));r.Add(Frame(2,b));r.Add(Frame(2,b));var a=r.Frames();Assert.AreEqual(2,a.Length);Assert.AreEqual(1,a[0].Time);Assert.AreEqual(2,a[1].Time);}
  [Test] public void BufferRejectsTimeReversal(){var b=new Board(3);var r=new ReplayBuffer(2);r.Add(Frame(2,b));Assert.Throws<ArgumentException>(()=>r.Add(Frame(1,b)));}
  [Test] public void CodecRoundTrip(){var b=new Board(96);b.Seed(1,4,4,1);var rs=new ReplayRider[6];rs[0]=new ReplayRider(4.5f,4.5f,true);var data=new ReplayData(new uint[]{0,1,2,3,4,5,6},new[]{ReplayFrame.Capture(2,b,rs),Frame(3,b)});using(var ms=new MemoryStream()){ReplayCodec.Write(ms,data);ms.Position=0;var copy=ReplayCodec.Read(ms);Assert.AreEqual(2,copy.Frames.Length);Assert.AreEqual(4.5f,copy.Frames[0].Riders[0].X);Assert.AreEqual(data.Frames[0].Cells,copy.Frames[0].Cells);Assert.AreEqual(data.Palette,copy.Palette);}}
  [Test] public void CodecRejectsTruncationAndTrailingData(){var data=new ReplayData(new uint[7],new[]{Frame(0,new Board(96))});using(var ms=new MemoryStream()){ReplayCodec.Write(ms,data);var bytes=ms.ToArray();Assert.Throws<EndOfStreamException>(()=>ReplayCodec.Read(new MemoryStream(bytes,0,bytes.Length-1)));ms.WriteByte(0);ms.Position=0;Assert.Throws<InvalidDataException>(()=>ReplayCodec.Read(ms));}}
  [Test] public void SeekFindsLatestFrameAtOrBeforeTime(){var b=new Board(3);var f=new[]{Frame(2,b),Frame(3,b),Frame(4,b)};Assert.AreEqual(0,ReplayData.IndexAt(f,0));Assert.AreEqual(1,ReplayData.IndexAt(f,3.8f));Assert.AreEqual(2,ReplayData.IndexAt(f,10));}
  [Test] public void CodecRejectsInvalidCell(){var f=Frame(0,new Board(96));f.Cells[0]=254;using(var ms=new MemoryStream())Assert.Throws<InvalidDataException>(()=>ReplayCodec.Write(ms,new ReplayData(new uint[7],new[]{f})));}
 }
}
