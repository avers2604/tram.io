using NUnit.Framework;
namespace TramIO {
 public class FrameDiagnosticsTests {
  [TestCase(20)][TestCase(30)][TestCase(60)] public void ConstantRate(int fps){var w=new FrameDiagnostics();for(int i=0;i<fps*2;i++)if(w.Sample(1d/fps,out var r)){Assert.AreEqual(fps,r.Fps,1e-8);Assert.AreEqual(1000d/fps,r.MeanMs,1e-8);Assert.AreEqual(fps<30,r.SlowFrames>0);return;}Assert.Fail("No report");}
  [Test] public void InvalidSampleClearsWindow(){var w=new FrameDiagnostics();Assert.IsFalse(w.Sample(.75,out _));Assert.IsFalse(w.Sample(double.NaN,out _));Assert.IsFalse(w.Sample(.5,out _));Assert.IsTrue(w.Sample(.5,out var r));Assert.AreEqual(2,r.Fps);Assert.AreEqual(2,r.SlowFrames);}
  [Test] public void LongFrameIsReported(){var w=new FrameDiagnostics();Assert.IsTrue(w.Sample(1.5,out var r));Assert.AreEqual(1500,r.MaxMs);Assert.AreEqual(1,r.SlowFrames);}
 }
}
