using NUnit.Framework;
namespace TramIO {
 public class ReplayPresentationTests {
  static ReplayFrame Frame(float t,float x,float y,bool alive=true){var r=new ReplayRider[6];r[0]=new ReplayRider(x,y,alive);return new ReplayFrame(t,new byte[0],r);}
  [Test] public void TrailsAndOceanAreDistinct(){Assert.AreEqual(-1,ReplayPresentation.Kind(255));Assert.AreEqual(0,ReplayPresentation.Kind(0));Assert.AreEqual(3,ReplayPresentation.Kind(3));Assert.AreEqual(8,ReplayPresentation.Kind((byte)(3|2<<3)));}
  [Test] public void RunsCoverEachCellExactlyOnce(){var cells=new byte[]{1,1,255,0,16,16};var seen=new int[6];ReplayPresentation.Visit(cells,3,2,p=>{if(p.Wall)return;for(int y=p.Y;y<p.EndY;y++)for(int x=p.X;x<p.EndX;x++){seen[y*3+x]++;Assert.AreEqual(ReplayPresentation.Kind(cells[y*3+x]),p.Kind);}});for(int i=0;i<6;i++)Assert.AreEqual(cells[i]==255?0:1,seen[i]);}
  [Test] public void SharedLevelEdgeHasNoWall(){int walls=0;ReplayPresentation.Visit(new byte[]{1,2},2,1,p=>{if(p.Wall)walls++;});Assert.AreEqual(6,walls);}
  [Test] public void HigherLevelHasOneInternalWall(){int walls=0;ReplayPresentation.Visit(new byte[]{1,0},2,1,p=>{if(p.Wall)walls++;});Assert.AreEqual(7,walls);}
  [Test] public void MidpointInterpolatesAndRebuildsHead(){var frames=new[]{Frame(0,10,10),Frame(.25f,12,10)};var path=new MotionHistory(32);var p=ReplayPresentation.Pose(frames,0,.125f,0,path,100,200);Assert.IsTrue(p.Alive);Assert.AreEqual(11,p.X);Assert.AreEqual(10,p.Y);Assert.AreEqual(111,path.Sample(0).X,1e-8);Assert.AreEqual(210,path.Sample(0).Y,1e-8);}
  [Test] public void DoesNotInterpolateAcrossRespawnOrDeath(){var path=new MotionHistory(32);var a=Frame(0,10,10);foreach(var b in new[]{Frame(.25f,80,80),Frame(.25f,12,10,false),Frame(2,12,10)}){Assert.IsFalse(ReplayPresentation.Continuous(a,b,0));Assert.AreEqual(10,ReplayPresentation.Pose(new[]{a,b},0,.125f,0,path).X);}Assert.IsFalse(ReplayPresentation.Pose(new[]{a,Frame(.25f,10,10,false)},1,.25f,0,path).Alive);}
  [Test] public void SeekingReconstructsTheSameTail(){var frames=new[]{Frame(0,10,10),Frame(.25f,12,10),Frame(.5f,12,12)};var path=new MotionHistory(32);ReplayPresentation.Pose(frames,1,.375f,0,path);var a=path.Sample(1);ReplayPresentation.Pose(frames,2,.5f,0,path);ReplayPresentation.Pose(frames,1,.375f,0,path);var b=path.Sample(1);Assert.AreEqual(a.X,b.X,1e-8);Assert.AreEqual(a.Y,b.Y,1e-8);}
 }
}
