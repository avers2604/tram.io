using NUnit.Framework;
namespace TramIO {
 public class AtlasCountriesTests {
  [Test] public void MaskHasExpectedDimensions(){Assert.AreEqual(360*180,AtlasCountries.Decode().Length);}
  [TestCase(ArenaShape.Brazil,30,-52,-12)][TestCase(ArenaShape.Italy,142,12,42)][TestCase(ArenaShape.Japan,156,138,37)][TestCase(ArenaShape.SouthKorea,97,127,36)][TestCase(ArenaShape.Madagascar,79,47,-20)] public void CountryPinMatchesMask(ArenaShape shape,int id,int lon,int lat){Assert.AreEqual(id,AtlasCountries.IdFor(shape));Assert.AreEqual(id,AtlasCountries.Cell(AtlasCountries.Decode(),lon+180,lat+90));}
  [Test] public void ContinentsDoNotPaintIndividualCountries(){Assert.AreEqual(0,AtlasCountries.IdFor(ArenaShape.Africa));Assert.AreEqual(0,AtlasCountries.IdFor(ArenaShape.SouthAmerica));var flags=AtlasCountries.Completed(s=>s==ArenaShape.Africa?100:0);for(int i=1;i<flags.Length;i++)Assert.IsFalse(flags[i]);}
  [Test] public void ProgressColorsOnlyEligibleCountry(){var flags=AtlasCountries.Completed(s=>s==ArenaShape.Brazil?90:s==ArenaShape.Italy?89.99f:float.NaN);Assert.IsTrue(flags[30]);Assert.IsFalse(flags[142]);Assert.IsFalse(flags[0]);}
  [Test] public void InvalidRecordDoesNotComplete(){var flags=AtlasCountries.Completed(s=>float.PositiveInfinity);foreach(var b in flags)Assert.IsFalse(b);}
  [Test] public void SampleWrapsLongitudeAndClampsLatitude(){var d=AtlasCountries.Decode();Assert.AreEqual(AtlasCountries.Cell(d,0,90),AtlasCountries.Cell(d,360,90));Assert.AreEqual(AtlasCountries.Cell(d,50,0),AtlasCountries.Cell(d,50,-2));}
 }
}
