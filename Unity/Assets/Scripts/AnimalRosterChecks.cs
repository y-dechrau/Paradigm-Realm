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
   w.units.Clear();Check(!w.BoltForChecks(deer),"with nothing near it does not bolt");w.animals.Clear();
   // Dens (12 Dec 2026): one sends its kind out on its turn, up to a pack; a civilian walks past; a soldier clears it.
   var den=new AnimalDen{id=1,kind=3,x=open.x,y=open.y};w.dens.Add(den);w.turn=DenRules.Every*4-2;w.TickAnimalsForChecks(false);
   Check(w.animals.Count(a=>a.kind==3)==1,"a den sends out one of its kind");
   Check(w.animals.All(a=>a.x!=open.x||a.y!=open.y),"no animal stands on the den");
   for(int k=0;k<DenRules.Every*8;k++)w.TickAnimalsForChecks(false);Check(w.animals.Count(a=>a.kind==3&&w.Distance(a.x,a.y,open.x,open.y)<=DenRules.PackReach)<=DenRules.Pack,"never more than a pack near it");
   w.animals.Clear();var worker=w.Add(0,1,side.x,side.y);w.Move(worker,open.x,open.y);Check(w.DenAt(open.x,open.y)!=null,"a civilian does not clear a den");w.units.Clear();
   var soldier=w.Add(0,2,side.x,side.y);w.Move(soldier,open.x,open.y);Check(w.DenAt(open.x,open.y)==null&&soldier.x==open.x&&soldier.y==open.y,"a soldier walking onto a den clears it");w.units.Clear();}
  // Dying out (12 Dec 2026): Ice Age kinds are placed in full at Dawn, half in the Classical Age, never from the Medieval Age.
  Check(World.IceAgeKind(0)&&World.IceAgeKind(1)&&World.IceAgeKind(5)&&World.IceAgeKind(6)&&!World.IceAgeKind(2)&&!World.IceAgeKind(3)&&!Enumerable.Range(7,6).Any(World.IceAgeKind),"lion, smilodon, mammoth and rhinoceros die out; bear, wolf and the new animals stay");
  Check(DenRules.ShareAt(0)==100&&DenRules.ShareAt(1)==50&&DenRules.ShareAt(2)==0&&DenRules.ShareAt(5)==0,"placed in full, then half, then not at all");
  {var d=World.New(5524,"Dens",0,1,1,0,1,2,3,hex:true,natives:false,wild:true);d.turn=DenRules.From;for(int k=0;k<200;k++){d.turn++;d.DensTurnForChecks();}
   Check(d.dens.Count>=1&&d.dens.Count<=d.DenLimit(),"dens appear, within their limit ("+d.dens.Count+")");
   Check(d.dens.All(a=>d.dens.All(b=>a==b||d.Distance(a.x,a.y,b.x,b.y)>=DenRules.Apart))&&d.dens.All(a=>d.At(a.x,a.y).owner<0),"dens stand apart on unclaimed land");}
  // New animals are placed: over many spawns more than one of the new kinds appears, and every crocodile is at the water.
  {var g=World.New(5523,"Wild",0,1,1,0,1,2,3,hex:true,natives:false,wild:true);g.animals.Clear();for(int k=0;k<40;k++)g.SpawnAnimalsForChecks();
   Check(g.animals.Select(a=>a.kind).Where(k=>k>=7).Distinct().Count()>=2,"new animals appear in a new world");
   Check(g.animals.Where(a=>a.kind==9).All(a=>g.WarmWaterEdge(g.At(a.x,a.y))),"crocodiles appear only at warm water's edge");}
 }
}
}
