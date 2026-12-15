using NUnit.Framework;
namespace TramIO {
 public class GarageSessionTests {
  [TestCase(-1,1)] [TestCase(0,1)] [TestCase(6,6)] [TestCase(7,1)]
  public void InvalidSavedSelectionFallsBackToFirst(int saved,int expected){Assert.That(new GarageSession(saved).Selected,Is.EqualTo(expected));}
  [Test] public void AllTramsCanBeSelectedWithoutUnlocking(){var s=new GarageSession(1);for(int i=1;i<=TramCatalog.Count;i++){Assert.That(s.Select(i),Is.True);Assert.That(s.Selected,Is.EqualTo(i));}}
  [Test] public void PreviousWrapsFromFirstToLast(){var s=new GarageSession(1);s.Cycle(-1);Assert.That(s.Selected,Is.EqualTo(TramCatalog.Count));}
  [Test] public void NextWrapsFromLastToFirst(){var s=new GarageSession(TramCatalog.Count);s.Cycle(1);Assert.That(s.Selected,Is.EqualTo(1));}
  [Test] public void InvalidSelectionDoesNotChangeCurrent(){var s=new GarageSession(3);Assert.That(s.Select(99),Is.False);Assert.That(s.Selected,Is.EqualTo(3));}
  [Test] public void SimulationOnlyRunsDuringMatch(){var s=new GarageSession(1);Assert.That(s.IsRunning,Is.False);Assert.That(s.Start(),Is.True);Assert.That(s.IsRunning,Is.True);Assert.That(s.Pause(),Is.True);Assert.That(s.IsRunning,Is.False);Assert.That(s.Resume(),Is.True);Assert.That(s.IsRunning,Is.True);Assert.That(s.Finish(),Is.True);Assert.That(s.IsRunning,Is.False);}
  [Test] public void CannotChangeTramDuringMatch(){var s=new GarageSession(2);s.Start();Assert.That(s.Select(4),Is.False);Assert.That(s.Cycle(1),Is.False);Assert.That(s.Selected,Is.EqualTo(2));}
  [Test] public void CannotResumeFinishedMatch(){var s=new GarageSession(1);s.Start();s.Finish();Assert.That(s.Resume(),Is.False);Assert.That(s.Mode,Is.EqualTo(SessionMode.Result));}
  [Test] public void RetryKeepsTram(){var s=new GarageSession(4);s.Start();s.Finish();Assert.That(s.Start(),Is.True);Assert.That(s.Selected,Is.EqualTo(4));}
  [Test] public void ReturnToGaragePreservesTramAndEnablesSelection(){var s=new GarageSession(4);s.Start();s.Pause();s.Garage();Assert.That(s.Selected,Is.EqualTo(4));Assert.That(s.Select(2),Is.True);}
  [Test] public void CannotStartDuplicateMatch(){var s=new GarageSession(1);s.Start();Assert.That(s.Start(),Is.False);}
  [TestCase(1)] [TestCase(3)] [TestCase(6)]
  public void FleetAssignmentIsUniqueAndStartsWithPlayer(int id){var s=new GarageSession(id);var seen=new System.Collections.Generic.HashSet<int>();for(int slot=0;slot<TramCatalog.Count;slot++)Assert.That(seen.Add(s.TramForSlot(slot)),Is.True);Assert.That(s.TramForSlot(0),Is.EqualTo(id));}
  [Test] public void InvalidSlotIsRejected(){var s=new GarageSession(2);Assert.Throws<System.ArgumentOutOfRangeException>(()=>s.TramForSlot(TramCatalog.Count));}
  [TestCase(1,"ЛВС-86К")] [TestCase(4,"Поларис")] [TestCase(6,"ЛМ-99")]
  public void LocalizedNamesMatchSelection(int id,string name){Assert.That(GarageSession.DisplayName(id),Is.EqualTo(name));}
 }
}
