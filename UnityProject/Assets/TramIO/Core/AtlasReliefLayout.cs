using System;
namespace TramIO {
 public static class AtlasReliefLayout {
  public const int Top=0,Border=1,Coast=2;
  public readonly struct Piece {
   public readonly int Kind,Id,X0,Y0,X1,Y1;
   public Piece(int kind,int id,int x0,int y0,int x1,int y1){Kind=kind;Id=id;X0=x0;Y0=y0;X1=x1;Y1=y1;}
  }
  public static void Visit(byte[] raster,int width,int height,Action<Piece> emit){
   if(width<=0||height<=0||raster==null||(long)width*height!=raster.Length||emit==null)throw new ArgumentException("Invalid atlas raster");
   int At(int x,int y)=>x>=0&&x<width&&y>=0&&y<height?raster[y*width+x]:0;
   void Edge(int id,int other,int x,int y,int xx,int yy,bool primary){if(other==0)emit(new Piece(Coast,id,x,y,xx,yy));else if(other!=id&&primary)emit(new Piece(Border,id,x,y,xx,yy));}
   for(int y=0;y<height;y++){
    for(int x=0;x<width;){int id=At(x,y),end=x+1;while(end<width&&At(end,y)==id)end++;if(id!=0)emit(new Piece(Top,id,x,y,end,y+1));x=end;}
    for(int x=0;x<width;x++){int id=At(x,y);if(id==0)continue;Edge(id,At(x-1,y),x,y,x,y+1,false);Edge(id,At(x+1,y),x+1,y,x+1,y+1,true);Edge(id,At(x,y-1),x,y,x+1,y,false);Edge(id,At(x,y+1),x,y+1,x+1,y+1,true);}
   }
  }
 }
}
