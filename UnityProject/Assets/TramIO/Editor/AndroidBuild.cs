using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
namespace TramIO.Editor {
 public static class AndroidBuild {
  [MenuItem("Tram.io/Build unverified development APK")]
  public static void Build(){
   if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
    throw new BuildFailedException("Switch to Android in Build Profiles, or launch with -buildTarget Android. Install Android Build Support, SDK, NDK and OpenJDK via Unity Hub.");
   if(Application.unityVersion!="6000.0.87f1")throw new BuildFailedException("Use reviewed Unity 6000.0.87f1; review policy before changing editor.");
   Setup.Prepare();
   PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
   PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
   PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel30;
   PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
   var version=new Version(PlayerSettings.bundleVersion);PlayerSettings.Android.bundleVersionCode=checked(version.Major*1000000+version.Minor*1000+version.Build);
   PlayerSettings.Android.forceInternetPermission=false;
   PlayerSettings.Android.forceSDCardPermission=false;
   PlayerSettings.Android.useCustomKeystore=false;
   PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
   PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
   EditorUserBuildSettings.buildAppBundle=false;
   EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
   PlayerSettings.Android.buildApkPerCpuArchitecture=false;
   AssetDatabase.SaveAssets();
   var staged=Environment.GetEnvironmentVariable("TRAMIO_STAGED_APK");var path=Path.GetFullPath(string.IsNullOrEmpty(staged)?"Builds/dev/TramIO-arm64.apk":staged);Directory.CreateDirectory(Path.GetDirectoryName(path));
   var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/TramIO/Main.unity"},locationPathName=path,target=BuildTarget.Android,options=BuildOptions.None});
   if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("Tram.io APK build failed: "+report.summary.result);
   Debug.Log("APK created: "+path+" ("+report.summary.totalSize+" bytes)");
  }
 }
}
