using System;
using System.Collections.Generic;
namespace TramIO {
 public sealed class Board {
  public int Size {get;}
  public int PlayableCount {get;}
  readonly bool[] playable;readonly byte[] clearance;
  readonly int[] owner, trail, visited, queue;
  int stamp;
  readonly Dictionary<int,int> counts=new Dictionary<int,int>();
  void ChangeCount(int id,int delta){counts.TryGetValue(id,out int old);int next=old+delta;if(next==0)counts.Remove(id);else counts[id]=next;}
  void SetOwner(int index,int id){int previous=owner[index];if(previous==id)return;ChangeCount(previous,-1);owner[index]=id;ChangeCount(id,1);}
  static bool[] MakeMask(int size,ArenaShape shape,int seed){if(size<3)throw new ArgumentOutOfRangeException(nameof(size));var mask=new bool[checked(size*size)];for(int y=0;y<size;y++)for(int x=0;x<size;x++)mask[y*size+x]=ArenaRules.Contains(shape,size,x,y,seed);return mask;}
  public Board(int size,ArenaShape shape=ArenaShape.Square,int seed=0):this(size,MakeMask(size,shape,seed)){}
  public Board(int size,bool[] mask){if(size<3)throw new ArgumentOutOfRangeException(nameof(size));if(mask==null||mask.Length!=checked(size*size))throw new ArgumentException("Invalid mask",nameof(mask));Size=size;owner=new int[mask.Length];trail=new int[mask.Length];visited=new int[mask.Length];queue=new int[mask.Length];playable=(bool[])mask.Clone();int count=0;foreach(bool cell in playable)if(cell)count++;PlayableCount=count;if(count>0)counts[0]=count;clearance=new byte[mask.Length];for(int y=0;y<Size;y++)for(int x=0;x<Size;x++){int c=0;if(Inside(x-1,y))c++;if(Inside(x+1,y))c++;if(Inside(x,y-1))c++;if(Inside(x,y+1))c++;clearance[I(x,y)]=(byte)c;}}

  public bool Inside(int x,int y)=>x>=0&&y>=0&&x<Size&&y<Size&&playable[I(x,y)];
  public int Clearance(int x,int y)=>x>=0&&y>=0&&x<Size&&y<Size?clearance[I(x,y)]:0;
  int I(int x,int y)=>y*Size+x;
  public int Owner(int x,int y)=>Inside(x,y)?owner[I(x,y)]:0;
  public int TrailAt(int x,int y)=>Inside(x,y)?trail[I(x,y)]:0;
  public void Trail(int x,int y,int id){if(Inside(x,y)) trail[I(x,y)]=id;}
  public void Seed(int id,int x,int y,int r){for(int j=y-r;j<=y+r;j++)for(int i=x-r;i<=x+r;i++)if(Inside(i,j)){SetOwner(I(i,j),id);trail[I(i,j)]=0;}}
  // Synchronous snapshot on the simulation thread; no mutable backing arrays escape.
  public void CopyReplayCells(byte[] destination){if(destination==null||destination.Length!=owner.Length)throw new ArgumentException("Invalid replay buffer");for(int i=0;i<owner.Length;i++){if(!playable[i]){destination[i]=255;continue;}int o=owner[i],t=trail[i];if((uint)o>6u||(uint)t>6u)throw new ArgumentException("Invalid owner or trail");destination[i]=(byte)(o|(t<<3));}}
  public void CopyReplayInputs(int[] owners,int[] trails,byte[] mask){int n=owner.Length;if(owners==null||trails==null||mask==null||owners.Length!=n||trails.Length!=n||mask.Length!=n||ReferenceEquals(owners,trails))throw new ArgumentException("Invalid snapshot buffers");Array.Copy(owner,owners,n);Array.Copy(trail,trails,n);for(int i=0;i<n;i++)mask[i]=(byte)(playable[i]?1:0);}
  public int Count(int id)=>counts.TryGetValue(id,out int count)?count:0;
  public void Remove(int id){for(int i=0;i<owner.Length;i++){if(owner[i]==id)SetOwner(i,0);if(trail[i]==id)trail[i]=0;}}
  // Adapted from BodhiProtocol/paper-io index.html closePath (MIT, 2026).
  // Ported to a flat C# grid, preallocated traversal storage and enemy-trail reporting.
  public int[] Capture(int id){
   if(id<=0)throw new ArgumentOutOfRangeException(nameof(id));
   for(int i=0;i<owner.Length;i++)if(trail[i]==id){SetOwner(i,id);trail[i]=0;}
   if(stamp==int.MaxValue){Array.Clear(visited,0,visited.Length);stamp=0;}stamp++;
   int read=0,write=0;
   void Enqueue(int x,int y){if(!Inside(x,y))return;int i=I(x,y);if(owner[i]==id||visited[i]==stamp)return;visited[i]=stamp;queue[write++]=i;}
   for(int y=0;y<Size;y++)for(int x=0;x<Size;x++)if(Inside(x,y)&&(!Inside(x-1,y)||!Inside(x+1,y)||!Inside(x,y-1)||!Inside(x,y+1)))Enqueue(x,y);
   while(read<write){int i=queue[read++],x=i%Size,y=i/Size;Enqueue(x-1,y);Enqueue(x+1,y);Enqueue(x,y-1);Enqueue(x,y+1);}
   var cut=new HashSet<int>();
   for(int i=0;i<owner.Length;i++)if(playable[i]&&visited[i]!=stamp&&owner[i]!=id){if(trail[i]>0&&trail[i]!=id){cut.Add(trail[i]);trail[i]=0;}SetOwner(i,id);}
   var victims=new int[cut.Count];cut.CopyTo(victims);Array.Sort(victims);return victims;
  }
  // For multiple closures, read the same board for every flood fill, then commit claims.
  // Existing owners retain contested cells. Enemy trails cut by any closing loop are
  // reported from the pre-commit snapshot, including another closing rider's trail.
  readonly CollisionBatch captureCuts=new CollisionBatch(6);
  int[] claims;
  public CollisionBatch CaptureTogether(int[] ids,int count){
   // Validate the entire batch before clearing results or touching the board.
   if(count<0||count>6)throw new ArgumentOutOfRangeException(nameof(count));
   if(count>0&&ids==null)throw new ArgumentNullException(nameof(ids));
   if(count>0&&count>ids.Length)throw new ArgumentOutOfRangeException(nameof(count));
   int participants=0;
   for(int k=0;k<count;k++){
    int id=ids[k];if(id<=0||id>6)throw new ArgumentOutOfRangeException(nameof(ids));
    int bit=1<<id;if((participants&bit)!=0)throw new ArgumentException("Duplicate closing participant",nameof(ids));participants|=bit;
   }
   captureCuts.Clear();if(count==0)return captureCuts;
   if(count==1){foreach(int victim in Capture(ids[0]))captureCuts.Mark(victim,ids[0]);return captureCuts;}
   if(claims==null)claims=new int[owner.Length];else Array.Clear(claims,0,claims.Length);
   for(int k=0;k<count;k++){
    int id=ids[k];
    if(stamp==int.MaxValue){Array.Clear(visited,0,visited.Length);stamp=0;}stamp++;
    int read=0,write=0;
    void Enqueue(int x,int y){if(!Inside(x,y))return;int i=I(x,y);if(owner[i]==id||trail[i]==id||visited[i]==stamp)return;visited[i]=stamp;queue[write++]=i;}
    for(int y=0;y<Size;y++)for(int x=0;x<Size;x++)if(Inside(x,y)&&(!Inside(x-1,y)||!Inside(x+1,y)||!Inside(x,y-1)||!Inside(x,y+1)))Enqueue(x,y);
    while(read<write){int i=queue[read++],x=i%Size,y=i/Size;Enqueue(x-1,y);Enqueue(x+1,y);Enqueue(x,y-1);Enqueue(x,y+1);}
    for(int i=0;i<owner.Length;i++){
     if(!playable[i]||visited[i]==stamp||(owner[i]==id&&trail[i]!=id))continue;
     if(trail[i]>0&&trail[i]!=id)captureCuts.Mark(trail[i],id);
     if(claims[i]==0)claims[i]=id;else if(claims[i]!=id)claims[i]=-1;
    }
   }
   for(int i=0;i<owner.Length;i++){
    if(claims[i]>0)SetOwner(i,claims[i]);
    int t=trail[i];if(t==0)continue;
    bool closed=false;for(int k=0;k<count;k++)if(ids[k]==t){closed=true;break;}
    if(closed||captureCuts.Dead(t))trail[i]=0;
   }
   return captureCuts;
  }

 }
}
