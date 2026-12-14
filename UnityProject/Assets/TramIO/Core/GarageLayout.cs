using System;
namespace TramIO {
 public readonly struct GarageLayout {
  public readonly HudLayout.Box Header,Record,Navigation,Options,Fleet,Arena,Start;
  public GarageLayout(float w,float h){Header=new HudLayout.Box(20,12,w-40,72);Record=new HudLayout.Box(20,90,w-40,52);Navigation=new HudLayout.Box(20,150,w-40,40);Options=new HudLayout.Box(20,198,w-40,40);Fleet=new HudLayout.Box(20,h-278,w-40,108);Arena=new HudLayout.Box(20,h-162,w-40,64);Start=new HudLayout.Box(20,h-82,w-40,60);}
 }
 public static class GarageMotion {
  public const double Duration=.32,FadeDuration=.18;
  static double Ease(double t){t=Math.Max(0,Math.Min(1,t));return t*t*(3-2*t);}
  public static float Scale(double age)=>(float)(.82+.18*Ease(age/Duration));
  public static float Opacity(double age)=>(float)Ease(age/FadeDuration);
 }
}
