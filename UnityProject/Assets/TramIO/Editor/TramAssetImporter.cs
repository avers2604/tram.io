using UnityEditor;
using UnityEngine;
using System.IO;
namespace TramIO.Editor {
 // Editor-only workflow for already downloaded, licensed FBX/OBJ models.
 public sealed class TramAssetImporter : EditorWindow {
  GameObject source;int model=1,section;float yaw;
  [MenuItem("Tram.io/Import licensed tram section")]
  static void Open(){GetWindow<TramAssetImporter>("Tram section");}
  void OnGUI(){
   EditorGUILayout.HelpBox("Select a static model asset containing ONE section. Verify its licence. The importer fits its dimensions into the arcade footprint; rotate it so the front points +Z.",MessageType.Info);
   source=(GameObject)EditorGUILayout.ObjectField("Source model",source,typeof(GameObject),false);
   string[] names=new string[TramCatalog.Count];for(int i=0;i<names.Length;i++)names[i]=TramCatalog.Get(i+1).Name;
   model=EditorGUILayout.Popup("Tram",model-1,names)+1;var spec=TramCatalog.Get(model);
   section=Mathf.Clamp(section,0,spec.Sections-1);section=EditorGUILayout.IntSlider("Section (front = 0)",section,0,spec.Sections-1);yaw=EditorGUILayout.FloatField("Rotation Y",yaw);
   using(new EditorGUI.DisabledScope(!source)){if(GUILayout.Button("Save normalized prefab"))Import(spec);}
  }
  void Import(TramSpec spec){
   if(!EditorUtility.IsPersistent(source)||!AssetDatabase.Contains(source)){Debug.LogError("Select a model asset in Project, not a scene object.");return;}
   if(source.GetComponentsInChildren<MonoBehaviour>(true).Length>0||source.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length>0||source.GetComponentsInChildren<Animator>(true).Length>0||source.GetComponentsInChildren<Rigidbody>(true).Length>0){Debug.LogError("Only static model assets without scripts, animation or rigidbodies are supported.");return;}
   var root=new GameObject("Section"+section);
   try{
    var instance=(GameObject)Instantiate(source,root.transform);instance.transform.localPosition=Vector3.zero;instance.transform.localRotation=Quaternion.Euler(0,yaw,0);
    var renderers=instance.GetComponentsInChildren<MeshRenderer>(true);if(renderers.Length==0){Debug.LogError("No static mesh renderers found.");return;}
    Bounds b=renderers[0].bounds;foreach(var r in renderers)b.Encapsulate(r.bounds);
    if(b.size.x<.0001f||b.size.y<.0001f||b.size.z<.0001f){Debug.LogError("Degenerate model bounds.");return;}
    // Scale a parent in world axes; source rotation is preserved.
    var fit=new GameObject("Fit");fit.transform.SetParent(root.transform,false);instance.transform.SetParent(fit.transform,true);
    fit.transform.localScale=new Vector3(spec.Width/b.size.x,(spec.Height+.12f)/b.size.y,spec.SectionLength/b.size.z);
    fit.transform.localPosition=-Vector3.Scale(new Vector3(b.center.x,b.min.y,b.center.z),fit.transform.localScale)+Vector3.up*.12f;
    foreach(var c in root.GetComponentsInChildren<Collider>(true))DestroyImmediate(c);
    string dir="Assets/TramIO/Resources/Trams/"+spec.Key;string path=dir+"/Section"+section+".prefab";
    if(File.Exists(path)&&!EditorUtility.DisplayDialog("Replace prefab?",path,"Replace","Cancel"))return;
    Directory.CreateDirectory(dir);AssetDatabase.Refresh();PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();Debug.Log("Tram.io: saved "+path+". Check orientation and materials in Play mode.");
   }finally{DestroyImmediate(root);}
  }
 }
}
