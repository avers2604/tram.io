using System;
namespace TramIO {
 // Owns snapshot storage until Finish transfers it to the encoder. Never mutate published frames.
 public sealed class ReplayRecorder {
  sealed class Slot {public float Time;public readonly byte[] Cells;public readonly ReplayRider[] Riders=new ReplayRider[6];public Slot(int cells){Cells=new byte[cells];}}
  readonly Slot[] slots;int start,count,grid;bool finished;
  public ReplayRecorder(int capacity=ReplayBuffer.Capacity){if(capacity<1||capacity>ReplayBuffer.Capacity)throw new ArgumentOutOfRangeException(nameof(capacity));slots=new Slot[capacity];}
  public void Capture(float time,Board board,ReplayRider[] riders){
   if(finished)throw new InvalidOperationException("Recording finished");
   if(board==null||riders==null||riders.Length!=6||float.IsNaN(time)||float.IsInfinity(time)||time<0)throw new ArgumentException("Invalid replay frame");
   if(grid!=0&&grid!=board.Size)throw new ArgumentException("Grid changed");
   int last=(start+count+slots.Length-1)%slots.Length;if(count>0&&time<slots[last].Time)throw new ArgumentException("Time reversal");
   bool same=count>0&&time==slots[last].Time;int i=same?last:(start+count)%slots.Length;
   var slot=slots[i]??new Slot(checked(board.Size*board.Size));ReplayFrame.FillCells(board,slot.Cells);Array.Copy(riders,slot.Riders,6);slot.Time=time;slots[i]=slot;grid=board.Size;
   if(!same){if(count==slots.Length)start=(start+1)%slots.Length;else count++;}
  }
  public ReplayFrame[] Finish(){if(finished)throw new InvalidOperationException("Recording finished");finished=true;var result=new ReplayFrame[count];for(int i=0;i<count;i++){var slot=slots[(start+i)%slots.Length];result[i]=new ReplayFrame(slot.Time,slot.Cells,slot.Riders);}Array.Clear(slots,0,slots.Length);return result;}
 }
}
