using UnityEngine;
namespace TramIO {
 // Own only resources created by this game instance. A scene camera is borrowed.
 public sealed class SceneCameraLease : System.IDisposable {
  readonly bool ownsCamera;
  AudioListener ownedListener;
  public Camera View {get; private set;}
  public SceneCameraLease(Camera existing){
   ownsCamera=!existing;
   if(ownsCamera){var go=new GameObject("Camera");go.tag="MainCamera";View=go.AddComponent<Camera>();}
   else View=existing;
  }
  public void EnsureAudioListener(){
   if(View&&Object.FindFirstObjectByType<AudioListener>()==null){
    ownedListener=View.gameObject.AddComponent<AudioListener>();
   }
  }
  public void Dispose(){
   if(ownsCamera&&View){View.gameObject.SetActive(false);Object.Destroy(View.gameObject);}
   else if(ownedListener){ownedListener.enabled=false;Object.Destroy(ownedListener);}
   ownedListener=null;View=null;
  }
 }
}
