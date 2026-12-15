using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace TramIO {
 public class SceneCameraLeaseTests {
  [UnityTest] public IEnumerator OwnedCameraIsDestroyed(){
   var lease=new SceneCameraLease(null);var camera=lease.View;
   try{Assert.IsNotNull(camera);lease.Dispose();lease.Dispose();Assert.IsFalse(camera.gameObject.activeSelf);yield return null;Assert.IsTrue(camera==null);}
   finally{lease.Dispose();if(camera)Object.Destroy(camera.gameObject);}
  }
  [UnityTest] public IEnumerator BorrowedCameraIsNotDestroyed(){
   var go=new GameObject("Borrowed test camera");var camera=go.AddComponent<Camera>();camera.enabled=false;
   var lease=new SceneCameraLease(camera);
   try{Assert.AreSame(camera,lease.View);lease.Dispose();yield return null;Assert.IsTrue(camera!=null);Assert.IsTrue(go.activeSelf);Assert.IsFalse(camera.enabled);}
   finally{lease.Dispose();if(go)Object.Destroy(go);}
  }
 }
}
