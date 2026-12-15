using System;
using System.Globalization;
using System.Text;
namespace TramIO {
 public readonly struct ProfileSample {
  public readonly int Budget,Tier,GC0,Thermal;public readonly FrameReport Frame;public readonly double CpuMs,GpuMs;public readonly long UnityBytes,ManagedBytes;
  public ProfileSample(int budget,int tier,FrameReport frame,double cpu,double gpu,long unity,long managed,int gc,int thermal){Budget=budget;Tier=tier;Frame=frame;CpuMs=cpu;GpuMs=gpu;UnityBytes=unity;ManagedBytes=managed;GC0=gc;Thermal=thermal;}
 }
 public sealed class ProfileHistory {
  public const int Capacity=300;
  readonly ProfileSample[] rows;int start,count;long sequence;
  public ProfileHistory(int capacity=Capacity){if(capacity<1||capacity>Capacity)throw new ArgumentOutOfRangeException(nameof(capacity));rows=new ProfileSample[capacity];}
  public int Count=>count;
  public void Clear(){start=count=0;sequence=0;}
  public void Add(ProfileSample row){rows[(start+count)%rows.Length]=row;if(count==rows.Length)start=(start+1)%rows.Length;else count++;sequence++;}
  public ProfileSample At(int index){if(index<0||index>=count)throw new ArgumentOutOfRangeException(nameof(index));return rows[(start+index)%rows.Length];}
  public static bool ValidTiming(double value)=>value>0&&!double.IsNaN(value)&&!double.IsInfinity(value);
  static string Number(double value)=>value.ToString("F3",CultureInfo.InvariantCulture);
  static string Timing(double value)=>ValidTiming(value)?Number(value):"n/a";
  static string Integer(long value)=>value.ToString(CultureInfo.InvariantCulture);
  public string ToTsv(){var sb=new StringBuilder("sample\ttarget_fps\tquality_tier\tfps\tmean_ms\tmax_ms\tslow_frames\tcpu_sample_ms\tgpu_sample_ms\tunity_bytes\tmanaged_bytes\tgc0\tthermal\n");for(int i=0;i<count;i++){var r=At(i);sb.Append(Integer(sequence-count+i+1)).Append('\t').Append(Integer(r.Budget)).Append('\t').Append(Integer(r.Tier)).Append('\t').Append(Number(r.Frame.Fps)).Append('\t').Append(Number(r.Frame.MeanMs)).Append('\t').Append(Number(r.Frame.MaxMs)).Append('\t').Append(Integer(r.Frame.SlowFrames)).Append('\t').Append(Timing(r.CpuMs)).Append('\t').Append(Timing(r.GpuMs)).Append('\t').Append(r.UnityBytes>0?Integer(r.UnityBytes):"n/a").Append('\t').Append(r.ManagedBytes>0?Integer(r.ManagedBytes):"n/a").Append('\t').Append(Integer(r.GC0)).Append('\t').Append(r.Thermal>=0?Integer(r.Thermal):"n/a").Append('\n');}return sb.ToString();}
 }
}
