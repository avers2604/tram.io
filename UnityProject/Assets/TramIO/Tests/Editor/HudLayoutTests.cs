using NUnit.Framework;
namespace TramIO {
 public class HudLayoutTests {
  [TestCase(430,780)][TestCase(430,930)][TestCase(500,780)][TestCase(1200,780)]
  public void MainPanelsDoNotOverlap(float w,float h){var p=new HudLayout(w,h);Assert.IsFalse(p.Top.Overlaps(p.Kills));Assert.IsFalse(p.Kills.Overlaps(p.Leaders));Assert.IsFalse(p.Map.Overlaps(p.Action));Assert.IsFalse(p.Map.Overlaps(p.Boost));Assert.IsFalse(p.Action.Overlaps(p.Boost));Assert.IsFalse(p.Boost.Overlaps(p.Timer));Assert.IsFalse(p.Map.Overlaps(p.Timer));Assert.IsFalse(p.Leaders.Overlaps(p.Timer));}
  [TestCase(430,780)][TestCase(430,1000)][TestCase(1200,780)]
  public void AllPanelsFit(float w,float h){var p=new HudLayout(w,h);foreach(var r in new[]{p.Top,p.Kills,p.Leaders,p.Map,p.Action,p.Boost,p.Timer,p.Combo,p.Dialog})Assert.IsTrue(r.Fits(w,h));}
  [Test] public void MapIsSquare(){var p=new HudLayout(430,780);Assert.AreEqual(p.Map.Width,p.Map.Height);}
  [Test] public void SteeringBandExcludesControls(){var p=new HudLayout(430,780);Assert.LessOrEqual(p.Leaders.Y+p.Leaders.Height,HudLayout.TopReserved);Assert.LessOrEqual(p.Combo.Y+p.Combo.Height,HudLayout.TopReserved);Assert.GreaterOrEqual(p.Timer.Y,780-HudLayout.BottomReserved);Assert.GreaterOrEqual(p.Map.Y,780-HudLayout.BottomReserved);}
 }
}
