using System;
using System.Security.Cryptography;
namespace TramIO {
 public enum CustomArenaError { None, InvalidSize, TooSmall, Disconnected, NoStarts }
 public static class CustomArena {
  public const int Size=96, MinArea=1500, Margin=4, CodeLength=1540;
  const string Prefix="TA1:";
  static byte[] Pack(bool[] mask){if(mask==null||mask.Length!=Size*Size)throw new ArgumentException("Invalid arena mask");var bytes=new byte[mask.Length/8];for(int i=0;i<mask.Length;i++)if(mask[i])bytes[i/8]|=(byte)(1<<(i%8));return bytes;}
  public static string Encode(bool[] mask)=>Prefix+Convert.ToBase64String(Pack(mask));
  public static bool TryDecode(string code,out bool[] mask){mask=null;if(code==null||code.Length!=CodeLength||!code.StartsWith(Prefix,StringComparison.Ordinal))return false;try{var b=Convert.FromBase64String(code.Substring(Prefix.Length));if(b.Length!=Size*Size/8)return false;var data=new bool[Size*Size];for(int i=0;i<data.Length;i++)data[i]=(b[i/8]&(1<<(i%8)))!=0;mask=data;return true;}catch(FormatException){return false;}}
  public static string Id(bool[] mask){using(var sha=SHA256.Create()){return BitConverter.ToString(sha.ComputeHash(Pack(mask))).Replace("-","").ToLowerInvariant();}}
  public static CustomArenaError Validate(bool[] mask){
   if(mask==null||mask.Length!=Size*Size)return CustomArenaError.InvalidSize;int count=0,start=-1;for(int i=0;i<mask.Length;i++)if(mask[i]){count++;if(start<0)start=i;}if(count<MinArea)return CustomArenaError.TooSmall;
   var visited=new bool[mask.Length];var q=new int[mask.Length];int head=0,tail=0;void Add(int x,int y){if(x<0||y<0||x>=Size||y>=Size)return;int i=y*Size+x;if(!mask[i]||visited[i])return;visited[i]=true;q[tail++]=i;}
   Add(start%Size,start/Size);while(head<tail){int i=q[head++],x=i%Size,y=i/Size;Add(x-1,y);Add(x+1,y);Add(x,y-1);Add(x,y+1);}if(tail!=count)return CustomArenaError.Disconnected;
   try{ArenaRules.Starts(new Board(Size,mask));}catch(InvalidOperationException){return CustomArenaError.NoStarts;}return CustomArenaError.None;
  }
  public static void Stroke(bool[] mask,int x0,int y0,int x1,int y1,int radius,bool value){if(mask==null||mask.Length!=Size*Size)throw new ArgumentException("Invalid mask");if(x0<0||x0>=Size||y0<0||y0>=Size||x1<0||x1>=Size||y1<0||y1>=Size||radius<1||radius>16)throw new ArgumentOutOfRangeException();int steps=Math.Max(Math.Abs(x1-x0),Math.Abs(y1-y0));for(int s=0;s<=steps;s++){int x=steps==0?x0:(int)Math.Round(x0+(x1-x0)*(double)s/steps),y=steps==0?y0:(int)Math.Round(y0+(y1-y0)*(double)s/steps);for(int j=Math.Max(0,y-radius);j<=Math.Min(Size-1,y+radius);j++)for(int i=Math.Max(0,x-radius);i<=Math.Min(Size-1,x+radius);i++)if((i-x)*(i-x)+(j-y)*(j-y)<=radius*radius)mask[j*Size+i]=value;}}
  // Fit the nonempty bounding box to the arena with a margin, keeping its aspect ratio.
  public static bool[] Fit(bool[] source,int width,int height){if(width<1||height<1||width>2048||height>2048||source==null||source.Length!=width*height)throw new ArgumentException("Invalid image dimensions");int minX=width,minY=height,maxX=-1,maxY=-1;for(int y=0;y<height;y++)for(int x=0;x<width;x++)if(source[y*width+x]){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}var result=new bool[Size*Size];if(maxX<0)return result;int w=maxX-minX+1,h=maxY-minY+1;double scale=(Size-2*Margin)/(double)Math.Max(w,h);int tw=Math.Max(1,(int)Math.Round(w*scale)),th=Math.Max(1,(int)Math.Round(h*scale));int left=(Size-tw)/2,bottom=(Size-th)/2;for(int y=0;y<th;y++)for(int x=0;x<tw;x++){int sx=minX+Math.Min(w-1,(int)((x+.5)*w/tw)),sy=minY+Math.Min(h-1,(int)((y+.5)*h/th));result[(bottom+y)*Size+left+x]=source[sy*width+sx];}return result;}
 }
}
