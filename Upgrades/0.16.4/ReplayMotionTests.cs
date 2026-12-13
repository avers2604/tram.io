using NUnit.Framework;
namespace TramIO {
 public class ReplayMotionTests {
  static ReplayFrame Frame(float t,float x,bool live=true){var r=new ReplayRider[6];r[0]=new ReplayRider(x,10,live);return new ReplayFrame(t,null,r);}
  [Test] public void TravelIsStableAcrossSeeking(){var f=new[]{Frame(0,10),Frame(.25f,12),Frame(.5f,14)};var d=new ReplayWheelTravel(f);Assert.AreEqual(3,d.At(1,.375f,0),1e-8);Assert.AreEqual(4,d.At(2,.5f,0),1e-8);Assert.AreEqual(1,d.At(0,.125f,0),1e-8);}
  [Test] public void TravelResetsAtDiscontinuities(){var f=new[]{Frame(0,10),Frame(.25f,12),Frame(.5f,80),Frame(.75f,81)};var d=new ReplayWheelTravel(f);Assert.AreEqual(2,d.At(1,.375f,0),1e-8);Assert.AreEqual(0,d.At(2,.5f,0),1e-8);Assert.AreEqual(.5,d.At(2,.625f,0),1e-8);}
  [TestCase(50)][TestCase(75)][TestCase(90)] public void PinchKeepsAnchor(double tilt){var a=new ReplayCameraView(48,48,20,45,tilt);var b=a.Pinch(.1,.2,.2,.1,100,125);var old=a.Pan(-.1,-.2);var next=b.Pan(-.2,-.1);Assert.AreEqual(old.X,next.X,1e-8);Assert.AreEqual(old.Z,next.Z,1e-8);Assert.AreEqual(16,b.Size,1e-8);}
  [Test] public void TiltCyclesAndResetRestoresDefault(){var a=ReplayCameraView.Overview();Assert.AreEqual(50,a.CycleTilt().Tilt);Assert.AreEqual(90,a.CycleTilt().CycleTilt().Tilt);Assert.AreEqual(75,a.CycleTilt().CycleTilt().CycleTilt().Tilt);}
 }
}
