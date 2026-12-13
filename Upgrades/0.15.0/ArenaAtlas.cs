using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
namespace TramIO {
 public static class ArenaAtlas {
  public readonly struct Pin {public readonly ArenaShape Shape;public readonly double Lon,Lat;public Pin(ArenaShape shape,double lon,double lat){Shape=shape;Lon=lon;Lat=lat;}}
  public readonly struct Region {public readonly double West,East,South,North;public Region(double w,double e,double s,double n){West=w;East=e;South=s;North=n;}public double U(double lon)=>(lon-West)/(East-West);public double V(double lat)=>(North-lat)/(North-South);}
  static readonly Region[] Regions={new Region(-135,-15,-60,85),new Region(-35,50,30,75),new Region(45,155,-5,60),new Region(-25,60,-40,40),new Region(105,180,-50,0)};
  static readonly Pin[][] Locations={
   new[]{new Pin(ArenaShape.Mexico,-102,23),new Pin(ArenaShape.Brazil,-52,-12),new Pin(ArenaShape.Greenland,-43,72),new Pin(ArenaShape.Argentina,-64,-36),new Pin(ArenaShape.SouthAmerica,-72,-19)},
   new[]{new Pin(ArenaShape.Italy,12,42),new Pin(ArenaShape.UnitedKingdom,-3,55),new Pin(ArenaShape.Iceland,-19,65),new Pin(ArenaShape.France,2,46),new Pin(ArenaShape.Turkey,35,39)},
   new[]{new Pin(ArenaShape.Japan,138,37),new Pin(ArenaShape.India,79,22),new Pin(ArenaShape.SouthKorea,127,36)},
   new[]{new Pin(ArenaShape.Madagascar,47,-20),new Pin(ArenaShape.Africa,20,5)},
   new[]{new Pin(ArenaShape.Australia,134,-25)}
  };
  public static int RegionCount=>Regions.Length;
  public static Region Bounds(int region)=>Regions[region];
  public static IEnumerable<Pin> Pins(int region){foreach(var p in Locations[region])yield return p;}
  public static IEnumerable<ArenaShape> OtherShapes(){var geo=new HashSet<ArenaShape>();foreach(var group in Locations)foreach(var p in group)geo.Add(p.Shape);for(int i=0;i<MatchRules.ShapeCount;i++){var shape=(ArenaShape)i;if(!geo.Contains(shape))yield return shape;}}
  // Natural Earth lowres land, equirectangular 2-degree cells, south-to-north, public domain.
  const string CompressedLand="H4sIAAAAAAAC/71Vv2sUQRR+c3vJCh7sVeYg8ebsrExA0StCdoNgm/wHBhQsTRlBsoMBGwv9D9L4J1iky3RJIQT/Adk0psySKLdn9nac9+bH7sI1gjjFze53337fm3lv3ij1N4OVc8AIqnlUAJxSYE00gJFBs7wJAwicQoCiJYwaVyoGyNrKAPIeRC12Cma8BStWWkMzzHyqeGX8zFgzkwihq6ZOAaAL/3f05qLZfHI4F83dQ78FD+crs9artPN6ExQwsOSFdqh2R/fbkjuWHDdBDh3zUDYMWcFsjJLyUJj46y9LjvacnqkmLBk1SnIvfLahwM8kfStqsqC8VyEjslcu0DBTa4bMPBkJVYSf5Ir3PTnA91169n6SyIqjk0gXHUzWuXpKS3nhlp1TnCqmehp3vB+SM1+a3k8RmZLIbnedn+IohOQxFC64qiYnQtR7hDwKHH48u+s3FP0kxbI2HNQr4eSqj5E4X2iEwdzu3F+pqwFpdyo0TA7qZBYUG65Hh+vhbXueU9gW9VESOYWilC6h05rcM3GrJRgL3m2Vs17kcSiCIvFoYMlTtpdFjiwfJkb5MJXRvhcevgfTN2ZhdR3VpR8Y8qXS/21ZNOE2MWn1rtE0frOOSczkQqOujGQ8ctHZpmVLgJHhpGq2I1t9ZUTdUNm9k6a5iTT5iWh81cwqDB7kKYq86tkqInIWfFEYBu8w60dxrr+8JHLad2S0zj5O5TVK88CRXyN8ebjRaIuYugPja3oolajQr6uLjZ67aqvIbMGNg4msSYeo9tihcR8rQUtM9Z7KTdvmY922BO4kw+gGj6xjqPM81BLhHoplJ1ZjswuFtklFKPVa9114W2YTuezotiYvfOs/o2vgA8+DPcjfzBwc0u/5AealSmfH9lLJ1ezi87KemE447Jrl3LABfIq/xqCeYz8cHWlsErNbOqqlb9/NCdKXiM7bE5vYlV9BZtIl8SyLZVPNyUaJJ9aUrG8PO0cR3Tq83WZFdeYrZdRoBRXL4399x/wBwC43p+kHAAA=";
  public static byte[] LandMask(){using(var input=new MemoryStream(Convert.FromBase64String(CompressedLand)))using(var gzip=new GZipStream(input,CompressionMode.Decompress))using(var output=new MemoryStream()){gzip.CopyTo(output);var data=output.ToArray();if(data.Length!=2025)throw new InvalidDataException("Invalid atlas mask");return data;}}
 }
}
