using NUnit.Framework;
using UnityEngine;
namespace TramIO {
 public class TerritoryMeshTests {
  [TestCase(false)][TestCase(true)] public void SurfaceHasFiniteNondegenerateTriangles(bool arena){
   var b=new Board(9);b.Seed(1,4,4,2);b.Seed(2,5,5,1);var mesh=new Mesh();try{
    new TerritoryRenderer(mesh,arena?1:2,arena).Rebuild(b,arena);var v=mesh.vertices;var n=mesh.normals;Assert.Greater(v.Length,0);Assert.AreEqual(v.Length,n.Length);
    for(int s=0;s<mesh.subMeshCount;s++){var t=mesh.GetTriangles(s);for(int i=0;i<t.Length;i+=3){var cross=Vector3.Cross(v[t[i+1]]-v[t[i]],v[t[i+2]]-v[t[i]]);Assert.Greater(cross.sqrMagnitude,1e-10f);Assert.Greater(Vector3.Dot(cross,n[t[i]]),0);}}
   }finally{Object.DestroyImmediate(mesh);}
  }
  [Test] public void RebuildDoesNotMutateBoard(){var b=new Board(9);b.Seed(1,3,3,1);b.Trail(6,6,2);int before=b.Count(1);var mesh=new Mesh();try{var r=new TerritoryRenderer(mesh,2);r.Rebuild(b);Assert.AreEqual(before,b.Count(1));Assert.AreEqual(2,b.TrailAt(6,6));b.Remove(1);r.Rebuild(b);Assert.AreEqual(0,mesh.vertexCount);}finally{Object.DestroyImmediate(mesh);}}
 }
}
