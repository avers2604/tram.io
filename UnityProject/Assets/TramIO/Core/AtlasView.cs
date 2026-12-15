using System;
namespace TramIO {
 public readonly struct AtlasView {
  public readonly double CenterLon,CenterLat,Height,Aspect;
  public double Width=>Height*Aspect;
  public double West=>CenterLon-Width*.5; public double East=>CenterLon+Width*.5;
  public double South=>CenterLat-Height*.5; public double North=>CenterLat+Height*.5;
  static double Clamp(double x,double lo,double hi)=>Math.Max(lo,Math.Min(hi,x));
  AtlasView(double lon,double lat,double height,double aspect){
   Aspect=Clamp(aspect,.5,2.4);Height=Clamp(height,8,Math.Min(180,360/Aspect));
   double width=Height*Aspect;CenterLon=Clamp(lon,-180+width*.5,180-width*.5);CenterLat=Clamp(lat,-90+Height*.5,90-Height*.5);
  }
  public static AtlasView Fit(ArenaAtlas.Region r,double aspect){aspect=Clamp(aspect,.5,2.4);return new AtlasView((r.West+r.East)*.5,(r.South+r.North)*.5,Math.Max(r.North-r.South,(r.East-r.West)/aspect)*1.06,aspect);}
  public double Longitude(double u)=>West+u*Width; public double Latitude(double v)=>North-v*Height;
  public double U(double lon)=>(lon-West)/Width; public double V(double lat)=>(North-lat)/Height;
  public AtlasView Zoom(double factor,double u,double v){var size=new AtlasView(CenterLon,CenterLat,Height*factor,Aspect);return new AtlasView(Longitude(u)+(.5-u)*size.Width,Latitude(v)+(v-.5)*size.Height,size.Height,Aspect);}
  public AtlasView Pan(double du,double dv)=>new AtlasView(CenterLon-du*Width,CenterLat+dv*Height,Height,Aspect);
  public AtlasView Focus(double lon,double lat,double height)=>new AtlasView(lon,lat,height,Aspect);
  public AtlasView Flight(AtlasView target,double fraction){double t=Clamp(fraction,0,1);t=t*t*(3-2*t);return new AtlasView(CenterLon+(target.CenterLon-CenterLon)*t,CenterLat+(target.CenterLat-CenterLat)*t,Height+(target.Height-Height)*t,Aspect);}
  public AtlasView Blend(AtlasView target,double dt){double t=1-Math.Exp(-10*Clamp(dt,0,.1));return new AtlasView(CenterLon+(target.CenterLon-CenterLon)*t,CenterLat+(target.CenterLat-CenterLat)*t,Height+(target.Height-Height)*t,target.Aspect);}
 }
}
