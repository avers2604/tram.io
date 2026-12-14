using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  ProfileHistory profileHistory;FrameTiming[] profileTiming;bool? profileFeature;ulong profileTimestamp;
  void ResetProfileTiming(){profileFeature=null;profileTimestamp=0;}
  void CaptureProfileTiming(){if(!session.IsRunning)return;if(!profileFeature.HasValue)profileFeature=FrameTimingManager.IsFeatureEnabled();if(profileFeature.Value)FrameTimingManager.CaptureFrameTimings();}
  static string TimingLabel(double ms)=>ProfileHistory.ValidTiming(ms)?$"{ms:F1} мс":"н/д";
  string StoreProfileSample(FrameReport report,int budget,long unity,long managed,int gc){double cpu=0,gpu=0;if(profileFeature==true){if(profileTiming==null)profileTiming=new FrameTiming[1];if(FrameTimingManager.GetLatestTimings(1,profileTiming)>0){var timing=profileTiming[0];if(timing.frameStartTimestamp>profileTimestamp){profileTimestamp=timing.frameStartTimestamp;cpu=timing.cpuFrameTime;gpu=timing.gpuFrameTime;}}}if(profileHistory==null)profileHistory=new ProfileHistory();profileHistory.Add(new ProfileSample(budget,EffectiveQuality,report,cpu,gpu,unity,managed,gc,thermalStatus));return "\nCPU: "+TimingLabel(cpu)+" · GPU: "+TimingLabel(gpu);}
  void CopyProfileReport(){if(profileHistory==null||profileHistory.Count==0){HudSet(settingsError,"Нет замеров: включите диагностику и сыграйте матч");return;}GUIUtility.systemCopyBuffer=profileHistory.ToTsv();HudSet(settingsError,"Отчёт скопирован в буфер обмена");}
 }
}
