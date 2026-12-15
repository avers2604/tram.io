using System;
using System.Collections.Generic;
namespace TramIO {
 public enum PlayMode { Classic, Timed, Endless, Observer }
 public static class ExtendedRules {
  public const float RespawnDelay=3f;
  public static bool EndOnLast(PlayMode mode)=>mode!=PlayMode.Endless;
  public static bool EndOnArea(PlayMode mode)=>mode==PlayMode.Classic;
  public static bool Records(PlayMode mode)=>mode!=PlayMode.Observer;
  public static PlayMode ModeFrom(int value)=>value>=0&&value<=3?(PlayMode)value:PlayMode.Classic;
  // Entire start patch plus margin must be neutral and free of any active trail.
  public static bool SafeSpawn(Board board,int x,int y){for(int j=y-4;j<=y+4;j++)for(int i=x-4;i<=x+4;i++)if(!board.Inside(i,j)||board.Owner(i,j)!=0||board.TrailAt(i,j)!=0)return false;return true;}
  public static bool TrySpawn(Board board,int offset,Func<int,int,bool> clear,out int x,out int y){int n=board.Size,total=n*n;int start=(int)(((long)offset%total+total)%total);for(int k=0;k<total;k++){int i=(start+k)%total;int a=i%n,b=i/n;if(clear(a,b)&&SafeSpawn(board,a,b)){x=a;y=b;return true;}}x=y=-1;return false;}
 }
 [Serializable] public sealed class SavedArena {public string id,code;}
 [Serializable] public sealed class ArenaLibrary {
  public const int Capacity=32;
  public List<SavedArena> maps=new List<SavedArena>();
  public bool Save(bool[] mask,out string id){id=null;if(CustomArena.Validate(mask)!=CustomArenaError.None)return false;string key=CustomArena.Id(mask);if(maps==null)maps=new List<SavedArena>();foreach(var m in maps)if(m!=null&&m.id==key){id=key;return true;}if(maps.Count>=Capacity)return false;maps.Add(new SavedArena{id=key,code=CustomArena.Encode(mask)});id=key;return true;}
  public bool Remove(string id)=>maps!=null&&maps.RemoveAll(m=>m!=null&&m.id==id)>0;
  public bool TryLoad(string id,out bool[] mask){mask=null;if(maps==null)return false;foreach(var m in maps)if(m!=null&&m.id==id&&CustomArena.TryDecode(m.code,out var data)&&CustomArena.Id(data)==id&&CustomArena.Validate(data)==CustomArenaError.None){mask=data;return true;}return false;}
 }
}
