using System;
namespace TramIO {
 // Only cell entries are submitted. Staying in a cell is not a new trail crossing.
 public readonly struct CellMove {
  public readonly int Id,X,Y; public readonly bool BoundaryDeath;
  public CellMove(int id,int x,int y,bool boundaryDeath=false){Id=id;X=x;Y=y;BoundaryDeath=boundaryDeath;}
 }
 public sealed class CollisionBatch {
  readonly bool[] dead; readonly int[] actor;
  public CollisionBatch(int participants){dead=new bool[participants+1];actor=new int[participants+1];}
  public bool Dead(int id)=>dead[id];
  public int Actor(int id)=>actor[id];
  public void Clear(){Array.Clear(dead,0,dead.Length);Array.Clear(actor,0,actor.Length);}
  // Multiple causes or attackers: elimination counts once, no arbitrary kill credit.
  public void Mark(int victim,int attacker){if(victim<=0||victim>=dead.Length)return;if(!dead[victim]){dead[victim]=true;actor[victim]=attacker;}else if(actor[victim]!=attacker)actor[victim]=0;}
  public void Resolve(Board board,CellMove[] moves)=>Resolve(board,moves,moves.Length);
  public void Resolve(Board board,CellMove[] moves,int count){
   Clear();
   for(int i=0;i<count;i++){
    var m=moves[i];if(m.BoundaryDeath||!board.Inside(m.X,m.Y)){Mark(m.Id,0);continue;}
    int crossed=board.TrailAt(m.X,m.Y);if(crossed!=0)Mark(crossed,crossed==m.Id?0:m.Id);
   }
   // Two entrants trying to lay a fresh trail in the same cell cannot overwrite each other.
   for(int i=0;i<count;i++){
    var a=moves[i];if(a.BoundaryDeath||!board.Inside(a.X,a.Y)||board.Owner(a.X,a.Y)==a.Id)continue;
    for(int j=i+1;j<count;j++){
     var b=moves[j];if(b.BoundaryDeath||a.Id==b.Id||a.X!=b.X||a.Y!=b.Y||board.Owner(b.X,b.Y)==b.Id)continue;
     Mark(a.Id,b.Id);Mark(b.Id,a.Id);
    }
   }
  }
 }
 public enum StepResult { Continue, Win, Loss, Draw }
 public static class StepOutcome {
  public static StepResult Evaluate(bool playerAlive,int live,PlayMode mode){
   if(mode==PlayMode.Observer)return StepResult.Continue;
   if(!playerAlive)return live==0?StepResult.Draw:StepResult.Loss;
   return live==1&&ExtendedRules.EndOnLast(mode)?StepResult.Win:StepResult.Continue;
  }
 }
}
