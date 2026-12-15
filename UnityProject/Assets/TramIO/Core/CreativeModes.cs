using System;
using System.Collections.Generic;
namespace TramIO {
 public static class GeneratedArena {
  // Stable integer hash; no dependency on Unity's global random state.
  static uint Hash(uint v){unchecked{v^=v>>16;v*=0x7feb352du;v^=v>>15;v*=0x846ca68bu;return v^(v>>16);}}
  static double Unit(int seed,uint salt)=>Hash(unchecked((uint)seed+salt))/4294967295d;
  public static bool Contains(int seed,int size,int x,int y){
   if(size<=0||x<0||y<0||x>=size||y>=size)return false;
   double dx=(x+.5-size*.5)/(size*.5),dy=(y+.5-size*.5)/(size*.5),a=Math.Atan2(dy,dx);
   double limit=.73+(.08+.07*Unit(seed,11))*Math.Cos((2+(int)(Unit(seed,23)*3.999))*a+2*Math.PI*Unit(seed,31))
      +(.05+.05*Unit(seed,41))*Math.Cos((5+(int)(Unit(seed,53)*3.999))*a+2*Math.PI*Unit(seed,61));
   return dx*dx+dy*dy<=limit*limit;
  }
 }
 public static class CreativeRules {
  public const int TimedSeconds=180;
  public static bool TimeExpired(float seconds)=>seconds>=TimedSeconds;
  public static int CompareTerritory(int player,int opponent)=>player.CompareTo(opponent);
 }
 [Serializable] public sealed class MatchEntry {
  public string arena; public int seed,kills,combo,seconds; public float peak; public bool timed,win,draw; public int mode;
 }
 [Serializable] public sealed class LocalHistory {
  public const int Capacity=20;
  public int matches,wins,kills;public float best;public List<MatchEntry> entries=new List<MatchEntry>();
  public List<MatchEntry> bestEntries=new List<MatchEntry>();public int galleryVersion;
  public void EnsureGallery(){if(bestEntries==null)bestEntries=new List<MatchEntry>();if(galleryVersion==0){bestEntries.Clear();if(entries!=null)foreach(var e in entries)if(e!=null)bestEntries.Add(e);galleryVersion=1;}SortGallery();}
  void SortGallery(){bestEntries.RemoveAll(e=>e==null);bestEntries.Sort((a,b)=>{int c=b.peak.CompareTo(a.peak);return c!=0?c:b.kills.CompareTo(a.kills);});if(bestEntries.Count>Capacity)bestEntries.RemoveRange(Capacity,bestEntries.Count-Capacity);}
  public void Add(MatchEntry entry){if(entry==null)throw new ArgumentNullException(nameof(entry));if(entries==null)entries=new List<MatchEntry>();EnsureGallery();bestEntries.Add(entry);SortGallery();matches++;if(entry.win)wins++;kills+=Math.Max(0,entry.kills);best=Math.Max(best,entry.peak);entries.Insert(0,entry);if(entries.Count>Capacity)entries.RemoveRange(Capacity,entries.Count-Capacity);}
 }
}
