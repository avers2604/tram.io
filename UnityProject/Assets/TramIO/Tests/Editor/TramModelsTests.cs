using NUnit.Framework;
namespace TramIO {
 public class TramModelsTests {
  [TestCase(1,2)] [TestCase(2,2)] [TestCase(3,1)] [TestCase(4,3)] [TestCase(5,1)] [TestCase(6,1)]
  public void FleetHasExpectedSectionCount(int id,int sections){Assert.AreEqual(sections,TramCatalog.Get(id).Sections);}
  [Test] public void InvalidModelFallsBackToDefault(){Assert.AreEqual(1,TramCatalog.Get(0).Id);Assert.AreEqual(1,TramCatalog.Get(999).Id);}
  [Test] public void SeedSuppliesPoseBehindHead(){var h=new MotionHistory(32);h.Reset(10,20,0,1);var p=h.Sample(2);Assert.AreEqual(10,p.X,.001);Assert.AreEqual(18,p.Y,.001);}
  [Test] public void PoseFollowsArcLengthAroundCorner(){var h=new MotionHistory(32);h.Reset(0,0,1,0);h.Push(1,0);h.Push(1,1);var p=h.Sample(1.5);Assert.AreEqual(.5,p.X,.001);Assert.AreEqual(0,p.Y,.001);}
  [Test] public void DuplicatePositionDoesNotConsumeHistory(){var h=new MotionHistory(4);h.Reset(0,0,1,0);h.Push(1,0);for(int i=0;i<30;i++)h.Push(1,0);Assert.AreEqual(0,h.Sample(1).X,.001);}
  [Test] public void HistoryWrapsAndReturnsRecentPosition(){var h=new MotionHistory(4);h.Reset(0,0,1,0);for(int i=1;i<=20;i++)h.Push(i,0);Assert.AreEqual(18.5,h.Sample(1.5).X,.001);}
  [Test] public void OverlongDistanceClampsToOldestPoint(){var h=new MotionHistory(4);h.Reset(0,0,1,0);for(int i=1;i<=20;i++)h.Push(i,0);Assert.AreEqual(17,h.Sample(100).X,.001);}
  [Test] public void ResetClearsPreviousMatch(){var h=new MotionHistory(16);h.Reset(0,0,1,0);h.Push(1,1);h.Reset(40,40,0,1);Assert.AreEqual(40,h.Sample(1).X,.001);Assert.AreEqual(39,h.Sample(1).Y,.001);}
 }
}
