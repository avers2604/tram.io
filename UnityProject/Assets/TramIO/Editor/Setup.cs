using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
namespace TramIO.Editor {
 public static class Setup {
  const string ScenePath="Assets/TramIO/Main.unity";
  [MenuItem("Tram.io/Prepare playable scene")]
  public static void Prepare(){RenderPipelineSetup.Configure();if(!File.Exists(ScenePath)){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorSceneManager.SaveScene(scene,ScenePath);}else EditorSceneManager.OpenScene(ScenePath);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};PlayerSettings.productName="Tram.io";PlayerSettings.bundleVersion="0.18.6";PlayerSettings.companyName="TramIO";PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"local.tramio.game");PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel30;PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;Directory.CreateDirectory("Assets/TramIO/Resources");var shader=Shader.Find("Universal Render Pipeline/Lit");if(shader!=null){var path="Assets/TramIO/Resources/TramBase.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null)AssetDatabase.CreateAsset(new Material(shader),path);else{mat.shader=shader;EditorUtility.SetDirty(mat);}}AssetDatabase.SaveAssets();}
 }
}
