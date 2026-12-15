using NUnit.Framework;
namespace TramIO {
 public class VisualBoardTests {
  [Test] public void IsolatedCellRoundsAllCorners(){var b=new Board(9);b.Seed(1,4,4,0);Assert.AreEqual(15,VisualBoard.Corners(b,1,4,4));}
  [Test] public void SharedEdgeDoesNotRoundItsEndpoints(){var b=new Board(9);b.Seed(1,4,4,0);b.Seed(1,5,4,0);Assert.AreEqual(3,VisualBoard.Corners(b,1,4,4));}
  [Test] public void FullySurroundedCellIsFlat(){var b=new Board(9);b.Seed(1,4,4,1);Assert.AreEqual(0,VisualBoard.Corners(b,1,4,4));}
  [Test] public void AdjacentEnemyDoesNotCountAsOwn(){var b=new Board(9);b.Seed(1,4,4,0);b.Seed(2,5,4,0);Assert.AreEqual(15,VisualBoard.Corners(b,1,4,4));}
  [Test] public void EdgeOfMapHasExposedCorners(){var b=new Board(9);b.Seed(1,0,0,0);Assert.AreEqual(15,VisualBoard.Corners(b,1,0,0));}
  [Test] public void TrailDoesNotChangeOwnedContour(){var b=new Board(9);b.Seed(1,4,4,0);b.Trail(5,4,1);Assert.AreEqual(15,VisualBoard.Corners(b,1,4,4));}
 }
}
