#!/usr/bin/env python3
"""Apply after 0.13.1. Uses embedded masks, no network or new runtime packages."""
from pathlib import Path
import sys,base64,zlib
root=Path(sys.argv[1]).resolve(); here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core'; runtime=root/'Assets/TramIO/Runtime'; tests=root/'Assets/TramIO/Tests/Editor'
geo=[line.split() for line in (here/'geo.txt').read_text().splitlines() if line.strip()]
assert len(geo)==6
names=[k for k,_,_ in geo]+['Vortex','Flower','Starfish','Cloud','Drop','Crystal','WildGenerated']
labels=['Турция','Южная Корея','Гренландия','Аргентина','Африка','Южная Америка','Вихрь','Цветок','Морская звезда','Облако','Капля','Кристалл','Случайная форма +']
def change(s,a,b):
 if s.count(a)!=1: raise SystemExit('Unexpected baseline: '+a[:120])
 return s.replace(a,b,1)
changes={}
def edit(p, pairs):
 s=p.read_text()
 for a,b in pairs:s=change(s,a,b)
 changes[p]=s
edit(core/'MatchRules.cs', [('Ripple, Nebula }','Ripple, Nebula, '+', '.join(names)+' }'),('   switch(shape){','   if((int)shape>=(int)ArenaShape.Turkey)return ExtraArenas.Contains(shape,size,x,y,seed);\n   switch(shape){'),('public const int ShapeCount=24;','public const int ShapeCount=37;\n  public static bool IsGenerated(ArenaShape shape)=>shape==ArenaShape.Generated||shape==ArenaShape.WildGenerated;')])
edit(runtime/'TramGame.Options.cs',[('"Туманность"};','"Туманность",'+','.join('"'+s+'"' for s in labels)+'};')])
edit(runtime/'TramGame.Creative.cs',[('!customActive&&arenaShape==ArenaShape.Generated?arenaSeed:0','!customActive&&MatchRules.IsGenerated(arenaShape)?arenaSeed:0'),('"Новая случайная форма",secondary)){UseBuiltIn();arenaShape=ArenaShape.Generated;','arenaShape==ArenaShape.WildGenerated?"Новая случайная форма +":"Новая случайная форма",secondary)){UseBuiltIn();arenaShape=arenaShape==ArenaShape.WildGenerated?ArenaShape.WildGenerated:ArenaShape.Generated;'),('arenaSeed=code;arenaShape=ArenaShape.Generated;','arenaSeed=code;arenaShape=arenaShape==ArenaShape.WildGenerated?ArenaShape.WildGenerated:ArenaShape.Generated;')])
edit(tests/'CountryArenaTests.cs',[('Assert.AreEqual(ArenaShape.Nebula,MatchRules.NextShape(ArenaShape.Square,-1));Assert.AreEqual(ArenaShape.Square,MatchRules.NextShape(ArenaShape.Nebula,1));','Assert.AreEqual(ArenaShape.WildGenerated,MatchRules.NextShape(ArenaShape.Square,-1));Assert.AreEqual(ArenaShape.Square,MatchRules.NextShape(ArenaShape.WildGenerated,1));')])
edit(tests/'NoveltyTests.cs',[('Assert.AreEqual(24,MatchRules.ShapeCount);','Assert.AreEqual(37,MatchRules.ShapeCount);')])
# Preserve the old mask/generator files and serialized enum values.
raw=[]
for key,cells,data in geo:
 m=zlib.decompress(base64.b64decode(data,validate=True));assert len(m)==1152 and sum(b.bit_count() for b in m)==int(cells)
 raw.append('   Convert.FromBase64String("'+base64.b64encode(m).decode()+'"), // '+key)
newsource='''// Natural Earth low-res derivatives, public domain; adapted game silhouettes.
using System;
namespace TramIO {
 internal static class ExtraArenas {
  static readonly byte[][] Geography={
'''+ '\n'.join(raw)+'''
  };
  static readonly double[,] Radial={
   {.71,.15,3,.8,.10,5,2.1}, // Vortex
   {.72,.17,6,.2,.05,2,.7}, // Flower
   {.68,.23,5,.3,.04,10,1.1}, // Starfish
   {.73,.10,7,.1,.07,3,2.0}, // Cloud
   {.70,.24,1,1.5,.04,3,.5}, // Drop
   {.74,.15,4,1.0,.07,8,.3}, // Crystal
  };
  static uint Hash(uint v){unchecked{v^=v>>16;v*=0x7feb352du;v^=v>>15;v*=0x846ca68bu;return v^(v>>16);}}
  static double Unit(int seed,uint salt)=>Hash(unchecked((uint)seed+salt))/4294967295d;
  internal static bool Contains(ArenaShape shape,int size,int x,int y,int seed){
   if(size<=0||x<0||y<0||x>=size||y>=size)return false;
   int index=(int)shape-(int)ArenaShape.Turkey;
   if(index>=0&&index<Geography.Length){int px=(int)((x+.5)*96/size),py=(int)((y+.5)*96/size),bit=py*96+px;return (Geography[index][bit>>3]&(1<<(bit&7)))!=0;}
   double dx=(x+.5-size*.5)/(size*.5),dy=(y+.5-size*.5)/(size*.5),a=Math.Atan2(dy,dx),limit;
   if(shape==ArenaShape.WildGenerated)limit=.70+(.10+.06*Unit(seed,101))*Math.Cos((1+(int)(Unit(seed,103)*4.999))*a+2*Math.PI*Unit(seed,107))+(.04+.05*Unit(seed,109))*Math.Cos((5+(int)(Unit(seed,113)*3.999))*a+2*Math.PI*Unit(seed,127))+.03*Math.Cos(2*a+2*Math.PI*Unit(seed,131));
   else {int row=index-Geography.Length;if(row<0||row>=Radial.GetLength(0))return false;limit=Radial[row,0]+Radial[row,1]*Math.Cos(Radial[row,2]*a+Radial[row,3])+Radial[row,4]*Math.Cos(Radial[row,5]*a+Radial[row,6]);}
   return dx*dx+dy*dy<=limit*limit;
  }
 }
}
'''
for p in (core/'ExtraArenas.cs',tests/'ExtraArenaTests.cs',root/'Tools/verify_extra.py'):
 if p.exists():raise SystemExit('Upgrade already installed: '+str(p))
changes[core/'ExtraArenas.cs']=newsource
changes[tests/'ExtraArenaTests.cs']=(here/'ExtraArenaTests.cs').read_text()
changes[root/'Tools/verify_extra.py']=(here/'verify_extra.py').read_text()
for p,s in changes.items():p.write_text(s)
print('0.14.0 applied')
