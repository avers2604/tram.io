using System;
using System.Diagnostics;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEditor;
namespace TramIO {
 public static class BurstPackingPilot {
  [BurstCompile(CompileSynchronously=true)]
  struct PackJob:IJobParallelFor {
   [ReadOnly] public NativeArray<int> Owners,Trails;
   [ReadOnly] public NativeArray<byte> Mask;
   [WriteOnly] public NativeArray<byte> Output;
   public void Execute(int i){int o=Owners[i],t=Trails[i];Output[i]=Mask[i]==0?(byte)255:(uint)o>6u||(uint)t>6u?(byte)254:(byte)(o|(t<<3));}
  }
  static void Equal(byte[] a,byte[] b){for(int i=0;i<a.Length;i++)if(a[i]!=b[i]||b[i]==254)throw new InvalidOperationException("Packing mismatch at "+i);}
  static double Measure(Action action,int iterations){var watch=Stopwatch.StartNew();for(int i=0;i<iterations;i++)action();return watch.Elapsed.TotalMilliseconds/iterations;}
  static void Compare(int size,bool irregular){int n=size*size;var random=new Random(182);var mask=new bool[n];for(int i=0;i<n;i++)mask[i]=!irregular||random.NextDouble()>.3;var board=new Board(size,mask);for(int i=0;i<n;i++)if(mask[i]){board.Seed(random.Next(7),i%size,i/size,0);board.Trail(i%size,i/size,random.Next(7));}
   var expected=new byte[n];var managed=new byte[n];var actual=new byte[n];var o=new int[n];var t=new int[n];var m=new byte[n];
   using(var no=new NativeArray<int>(n,Allocator.Persistent))using(var nt=new NativeArray<int>(n,Allocator.Persistent))using(var nm=new NativeArray<byte>(n,Allocator.Persistent))using(var output=new NativeArray<byte>(n,Allocator.Persistent)){
    var job=new PackJob{Owners=no,Trails=nt,Mask=nm,Output=output};
    void Baseline(){for(int y=0;y<size;y++)for(int x=0;x<size;x++){int i=y*size+x;if(!board.Inside(x,y)){expected[i]=255;continue;}int own=board.Owner(x,y),trail=board.TrailAt(x,y);if((uint)own>6u||(uint)trail>6u)throw new ArgumentException("Invalid owner or trail");expected[i]=(byte)(own|(trail<<3));}}
    void Native(bool parallel){board.CopyReplayInputs(o,t,m);no.CopyFrom(o);nt.CopyFrom(t);nm.CopyFrom(m);if(parallel)job.Schedule(n,128).Complete();else job.Run(n);output.CopyTo(actual);}
    Baseline();board.CopyReplayCells(managed);Equal(expected,managed);Native(false);Equal(expected,actual);Native(true);Equal(expected,actual);
    // All reported times include input export and output copying, not just the job kernel.
    const int iterations=200;double old=Measure(Baseline,iterations),direct=Measure(()=>board.CopyReplayCells(managed),iterations),single=Measure(()=>Native(false),iterations),parallel=Measure(()=>Native(true),iterations);
    Equal(expected,actual);UnityEngine.Debug.Log($"Packing {size}x{size}, irregular={irregular}: old {old:F4} ms, direct {direct:F4} ms, Burst Run {single:F4} ms, Jobs Schedule {parallel:F4} ms; Burst enabled={BurstCompiler.IsEnabled}");
   }
  }
  [MenuItem("Tram.io/Performance/Run Burst packing pilot")]
  public static void Run(){Compare(96,false);Compare(96,true);Compare(256,false);Compare(256,true);}
 }
}
