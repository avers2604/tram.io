using UnityEngine;
using UnityEngine.Rendering;
namespace TramIO {
 public sealed partial class TramGame {
  bool soundEnabled,vibrationEnabled;
  AudioSource motor,oneShot;
  AudioClip motorClip,captureClip,bellClip,lossClip,pickupClip,winClip;
  readonly FeedbackGate vibrationGate=new FeedbackGate(),soundGate=new FeedbackGate();
  sealed class RingFx {public LineRenderer line;public float age,duration;public FeedbackKind kind;}
  const int RingCapacity=12;
  readonly RingFx[] rings=new RingFx[RingCapacity];
  int ringCursor;
  void LoadFeedbackOptions(){soundEnabled=FeedbackRules.Enabled(PlayerPrefs.GetInt("tram.sound",1));vibrationEnabled=FeedbackRules.Enabled(PlayerPrefs.GetInt("tram.vibration",0));}
  void SaveFeedbackOptions(){PlayerPrefs.SetInt("tram.sound",soundEnabled?1:0);PlayerPrefs.SetInt("tram.vibration",vibrationEnabled?1:0);PlayerPrefs.Save();}
  void DrawFeedbackOptions(float w){
   if(GUI.Button(new Rect(20,163,(w-48)*.5f,35),soundEnabled?"Звук: вкл.":"Звук: выкл.",secondary)){soundEnabled=!soundEnabled;SaveFeedbackOptions();}
   if(GUI.Button(new Rect(w*.5f+4,163,(w-48)*.5f,35),vibrationEnabled?"Вибрация: вкл.":"Вибрация: выкл.",secondary)){vibrationEnabled=!vibrationEnabled;SaveFeedbackOptions();}
  }
  void InitFeedback(){
   if(FindFirstObjectByType<AudioListener>()==null)cam.gameObject.AddComponent<AudioListener>();
   var go=new GameObject("Local sound");go.transform.SetParent(matchRoot.transform,false);
   motor=go.AddComponent<AudioSource>();motor.playOnAwake=false;motor.loop=true;motor.spatialBlend=0;motor.volume=.16f;
   oneShot=go.AddComponent<AudioSource>();oneShot.playOnAwake=false;oneShot.spatialBlend=0;oneShot.volume=.65f;
   motorClip=Resources.Load<AudioClip>("Audio/rolling");captureClip=Resources.Load<AudioClip>("Audio/capture");bellClip=Resources.Load<AudioClip>("Audio/bell");lossClip=Resources.Load<AudioClip>("Audio/loss");pickupClip=Resources.Load<AudioClip>("Audio/pickup");winClip=Resources.Load<AudioClip>("Audio/win");
   motor.clip=motorClip;if(soundEnabled&&motorClip&&!Observer)motor.Play();
   soundGate.Reset();vibrationGate.Reset();ringCursor=0;
   var points=new Vector3[40];for(int j=0;j<points.Length;j++){float a=j*Mathf.PI*2/points.Length;points[j]=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));}
   for(int i=0;i<rings.Length;i++){
    var obj=new GameObject("Feedback ring "+i);obj.transform.SetParent(matchRoot.transform,false);var line=obj.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.alignment=LineAlignment.View;line.positionCount=points.Length;line.SetPositions(points);line.widthMultiplier=.12f;line.sharedMaterial=worldMaterials[1];line.shadowCastingMode=ShadowCastingMode.Off;line.receiveShadows=false;line.enabled=false;rings[i]=new RingFx{line=line};
   }
  }
  void ClearFeedback(){if(motor)motor.Stop();if(oneShot)oneShot.Stop();motor=oneShot=null;for(int i=0;i<rings.Length;i++)rings[i]=null;}
  void PauseFeedback(){if(motor)motor.Pause();if(oneShot)oneShot.Pause();}
  void ResumeFeedback(){if(soundEnabled){if(motor)motor.UnPause();if(oneShot)oneShot.UnPause();}}
  void PlayCue(AudioClip clip,bool priority=false){if(!soundEnabled||!oneShot||!clip)return;if(priority){oneShot.Stop();oneShot.PlayOneShot(clip);}else if(soundGate.Try(simulationTime,.12f))oneShot.PlayOneShot(clip);}
  void Haptic(){if(!vibrationEnabled||!Application.isFocused||!vibrationGate.Try(simulationTime,.5f))return;
#if UNITY_ANDROID && !UNITY_EDITOR
   Handheld.Vibrate();
#endif
  }
  void Ring(FeedbackKind kind,Vector2 p,int colorId){var fx=rings[ringCursor];ringCursor=(ringCursor+1)%RingCapacity;if(fx==null||!fx.line)return;fx.kind=kind;fx.age=0;fx.duration=FeedbackRules.Duration(kind);fx.line.transform.localPosition=new Vector3(p.x,.32f,p.y);fx.line.transform.localScale=Vector3.one*.5f;fx.line.widthMultiplier=.15f;fx.line.sharedMaterial=worldMaterials[colorId];fx.line.enabled=true;}
  void Feedback(FeedbackKind kind,Vector2 p,int actor,int victim=0){
   // Visual feedback is independent of audio settings; no gameplay side effects.
   Ring(kind,p,kind==FeedbackKind.Elimination?victim:actor);
   if(Observer||!FeedbackRules.ForPlayer(kind,actor,victim))return;
   if(kind==FeedbackKind.Elimination&&victim==1){PlayCue(lossClip,true);Haptic();return;}
   PlayCue(kind==FeedbackKind.Capture?captureClip:kind==FeedbackKind.Pickup?pickupClip:bellClip);Haptic();
  }
  void UpdateFeedback(float dt){
   foreach(var fx in rings){if(fx==null||!fx.line||!fx.line.enabled)continue;fx.age+=dt;if(fx.age>=fx.duration){fx.line.enabled=false;continue;}float t=fx.age/fx.duration;float radius=Mathf.Lerp(.6f,fx.kind==FeedbackKind.Capture?5f:fx.kind==FeedbackKind.Elimination?3.5f:2.5f,1-(1-t)*(1-t));fx.line.transform.localScale=Vector3.one*radius;fx.line.widthMultiplier=.16f*(1-t);}
   if(session.IsRunning&&motor&&motor.isPlaying&&riders.Count>0){float target=riders[0].boost.Multiplier(simulationTime);motor.pitch=Mathf.Lerp(motor.pitch,Mathf.Clamp(target,.7f,1.35f),Mathf.Clamp01(dt*6));}
  }
  void FinishFeedback(){if(motor)motor.Stop();if(won)PlayCue(winClip,true);}
 }
}
