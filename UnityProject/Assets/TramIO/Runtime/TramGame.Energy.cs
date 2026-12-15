using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  bool energyPaused;
  bool EnergyActive=>!energyPaused&&Application.isFocused;
  readonly ReplayRenderGate replayRenderGate=new ReplayRenderGate();
  void InitEnergy(){Application.runInBackground=false;}
  void ApplyFrameBudget(){if(session==null)return;int fps=EnergyPolicy.FrameRate(EnergyActive,session.Mode,GarageFront||(atlasPanel&&!atlasOther),replayPanel&&replayPlaying);if(Application.targetFrameRate!=fps)Application.targetFrameRate=fps;}
  bool TickEnergy(){ApplyFrameBudget();return EnergyActive;}
  void SuspendEnergy(){ResetDiagnostics();StopEditorStroke();ResetReplayPinch();replayDragId=int.MinValue;ResetAtlasTouch();replayPlaying=false;replayRenderGate.Invalidate();if(replay3dCamera)replay3dCamera.enabled=false;HideAtlasRelief();if(session!=null){PauseGame();PauseFeedback();}ApplyFrameBudget();}
  void ResumeEnergy(){ResetDiagnostics();replayRenderGate.Invalidate();ApplyFrameBudget();}
 }
}
