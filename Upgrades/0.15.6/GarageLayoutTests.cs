using NUnit.Framework;
namespace TramIO {
 public class GarageLayoutTests {
  [TestCase(430,780)][TestCase(430,1000)][TestCase(1200,780)]
  public void PanelsFitAndDoNotOverlap(float w,float h){var p=new GarageLayout(w,h);var boxes=new[]{p.Header,p.Record,p.Navigation,p.Options,p.Fleet,p.Arena,p.Start};for(int i=0;i<boxes.Length;i++){Assert.IsTrue(boxes[i].Fits(w,h));for(int j=i+1;j<boxes.Length;j++)Assert.IsFalse(boxes[i].Overlaps(boxes[j]));}Assert.GreaterOrEqual(p.Fleet.Y-238,264);}
  [Test] public void ModelAnimationEndsAtFullScale(){Assert.AreEqual(.82f,GarageMotion.Scale(0),.00001f);Assert.AreEqual(1,GarageMotion.Scale(GarageMotion.Duration),.00001f);Assert.AreEqual(1,GarageMotion.Scale(100),.00001f);}
  [Test] public void MenuOpacityIsBounded(){Assert.AreEqual(0,GarageMotion.Opacity(-1));Assert.AreEqual(1,GarageMotion.Opacity(1));Assert.That(GarageMotion.Opacity(.09),Is.InRange(0f,1f));}
  [Test] public void AllTramsCanBeSelectedWithoutUnlocks(){var session=new GarageSession(1);for(int i=1;i<=TramCatalog.Count;i++){Assert.IsTrue(session.Select(i));Assert.AreEqual(i,session.Selected);}}
 }
}
