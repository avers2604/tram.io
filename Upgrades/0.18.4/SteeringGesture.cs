namespace TramIO {
 // One contact owns steering until all contacts lift. The last heading persists on release.
 public sealed class SteeringGesture {
  bool touches,hasOwner,touchClaimed=true,seen,mouseActive,mouseBlocked=true;int owner;float startX,startY;
  public void Reset(){touches=hasOwner=seen=mouseActive=false;touchClaimed=mouseBlocked=true;}
  public void StartFrame(bool hasTouches,bool mouseHeld){touches=hasTouches;seen=false;if(touches){mouseActive=false;mouseBlocked=true;}else{hasOwner=touchClaimed=false;if(!mouseHeld){mouseBlocked=false;mouseActive=false;}}}
  bool Delta(float x,float y,float threshold,out float dx,out float dy){dx=x-startX;dy=y-startY;if(dx*dx+dy*dy>threshold*threshold)return true;dx=dy=0;return false;}
  public bool Touch(int id,bool began,bool ended,bool allowed,float x,float y,float threshold,out float dx,out float dy){dx=dy=0;if(!touches)return false;if(!touchClaimed&&began&&!ended&&allowed){hasOwner=touchClaimed=true;owner=id;startX=x;startY=y;}if(!hasOwner||owner!=id)return false;seen=true;if(ended){hasOwner=false;return false;}return Delta(x,y,threshold,out dx,out dy);}
  public bool Mouse(bool down,bool held,bool allowed,float x,float y,float threshold,out float dx,out float dy){dx=dy=0;if(touches||mouseBlocked||!held){mouseActive=false;return false;}if(down){mouseActive=allowed;startX=x;startY=y;}return mouseActive&&Delta(x,y,threshold,out dx,out dy);}
  public void EndFrame(){if(!seen)hasOwner=false;}
 }
}
