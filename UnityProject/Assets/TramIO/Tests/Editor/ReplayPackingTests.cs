using System;
using NUnit.Framework;
namespace TramIO {
 public class ReplayPackingTests {
  [Test] public void PackingMatchesPublicCellAccess(){var m=new bool[64];for(int i=0;i<64;i++)m[i]=i%5!=0;var b=new Board(8,m);for(int y=0;y<8;y++)for(int x=0;x<8;x++){b.Seed((x+y)%7,x,y,0);b.Trail(x,y,(x*3+y)%7);}var result=new byte[64];b.CopyReplayCells(result);for(int i=0;i<64;i++)Assert.AreEqual(m[i]?(byte)(b.Owner(i%8,i/8)|(b.TrailAt(i%8,i/8)<<3)):(byte)255,result[i]);}
  [Test] public void RawExportIsDetached(){var b=new Board(8);b.Seed(2,3,3,0);b.Trail(3,3,4);var o=new int[64];var t=new int[64];var m=new byte[64];b.CopyReplayInputs(o,t,m);Assert.AreEqual(2,o[27]);Assert.AreEqual(4,t[27]);Assert.AreEqual(1,m[27]);o[27]=6;Assert.AreEqual(2,b.Owner(3,3));}
  [Test] public void InvalidOwnerOrTrailRejected(){var b=new Board(8);var dst=new byte[64];b.Trail(3,3,7);Assert.Throws<ArgumentException>(()=>b.CopyReplayCells(dst));b.Trail(3,3,0);b.Seed(-1,3,3,0);Assert.Throws<ArgumentException>(()=>b.CopyReplayCells(dst));}
  [Test] public void RejectsWrongBufferLength(){var b=new Board(8);Assert.Throws<ArgumentException>(()=>b.CopyReplayCells(new byte[63]));Assert.Throws<ArgumentException>(()=>b.CopyReplayInputs(new int[64],new int[63],new byte[64]));}
 }
}
