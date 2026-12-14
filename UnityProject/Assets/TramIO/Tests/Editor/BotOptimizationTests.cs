using NUnit.Framework;
namespace TramIO {
 public class BotOptimizationTests {
  [Test] public void ClearanceMatchesMaskAndIsIndependentOfOwnership(){var mask=new bool[64];for(int i=0;i<64;i++)mask[i]=true;mask[3*8+4]=false;var b=new Board(8,mask);b.Seed(1,3,3,1);b.Trail(3,3,2);for(int y=0;y<8;y++)for(int x=0;x<8;x++){int c=(b.Inside(x-1,y)?1:0)+(b.Inside(x+1,y)?1:0)+(b.Inside(x,y-1)?1:0)+(b.Inside(x,y+1)?1:0);Assert.AreEqual(c,b.Clearance(x,y));}Assert.AreEqual(0,b.Clearance(-1,0));Assert.AreEqual(0,b.Clearance(8,0));}
  [Test] public void ReturnResumesAfterTerritoryIsRestored(){var b=new Board(16);var p=new BotPlanner(16);Assert.IsFalse(p.TryReturn(b,1,7,8,out _,out _));b.Seed(1,11,8,1);Assert.IsTrue(p.TryReturn(b,1,7,8,out int x,out int y));Assert.AreEqual(8,x);Assert.AreEqual(8,y);b.Remove(1);Assert.IsFalse(p.TryReturn(b,1,7,8,out _,out _));}
  [Test] public void RepeatedSamplesPreserveExpansionTarget(){var b=new Board(24);b.Seed(1,12,12,2);var p=new BotPlanner(24);Assert.IsTrue(p.TryExpansion(b,1,12.5,12.5,0,8,out double x,out double y));Assert.IsTrue(p.TryExpansion(b,1,12.5,12.5,0,8,out double xx,out double yy));Assert.AreEqual(x,xx);Assert.AreEqual(y,yy);Assert.IsTrue(b.Inside((int)x,(int)y));}
  [Test] public void InterceptIgnoresRivalOnOwnLand(){var b=new Board(32);b.Seed(2,15,8,0);b.Trail(10,8,2);Assert.IsFalse(BotIntercept.TryChoose(b,1,8.5,8.5,12,8,11,new[]{new RivalMotion(2,15.5,8.5,0,0)},out _,out _));}
 }
}
