using NUnit.Framework;
namespace TramIO {
 public class ContourTilesTests {
  [TestCase(0,0)][TestCase(1,1)][TestCase(3,1)][TestCase(5,2)][TestCase(7,1)][TestCase(10,2)][TestCase(15,1)]
  public void ComponentsRespectFourConnectedOwnership(int mask,int count){Assert.AreEqual(count,ContourTiles.For(mask).Length);}
  [Test] public void AllPolygonsWindClockwiseAndStayInTile(){for(int m=0;m<16;m++)foreach(var p in ContourTiles.For(m)){double area=0;for(int i=0;i<p.Length;i++){var a=p[i];var b=p[(i+1)%p.Length];Assert.That(a.X,Is.InRange(0f,1f));Assert.That(a.Y,Is.InRange(0f,1f));area+=a.X*b.Y-b.X*a.Y;}Assert.Less(area,0);}}
  [Test] public void SingleAndTripleMasksComplementEachOther(){for(int i=0;i<4;i++){var a=ContourTiles.For(1<<i)[0];var b=ContourTiles.For(15^(1<<i))[0];Assert.AreEqual(1,Area(a)+Area(b),.00001);}}
  [Test] public void OppositeCornersStaySeparated(){Assert.Less(Area(ContourTiles.For(5)[0])+Area(ContourTiles.For(5)[1]),.5);}
  [Test] public void FanTrianglesAreNonnegative(){for(int m=1;m<16;m++)foreach(var p in ContourTiles.For(m))for(int j=1;j<p.Length-1;j++){var a=p[0];var b=p[j];var c=p[j+1];Assert.LessOrEqual((b.X-a.X)*(c.Y-a.Y)-(b.Y-a.Y)*(c.X-a.X),.000001);}}
  static double Area(ContourPoint[] p){double s=0;for(int i=0;i<p.Length;i++){var a=p[i];var b=p[(i+1)%p.Length];s+=a.X*b.Y-b.X*a.Y;}return -s/2;}
 }
}
