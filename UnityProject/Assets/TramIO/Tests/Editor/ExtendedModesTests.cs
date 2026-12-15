using NUnit.Framework;
using System.Linq;
namespace TramIO {
 public class ExtendedModesTests {
  [TestCase(PlayMode.Classic,true,true)][TestCase(PlayMode.Timed,true,false)][TestCase(PlayMode.Endless,false,false)][TestCase(PlayMode.Observer,true,false)]
  public void ModesRespectLastSurvivorAndAreaRules(PlayMode mode,bool last,bool area){Assert.AreEqual(last,ExtendedRules.EndOnLast(mode));Assert.AreEqual(area,ExtendedRules.EndOnArea(mode));}
  [Test] public void SafeRespawnNeverOverwritesOwnedLandOrTrail(){var b=new Board(24);b.Seed(1,6,6,3);b.Trail(17,17,1);Assert.IsFalse(ExtendedRules.SafeSpawn(b,6,6));Assert.IsFalse(ExtendedRules.SafeSpawn(b,17,17));Assert.IsTrue(ExtendedRules.SafeSpawn(b,17,6));Assert.IsFalse(ExtendedRules.SafeSpawn(b,2,2));}
  [Test] public void SpawnSearchRejectsBlockedBoard(){var b=new Board(16);b.Seed(1,8,8,20);Assert.IsFalse(ExtendedRules.TrySpawn(b,0,(x,y)=>true,out _,out _));}
  [Test] public void SpawnSearchRespectsRiderClearance(){var b=new Board(24);Assert.IsTrue(ExtendedRules.TrySpawn(b,0,(x,y)=>x>=14&&y>=14,out int x,out int y));Assert.GreaterOrEqual(x,14);Assert.GreaterOrEqual(y,14);}
  [Test] public void GalleryRetainsOldBestAfterRecentHistoryRollsOver(){var h=new LocalHistory();h.Add(new MatchEntry{peak=99});for(int i=0;i<30;i++)h.Add(new MatchEntry{peak=i});Assert.AreEqual(99,h.bestEntries[0].peak);Assert.IsFalse(h.entries.Any(e=>e.peak==99));Assert.AreEqual(20,h.bestEntries.Count);}
  [Test] public void GalleryMigratesOldHistoryWithoutDoubleCounting(){var h=new LocalHistory{matches=7};h.entries.Add(new MatchEntry{peak=50});h.entries.Add(new MatchEntry{peak=70});h.EnsureGallery();h.EnsureGallery();Assert.AreEqual(2,h.bestEntries.Count);Assert.AreEqual(70,h.bestEntries[0].peak);Assert.AreEqual(7,h.matches);}
  [Test] public void LibraryDeduplicatesAndKeepsDistinctMaps(){var a=Enumerable.Repeat(true,96*96).ToArray();var b=(bool[])a.Clone();b[0]=false;var l=new ArenaLibrary();Assert.IsTrue(l.Save(a,out string id));Assert.IsTrue(l.Save(a,out string again));Assert.AreEqual(id,again);Assert.IsTrue(l.Save(b,out string second));Assert.AreNotEqual(id,second);Assert.AreEqual(2,l.maps.Count);Assert.IsTrue(l.Remove(id));Assert.AreEqual(second,l.maps[0].id);}
  [Test] public void LibraryRejectsInvalidMasks(){var l=new ArenaLibrary();Assert.IsFalse(l.Save(new bool[96*96],out _));Assert.AreEqual(0,l.maps.Count);}
  [TestCase(-1,PlayMode.Classic)][TestCase(4,PlayMode.Classic)][TestCase(2,PlayMode.Endless)][TestCase(3,PlayMode.Observer)] public void SavedModeIsValidated(int value,PlayMode expected){Assert.AreEqual(expected,ExtendedRules.ModeFrom(value));}
  [Test] public void LibraryRestoresMaskAndRejectsMismatchedId(){var a=Enumerable.Repeat(true,96*96).ToArray();var l=new ArenaLibrary();Assert.IsTrue(l.Save(a,out string id));Assert.IsTrue(l.TryLoad(id,out var restored));CollectionAssert.AreEqual(a,restored);l.maps[0].code=CustomArena.Encode(new bool[96*96]);Assert.IsFalse(l.TryLoad(id,out _));}
  [Test] public void ObserverDoesNotRecordPlayerStats(){Assert.IsFalse(ExtendedRules.Records(PlayMode.Observer));Assert.IsTrue(ExtendedRules.Records(PlayMode.Endless));}
 }
}
