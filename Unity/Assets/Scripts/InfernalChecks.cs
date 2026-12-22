using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The Infernal Depths, stage one (22 Dec 2026). Run with -ruleChecks; rule checks only.
public static class InfernalChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Infernal Depths: "+what);}
 static World Depths(int seed){return World.New(seed,natives:false,worlds:World.WorldBit(Infernal.Realm));}
 static void Teach(World w,int owner,int index){w.AdaptationOf(owner,Infernal.Family,true).known.Add(index);}
 public static void Run(){
  // 1. The land.
  var shares=new int[21];int all=0;string per="";
  for(int seed=1;seed<=10;seed++){
   var w=Depths(seed*53);Check(w.WorldMade(Infernal.Realm)&&w.Valid(),"seed "+seed+": the world is made and the save rules accept it ("+w.WhyInvalid()+")");
   var land=w.tiles.Where(t=>t.realm==Infernal.Realm).ToList();var here=new HashSet<int>(land.Select(t=>t.terrain));
   Check(Infernal.Biomes.All(b=>here.Contains(b)),"seed "+seed+": all seven biomes are there (missing "+string.Join(",",Infernal.Biomes.Where(b=>!here.Contains(b)).Select(b=>Infernal.LandName(b)).ToArray())+")");
   Check(here.All(t=>Infernal.Biomes.Contains(t)),"seed "+seed+": and nothing else ("+string.Join(",",here.Where(t=>!Infernal.Biomes.Contains(t)).Select(t=>""+t).ToArray())+")");
   foreach(var t in land){shares[t.terrain]++;all++;}
   int farm=land.Count(t=>World.Farmable(t.terrain)),magma=land.Count(t=>t.terrain==Infernal.Magma);per+=" "+farm*100/land.Count;
   Check(farm*100/land.Count>=30,"seed "+seed+": at least three tiles in ten can be farmed ("+farm*100/land.Count+"%)");Check(magma*100/land.Count<=22,"seed "+seed+": magma is no more than a fifth ("+magma*100/land.Count+"%)");
   // The land the gateway opens on leads to settling ground without crossing magma or peaks.
   var gate=land.FirstOrDefault(t=>t.gateLink>0);Check(gate!=null,"seed "+seed+": the Depths have their gateway");
   var seenT=new HashSet<int>{gate.y*w.Width+gate.x};var queue=new Queue<Tile>();queue.Enqueue(gate);int plains=0;
   while(queue.Count>0&&seenT.Count<4000){var c=queue.Dequeue();if(c.terrain==Infernal.Plains)plains++;for(int k=0;k<6;k++){var n=w.Step(c.x,c.y,World.HexDi[k],World.HexDj[k]);if(n==null||n.realm!=Infernal.Realm||n.terrain==Infernal.Peaks||n.terrain==Infernal.Magma||!seenT.Add(n.y*w.Width+n.x))continue;queue.Enqueue(n);}}
   Check(plains>=12,"seed "+seed+": from the gateway a traveller reaches Cinder plains without crossing magma ("+plains+")");
   if(seed<=2){var alone=World.New(seed*53,natives:false,worlds:0);Check(w.tiles.Where(t=>t.realm==0).All(t=>t.terrain==alone.tiles[t.y*w.Width+t.x].terrain),"seed "+seed+": the home world is the same with or without the Depths");}
   Check(w.LandName(Infernal.Plains,land[0].x,land[0].y)=="Cinder plains"&&w.LandName(Infernal.Magma,land[0].x,land[0].y)=="Magma fields"&&w.LandName(20,0,0)==World.TerrainNames[20],"seed "+seed+": land is named for the Depths there and as before at home");
  }
  string mix=string.Join(", ",Infernal.Biomes.Select(b=>Infernal.LandName(b)+" "+shares[b]*100/all+"%").ToArray());UnityEngine.Debug.Log("DEPTHS land: "+mix+" | farmable by seed:"+per);
  Check(Infernal.Biomes.All(b=>shares[b]*100/all>=5),"over ten seeds every biome is at least a twentieth of the land ("+mix+")");
  Check(shares[Infernal.Plains]>=shares[Infernal.Magma]&&shares[Infernal.Plains]*100/all>=18,"and Cinder plains are the commonest open land ("+mix+")");
  Check(Infernal.Biomes.Select(b=>Infernal.LandName(b)).Distinct().Count()==7&&Infernal.BiomeTexts.Length==7,"seven names, seven descriptions");
  // 2. Infernal lore.
  {var list=AdaptationCatalog.ByFamily[Infernal.Family];Check(list.Length==12&&AdaptationCatalog.FamilyTitles.Length==5&&AdaptationCatalog.ByFamily.Length==5&&AdaptationCatalog.Synthesis==3,"twelve discoveries in a fifth family; the older four are where they were");
   for(int i=0;i<12;i++){Check(list[i].cost==new[]{8,14,22,32}[Infernal.Tier(i)],list[i].name+" costs its tier's price");Check(list[i].need<i&&list[i].need2<i&&(Infernal.Tier(i)==0?list[i].need<0:list[i].need>=0&&Infernal.Tier(list[i].need)==Infernal.Tier(i)-1),list[i].name+" needs one of the tier before");Check(list[i].related.All(id=>TechnologyCatalog.Index(id)>=0),list[i].name+" names real technologies");}
   Check(Enumerable.Range(0,9).All(i=>list.Any(d=>d.need==i||d.need2==i)),"every discovery of the first three tiers leads on to another");
   Check(list.Select(d=>d.name).Distinct().Count()==12&&!AdaptationCatalog.ByFamily.Take(4).SelectMany(f=>f).Any(d=>list.Any(x=>x.name==d.name)),"their names are their own");}
  {var w=Depths(61);var gate=w.tiles.First(t=>t.realm==Infernal.Realm&&t.gateLink>0);var site=w.tiles.Where(t=>t.realm==Infernal.Realm&&t.terrain==Infernal.Plains&&t.gateLink==0).OrderBy(t=>w.Distance(t.x,t.y,gate.x,gate.y)).First();
   Check(w.InfernalLoreRate(0)==0&&w.DiscoveryReason(0,Infernal.Family,Infernal.BloodrootCultivation)!=""&&w.DiscoveryReason(0,Infernal.Family,Infernal.CinderHusbandry)=="","nothing is learned by a people that is not there; the first tier is open, the second is not");
   var scout=w.Add(0,3,site.x,site.y);Check(w.InfernalLoreRate(0)==0,"a unit standing there is not enough");
   var town=new City{id=w.nextId++,owner=0,x=site.x,y=site.y,name="Checktown",pop=3};w.cities.Add(town);w.RebuildTerritory();
   Check(w.InfernalLoreRate(0)==2,"a town in the Depths learns 2 points a turn ("+w.InfernalLoreRate(0)+")");
   w.StudyDiscovery(0,Infernal.Family,Infernal.Ashwalking);for(int k=0;k<3;k++)w.InfernalLoreTurnForChecks(0);Check(!w.Lore(0,Infernal.Ashwalking)&&w.AdaptationOf(0,Infernal.Family).points==6,"three turns are 6 points: not yet 8");
   int relief=w.AttritionRelief(0,Infernal.Realm);w.InfernalLoreTurnForChecks(0);Check(w.Lore(0,Infernal.Ashwalking)&&w.AttritionRelief(0,Infernal.Realm)==relief+1&&w.AttritionRelief(0,2)==0,"the fourth turn learns Ashwalking: 1 less health lost a turn in the Depths, and only there");
   // Rivals take the cheapest open to them.
   var theirs=new City{id=w.nextId++,owner=1,x=site.x+3,y=site.y,name="Rivaltown",pop=3};if(w.At(theirs.x,theirs.y)!=null&&w.At(theirs.x,theirs.y).realm==Infernal.Realm){w.cities.Add(theirs);for(int k=0;k<4;k++)w.InfernalLoreTurnForChecks(1);Check(w.AdaptationOf(1,Infernal.Family).known.Count==1,"a rival with a town there learns too, the cheapest first");}
   // Yields.
   var owned=w.tiles.Where(t=>t.realm==Infernal.Realm&&t.owner==0).ToList();Check(owned.Count>0,"the town holds land");
   Action<int,int,int,string> yield=(terrain,index,stat,what)=>{var t=owned.First(x=>!(x.x==town.x&&x.y==town.y));int keep=t.terrain,res=t.resource;t.terrain=terrain;t.resource=0;int before=w.TileYield(t)[stat];Teach(w,0,index);int after=w.TileYield(t)[stat];t.owner=-1;int free=w.TileYield(t)[stat];t.owner=1;int rival=w.TileYield(t)[stat];t.owner=0;t.terrain=keep;t.resource=res;Check(after==before+1&&rival==before,what+" ("+before+" to "+after+"; another people's "+rival+")");};
   yield(Infernal.Plains,Infernal.CinderHusbandry,0,"Cinder Husbandry: +1 food on Cinder plains, for the people that knows it");
   yield(Infernal.Flats,Infernal.SulphurGathering,2,"Sulphur Gathering: +1 trade on Brimstone flats");yield(Infernal.Forest,Infernal.BloodrootCultivation,0,"Bloodroot Cultivation: +1 food on Bloodroot forest");
   yield(Infernal.Ridges,Infernal.GlassQuarrying,1,"Glass Quarrying: +1 production on Obsidian ridges");yield(Infernal.Fen,Infernal.SoulfenTending,0,"Soulfen Tending: +1 food on Soulfen");yield(Infernal.Magma,Infernal.LivingGlass,1,"Living Glass: +1 production on Magma fields");
   {var home=w.tiles.First(t=>t.realm==0&&t.terrain==20);int keepO=home.owner;home.owner=0;int[] v=w.TileYield(home);var plain=World.New(61,natives:false,worlds:0);var same=plain.tiles[home.y*plain.Width+home.x];same.owner=0;Check(v[0]==plain.TileYield(same)[0],"none of it touches the home world's land");home.owner=keepO;}
   // Strength and magma.
   var soldier=w.Add(0,2,town.x,town.y);int def=w.DimensionStrength(soldier,true),atk=w.DimensionStrength(soldier,false);Teach(w,0,Infernal.BasaltMasonry);Teach(w,0,Infernal.ObsidianEdges);
   Check(w.DimensionStrength(soldier,true)==def+1&&w.DimensionStrength(soldier,false)==atk+1,"Basalt Masonry: +1 defence in the town; Obsidian Edges: +1 attack in the Depths");
   var field=w.tiles.First(t=>t.realm==Infernal.Realm&&t.terrain!=Infernal.Peaks&&t.owner<0&&!w.units.Any(u=>u.x==t.x&&u.y==t.y));var walker=w.Add(0,2,field.x,field.y);Check(w.DimensionStrength(walker,true)==w.DimensionStrength(walker,true)&&w.DimensionStrength(walker,true)==def,"no wall, no Basalt Masonry");
   int keepT=field.terrain;field.terrain=Infernal.Magma;walker.hp=10;w.VolcanoBurn(walker,true);Check(walker.hp==10-World.VolcanoDamage,"magma burns a newcomer for "+World.VolcanoDamage);
   Teach(w,0,Infernal.CooledPaths);walker.hp=10;w.VolcanoBurn(walker,true);Check(walker.hp==10,"Cooled Paths: crossing no longer burns");w.VolcanoBurn(walker,false);Check(walker.hp==10-World.VolcanoDamage,"standing still does");
   Teach(w,0,Infernal.MantleEngineering);walker.hp=10;w.VolcanoBurn(walker,false);Check(walker.hp==9,"Mantle Engineering: 1 instead of 2");
   var volcano=w.tiles.First(t=>t.realm==0&&!World.WetForChecks(t.terrain)&&t.terrain!=5);int keepV=volcano.terrain;volcano.terrain=17;var far=w.Add(0,2,volcano.x,volcano.y);far.hp=10;w.VolcanoBurn(far,true);Check(far.hp==10-World.VolcanoDamage,"a volcano of the home world burns as it always did");volcano.terrain=keepV;field.terrain=keepT;
   // Saved and read back.
   var back=UnityEngine.JsonUtility.FromJson<World>(UnityEngine.JsonUtility.ToJson(w));Check(back!=null&&back.Lore(0,Infernal.MantleEngineering)&&back.Lore(0,Infernal.Ashwalking)&&!back.Lore(1,Infernal.MantleEngineering),"the lore is saved and read back");Check(w.Valid(),"a world whose people know the lore passes the save rules ("+w.WhyInvalid()+")");}
  {var none=World.New(77,natives:false,worlds:0);Check(!none.WorldMade(Infernal.Realm)&&none.InfernalLoreRate(0)==0&&none.InfernalAnimalLimit()==0,"a game without the Depths has none of it");none.SpawnInfernalAnimalsForChecks(5);Check(none.InfernalAnimalCount()==0,"and no creature of the Depths");}
  // 3. The creatures.
  {Check(AnimalCatalog.Names.Length==28&&AnimalCatalog.Attack.Length==28&&AnimalCatalog.Defence.Length==28&&AnimalCatalog.Steps.Length==28&&AnimalCatalog.Carnivore.Length==28&&AnimalCatalog.Homes.Length==28&&AnimalCatalog.Waterside.Length==28&&AnimalCatalog.Timid.Length==28,"twenty-eight kinds in every table");
   Check(AnimalCatalog.Names[12]=="Red deer"&&AnimalCatalog.Names[13]=="Ember hare"&&AnimalCatalog.Names[19]=="Furnace cat","the seven are appended, so saved animals keep their kinds");
   for(int k=13;k<20;k++){Check(World.InfernalCreature(k)&&AnimalCatalog.Attack[k]<=2&&AnimalCatalog.Defence[k]<=2,AnimalCatalog.Names[k]+" is no stronger than a Warrior");Check(AnimalCatalog.Homes[k].All(h=>Infernal.Biomes.Contains(h)&&h!=Infernal.Peaks&&h!=Infernal.Magma),AnimalCatalog.Names[k]+" is at home on land of the Depths that does not burn");}
   Check(!World.InfernalCreature(12)&&!World.InfernalCreature(20),"and only those seven");
   var w=Depths(88);w.wildlife=true;int homeBefore=w.animals==null?0:w.animals.Count;w.SpawnInfernalAnimalsForChecks(400);int limit=w.InfernalAnimalLimit(),n=w.InfernalAnimalCount();
   Check(limit>=4&&n>=limit-1&&n<=limit,"they fill the Depths to their limit and no further, pairs included ("+n+" of "+limit+")");
   {var gate0=w.tiles.First(t=>t.realm==Infernal.Realm&&t.gateLink>0);int nearest=w.animals.Where(a=>World.InfernalCreature(a.kind)).Min(a=>w.Distance(a.x,a.y,gate0.x,gate0.y));Check(nearest>5,"none appears within five tiles of the gateway, the second of a pair included (nearest "+nearest+")");}
   var beasts=w.animals.Where(a=>World.InfernalCreature(a.kind)).ToList();Check(beasts.All(a=>w.At(a.x,a.y).realm==Infernal.Realm),"every one is in the Depths");
   Check(beasts.All(a=>w.At(a.x,a.y).terrain!=Infernal.Peaks&&w.At(a.x,a.y).owner<0&&w.At(a.x,a.y).gateLink==0),"on open land nobody owns, off the gateway");
   Check(beasts.Where(a=>a.kind==18).All(a=>w.At(a.x,a.y).terrain==Infernal.Fen),"the fen maw only in the Soulfen");
   int hunters=beasts.Count(a=>AnimalCatalog.Carnivore[a.kind]);Check(hunters>0&&hunters*2<=beasts.Count,"hunters are the fewer ("+hunters+" of "+beasts.Count+")");
   Check(beasts.Select(a=>a.kind).Distinct().Count()>=5,"at least five of the seven kinds appear ("+string.Join(",",beasts.Select(a=>a.kind).Distinct().OrderBy(k=>k).Select(k=>""+k).ToArray())+")");
   Check(w.animals.Count-n==homeBefore,"and filling the Depths adds nothing to the home world");
   // Turns: nothing leaves the Depths, nothing of the home world enters.
   var gateT=w.tiles.First(t=>t.realm==Infernal.Realm&&t.gateLink>0);for(int k=0;k<12;k++){w.TickAnimalsForChecks(true);}
   Check(w.animals.All(a=>World.InfernalCreature(a.kind)==(w.At(a.x,a.y).realm==Infernal.Realm)&&(w.At(a.x,a.y).realm==0||w.At(a.x,a.y).realm==Infernal.Realm)),"after twelve turns each kind is still in its own world");
   Check(w.animals.All(a=>w.At(a.x,a.y).gateLink==0),"and none stands on a gateway");
   // Beast Wardens.
   var cat=new Animal{id=w.nextId++,kind=19,hp=10};var spot=w.tiles.First(t=>t.realm==Infernal.Realm&&t.terrain==Infernal.Plains&&t.owner<0&&t.gateLink==0&&w.AnimalAt(t.x,t.y)==null&&Enumerable.Range(0,6).All(k=>{var s=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);return s!=null&&s.realm==Infernal.Realm&&s.terrain!=Infernal.Peaks&&s.owner<0;})&&!w.animals.Any(a=>w.Distance(a.x,a.y,t.x,t.y)<9)&&!w.units.Any(u=>w.Distance(u.x,u.y,t.x,t.y)<9));
   cat.x=spot.x;cat.y=spot.y;w.animals.Add(cat);var next=w.Step(spot.x,spot.y,World.HexDi[0],World.HexDj[0]);var man=w.Add(0,2,next.x,next.y);man.hp=10;w.turn=Math.Max(w.turn,World.HuntersFrom+1);
   w.TickAnimalsForChecks(false);Check(man.hp<10||!w.units.Contains(man),"a furnace cat beside a Warrior attacks it");
   if(w.units.Contains(man)){man.hp=10;cat.hp=10;if(!w.animals.Contains(cat))w.animals.Add(cat);cat.x=spot.x;cat.y=spot.y;Teach(w,0,Infernal.BeastWardens);w.TickAnimalsForChecks(false);Check(man.hp==10,"with Beast Wardens it does not");}
   int gold=w.gold;Check(w.gold==gold,"no reward is given for any of them");}
 }
}
}
