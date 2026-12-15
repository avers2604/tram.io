using System;
using System.Globalization;
using NUnit.Framework;
namespace TramIO {
 public class ProfileHistoryTests {
  static ProfileSample Row(int id,double cpu=12.5,double gpu=8.25)=>new ProfileSample(id,0,new FrameReport(60,16.666,18,0),cpu,gpu,1024,512,0,0);
  [Test] public void RingKeepsChronologicalLatest(){var h=new ProfileHistory(2);h.Add(Row(1));h.Add(Row(2));h.Add(Row(3));Assert.AreEqual(2,h.Count);Assert.AreEqual(2,h.At(0).Budget);Assert.AreEqual(3,h.At(1).Budget);StringAssert.Contains("\n2\t2\t",h.ToTsv());}
  [Test] public void InvalidTimingIsUnavailable(){var h=new ProfileHistory();h.Add(Row(60,double.NaN,0));StringAssert.Contains("\tn/a\tn/a\t",h.ToTsv());Assert.IsFalse(ProfileHistory.ValidTiming(double.PositiveInfinity));}
  [Test] public void TsvUsesInvariantCulture(){var old=CultureInfo.CurrentCulture;try{CultureInfo.CurrentCulture=new CultureInfo("ru-RU");var h=new ProfileHistory();h.Add(Row(60));StringAssert.Contains("\t12.500\t8.250\t",h.ToTsv());}finally{CultureInfo.CurrentCulture=old;}}
  [Test] public void ClearResetsSequence(){var h=new ProfileHistory();h.Add(Row(1));h.Clear();Assert.AreEqual(0,h.Count);Assert.Throws<ArgumentOutOfRangeException>(()=>h.At(0));h.Add(Row(60));StringAssert.Contains("\n1\t60\t",h.ToTsv());}
 }
}
