using System;
using System.Linq;
namespace ParadigmRealm {
// The six animals added on 11 Dec 2026 (Wildlife.cs, kinds 7-12), held to what they say.
public static class AnimalRosterChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Animals: "+what);}
 public static void Run(){
  Check(new[]{7,8,9}.All(k=>AnimalCatalog.Carnivore[k])&&new[]{10,11,12}.All(k=>!AnimalCatalog.Carnivore[k]),"hyena, tiger and crocodile hunt; aurochs, bison and deer graze");
  Check(AnimalCatalog.Names[4]=="Megatherium"&&AnimalCatalog.Names[6]=="Woolly rhinoceros","the first seven keep their numbers, so saves still read");
  for(int k=0;k<AnimalCatalog.Names.Length;k++)Check(AnimalCatalog.Attack[k]<=2&&AnimalCatalog.Defence[k]<=2,AnimalCatalog.Names[k]+" is no stronger than the old animals");
  var w=World.New(5522,"Animals",0,1,1,0,1,2,4,hex:true,natives:false,wild:true);w.turn=World.HuntersFrom+1;var city=w.Found(w.units.First(u=>u.owner==0&&u.type==0));w.units.Clear();w.animals.Clear();
  Func<Tile,bool> land=t=>t!=null&&t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.owner<0&&t.gateLink==0;
  // The crocodile keeps to warm water's edge however long it wanders.
  var shore=w.tiles.FirstOrDefault(t=>land(t)&&w.WarmWaterEdge(t)&&w.Distance(t.x,t.y,city.x,city.y)>=10);
  if(shore!=null){var croc=new Animal{id=9201,kind=9,x=shore.x,y=shore.y};w.animals.Add(croc);
   for(int k=0;k<40;k++){w.TickAnimalsForChecks(false);if(!w.animals.Contains(croc))break;Check(w.WarmWaterEdge(w.At(croc.x,croc.y)),"a crocodile stays at warm water's edge");}w.animals.Clear();}
  // The red deer never fights: beside a unit it runs and the unit is unhurt.
  var open=w.tiles.FirstOrDefault(t=>land(t)&&w.Distance(t.x,t.y,city.x,city.y)>=10&&w.tiles.Where(n=>n.realm==0&&w.Distance(n.x,n.y,t.x,t.y)<=3).All(n=>land(n)));
  if(open!=null){var side=w.tiles.First(t=>t.realm==0&&w.Distance(t.x,t.y,open.x,open.y)==1);
   var deer=new Animal{id=9202,kind=12,x=open.x,y=open.y};w.animals.Add(deer);var man=w.Add(0,2,side.x,side.y);
   Check(w.BoltForChecks(deer)&&w.Distance(deer.x,deer.y,man.x,man.y)>=2,"a deer beside a unit runs");
   deer.x=open.x;deer.y=open.y;w.TickAnimalsForChecks(false);Check(man.hp==10&&w.Distance(deer.x,deer.y,man.x,man.y)>=2,"a deer never strikes a unit");
   w.units.Clear();Check(!w.BoltForChecks(deer),"with nothing near it does not bolt");w.animals.Clear();}
  // New animals are placed: over many spawns more than one of the new kinds appears, and every crocodile is at the water.
  {var g=World.New(5523,"Wild",0,1,1,0,1,2,3,hex:true,natives:false,wild:true);g.animals.Clear();for(int k=0;k<40;k++)g.SpawnAnimalsForChecks();
   Check(g.animals.Select(a=>a.kind).Where(k=>k>=7).Distinct().Count()>=2,"new animals appear in a new world");
   Check(g.animals.Where(a=>a.kind==9).All(a=>g.WarmWaterEdge(g.At(a.x,a.y))),"crocodiles appear only at warm water's edge");}
 }
}
}
