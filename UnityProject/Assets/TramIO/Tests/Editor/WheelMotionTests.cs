using NUnit.Framework;
using System;
namespace TramIO {
 public class WheelMotionTests {
  [Test] public void FirstPoseDoesNotSpin(){var w=new WheelMotion();Assert.AreEqual(0,w.Update(40,20,.145,true));}
  [Test] public void OneCircumferenceReturnsToInitialAngle(){var w=new WheelMotion();w.Update(0,0,.145,true);Assert.AreEqual(0,w.Update(2*Math.PI*.145,0,.145,false),.0001);}
  [Test] public void QuarterTurnMatchesDistance(){var w=new WheelMotion();w.Update(0,0,.145,true);Assert.AreEqual(90,w.Update(Math.PI*.145/2,0,.145,false),.0001);}
  [Test] public void StationaryPoseDoesNotRotate(){var w=new WheelMotion();w.Update(0,0,.145,true);var a=w.Update(.1,0,.145,false);Assert.AreEqual(a,w.Update(.1,0,.145,false));}
  [Test] public void ResetAfterRespawnClearsRotation(){var w=new WheelMotion();w.Update(0,0,.145,true);w.Update(.1,0,.145,false);Assert.AreEqual(0,w.Update(80,80,.145,true));}
  [Test] public void DiagonalMovementUsesEuclideanDistance(){var w=new WheelMotion();w.Update(0,0,.145,true);Assert.AreEqual(90,w.Update(Math.PI*.145/(2*Math.Sqrt(2)),Math.PI*.145/(2*Math.Sqrt(2)),.145,false),.0001);}
  [Test] public void MultipleStepsAccumulate(){var w=new WheelMotion();w.Update(0,0,.145,true);var d=Math.PI*.145/4;w.Update(d,0,.145,false);Assert.AreEqual(90,w.Update(2*d,0,.145,false),.0001);}
 }
}
