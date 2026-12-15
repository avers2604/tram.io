using NUnit.Framework;
namespace TramIO {
 public class FeedbackTests {
  [TestCase(0,false)][TestCase(1,true)][TestCase(2,true)][TestCase(-1,true)] public void SavedSwitchZeroOnlyDisables(int v,bool expected){Assert.AreEqual(expected,FeedbackRules.Enabled(v));}
  [Test] public void RivalCaptureDoesNotPlayPlayerSound(){Assert.IsFalse(FeedbackRules.ForPlayer(FeedbackKind.Capture,2,0));}
  [Test] public void PlayerEliminationByRivalIsAudible(){Assert.IsTrue(FeedbackRules.ForPlayer(FeedbackKind.Elimination,3,1));}
  [Test] public void PlayerKillIsAudible(){Assert.IsTrue(FeedbackRules.ForPlayer(FeedbackKind.Elimination,1,3));}
  [Test] public void RivalKillDoesNotPlayPlayerSound(){Assert.IsFalse(FeedbackRules.ForPlayer(FeedbackKind.Elimination,2,3));}
  [Test] public void PlayerPickupIsAudible(){Assert.IsTrue(FeedbackRules.ForPlayer(FeedbackKind.Pickup,1,0));}
  [Test] public void CooldownAllowsFirstEventAndRejectsRapidRepeat(){var g=new FeedbackGate();Assert.IsTrue(g.Try(0,.35f));Assert.IsFalse(g.Try(.1f,.35f));Assert.IsTrue(g.Try(.4f,.35f));}
  [Test] public void ResetAllowsNewMatchAtTimeZero(){var g=new FeedbackGate();g.Try(50,1);g.Reset();Assert.IsTrue(g.Try(0,1));}
  [TestCase(FeedbackKind.Capture)][TestCase(FeedbackKind.Elimination)][TestCase(FeedbackKind.Pickup)] public void RingLifetimeIsPositiveAndBounded(FeedbackKind k){Assert.That(FeedbackRules.Duration(k),Is.InRange(.1f,2f));}
 }
}
