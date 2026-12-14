using NUnit.Framework;
namespace TramIO {
 public class SteeringGestureTests {
  static SteeringGesture Ready(){var g=new SteeringGesture();g.StartFrame(false,false);g.EndFrame();return g;}
  static bool Touch(SteeringGesture g,int id,bool began,bool ended,bool allowed,float x)=>g.Touch(id,began,ended,allowed,x,0,10,out _,out _);
  [Test] public void OnlyOwningFingerSteers(){var g=Ready();g.StartFrame(true,true);Assert.IsFalse(Touch(g,1,true,false,false,0));Assert.IsFalse(Touch(g,2,true,false,true,0));g.EndFrame();g.StartFrame(true,true);Assert.IsFalse(Touch(g,1,false,false,true,20));Assert.IsTrue(Touch(g,2,false,false,true,20));g.EndFrame();}
  [Test] public void MissingOwnerDoesNotTransferToAnotherContact(){var g=Ready();g.StartFrame(true,true);Touch(g,1,true,false,true,0);g.EndFrame();g.StartFrame(true,true);Assert.IsFalse(Touch(g,2,true,false,true,0));g.EndFrame();g.StartFrame(true,true);Assert.IsFalse(Touch(g,2,false,false,true,20));g.EndFrame();g.StartFrame(false,false);g.EndFrame();g.StartFrame(true,true);Touch(g,2,true,false,true,0);Assert.IsTrue(Touch(g,2,false,false,true,20));}
  [Test] public void EndedAndCanceledContactNeverSteer(){var g=Ready();g.StartFrame(true,true);Touch(g,1,true,false,true,0);g.EndFrame();g.StartFrame(true,true);Assert.IsFalse(Touch(g,1,false,true,true,50));Assert.IsFalse(Touch(g,2,true,false,true,0));}
  [Test] public void EmulatedMouseIsBlockedUntilRelease(){var g=Ready();g.StartFrame(true,true);Touch(g,1,true,false,true,0);g.EndFrame();g.StartFrame(false,true);Assert.IsFalse(g.Mouse(true,true,true,100,0,10,out _,out _));g.StartFrame(false,false);g.StartFrame(false,true);Assert.IsFalse(g.Mouse(true,true,true,0,0,10,out _,out _));Assert.IsTrue(g.Mouse(false,true,true,11,0,10,out _,out _));}
  [Test] public void ResetRequiresFreshGesture(){var g=Ready();g.Reset();g.StartFrame(true,true);Touch(g,1,true,false,true,0);Assert.IsFalse(Touch(g,1,false,false,true,50));g.StartFrame(false,false);g.StartFrame(true,true);Touch(g,1,true,false,true,0);Assert.IsTrue(Touch(g,1,false,false,true,50));}
  [Test] public void DeadZoneUsesSquaredDistance(){var g=Ready();g.StartFrame(true,true);Touch(g,1,true,false,true,0);Assert.IsFalse(Touch(g,1,false,false,true,10));Assert.IsTrue(g.Touch(1,false,false,true,6,9,10,out float dx,out float dy));Assert.AreEqual(6,dx);Assert.AreEqual(9,dy);}
 }
}
