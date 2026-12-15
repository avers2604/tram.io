using System;
using UnityEngine;
using UnityEngine.Profiling;
using UiText=UnityEngine.UI.Text;
namespace TramIO {
 public sealed partial class TramGame {
  readonly FrameDiagnostics diagnostics=new FrameDiagnostics();bool diagnosticsEnabled,diagnosticsLoaded;int diagnosticBudget=-1,lastCollections,thermalStatus=-1;float nextThermal;string diagnosticReport="Измерение…";UiText diagnosticsButton,diagnosticsText;Canvas diagnosticsCanvas;RectTransform diagnosticsSafe,diagnosticsPanel;Rect diagnosticLastSafe;int diagnosticW,diagnosticH;
  void LoadDiagnostics(){if(diagnosticsLoaded)return;diagnosticsLoaded=true;diagnosticsEnabled=PlayerPrefs.GetInt("tram.diagnostics",0)==1;ResetDiagnostics();}
  string DiagnosticsLabel()=>"Диагностика: "+(diagnosticsEnabled?"вкл.":"выкл.");
  void ToggleDiagnostics(){LoadDiagnostics();diagnosticsEnabled=!diagnosticsEnabled;if(diagnosticsEnabled&&profileHistory!=null)profileHistory.Clear();PlayerPrefs.SetInt("tram.diagnostics",diagnosticsEnabled?1:0);PlayerPrefs.Save();ResetDiagnostics();}
  void ResetDiagnostics(){ResetProfileTiming();diagnostics.Reset();diagnosticBudget=-1;lastCollections=GC.CollectionCount(0);nextThermal=0;thermalStatus=-1;diagnosticReport="Измерение…";}
  static int ReadThermalStatus(){
#if UNITY_ANDROID && !UNITY_EDITOR
   try{using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))using(var power=activity.Call<AndroidJavaObject>("getSystemService","power")){int status=power.Call<int>("getCurrentThermalStatus");return status>=0&&status<=6?status:-1;}}catch(Exception){return -1;}
#else
   return -1;
#endif
  }
  static string ThermalLabel(int status){switch(status){case 0:return "нет ограничений";case 1:return "лёгкий";case 2:return "умеренный";case 3:return "сильный";case 4:return "критический";case 5:return "аварийный";case 6:return "отключение";default:return "н/д";}}
  static string DiagnosticMemory(long bytes)=>bytes>0?$"{bytes/1048576d:F1} МиБ":"н/д";
  void TickDiagnostics(){LoadDiagnostics();if(!diagnosticsEnabled)return;if(!session.IsRunning){if(diagnosticBudget!=-1)ResetDiagnostics();return;}int budget=Application.targetFrameRate;if(diagnosticBudget!=budget){ResetDiagnostics();diagnosticBudget=budget;return;}CaptureProfileTiming();if(!diagnostics.Sample(Time.unscaledDeltaTime,out var report))return;if(Time.unscaledTime>=nextThermal){thermalStatus=ReadThermalStatus();nextThermal=Time.unscaledTime+5;}int gc=GC.CollectionCount(0),delta=Math.Max(0,gc-lastCollections);lastCollections=gc;long unity=Profiler.GetTotalAllocatedMemoryLong(),managed=GC.GetTotalMemory(false);diagnosticReport=$"{report.Fps:F1}/{budget} FPS · {report.MeanMs:F1} мс · пик {report.MaxMs:F1}\nUnity {DiagnosticMemory(unity)} · C# {DiagnosticMemory(managed)}\nGC0 {delta} · кадры >33 мс: {report.SlowFrames} · тепло: {ThermalLabel(thermalStatus)}"+StoreProfileSample(report,budget,unity,managed,delta);}
  void TickDiagnosticsCanvas(){if(!diagnosticsEnabled||session==null||!session.IsRunning){if(diagnosticsCanvas)HudVisible(diagnosticsCanvas,false);return;}if(!diagnosticsCanvas){if(!EnsureCanvasAssets())return;var go=new GameObject("Local diagnostics",typeof(RectTransform),typeof(Canvas));go.transform.SetParent(transform,false);diagnosticsCanvas=go.GetComponent<Canvas>();diagnosticsCanvas.renderMode=RenderMode.ScreenSpaceOverlay;diagnosticsCanvas.sortingOrder=20;diagnosticsSafe=HudNode("Safe area",go.transform);diagnosticsPanel=HudPanel("Diagnostics",diagnosticsSafe,new Color(.08f,.08f,.14f,.85f));diagnosticsText=HudLabel("Readings",diagnosticsPanel,"",12,Color.white);HudPlace(diagnosticsText.rectTransform,8,2,374,76);}
   var safe=SafeScreen();if(safe.width<=0||safe.height<=0||Screen.width<=0||Screen.height<=0)return;HudVisible(diagnosticsCanvas,true);if(safe!=diagnosticLastSafe||Screen.width!=diagnosticW||Screen.height!=diagnosticH){float scale=LayoutScale(safe),w=safe.width/scale,h=safe.height/scale;diagnosticsCanvas.scaleFactor=scale;diagnosticsSafe.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);diagnosticsSafe.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);diagnosticsSafe.offsetMin=diagnosticsSafe.offsetMax=Vector2.zero;HudPlace(diagnosticsPanel,(w-390)*.5f,h-HudLayout.BottomReserved-84,390,80);diagnosticLastSafe=safe;diagnosticW=Screen.width;diagnosticH=Screen.height;}HudSet(diagnosticsText,diagnosticReport);
  }
  void DisposeDiagnostics(){if(diagnosticsCanvas){diagnosticsCanvas.gameObject.SetActive(false);Destroy(diagnosticsCanvas.gameObject);}}
 }
}
