using System;
using System.IO;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
namespace TramIO.Editor {
 public static class MigrationCheck {
  public static void Prepare(){
   if(Application.unityVersion!="6000.0.87f1")throw new BuildFailedException("Unexpected Unity version: "+Application.unityVersion);
   string marker=Environment.GetEnvironmentVariable("TRAMIO_MIGRATION_MARKER");
   if(string.IsNullOrEmpty(marker))throw new BuildFailedException("Run Tools/prepare_unity.sh");
   if(!File.Exists("Packages/packages-lock.json"))throw new BuildFailedException("UPM has not generated the package lock.");
   Setup.Prepare();
   if(!File.Exists("Assets/TramIO/Main.unity")||GraphicsSettings.defaultRenderPipeline==null||Shader.Find("Universal Render Pipeline/Lit")==null)
    throw new BuildFailedException("Scene or URP initialization incomplete.");
   File.WriteAllText(marker,Application.unityVersion);
  }
 }
}
