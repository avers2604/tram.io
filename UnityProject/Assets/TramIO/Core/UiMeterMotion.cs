using System;
namespace TramIO {
 public sealed class UiMeterMotion {
  public const float Duration=.16f;
  float current,start,target,age;
  public float Tick(float value,float dt,bool snap=false){
   if(float.IsNaN(value))value=current;value=Math.Max(0f,Math.Min(1f,value));
   if(snap){current=start=target=value;age=Duration;return current;}
   if(value!=target){start=current;target=value;age=0;}
   if(dt>0&&!float.IsInfinity(dt))age=Math.Min(Duration,age+dt);
   float t=age/Duration;current=t>=1?target:start+(target-start)*t*t*(3-2*t);return current;
  }
 }
 public static class TypographyGlyphs {
  public const string Required=" ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя%×·‹›−—…№°Ⅱ✓○+-.,:;!?()[]/«»_";
 }
}
