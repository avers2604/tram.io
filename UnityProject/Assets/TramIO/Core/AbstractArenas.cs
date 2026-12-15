using System;
namespace TramIO {
 public static class AbstractArenas {
  // Each row describes an original radial silhouette: base radius, then amplitude/frequency/phase triples.
  static readonly double[,] Parameters={
   {.73,.17,3,.4,.08,5,1.2}, // Amoeba
   {.72,.13,2,.8,.13,5,2.1}, // Inkblot
   {.73,.22,4,.2,.04,2,1.4}, // Clover
   {.73,.18,2,1.6,.09,3,.2}, // Wave
   {.72,.17,1,.6,.09,3,2.5}, // Comet
   {.72,.12,3,1.4,.13,7,.3}, // Coral
   {.71,.19,5,.2,.04,2,1.1}, // Petals
   {.72,.16,2,2.1,.10,4,.9}, // Shell
   {.74,.12,6,.8,.07,3,.1}, // Ripple
   {.71,.16,3,2.0,.10,5,1.8}, // Nebula
  };
  public static bool Contains(ArenaShape shape,int size,int x,int y){
   int row=(int)shape-(int)ArenaShape.Amoeba-((int)shape>(int)ArenaShape.Generated?1:0);if(row<0||row>=Parameters.GetLength(0)||size<=0||x<0||y<0||x>=size||y>=size)return false;
   double dx=(x+.5-size*.5)/(size*.5),dy=(y+.5-size*.5)/(size*.5),angle=Math.Atan2(dy,dx);
   double limit=Parameters[row,0]+Parameters[row,1]*Math.Cos(Parameters[row,2]*angle+Parameters[row,3])+Parameters[row,4]*Math.Cos(Parameters[row,5]*angle+Parameters[row,6]);
   return dx*dx+dy*dy<=limit*limit;
  }
 }
}
