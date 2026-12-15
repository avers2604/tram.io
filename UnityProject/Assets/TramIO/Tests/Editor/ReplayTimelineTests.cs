using NUnit.Framework;
namespace TramIO {
 public class ReplayTimelineTests {
  static ReplayFrame[] Frames(params float[] times){var f=new ReplayFrame[times.Length];for(int i=0;i<f.Length;i++)f[i]=new ReplayFrame(times[i],null,null);return f;}
  [Test] public void StepFromExactSnapshot(){var f=Frames(5,5.25f,5.5f);Assert.AreEqual(5,ReplayTimeline.Step(f,5.25f,-1));Assert.AreEqual(5.5f,ReplayTimeline.Step(f,5.25f,1));}
  [Test] public void StepFromBetweenSnapshots(){var f=Frames(5,5.25f,5.5f);Assert.AreEqual(5.25f,ReplayTimeline.Step(f,5.4f,-1));Assert.AreEqual(5.5f,ReplayTimeline.Step(f,5.4f,1));}
  [Test] public void StepClampsAndHandlesSingleSnapshot(){var f=Frames(3,4);Assert.AreEqual(3,ReplayTimeline.Step(f,3,-1));Assert.AreEqual(3,ReplayTimeline.Step(f,2,1));Assert.AreEqual(4,ReplayTimeline.Step(f,4,1));Assert.AreEqual(7,ReplayTimeline.Step(Frames(7),7,1));}
  [Test] public void SpeedCycleIncludesSlowMotion(){float s=1;foreach(float expected in new[]{2f,4f,.25f,.5f,1f}){s=ReplayTimeline.NextSpeed(s);Assert.AreEqual(expected,s);}Assert.AreEqual(1,ReplayTimeline.NextSpeed(3));}
  [Test] public void ClockShowsHundredths(){Assert.AreEqual("01:02.25",ReplayTimeline.Clock(62.25f));Assert.AreEqual("00:00.00",ReplayTimeline.Clock(-1));}
 }
}
