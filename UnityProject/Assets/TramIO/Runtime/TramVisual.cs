using System;
using System.Collections.Generic;
using UnityEngine;
namespace TramIO {
 // Presentation only. The existing head position is still the sole game collision point.
 public sealed class TramVisual : MonoBehaviour {
  TramSpec spec; Transform[] sections,joints; readonly List<Mesh> ownedMeshes=new List<Mesh>(); readonly List<Material> ownedMaterials=new List<Material>();
  Material paint,roof,glass,dark,white,red,trim,metal,bellows;
  WheelMotion[] wheelMotion; List<Transform>[] wheels; const float WheelRadius=.145f; Func<Color,Material> makeMaterial;
  public void Build(TramSpec model,Color team,Func<Color,Material> materialFactory,Color? territoryColor=null){
   spec=model;makeMaterial=materialFactory;paint=Mat(team);roof=Mat(new Color(.88f,.91f,.93f));glass=Mat(new Color(.075f,.15f,.23f));dark=Mat(new Color(.16f,.18f,.21f));white=Mat(new Color(1f,.94f,.7f));red=Mat(new Color(.8f,.06f,.08f));
   trim=Mat(Color.Lerp(team,Color.white,spec.Modern ? .72f : .88f));metal=Mat(new Color(.45f,.48f,.53f));bellows=Mat(new Color(.29f,.30f,.34f));
   SetEmission(white,new Color(.8f,.67f,.35f)*.65f);SetEmission(red,new Color(.65f,.015f,.025f)*.7f);
   wheelMotion=new WheelMotion[spec.Sections];wheels=new List<Transform>[spec.Sections];
   var marker=territoryColor.HasValue?Mat(territoryColor.Value):paint;sections=new Transform[spec.Sections];joints=new Transform[spec.Sections-1];
   for(int i=0;i<sections.Length;i++){
    wheelMotion[i]=new WheelMotion();wheels[i]=new List<Transform>();
    var section=new GameObject("Section "+i);section.transform.SetParent(transform,false);sections[i]=section.transform;section.transform.localPosition=new Vector3(0,0,-i*spec.Pitch);
    // Optional licensed, pre-normalized FBX prefabs. Local +Z forward; y=0 ground.
    var prefab=Resources.Load<GameObject>($"Trams/{spec.Key}/Section{i}");
    if(prefab!=null){var asset=Instantiate(prefab,section.transform,false);asset.transform.localPosition=Vector3.zero;asset.transform.localRotation=Quaternion.identity;foreach(var c in asset.GetComponentsInChildren<Collider>(true)){c.enabled=false;Destroy(c);}}
    else BuildSection(section.transform,i);
    // Player colour is visible even on an imported model with its own livery.
    Part(section.transform,PrimitiveType.Cube,new Vector3(0,spec.Height+.28f,0),new Vector3(.38f,.06f,.25f),marker);
    if(prefab==null){BatchSection(section.transform);BuildRunningGear(section.transform,i);}
    if(i>0)joints[i-1]=BuildJoint();
   }
  }
  // Merge the fixed procedural parts by material, not across moving joints.
  // Imported meshes are untouched: they may have their own animations or LODs.
  void BatchSection(Transform section){
   var groups=new Dictionary<Material,List<CombineInstance>>();
   var sources=new List<GameObject>();
   foreach(var f in section.GetComponentsInChildren<MeshFilter>(false)){
    var r=f.GetComponent<MeshRenderer>();if(!r||!f.sharedMesh||!f.sharedMesh.isReadable||f.sharedMesh.subMeshCount!=1||!r.sharedMaterial)continue;
    var mat=r.sharedMaterial;if(!groups.TryGetValue(mat,out var parts)){parts=new List<CombineInstance>();groups.Add(mat,parts);}
    parts.Add(new CombineInstance{mesh=f.sharedMesh,subMeshIndex=0,transform=section.worldToLocalMatrix*f.transform.localToWorldMatrix});sources.Add(f.gameObject);
   }
   foreach(var group in groups){
    var mesh=new Mesh{name="Batched tram part",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.CombineMeshes(group.Value.ToArray(),true,true);mesh.RecalculateBounds();ownedMeshes.Add(mesh);
    var go=new GameObject("Batched "+group.Key.name);go.transform.SetParent(section,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=group.Key;
   }
   foreach(var obj in sources){obj.SetActive(false);Destroy(obj);}
  }
  static void SetEmission(Material material,Color color){if(material.HasProperty("_EmissionColor")){material.EnableKeyword("_EMISSION");material.SetColor("_EmissionColor",color);}}
  Transform BuildJoint(){
   var joint=new GameObject("Articulation bellows").transform;joint.SetParent(transform,false);
   Part(joint,PrimitiveType.Cube,Vector3.zero,new Vector3(.89f,.92f,1f),dark);
   for(int i=0;i<5;i++)Part(joint,PrimitiveType.Cube,new Vector3(0,0,-.4f+i*.2f),new Vector3(1f,1f,.075f),bellows);
   BatchSection(joint);return joint;
  }
  void BuildRunningGear(Transform parent,int index){
   float w=spec.Width,l=spec.SectionLength;
   // Separate fixed bogie housings and rotating axles; never merge wheels into the body.
   var gear=new GameObject("Running gear").transform;gear.SetParent(parent,false);
   for(int axle=-1;axle<=1;axle+=2){
    float z=axle*l*.27f;
    Part(gear,PrimitiveType.Cube,new Vector3(0,.15f,z),new Vector3(w*.65f,.16f,.32f),dark);
    for(int side=-1;side<=1;side+=2){
     var pivot=new GameObject("Wheel pivot").transform;pivot.SetParent(parent,false);pivot.localPosition=new Vector3(side*w*.39f,WheelRadius,z);wheels[index].Add(pivot);
     var tyre=Part(pivot,PrimitiveType.Cylinder,Vector3.zero,new Vector3(WheelRadius*2,.065f,WheelRadius*2),dark);tyre.transform.localRotation=Quaternion.Euler(0,0,90);
     var hub=Part(pivot,PrimitiveType.Cylinder,new Vector3(side*.07f,0,0),new Vector3(.19f,.018f,.19f),metal);hub.transform.localRotation=Quaternion.Euler(0,0,90);
     Part(pivot,PrimitiveType.Cube,new Vector3(side*.091f,.035f,0),new Vector3(.014f,.045f,.035f),dark);
     BatchSection(pivot);
    }
   }
   BatchSection(gear);
  }
  Material Mat(Color c){var m=makeMaterial(c);ownedMaterials.Add(m);return m;}
  GameObject Part(Transform parent,PrimitiveType primitive,Vector3 p,Vector3 size,Material material){var g=GameObject.CreatePrimitive(primitive);g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=material;var c=g.GetComponent<Collider>();if(c){c.enabled=false;Destroy(c);}return g;}
  void BuildSection(Transform parent,int index){
   float w=spec.Width,l=spec.SectionLength,h=spec.Height,c=spec.Chamfer;bool front=index==0,rear=index==spec.Sections-1;
   Prism(parent,"Body",w,l,h,.17f,c,paint);Prism(parent,"Roof",w*.94f,l*.96f,.12f,h+.17f,c,roof);
   float wy=.17f+h*.68f;float windowH=h*.38f;float endW=w-2*c;
   Prism(parent,"Lower skirt",w*.96f,l*.95f,.115f,.135f,c,dark);
   if(spec.Modern)Prism(parent,"Upper fascia",w*.98f,l*.97f,.065f,h+.17f,c,trim);
   else Prism(parent,"Retro waist stripe",w*1.005f,l*.99f,.105f,.17f+h*.43f,c,trim);
   // Dark window band plus pillars and doors for a distinct tram silhouette.
   for(int side=-1;side<=1;side+=2){
    int windows=l>1.8f?(spec.Id==5?5:4):(spec.Id==1?3:2);float span=l-2*c-.12f, pitch=span/windows;
    for(int k=0;k<windows;k++){float z=-span*.5f+(k+.5f)*pitch;Part(parent,PrimitiveType.Cube,new Vector3(side*(w*.5f+.008f),wy,z),new Vector3(.022f,windowH,pitch*.78f),glass);}
    float doorZ=span*.25f;Part(parent,PrimitiveType.Cube,new Vector3(side*(w*.5f+.012f),.17f+h*.44f,doorZ),new Vector3(.024f,h*.70f,pitch*.55f),dark);
    Part(parent,PrimitiveType.Cube,new Vector3(side*(w*.5f+.026f),wy,doorZ),new Vector3(.015f,windowH,pitch*.40f),glass);
    Part(parent,PrimitiveType.Cube,new Vector3(side*(w*.5f+.035f),.17f+h*.37f,doorZ),new Vector3(.014f,h*.05f,pitch*.37f),trim);
    Part(parent,PrimitiveType.Cube,new Vector3(side*(w*.5f+.036f),.17f+h*.46f,doorZ),new Vector3(.014f,h*.64f,.018f),dark);
   }
   if(front)Cab(parent,1,l,endW,h,wy,windowH,true);
   if(rear)Cab(parent,-1,l,endW,h,wy,windowH,spec.DoubleCab);
   Part(parent,PrimitiveType.Cube,new Vector3(0,h+.33f,0),new Vector3(w*.58f,.13f,l*.36f),dark);
   for(int rib=0;rib<3;rib++)Part(parent,PrimitiveType.Cube,new Vector3(0,h+.407f,-l*.12f+rib*l*.12f),new Vector3(w*.42f,.024f,.024f),metal);
   if(index==0){float z=0;var arm=Part(parent,PrimitiveType.Cube,new Vector3(0,h+.55f,z-.06f),new Vector3(.055f,.055f,.48f),dark);arm.transform.localRotation=Quaternion.Euler(48,0,0);var upper=Part(parent,PrimitiveType.Cube,new Vector3(0,h+.71f,z-.06f),new Vector3(.055f,.055f,.42f),dark);upper.transform.localRotation=Quaternion.Euler(-45,0,0);Part(parent,PrimitiveType.Cube,new Vector3(0,h+.84f,z+.08f),new Vector3(w*.64f,.045f,.06f),dark);}
  }
  void Cab(Transform parent,int sign,float l,float w,float h,float y,float wh,bool cab){
   float z=sign*(l*.5f+.008f);if(cab||!spec.Modern)Part(parent,PrimitiveType.Cube,new Vector3(0,y,z),new Vector3(w*.88f,wh,.025f),glass);
   if(cab){
    Part(parent,PrimitiveType.Cube,new Vector3(0,y+wh*.65f,z),new Vector3(w*.46f,.09f,.026f),dark);
    Part(parent,PrimitiveType.Cube,new Vector3(0,y+wh*.65f,z+sign*.017f),new Vector3(w*.28f,.028f,.012f),white);
    if(!spec.Modern)Part(parent,PrimitiveType.Cube,new Vector3(0,y,z+sign*.02f),new Vector3(.032f,wh,.018f),trim);
    for(int side=-1;side<=1;side+=2)Part(parent,PrimitiveType.Cube,new Vector3(side*w*.43f,y-wh*.3f,z+sign*.025f),new Vector3(.052f,.055f,.065f),dark);
   }
   Part(parent,PrimitiveType.Cube,new Vector3(0,.18f+h*.12f,z),new Vector3(w*.84f,.07f,.05f),dark);
   for(int side=-1;side<=1;side+=2)Part(parent,PrimitiveType.Sphere,new Vector3(side*w*.32f,.17f+h*.23f,z+sign*.025f),new Vector3(.12f,.10f,.07f),sign==1?white:red);
  }
  void Prism(Transform parent,string name,float w,float l,float h,float bottom,float c,Material material){
   float x=w*.5f,z=l*.5f;c=Mathf.Min(c,Mathf.Min(x,z)*.8f);
   Vector2[] ring={new Vector2(-x+c,-z),new Vector2(x-c,-z),new Vector2(x,-z+c),new Vector2(x,z-c),new Vector2(x-c,z),new Vector2(-x+c,z),new Vector2(-x,z-c),new Vector2(-x,-z+c)};
   var v=new List<Vector3>();var indices=new List<int>();
   for(int i=0;i<8;i++){var a=ring[i];var b=ring[(i+1)%8];int start=v.Count;v.Add(new Vector3(a.x,bottom,a.y));v.Add(new Vector3(a.x,bottom+h,a.y));v.Add(new Vector3(b.x,bottom+h,b.y));v.Add(new Vector3(b.x,bottom,b.y));indices.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});}
   for(int top=0;top<=1;top++){int start=v.Count;foreach(var p in ring)v.Add(new Vector3(p.x,bottom+top*h,p.y));for(int i=1;i<7;i++){indices.Add(start);indices.Add(start+(top==1?i+1:i));indices.Add(start+(top==1?i:i+1));}}
   var mesh=new Mesh{name=name};mesh.SetVertices(v);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();ownedMeshes.Add(mesh);
   var obj=new GameObject(name);obj.transform.SetParent(parent,false);obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=material;
  }
  static Vector3 Position(PathPoint p,float y)=>new Vector3((float)p.X,y,(float)p.Y);
  public void Pose(MotionHistory path,Vector2 heading,float dt){
   if(sections==null)return;float y=transform.position.y;
   for(int i=0;i<sections.Length;i++){
    double d=i*spec.Pitch;Vector3 p=Position(path.Sample(d),y);Vector3 tangent=Position(path.Sample(Math.Max(0,d-.25)),y)-Position(path.Sample(d+.25),y);
    if(i==0)tangent=new Vector3(heading.x,0,heading.y);if(tangent.sqrMagnitude<.00001f)tangent=sections[i].forward;
    double wheelAngle=wheelMotion[i].Update(p.x,p.z,WheelRadius,dt<=0);
    foreach(var wheel in wheels[i])wheel.localRotation=Quaternion.Euler((float)wheelAngle,0,0);
    sections[i].position=p;var rotation=Quaternion.LookRotation(tangent);sections[i].rotation=dt<=0?rotation:Quaternion.Slerp(sections[i].rotation,rotation,1-Mathf.Exp(-dt*18));
   }
   for(int i=0;i<joints.Length;i++){var a=sections[i].position-sections[i].forward*spec.SectionLength*.5f;var b=sections[i+1].position+sections[i+1].forward*spec.SectionLength*.5f;var d=a-b;joints[i].position=(a+b)*.5f+Vector3.up*.48f;if(d.sqrMagnitude>.00001f)joints[i].rotation=Quaternion.LookRotation(d);joints[i].localScale=new Vector3(spec.Width*.76f,.64f,Mathf.Max(.12f,d.magnitude+.12f));}
  }
  public void SetReplayWheelTravel(double distance){if(wheels==null)return;float angle=(float)((distance/WheelRadius*180/Math.PI)%360);foreach(var set in wheels)foreach(var wheel in set)wheel.localRotation=Quaternion.Euler(angle,0,0);}
  void OnDestroy(){foreach(var m in ownedMeshes)if(m)Destroy(m);foreach(var m in ownedMaterials)if(m)Destroy(m);}
 }
}
