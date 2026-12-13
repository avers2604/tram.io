using NUnit.Framework;
namespace TramIO {
 public class BotInterceptTests {
  static bool Choose(Board b,RivalMotion[] rivals,out int x,out int y)=>BotIntercept.TryChoose(b,1,8.5,8.5,12,8,11,rivals,out x,out y);
  [Test] public void ExposedRivalCanBeIntercepted(){var b=new Board(32);b.Seed(2,24,8,1);b.Trail(10,8,2);Assert.IsTrue(Choose(b,new[]{new RivalMotion(2,15.5,8.5,8,0)},out int x,out int y));Assert.AreEqual(10,x);Assert.AreEqual(8,y);}
  [Test] public void RivalAboutToCloseIsIgnored(){var b=new Board(32);b.Seed(2,16,8,0);b.Trail(10,8,2);Assert.IsFalse(Choose(b,new[]{new RivalMotion(2,15.9,8.5,8,0)},out _,out _));}
  [Test] public void OwnTrailBlocksAttack(){var b=new Board(32);b.Trail(9,8,1);b.Trail(11,8,2);Assert.IsFalse(Choose(b,new[]{new RivalMotion(2,15.5,8.5,8,0)},out _,out _));}
  [Test] public void UnseenRivalIsIgnored(){var b=new Board(32);b.Trail(10,8,2);Assert.IsFalse(Choose(b,new[]{new RivalMotion(2,25.5,8.5,0,0)},out _,out _));}
  [Test] public void RivalAtHomeIsIgnored(){var b=new Board(32);b.Seed(2,15,8,0);b.Trail(10,8,2);Assert.IsFalse(Choose(b,new[]{new RivalMotion(2,15.5,8.5,0,0)},out _,out _));}
  [Test] public void OrderOfSnapshotDoesNotChangeTarget(){var b=new Board(32);b.Trail(10,8,2);b.Trail(8,10,3);var a=new RivalMotion(2,15.5,8.5,0,0);var c=new RivalMotion(3,8.5,15.5,0,0);Assert.IsTrue(Choose(b,new[]{a,c},out int x,out int y));Assert.IsTrue(Choose(b,new[]{c,a},out int xx,out int yy));Assert.AreEqual(x,xx);Assert.AreEqual(y,yy);}
  [Test] public void SlowAttackerCannotReachInTime(){var b=new Board(32);b.Seed(2,18,8,0);b.Trail(12,8,2);Assert.IsFalse(BotIntercept.TryChoose(b,1,8.5,8.5,12,2,11,new[]{new RivalMotion(2,15.5,8.5,8,0)},out _,out _));}
  [Test] public void GapInArenaBlocksDirectAttack(){var mask=new bool[32*32];for(int i=0;i<mask.Length;i++)mask[i]=true;mask[8*32+9]=false;var b=new Board(32,mask);b.Trail(10,8,2);Assert.IsFalse(Choose(b,new[]{new RivalMotion(2,15.5,8.5,0,0)},out _,out _));}
 }
}
