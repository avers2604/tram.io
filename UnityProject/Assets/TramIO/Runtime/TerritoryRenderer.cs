using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace TramIO {
 // Smooth visual-only marching-square patches with rounded convex and concave edges.
 // The board remains authoritative for capture, trails, bots, statistics and replays.
 public sealed class TerritoryRenderer {
  readonly Mesh mesh; readonly List<Vector3> vertices=new List<Vector3>(32768), normals=new List<Vector3>(32768);
  readonly List<int>[] indices; readonly Vector2[] inset=new Vector2[16], inward=new Vector2[16];
  readonly bool[] edge=new bool[16]; readonly float top,baseHeight,bevelHeight,bevelWidth;
  public TerritoryRenderer(Mesh mesh,int colors,bool arena=false){this.mesh=mesh;indices=new List<int>[colors];for(int i=0;i<colors;i++)indices[i]=new List<int>(4096);top=arena?0:.19f;baseHeight=arena?-.28f:.015f;bevelHeight=arena?.075f:.065f;bevelWidth=.065f;mesh.indexFormat=IndexFormat.UInt32;mesh.MarkDynamic();}
  static Vector2 P(ContourPoint p)=>new Vector2(p.X,p.Y);
  static Vector3 V(Vector2 p,float h,float x,float z)=>new Vector3(p.x+x,h,p.y+z);
  static bool TileEdge(Vector2 a,Vector2 b)=>(a.x==b.x&&(a.x==0||a.x==1))||(a.y==b.y&&(a.y==0||a.y==1));
  static Vector2 Right(Vector2 a,Vector2 b){var d=b-a;return new Vector2(d.y,-d.x).normalized;}
  void Add(Vector3 p,Vector3 n){vertices.Add(p);normals.Add(n);}
  void Quad(int id,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 na,Vector3 nb){int n=vertices.Count;Add(a,na);Add(b,nb);Add(c,nb);Add(d,na);var l=indices[id-1];l.Add(n);l.Add(n+1);l.Add(n+2);l.Add(n);l.Add(n+2);l.Add(n+3);}
  void Patch(int id,ContourPoint[] p,float x,float z){int count=p.Length;
   for(int k=0;k<count;k++)edge[k]=!TileEdge(P(p[k]),P(p[(k+1)%count]));
   for(int k=0;k<count;k++){int prev=(k+count-1)%count;var a=P(p[k]);Vector2 n=Vector2.zero;if(edge[prev])n+=Right(P(p[prev]),a);if(edge[k])n+=Right(a,P(p[(k+1)%count]));
    // At a shared tile edge, constrain the inset along that edge. Adjacent patches meet exactly.
    if(a.x==0||a.x==1)n.x=0;if(a.y==0||a.y==1)n.y=0;inward[k]=n.normalized;inset[k]=a+inward[k]*bevelWidth;
   }
   int start=vertices.Count;for(int k=0;k<count;k++)Add(V(inset[k],top,x,z),Vector3.up);var list=indices[id-1];for(int k=1;k<count-1;k++){list.Add(start);list.Add(start+k);list.Add(start+k+1);}
   for(int k=0;k<count;k++){if(!edge[k])continue;int j=(k+1)%count;var a=P(p[k]);var b=P(p[j]);var na=new Vector3(-inward[k].x,0,-inward[k].y);var nb=new Vector3(-inward[j].x,0,-inward[j].y);float shoulder=top-bevelHeight;
    Quad(id,V(a,baseHeight,x,z),V(b,baseHeight,x,z),V(b,shoulder,x,z),V(a,shoulder,x,z),na,nb);
    Quad(id,V(a,shoulder,x,z),V(b,shoulder,x,z),V(inset[j],top,x,z),V(inset[k],top,x,z),(na*bevelHeight+Vector3.up*bevelWidth).normalized,(nb*bevelHeight+Vector3.up*bevelWidth).normalized);
   }
  }
  int[] samples;int stride;
  void PrepareSamples(Board board,bool arena){int n=board.Size;stride=n+2;if(samples==null||samples.Length!=stride*stride)samples=new int[stride*stride];for(int z=0;z<n;z++)for(int x=0;x<n;x++)samples[(z+1)*stride+x+1]=arena?(board.Inside(x,z)?1:0):board.Owner(x,z);}
  int Sample(int x,int z)=>samples[(z+1)*stride+x+1];
  public void Rebuild(Board board,bool arena=false){PrepareSamples(board,arena);vertices.Clear();normals.Clear();foreach(var list in indices)list.Clear();
   // One extra tile on each side provides empty samples around all board boundaries.
   for(int z=-1;z<board.Size;z++)for(int x=-1;x<board.Size;x++){
    int a=Sample(x,z),b=Sample(x,z+1),c=Sample(x+1,z+1),d=Sample(x+1,z);
    if(a==0&&b==0&&c==0&&d==0)continue;
    if(a>0&&a<=indices.Length&&a==b&&a==c&&a==d){
     int end=x+1;while(end<board.Size&&Sample(end+1,z)==a&&Sample(end+1,z+1)==a)end++;
     // Merge consecutive fully interior tiles into one quad.
     Quad(a,new Vector3(x+.5f,top,z+.5f),new Vector3(x+.5f,top,z+1.5f),new Vector3(end+.5f,top,z+1.5f),new Vector3(end+.5f,top,z+.5f),Vector3.up,Vector3.up);x=end-1;continue;
    }
    for(int id=1;id<=indices.Length;id++){int mask=(a==id?1:0)|(b==id?2:0)|(c==id?4:0)|(d==id?8:0);if(mask==0)continue;foreach(var p in ContourTiles.For(mask))Patch(id,p,x+.5f,z+.5f);}
   }
   mesh.Clear();mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.subMeshCount=indices.Length;for(int i=0;i<indices.Length;i++)mesh.SetTriangles(indices[i],i,false);mesh.RecalculateBounds();
  }
 }
}
