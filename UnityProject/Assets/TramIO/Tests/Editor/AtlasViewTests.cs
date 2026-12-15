using NUnit.Framework;
namespace TramIO {
 public class AtlasViewTests {
  [TestCase(1.0)][TestCase(2.1)][TestCase(2.3)] public void FitKeepsRegionAndAspect(double aspect){for(int i=0;i<ArenaAtlas.RegionCount;i++){var r=ArenaAtlas.Bounds(i);var v=AtlasView.Fit(r,aspect);Assert.AreEqual(aspect,v.Width/v.Height,1e-8);Assert.LessOrEqual(v.West,r.West+1e-8);Assert.GreaterOrEqual(v.East,r.East-1e-8);Assert.LessOrEqual(v.South,r.South+1e-8);Assert.GreaterOrEqual(v.North,r.North-1e-8);}}
  [Test] public void ZoomKeepsAnchorWhenUnclamped(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2.1);var b=a.Zoom(.75,.3,.6);Assert.AreEqual(a.Longitude(.3),b.Longitude(.3),1e-8);Assert.AreEqual(a.Latitude(.6),b.Latitude(.6),1e-8);}
  [Test] public void PanCannotLeaveWorld(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2.1).Pan(100,-100);Assert.GreaterOrEqual(a.West,-180-1e-8);Assert.GreaterOrEqual(a.South,-90-1e-8);Assert.LessOrEqual(a.East,180+1e-8);Assert.LessOrEqual(a.North,90+1e-8);}
  [Test] public void DragMovesContentWithFinger(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2.1);var b=a.Pan(.1,.1);Assert.Less(b.CenterLon,a.CenterLon);Assert.Greater(b.CenterLat,a.CenterLat);}
  [Test] public void ZoomIsBounded(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2.1);for(int i=0;i<100;i++)a=a.Zoom(.5,.5,.5);Assert.AreEqual(8,a.Height,1e-8);for(int i=0;i<100;i++)a=a.Zoom(2,.5,.5);Assert.LessOrEqual(a.Width,360+1e-8);Assert.LessOrEqual(a.Height,180+1e-8);}
  [Test] public void TransitionConverges(){var a=AtlasView.Fit(ArenaAtlas.Bounds(1),2.1);var b=AtlasView.Fit(ArenaAtlas.Bounds(3),2.1);for(int i=0;i<120;i++)a=a.Blend(b,1.0/60);Assert.AreEqual(b.CenterLon,a.CenterLon,.001);Assert.AreEqual(b.CenterLat,a.CenterLat,.001);Assert.AreEqual(b.Height,a.Height,.001);}
 }
}
