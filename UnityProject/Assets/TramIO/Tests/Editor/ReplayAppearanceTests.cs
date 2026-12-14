using System.IO;
using NUnit.Framework;
namespace TramIO {
 public class ReplayAppearanceTests {
  static ReplayData Data(bool exact){var p=new uint[]{0,1,2,3,4,5,6};var f=new[]{ReplayFrame.Capture(0,new Board(96),new ReplayRider[6])};return new ReplayData(p,f,exact?new[]{new ReplayAppearance(4,0xffaa5511),new ReplayAppearance(5,2),new ReplayAppearance(6,3),new ReplayAppearance(1,4),new ReplayAppearance(2,5),new ReplayAppearance(3,6)}:null);}
  static byte[] Encode(ReplayData d){using(var m=new MemoryStream()){ReplayCodec.Write(m,d);return m.ToArray();}}
  [Test] public void NewRecordPreservesModelAndSeparateBodyColor(){var bytes=Encode(Data(true));Assert.AreEqual(ReplayCodec.HeaderV2+ReplayCodec.FrameBytes,bytes.Length);Assert.AreEqual((byte)'2',bytes[3]);var d=ReplayCodec.Read(new MemoryStream(bytes));Assert.IsTrue(d.HasAppearance);Assert.AreEqual(4,d.AppearanceAt(0).Model);Assert.AreEqual(0xffaa5511u,d.AppearanceAt(0).Body);Assert.AreEqual(1u,d.Palette[1]);}
  [Test] public void LegacyRecordRemainsReadable(){var bytes=Encode(Data(false));Assert.AreEqual((byte)'1',bytes[3]);var d=ReplayCodec.Read(new MemoryStream(bytes));Assert.IsFalse(d.HasAppearance);Assert.AreEqual(4,d.AppearanceAt(3).Model);Assert.AreEqual(d.Palette[4],d.AppearanceAt(3).Body);}
  [TestCase(0)][TestCase(7)][TestCase(255)] public void InvalidModelRejected(int id){var bytes=Encode(Data(true));bytes[ReplayCodec.Header]=(byte)id;Assert.Throws<InvalidDataException>(()=>ReplayCodec.Read(new MemoryStream(bytes)));}
  [Test] public void MetadataTruncationRejected(){var bytes=Encode(Data(true));Assert.Throws<EndOfStreamException>(()=>ReplayCodec.Read(new MemoryStream(bytes,0,ReplayCodec.Header+3)));}
 }
}
