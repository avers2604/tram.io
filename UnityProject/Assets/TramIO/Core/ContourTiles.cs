using System;
using System.Collections.Generic;
namespace TramIO {
 public readonly struct ContourPoint {
  public readonly float X,Y;
  public ContourPoint(float x,float y){X=x;Y=y;}
 }
 // Visual-only marching squares. Corners are ordered clockwise in XZ.
 // Samples are cell centers; opposite corners deliberately remain disconnected.
 public static class ContourTiles {
  public const int ArcSteps=6;
  static readonly ContourPoint[] C={new ContourPoint(0,0),new ContourPoint(0,1),new ContourPoint(1,1),new ContourPoint(1,0)};
  static readonly ContourPoint[][][] Table=MakeTable();
  public static ContourPoint[][] For(int mask)=>Table[mask&15];
  static ContourPoint Mid(int a,int b)=>new ContourPoint((C[a].X+C[b].X)*.5f,(C[a].Y+C[b].Y)*.5f);
  static ContourPoint Arc(int corner,int step){int next=(corner+1)&3,prev=(corner+3)&3;if(step==0)return Mid(corner,next);if(step==ArcSteps)return Mid(corner,prev);var p=C[corner];double a=step*Math.PI/(2*ArcSteps);return new ContourPoint(p.X+.5f*(float)((C[next].X-p.X)*Math.Cos(a)+(C[prev].X-p.X)*Math.Sin(a)),p.Y+.5f*(float)((C[next].Y-p.Y)*Math.Cos(a)+(C[prev].Y-p.Y)*Math.Sin(a)));}
  static ContourPoint[] Single(int k){var p=new List<ContourPoint>{C[k]};for(int i=0;i<=ArcSteps;i++)p.Add(Arc(k,i));return p.ToArray();}
  static ContourPoint[] Triple(int missing){var p=new List<ContourPoint>{C[(missing+2)&3],C[(missing+3)&3]};for(int i=ArcSteps;i>=0;i--)p.Add(Arc(missing,i));p.Add(C[(missing+1)&3]);return p.ToArray();}
  static ContourPoint[][][] MakeTable(){var t=new ContourPoint[16][][];for(int mask=0;mask<16;mask++){int count=0,last=0,missing=0;for(int k=0;k<4;k++){if((mask&(1<<k))!=0){count++;last=k;}else missing=k;}
   if(count==0)t[mask]=Array.Empty<ContourPoint[]>();
   else if(count==4)t[mask]=new[]{(ContourPoint[])C.Clone()};
   else if(count==1)t[mask]=new[]{Single(last)};
   else if(count==3)t[mask]=new[]{Triple(missing)};
   else if(mask==5||mask==10)t[mask]=new[]{Single(last),Single((last+2)&3)};
   else {for(int k=0;k<4;k++)if((mask&(1<<k))!=0&&(mask&(1<<((k+1)&3)))!=0){t[mask]=new[]{new[]{C[k],C[(k+1)&3],Mid((k+1)&3,(k+2)&3),Mid(k,(k+3)&3)}};break;}}
  }return t;}
 }
}
