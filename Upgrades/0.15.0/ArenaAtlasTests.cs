using NUnit.Framework;
using System.Collections.Generic;
namespace TramIO {
 public class ArenaAtlasTests {
  [Test] public void AllShapesAreAccessibleExactlyOnce(){var all=new HashSet<ArenaShape>();for(int r=0;r<ArenaAtlas.RegionCount;r++)foreach(var p in ArenaAtlas.Pins(r))Assert.IsTrue(all.Add(p.Shape));foreach(var a in ArenaAtlas.OtherShapes())Assert.IsTrue(all.Add(a));Assert.AreEqual(MatchRules.ShapeCount,all.Count);}
  [Test] public void AllPinsAreInsideTheirRegion(){for(int r=0;r<ArenaAtlas.RegionCount;r++){var b=ArenaAtlas.Bounds(r);foreach(var p in ArenaAtlas.Pins(r)){Assert.That(b.U(p.Lon),Is.InRange(0d,1d));Assert.That(b.V(p.Lat),Is.InRange(0d,1d));}}}
  [Test] public void NorthIsAboveSouth(){var b=ArenaAtlas.Bounds(0);Assert.Less(b.V(60),b.V(-30));}
  [Test] public void MapMaskHasExpectedSize(){Assert.AreEqual(180*90/8,ArenaAtlas.LandMask().Length);}
 }
}
