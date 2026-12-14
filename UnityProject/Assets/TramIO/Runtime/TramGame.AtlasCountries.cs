using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  bool atlasCountryDirty=true; bool[] atlasCountryFlags; byte[] atlasCountryRaster;
  void RefreshCountryAtlas(){
   if(atlasWorld&&!atlasCountryDirty)return;
   atlasCountryDirty=false;var flags=AtlasCountries.Completed(AtlasRecord);
   if(atlasWorld&&atlasCountryFlags!=null){bool same=true;for(int i=1;i<flags.Length;i++)if(flags[i]!=atlasCountryFlags[i]){same=false;break;}if(same)return;}
   if(atlasCountryRaster==null)atlasCountryRaster=AtlasCountries.Decode();
   var next=BuildCountryAtlas(atlasCountryRaster,flags);if(atlasWorld)Destroy(atlasWorld);atlasWorld=next;atlasCountryFlags=flags;
  }
  static byte CountryPixel(byte[] raster,int x,int y)=>AtlasCountries.Cell(raster,(x%720+720)%720/2,Mathf.Clamp(y,0,359)/2);
  static Texture2D BuildCountryAtlas(byte[] raster,bool[] completed){
   const int w=720,h=360;var pixels=new Color32[w*h];
   Color sea=new Color(.14f,.67f,.91f),shade=new Color(.13f,.48f,.64f),land=new Color(.95f,.98f,.92f),green=new Color(.25f,.76f,.30f),border=new Color(.99f,1,.98f);
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
    byte id=CountryPixel(raster,x,y);Color c;
    if(id==0)c=CountryPixel(raster,x-2,y+3)==0?sea:Color.Lerp(sea,shade,.55f);
    else{c=completed[id]?green:land;byte east=CountryPixel(raster,x+1,y),north=CountryPixel(raster,x,y+1);if(east!=id||north!=id)c=Color.Lerp(c,border,.8f);}
    pixels[y*w+x]=c;
   }
   var t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;t.SetPixels32(pixels);t.Apply(false,true);return t;
  }
 }
}
