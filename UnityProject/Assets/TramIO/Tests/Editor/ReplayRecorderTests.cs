using System;
using NUnit.Framework;
namespace TramIO {
 public class ReplayRecorderTests {
  [Test] public void OverwriteRetainsNewestInOrder(){var r=new ReplayRecorder(2);var b=new Board(8);var p=new ReplayRider[6];for(int i=0;i<5;i++){p[0]=new ReplayRider(i,1,true);r.Capture(i,b,p);}var f=r.Finish();Assert.AreEqual(2,f.Length);Assert.AreEqual(3,f[0].Time);Assert.AreEqual(4,f[1].Riders[0].X);}
  [Test] public void SameTimeReplacesAndCopiesRiders(){var r=new ReplayRecorder(2);var b=new Board(8);var p=new ReplayRider[6];r.Capture(0,b,p);b.Seed(1,3,3,1);p[0]=new ReplayRider(3,3,true);r.Capture(0,b,p);p[0]=default;var f=r.Finish();Assert.AreEqual(1,f.Length);Assert.AreEqual(1,ReplayFrame.Owner(f[0].Cells[27]));Assert.AreEqual(3,f[0].Riders[0].X);}
  [Test] public void FinishedRecorderCannotMutatePublishedData(){var r=new ReplayRecorder(1);var b=new Board(8);var p=new ReplayRider[6];r.Capture(0,b,p);var f=r.Finish();Assert.Throws<InvalidOperationException>(()=>r.Capture(1,b,p));Assert.Throws<InvalidOperationException>(()=>r.Finish());Assert.AreEqual(0,f[0].Time);}
  [Test] public void RejectsTimeReversalAndChangedGrid(){var r=new ReplayRecorder(2);var b=new Board(8);var p=new ReplayRider[6];r.Capture(2,b,p);Assert.Throws<ArgumentException>(()=>r.Capture(1,b,p));Assert.Throws<ArgumentException>(()=>r.Capture(3,new Board(9),p));Assert.AreEqual(2,r.Finish()[0].Time);}
 }
}
