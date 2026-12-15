using System;
using NUnit.Framework;
namespace TramIO {
 public class CaptureValidationTests {
  [TestCase(0)][TestCase(7)][TestCase(-1)]
  public void InvalidSingleParticipantCannotModifyBoard(int id){
   var board=new Board(12);board.Seed(1,4,4,1);board.Trail(7,7,2);
   Assert.Throws<ArgumentOutOfRangeException>(()=>board.CaptureTogether(new[]{id},1));
   Assert.AreEqual(9,board.Count(1));Assert.AreEqual(2,board.TrailAt(7,7));Assert.AreEqual(0,board.Count(id==0?7:id));
  }
  [TestCase(-1)][TestCase(2)][TestCase(7)]
  public void RejectsCountOutsideSuppliedBuffer(int count){
   var board=new Board(12);board.Trail(4,4,1);
   Assert.Throws<ArgumentOutOfRangeException>(()=>board.CaptureTogether(new[]{1},count));
   Assert.AreEqual(1,board.TrailAt(4,4));
  }
  [Test] public void DuplicateClosingParticipantRejected(){
   var board=new Board(12);board.Trail(4,4,1);
   Assert.Throws<ArgumentException>(()=>board.CaptureTogether(new[]{1,1},2));
   Assert.AreEqual(1,board.TrailAt(4,4));
  }
  [Test] public void MissingParticipantBufferRejected(){
   var board=new Board(12);Assert.Throws<ArgumentNullException>(()=>board.CaptureTogether(null,1));
  }
  [Test] public void EmptyBatchIsNoOp(){
   var board=new Board(12);board.Trail(4,4,1);var cuts=board.CaptureTogether(null,0);
   Assert.IsFalse(cuts.Dead(1));Assert.AreEqual(1,board.TrailAt(4,4));
  }
 }
}
