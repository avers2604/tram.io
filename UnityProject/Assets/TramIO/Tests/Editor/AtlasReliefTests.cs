using NUnit.Framework;
using System.Collections.Generic;
namespace TramIO {
 public class AtlasReliefTests {
  [Test] public void TopRunsCoverEveryLandCellExactlyOnce(){var raster=new byte[]{1,1,0,2,2,2};var seen=new int[6];AtlasReliefLayout.Visit(raster,3,2,p=>{if(p.Kind!=AtlasReliefLayout.Top)return;for(int y=p.Y0;y<p.Y1;y++)for(int x=p.X0;x<p.X1;x++)seen[y*3+x]++;});for(int i=0;i<6;i++)Assert.AreEqual(raster[i]==0?0:1,seen[i]);}
  [Test] public void CoastAndBorderAreDistinct(){int coast=0,border=0;AtlasReliefLayout.Visit(new byte[]{1,2},2,1,p=>{if(p.Kind==AtlasReliefLayout.Coast)coast++;if(p.Kind==AtlasReliefLayout.Border)border++;});Assert.AreEqual(6,coast);Assert.AreEqual(1,border);}
  [Test] public void SharedCountryEdgeDoesNotProduceWall(){int coast=0,border=0;AtlasReliefLayout.Visit(new byte[]{1,1},2,1,p=>{if(p.Kind==AtlasReliefLayout.Coast)coast++;if(p.Kind==AtlasReliefLayout.Border)border++;});Assert.AreEqual(6,coast);Assert.AreEqual(0,border);}
  [Test] public void OceanDoesNotProduceGeometry(){int count=0;AtlasReliefLayout.Visit(new byte[4],2,2,p=>count++);Assert.AreEqual(0,count);}
  [Test] public void RealAtlasHasBoundedGeometry(){int count=0,area=0;var data=AtlasCountries.Decode();AtlasReliefLayout.Visit(data,360,180,p=>{count++;if(p.Kind==AtlasReliefLayout.Top)area+=(p.X1-p.X0)*(p.Y1-p.Y0);});int land=0;foreach(byte id in data)if(id!=0)land++;Assert.AreEqual(land,area);Assert.Less(count,64800);}
  [Test] public void FlightStartsAndEndsExactly(){var start=AtlasView.Fit(ArenaAtlas.Bounds(0),2);var end=start.Focus(-52,-12,16);var a=start.Flight(end,0);var b=start.Flight(end,1);Assert.AreEqual(start.CenterLon,a.CenterLon,1e-8);Assert.AreEqual(start.Height,a.Height,1e-8);Assert.AreEqual(end.CenterLon,b.CenterLon,1e-8);Assert.AreEqual(end.Height,b.Height,1e-8);}
  [Test] public void FlightPreservesMapBounds(){var start=AtlasView.Fit(ArenaAtlas.Bounds(0),2);var end=start.Focus(138,37,8);for(int i=0;i<=100;i++){var a=start.Flight(end,i/100d);Assert.GreaterOrEqual(a.West,-180-1e-8);Assert.LessOrEqual(a.East,180+1e-8);Assert.GreaterOrEqual(a.South,-90-1e-8);Assert.LessOrEqual(a.North,90+1e-8);}}
 }
}
