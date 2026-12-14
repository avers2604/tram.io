using NUnit.Framework;
namespace TramIO {
 public class UiPresentationTests {
  [Test] public void ReducedMotionIsImmediate(){Assert.AreEqual(1f,UiPresentation.MenuOpacity(0,true));Assert.AreEqual(1f,UiPresentation.PreviewScale(0,true));Assert.AreEqual(0f,UiPresentation.PreviewDegrees(.1f,true));Assert.AreEqual(0f,UiPresentation.ButtonFade(true));}
  [Test] public void RegularMotionMatchesExistingGarage(){Assert.AreEqual(GarageMotion.Opacity(.09),UiPresentation.MenuOpacity(.09,false));Assert.AreEqual(GarageMotion.Scale(.16),UiPresentation.PreviewScale(.16,false));Assert.AreEqual(2.2f,UiPresentation.PreviewDegrees(.1f,false),1e-5);Assert.AreEqual(.08f,UiPresentation.ButtonFade(false));}
  [Test] public void HeadingThreshold(){Assert.IsFalse(UiPresentation.Heading(21));Assert.IsTrue(UiPresentation.Heading(22));}
  [Test] public void ReducedMeterSnapsToTarget(){var meter=new UiMeterMotion();meter.Tick(.2f,.016f,true);Assert.AreEqual(.9f,meter.Tick(.9f,.016f,true));}
 }
}
