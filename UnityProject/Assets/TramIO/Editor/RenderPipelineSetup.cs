using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
namespace TramIO.Editor {
 public static class RenderPipelineSetup {
  const string Folder="Assets/TramIO/Settings";
  [MenuItem("Tram.io/Configure mobile URP")]
  public static void Configure(){
   Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
   var data=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Folder+"/MobileRenderer.asset");
   if(!data){data=ScriptableObject.CreateInstance<UniversalRendererData>();AssetDatabase.CreateAsset(data,Folder+"/MobileRenderer.asset");}
   ResourceReloader.ReloadAllNullIn(data,UniversalRenderPipelineAsset.packagePath);EditorUtility.SetDirty(data);
   var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Folder+"/MobileURP.asset");
   if(!pipeline){pipeline=UniversalRenderPipelineAsset.Create(data);AssetDatabase.CreateAsset(pipeline,Folder+"/MobileURP.asset");}
   pipeline.msaaSampleCount=2;pipeline.shadowDistance=55;pipeline.renderScale=1f;pipeline.shadowCascadeCount=1;
   GraphicsSettings.defaultRenderPipeline=pipeline;
   int previous=QualitySettings.GetQualityLevel();try{for(int i=0;i<QualitySettings.names.Length;i++){QualitySettings.SetQualityLevel(i,false);QualitySettings.renderPipeline=pipeline;}}finally{QualitySettings.SetQualityLevel(previous,false);}
   EditorUtility.SetDirty(pipeline);AssetDatabase.SaveAssets();
  }
 }
}
