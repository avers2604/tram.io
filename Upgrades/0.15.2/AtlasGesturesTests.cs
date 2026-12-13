using NUnit.Framework;
namespace TramIO {
 public class AtlasGesturesTests {
  [Test] public void PinchKeepsMovingMidpointAnchor(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2);var b=AtlasGestures.Pinch(a,.4,.6,.5,.5,100,150);Assert.AreEqual(a.Longitude(.4),b.Longitude(.5),1e-8);Assert.AreEqual(a.Latitude(.6),b.Latitude(.5),1e-8);Assert.Less(b.Height,a.Height);}
  [Test] public void CoincidentFingersDoNotChangeZoom(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2);var b=AtlasGestures.Pinch(a,.5,.5,.5,.5,0,50);Assert.AreEqual(a.Height,b.Height);}
  [Test] public void ExtremePinchRemainsBounded(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2);var b=AtlasGestures.Pinch(a,.5,.5,10,-10,100,1);Assert.LessOrEqual(b.East,180+1e-8);Assert.GreaterOrEqual(b.South,-90-1e-8);}
  [Test] public void AtlasProgressCountsOnlyGeographicalArenas(){var p=AtlasGestures.Progress(s=>s==ArenaShape.Italy?95:0);Assert.AreEqual(16,p.Total);Assert.AreEqual(1,p.Completed);Assert.AreEqual(95d/16,p.Mean,1e-8);}
  [Test] public void InvalidRecordsAreClamped(){var p=AtlasGestures.Progress(s=>s==ArenaShape.Italy?float.NaN:s==ArenaShape.France?200:-10);Assert.AreEqual(1,p.Completed);Assert.AreEqual(100d/16,p.Mean,1e-8);}
 }
}
