using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  readonly UiMeterMotion hudMeterMotion=new UiMeterMotion();Board hudMeterBoard;int hudMeterRider;
  Font ChooseHudFont(){var font=Resources.Load<Font>("TramIO/NotoSans-Regular");if(font){foreach(char c in TypographyGlyphs.Required)if(!font.HasCharacter(c)){Debug.LogWarning("Tram.io: optional font lacks U+"+((int)c).ToString("X4"));font=null;break;}if(font)return font;}return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");}
  void TickHudMeter(int id,bool wasActive){bool snap=UiMotionReduced||!wasActive||hudMeterBoard!=board||hudMeterRider!=id||!session.IsRunning||hudLastMode!=session.Mode;hudMeterBoard=board;hudMeterRider=id;float fill=hudMeterMotion.Tick(Percent(id)/100f,Time.unscaledDeltaTime,snap);if(hudProgress.fillAmount!=fill)hudProgress.fillAmount=fill;Color color=Palette[id];if(hudProgress.color!=color)hudProgress.color=color;}
 }
}
