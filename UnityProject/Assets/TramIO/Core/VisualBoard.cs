namespace TramIO {
 // Visual-only geometry: capture and collisions remain on the existing board.
 public static class VisualBoard {
  // Bit order: bottom-left, top-left, top-right, bottom-right in XZ.
  public static int Corners(Board board,int id,int x,int z){
   if(id<=0||board.Owner(x,z)!=id)return 0;
   bool l=board.Owner(x-1,z)!=id,r=board.Owner(x+1,z)!=id;
   bool d=board.Owner(x,z-1)!=id,u=board.Owner(x,z+1)!=id;
   return (l&&d?1:0)|(l&&u?2:0)|(r&&u?4:0)|(r&&d?8:0);
  }
 }
}
