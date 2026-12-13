using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UiText=UnityEngine.UI.Text;
namespace TramIO {
 public sealed partial class TramGame {
  readonly AdaptiveQuality qualityPolicy=new AdaptiveQuality();
  int qualityMode,appliedQuality=-1;bool qualitySampling;
  UniversalRenderPipelineAsset qualityPipeline;float originalRenderScale;LightShadows originalShadows;UiText qualityLabel;
  static readonly string[] QualityNames={"Высокое","Среднее","Низкое"};
  void LoadQuality(){qualityMode=Mathf.Clamp(PlayerPrefs.GetInt("tram.graphics",0),0,3);qualityPipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;if(qualityPipeline)originalRenderScale=qualityPipeline.renderScale;originalShadows=sun.shadows;ApplyQuality();}
  int EffectiveQuality=>qualityMode==0?qualityPolicy.Tier:qualityMode-1;
  string QualityLabel()=>"Графика: "+(qualityMode==0?"Авто · ":"")+QualityNames[EffectiveQuality];
  void ApplyQuality(){int tier=EffectiveQuality;if(tier==appliedQuality)return;appliedQuality=tier;if(qualityPipeline)qualityPipeline.renderScale=Mathf.Clamp(originalRenderScale*AdaptiveQuality.Scale(tier),.1f,2f);if(sun)sun.shadows=tier==0?originalShadows:tier==1&&originalShadows!=LightShadows.None?LightShadows.Hard:LightShadows.None;}
  void CycleQuality(){qualityMode=(qualityMode+1)%4;qualityPolicy.ResetSamples();qualitySampling=false;PlayerPrefs.SetInt("tram.graphics",qualityMode);PlayerPrefs.Save();ApplyQuality();}
  void TickQuality(){bool active=qualityMode==0&&session.IsRunning&&Application.isFocused;if(!active){if(qualitySampling)qualityPolicy.ResetSamples();qualitySampling=false;return;}if(!qualitySampling){qualitySampling=true;qualityPolicy.ResetSamples();return;}if(qualityPolicy.Sample(Time.unscaledDeltaTime))ApplyQuality();}
  void RestoreQuality(){if(qualityPipeline)qualityPipeline.renderScale=originalRenderScale;if(sun)sun.shadows=originalShadows;}
 }
}
