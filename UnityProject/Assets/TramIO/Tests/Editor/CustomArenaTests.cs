using System;
using NUnit.Framework;
namespace TramIO {
 public class CustomArenaTests {
  static bool[] Square(){var mask=new bool[CustomArena.Size*CustomArena.Size];for(int y=8;y<88;y++)for(int x=8;x<88;x++)mask[y*96+x]=true;return mask;}
  [Test] public void SavedMaskRoundTrips(){var mask=Square();var code=CustomArena.Encode(mask);Assert.IsTrue(CustomArena.TryDecode(code,out var decoded));CollectionAssert.AreEqual(mask,decoded);Assert.AreEqual(CustomArena.Id(mask),CustomArena.Id(decoded));}
  [TestCase("")][TestCase("invalid!")][TestCase("TA1:AAAA")] public void RejectsBadCode(string code){Assert.IsFalse(CustomArena.TryDecode(code,out _));}
  [Test] public void BoardCopiesCustomMask(){var mask=Square();var board=new Board(96,mask);mask[20*96+20]=false;Assert.IsTrue(board.Inside(20,20));Assert.IsFalse(board.Inside(0,0));Assert.AreEqual(6400,board.PlayableCount);}
  [Test] public void AcceptsConnectedMapWithSixStarts(){Assert.AreEqual(CustomArenaError.None,CustomArena.Validate(Square()));}
  [Test] public void RejectsTooSmallMap(){Assert.AreEqual(CustomArenaError.TooSmall,CustomArena.Validate(new bool[96*96]));}
  [Test] public void RejectsDisconnectedIsland(){var mask=Square();mask[0]=true;Assert.AreEqual(CustomArenaError.Disconnected,CustomArena.Validate(mask));}
  [Test] public void RejectsNoRoomForStarts(){var mask=new bool[96*96];for(int y=0;y<96;y++)for(int x=0;x<96;x++)mask[y*96+x]=x%8<7||y==0;Assert.AreEqual(CustomArenaError.NoStarts,CustomArena.Validate(mask));}
  [Test] public void BrushMakesContinuousStrokeAndCanErase(){var mask=new bool[96*96];CustomArena.Stroke(mask,10,10,80,10,3,true);for(int x=10;x<=80;x++)Assert.IsTrue(mask[10*96+x]);CustomArena.Stroke(mask,45,10,45,10,4,false);Assert.IsFalse(mask[10*96+45]);}
  [Test] public void FitKeepsAspectAndCenters(){var mask=new bool[80*40];for(int y=10;y<30;y++)for(int x=10;x<70;x++)mask[y*80+x]=true;var fitted=CustomArena.Fit(mask,80,40);Assert.IsTrue(fitted[48*96+48]);Assert.IsFalse(fitted[5*96+48]);Assert.IsFalse(fitted[48*96]);Assert.IsTrue(fitted[48*96+5]);}
  [Test] public void CustomRecordIdChangesWithShape(){var a=Square();var b=Square();b[8*96+8]=false;Assert.AreNotEqual(CustomArena.Id(a),CustomArena.Id(b));}
  [Test] public void InvalidDimensionsAreRejected(){Assert.Throws<ArgumentException>(()=>new Board(96,new bool[5]));Assert.Throws<ArgumentException>(()=>CustomArena.Fit(new bool[2],2,2));}
 }
}
