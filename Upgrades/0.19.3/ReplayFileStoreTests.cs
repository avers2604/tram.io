using System;
using System.IO;
using NUnit.Framework;
namespace TramIO {
 public class ReplayFileStoreTests {
  string root,path;
  [SetUp] public void Setup(){root=Path.Combine(Path.GetTempPath(),"tram-replay-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);path=Path.Combine(root,"match.tmr");}
  [TearDown] public void Cleanup(){Directory.Delete(root,true);}
  static ReplayData Data(float time,bool v2=false){var frames=new[]{new ReplayFrame(time,new byte[ReplayCodec.Cells],new ReplayRider[6])};ReplayAppearance[] appearance=null;if(v2){appearance=new ReplayAppearance[6];for(int i=0;i<6;i++)appearance[i]=new ReplayAppearance(i+1,0xff00ff00);}return new ReplayData(new uint[7],frames,appearance);}
  static void Write(string file,ReplayData data){using(var s=File.Create(file))ReplayCodec.Write(s,data);}
  static ReplayData Read(string file){using(var s=File.OpenRead(file))return ReplayCodec.Read(s);}
  [TestCase(false)][TestCase(true)] public void SuccessfulSavePreservesFormat(bool v2){ReplayFileStore.Save(path,Data(1,v2));Assert.AreEqual(v2,Read(path).HasAppearance);ReplayFileStore.Save(path,Data(2,v2));Assert.AreEqual(2,Read(path).Frames[0].Time);Assert.IsFalse(File.Exists(path+".tmp"));Assert.IsFalse(File.Exists(path+".bak"));}
  [Test] public void InvalidCandidateNeverTouchesCommittedCopies(){Write(path,Data(1));Write(path+".bak",Data(0));Assert.Throws<InvalidDataException>(()=>ReplayFileStore.Save(path,new ReplayData(new uint[7],Array.Empty<ReplayFrame>())));Assert.AreEqual(1,Read(path).Frames[0].Time);Assert.AreEqual(0,Read(path+".bak").Frames[0].Time);Assert.IsFalse(File.Exists(path+".tmp"));}
  [Test] public void RecoversInterruptedStateWithCorruptPrimary(){File.WriteAllBytes(path,new byte[]{1,2,3});Write(path+".bak",Data(1));ReplayFileStore.Save(path,Data(2,true));Assert.AreEqual(2,Read(path).Frames[0].Time);Assert.IsFalse(File.Exists(path+".bak"));}
  [Test] public void RecoversWhenOnlyBackupExists(){Write(path+".bak",Data(1));ReplayFileStore.Save(path,Data(2));Assert.AreEqual(2,Read(path).Frames[0].Time);Assert.IsFalse(File.Exists(path+".bak"));}
 }
}
