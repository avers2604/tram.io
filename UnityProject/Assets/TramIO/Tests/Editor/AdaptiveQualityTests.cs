using NUnit.Framework;
namespace TramIO {
 public class AdaptiveQualityTests {
  static void Run(AdaptiveQuality p,int fps,int seconds){for(int i=0;i<fps*seconds;i++)p.Sample(1d/fps);}
  [Test] public void SustainedLowFpsReducesQuality(){var p=new AdaptiveQuality();Run(p,30,8);Assert.AreEqual(1,p.Tier);Run(p,30,15);Assert.AreEqual(2,p.Tier);}
  [Test] public void RecoveryRequiresSustainedHeadroom(){var p=new AdaptiveQuality();Run(p,30,23);Run(p,60,12);Assert.AreEqual(2,p.Tier);Run(p,60,40);Assert.AreEqual(0,p.Tier);}
  [Test] public void NeutralFpsDoesNotOscillate(){var p=new AdaptiveQuality();Run(p,30,8);Run(p,52,180);Assert.AreEqual(1,p.Tier);}
  [Test] public void InvalidSampleResetsWindow(){var p=new AdaptiveQuality();Run(p,30,3);p.Sample(4);p.Sample(double.NaN);Run(p,60,10);Assert.AreEqual(0,p.Tier);}
  [Test] public void ResetPreservesCurrentTier(){var p=new AdaptiveQuality();Run(p,30,8);p.ResetSamples();Run(p,30,1);Assert.AreEqual(1,p.Tier);}
  [Test] public void RenderScalesDecrease(){Assert.AreEqual(1f,AdaptiveQuality.Scale(0));Assert.AreEqual(.85f,AdaptiveQuality.Scale(1));Assert.AreEqual(.7f,AdaptiveQuality.Scale(2));}
 }
}
