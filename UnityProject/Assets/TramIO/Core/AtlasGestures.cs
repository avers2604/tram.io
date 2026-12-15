using System;
namespace TramIO {
 public static class AtlasGestures {
  public static AtlasView Pinch(AtlasView view,double oldU,double oldV,double newU,double newV,double oldDistance,double newDistance){
   if(oldDistance<1||newDistance<1)return view;
   double ratio=Math.Max(.5,Math.Min(2,oldDistance/newDistance));
   return view.Zoom(ratio,oldU,oldV).Pan(newU-oldU,newV-oldV);
  }
  public readonly struct Summary {
   public readonly int Total,Completed;public readonly double Mean;
   public Summary(int total,int completed,double mean){Total=total;Completed=completed;Mean=mean;}
  }
  public static Summary Progress(Func<ArenaShape,float> record){
   int total=0,completed=0;double sum=0;
   for(int i=0;i<ArenaAtlas.RegionCount;i++)foreach(var pin in ArenaAtlas.Pins(i)){
    float r=record(pin.Shape);double p=float.IsNaN(r)||float.IsInfinity(r)?0:Math.Max(0,Math.Min(100,r));
    total++;sum+=p;if(p>=90)completed++;
   }
   return new Summary(total,completed,total==0?0:sum/total);
  }
 }
}
