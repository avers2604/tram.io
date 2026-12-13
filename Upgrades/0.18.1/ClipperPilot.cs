using System;
using Clipper2Lib;
using UnityEditor;
namespace TramIO {
 // Editor-only trial: union the actual rounded tile outlines; never alter Board or the runtime mesh.
 public static class ClipperPilot {
  const long Scale=10000;
  static bool At(bool[,] mask,int x,int y)=>x>=0&&y>=0&&x<mask.GetLength(0)&&y<mask.GetLength(1)&&mask[x,y];
  public static Paths64 TilePaths(bool[,] mask){var paths=new Paths64();for(int y=-1;y<mask.GetLength(1);y++)for(int x=-1;x<mask.GetLength(0);x++){
   int m=(At(mask,x,y)?1:0)|(At(mask,x,y+1)?2:0)|(At(mask,x+1,y+1)?4:0)|(At(mask,x+1,y)?8:0);
   foreach(var polygon in ContourTiles.For(m)){var path=new Path64();foreach(var p in polygon)path.Add(new Point64((long)Math.Round((x+.5+p.X)*Scale),(long)Math.Round((y+.5+p.Y)*Scale)));paths.Add(path);}
  }return paths;}
  static double Area(Paths64 p){double sum=0;foreach(var path in p)sum+=Clipper.Area(path);return Math.Abs(sum);}
  static void Check(string name,bool[,] mask,int expected){var input=TilePaths(mask);var timer=System.Diagnostics.Stopwatch.StartNew();var merged=Clipper.Union(input,FillRule.NonZero);timer.Stop();if(Math.Abs(Area(input)-Area(merged))>1||merged.Count!=expected)throw new InvalidOperationException(name+": area or topology mismatch");UnityEngine.Debug.Log($"Clipper pilot {name}: {input.Count} patches -> {merged.Count} contours, {timer.Elapsed.TotalMilliseconds:F3} ms");}
  [MenuItem("Tram.io/Geometry/Run Clipper2 pilot")]
  public static void Run(){var solid=new bool[16,16];var hole=new bool[16,16];for(int y=0;y<16;y++)for(int x=0;x<16;x++){solid[x,y]=true;hole[x,y]=x<5||x>10||y<5||y>10;}var islands=new bool[16,16];islands[2,2]=islands[3,3]=islands[12,12]=true;Check("solid",solid,1);Check("hole",hole,2);Check("islands and diagonals",islands,3);Check("empty",new bool[16,16],0);}
 }
}
