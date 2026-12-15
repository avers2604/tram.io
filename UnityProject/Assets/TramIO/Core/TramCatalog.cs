namespace TramIO {
 public readonly struct TramSpec {
  public readonly int Id,Sections; public readonly string Key,Name; public readonly float TotalLength,Width,Height,Chamfer; public readonly bool Modern,DoubleCab;
  public TramSpec(int id,string key,string name,int sections,float total,float width,float height,float chamfer,bool modern,bool doubleCab){Id=id;Key=key;Name=name;Sections=sections;TotalLength=total;Width=width;Height=height;Chamfer=chamfer;Modern=modern;DoubleCab=doubleCab;}
  public float Gap=>.12f;
  public float SectionLength=>(TotalLength-(Sections-1)*Gap)/Sections;
  public float Pitch=>SectionLength+Gap;
 }
 public static class TramCatalog {
  // Deliberately compressed visual dimensions, not engineering dimensions.
  static readonly TramSpec[] Fleet={
   new TramSpec(1,"lvs86k","LVS-86K",2,3.10f,1.04f,.93f,.10f,false,false),
   new TramSpec(2,"bogatyr","Bogatyr-M",2,3.15f,1.02f,.86f,.18f,true,false),
   new TramSpec(3,"lvyonok","Lvyonok",1,2.50f,1.04f,.86f,.18f,true,false),
   new TramSpec(4,"polaris","Polaris",3,3.55f,1.00f,.84f,.15f,true,true),
   new TramSpec(5,"lm68m","LM-68M",1,2.40f,1.08f,.96f,.07f,false,false),
   new TramSpec(6,"lm99","LM-99",1,2.50f,1.05f,.91f,.13f,false,false)
  };
  public static int Count=>Fleet.Length;
  public static TramSpec Get(int id)=>id>=1&&id<=Fleet.Length?Fleet[id-1]:Fleet[0];
 }
}
