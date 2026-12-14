using UnityEngine;
using UnityEngine.UI;
using UiText=UnityEngine.UI.Text;
namespace TramIO {
 public sealed partial class TramGame {
  bool uiMotionLoaded,uiMotionReduced;UiText motionLabel;
  bool UiMotionReduced{get{if(!uiMotionLoaded){uiMotionReduced=PlayerPrefs.GetInt("tram.reduceMotion",0)==1;uiMotionLoaded=true;}return uiMotionReduced;}}
  string MotionLabel()=>UiMotionReduced?"Анимация: выкл.":"Анимация: вкл.";
  void SetUiButtonMotion(Button b){var colors=b.colors;colors.fadeDuration=UiPresentation.ButtonFade(UiMotionReduced);b.colors=colors;}
  void ToggleUiMotion(){uiMotionReduced=!UiMotionReduced;PlayerPrefs.SetInt("tram.reduceMotion",uiMotionReduced?1:0);PlayerPrefs.Save();foreach(var b in GetComponentsInChildren<Button>(true))SetUiButtonMotion(b);}
 }
}
