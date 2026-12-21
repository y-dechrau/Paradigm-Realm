using System;
using System.Linq;
namespace ParadigmRealm {
// Stage two of the soldiers proposal (21 Dec 2026): the elves', orcs' and dwarves' own soldiers. Run with -ruleChecks;
// rule checks only, not a played game.
public static class RaceSoldierChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Race soldiers: "+what);}
 static readonly int[] Swapped={2,4,5,8,10,16,18,19,21,22};
 // A people of the species whose own written unit does not sit on a swapped soldier (or, with own=true, one whose does).
 static int People(int species,bool own=false){return CivilisationCatalog.FantasyPeoples(species).First(c=>Swapped.Contains(CivLore.Of(c).UnitBase)==own);}
 static World Fresh(int seed,int species,bool own=false){int civ=species==0?-2:People(species,own);var w=World.New(seed,"Race",0,1,1,0,1,2,3,civChoice:civ,hex:true,natives:false,rations:true);if(species!=0){w.nations[0].civ=civ;w.nations[0].homeBorn=true;}w.nationalForces=true;var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=12;c.entertainers=Math.Max(0,c.pop-w.ContentSlots(c));w.nations[0].gold=500;w.gold=500;return w;}
 static void Know(World w,params string[] ids){foreach(var id in ids)w.nations[0].tech[TechnologyCatalog.Index(id)]=true;}
 public static void Run(){
  int n=World.UnitNames.Length;
  Check(n==43&&World.UnitNames[24]=="Greenwood Bow"&&World.UnitNames[28]=="Warband"&&World.UnitNames[33]=="Hearthguard"&&World.UnitNames[37]=="Runesmith"&&World.UnitNames[23]=="Frigate","fourteen soldiers appended after the Frigate, five more after them ("+n+")");
  Check(World.Attack.Length==n&&World.Defence.Length==n&&World.Moves.Length==n&&World.UnitCosts.Length==n&&World.UnitTech.Length==n&&World.UnitResource.Length==n&&World.UnitResource2.Length==n&&World.Upkeep.Length==n&&ForcesRules.Service.Length==n&&World.UnitRace.Length==n,"every unit table has "+n+" entries");
  Check(World.UnitTech.Skip(24).All(t=>t>=0)&&Enumerable.Range(24,14).All(t=>World.BuildUnit(World.UnitBuild(t))==t)&&Enumerable.Range(24,14).All(t=>SpeciesPeoples.ArtFile("elf",t)==null),"each has a technology, a build number and its own picture, not a species stand-in");
  Check(!World.Mounted(35)&&World.IsRanged(35)&&World.AgainstMounted(35)&&World.IsSiege(36)&&World.IsRanged(36)&&World.Mounted(25)&&World.Mounted(29)&&!ForcesRules.Mounted(25)&&!ForcesRules.Mounted(29)&&ForcesRules.Mounted(22),"stags and wolves are riders in battle but ask for no horses or Stable; the War Wagon is no rider");
  Check(!ForcesRules.Formation(27)&&!ForcesRules.Formation(32)&&!ForcesRules.Formation(37)&&World.IsHealer(27)&&World.IsHealer(37)&&World.IsHealer(10)&&!World.IsHealer(32),"Mist-Singer, War Drummer and Runesmith are trained in towns; two of them heal");
  // The kingdoms: refused with a reason, never a crash, and their lists and research cards are as before.
  {var w=Fresh(521,0);var c=w.cities.First(x=>x.owner==0);World.ViewerRace=0;
   Check(w.RaceOf(0)==0&&Enumerable.Range(24,14).All(t=>w.Barred(0,t))&&Enumerable.Range(38,5).All(t=>!w.Barred(0,t))&&Enumerable.Range(0,24).All(t=>!w.Barred(0,t)&&w.Fielded(0,t)==t),"a kingdom fields every common soldier and no race's");
   for(int t=24;t<38;t++)if(ForcesRules.Formation(t))Check(w.RaiseReason(0,t,null).StartsWith("Only the "),"a kingdom is told why it cannot raise the "+World.UnitNames[t]+" ("+w.RaiseReason(0,t,null)+")");
   Check(w.BuildReason(c,World.UnitBuild(27)).StartsWith("Only the elves")&&w.BuildReason(c,World.KennelBuilding).StartsWith("Only the orc"),"a kingdom's town trains no Mist-Singer and builds no Kennel");
   Check(!World.ActiveTechBenefits(TechnologyCatalog.Index("archery")).Any(b=>b.Contains("Greenwood"))&&!World.ActiveTechBenefits(TechnologyCatalog.Index("horseback")).Any(b=>b.Contains("Kennel")||b.Contains("Wolf")),"a kingdom's research cards name no race soldier");}
  // Elves.
  {var w=Fresh(522,SpeciesPeoples.Elves);var c=w.cities.First(x=>x.owner==0);Know(w,"archery","horseback","chivalry","medicine","maths","gunpowder");
   Check(w.RaceOf(0)==SpeciesPeoples.Elves&&w.Fielded(0,4)==24&&w.Fielded(0,18)==24&&w.Fielded(0,8)==25&&w.Fielded(0,5)==25&&w.Fielded(0,22)==25&&w.Fielded(0,10)==27&&w.Fielded(0,21)==-1&&w.Fielded(0,7)==7,"what the elves field in the place of the common soldiers");
   Check(w.RaiseReason(0,4,null).Contains("Greenwood Bow in its place")&&w.RaiseReason(0,21,null).Contains("do not field")&&w.RaiseReason(0,28,null).StartsWith("Only the orcs")&&w.RaiseReason(0,26,null).StartsWith("Never raised new"),"the elves are told what stands in for the Archer, that they have no Bombard, and how a Wild Hunt is made ("+w.RaiseReason(0,4,null)+")");
   Check(w.RefitTargetFor(0,4)==24,"an elf Archer from an older game refits to a Greenwood Bow ("+w.RefitTargetFor(0,4)+")");
   var bow=w.Add(0,24,c.x,c.y);var t=w.At(c.x,c.y);int keep=t.terrain;t.terrain=0;t.farm=true;int open=w.Strength(bow,null,false);t.terrain=1;t.farm=false;int wood=w.Strength(bow,null,false);t.terrain=keep;
   Check(wood-open==1,"a Greenwood Bow is 1 stronger in woodland ("+open+" > "+wood+")");
   Check(w.BeastReason(0,25).StartsWith("Requires stags"),"no Stag Rider without deer ("+w.BeastReason(0,25)+")");
   w.MineBesideCapitalForChecks(0,World.DeerResource);foreach(var d in w.tiles)if(d.owner==0&&d.resource==World.DeerResource)d.farm=true;
   Check(w.StagSupport(0)==World.StagsPerSource&&w.BeastReason(0,25)==""&&w.TownNeed(c,25)=="","a pasture on Deer keeps "+World.StagsPerSource+" Stag Rider formations and they need no Stable ("+w.StagSupport(0)+"; "+w.BeastReason(0,25)+w.TownNeed(c,25)+")");
   var stag=w.Add(0,25,c.x,c.y);var stag2=w.Add(0,25,c.x,c.y);Check(w.BeastReason(0,25)!="","a third Stag Rider waits for another herd");
   stag.promotion=1;Check(w.UpgradeTarget(stag)!=26,"a Veteran Stag Rider is not yet a Wild Hunt");
   stag.promotion=2;Check(w.UpgradeTarget(stag)==26&&w.EliteReason(0,stag,26)=="","an Elite Stag Rider may ride as the Wild Hunt");
   w.Add(0,26,c.x,c.y);Check(w.EliteReason(0,stag,26)!="","one Wild Hunt for every three towns ("+w.EliteReason(0,stag,26)+")");
   var hunt=w.units.First(u=>u.type==26);var hurt=new Unit{owner=1,type=2,hp=6};var whole=new Unit{owner=1,type=2,hp=10};Check(w.Strength(hunt,hurt,false)-w.Strength(hunt,whole,false)==2,"the Wild Hunt strikes a wounded enemy 2 harder");
   Check(w.TownNeed(c,27)!=""&&!w.Barred(0,27),"a Mist-Singer needs Gardens ("+w.TownNeed(c,27)+")");c.buildings.Add(33);Check(w.TownNeed(c,27)=="","with Gardens she can be trained");
   Check(!w.IsObsolete(0,24),"a Greenwood Bow is never retired by the Musketeer, who cannot shoot from afar");}
  // An elf people with its own written unit on the Archer or the Horseman keeps that soldier.
  {var w=Fresh(523,SpeciesPeoples.Elves,true);int b=CivLore.Of(w.nations[0].civ).UnitBase;Check(w.Fielded(0,b)==b&&!w.Barred(0,b),"a people keeps the soldier its own unit replaces ("+World.UnitNames[b]+")");}
  // Orcs.
  {var w=Fresh(524,SpeciesPeoples.Orcs);var c=w.cities.First(x=>x.owner==0);Know(w,"toolmaking","horseback","bronze","feudalism","mysticism","maths");
   Check(w.Fielded(0,2)==28&&w.Fielded(0,16)==28&&w.Fielded(0,8)==29&&w.Fielded(0,10)==32&&w.Fielded(0,18)==-1&&w.Fielded(0,4)==4&&w.Fielded(0,5)==5,"what the orcs field in the place of the common soldiers");
   w.units.RemoveAll(u=>u.owner==0&&ForcesRules.Formation(u.type));Check(w.EmergencyLevy(0,28)&&!w.EmergencyLevy(0,2),"a soldierless orc realm may always raise a Warband, not a Warrior");
   var a=w.Add(0,2,c.x,c.y);w.turn=1;w.RaceSoldiersTurn(0);Check(a.type==28,"the orcs' first Warrior is a Warband");
   var foe=new Unit{owner=1,type=2,hp=10};int alone=w.Strength(a,foe,false);var b=w.Add(0,28,c.x,c.y);int pack=w.Strength(a,foe,false);Check(pack-alone==1,"a Warband attacks 1 better beside another soldier ("+alone+" > "+pack+")");
   var d1=w.Add(0,32,c.x,c.y);int drum=w.Strength(a,foe,false);var d2=w.Add(0,32,c.x,c.y);Check(drum-pack==1&&w.Strength(a,foe,false)==drum,"a War Drummer adds 1 to attack and a second adds nothing");
   Check(w.BeastReason(0,29).Contains("Kennel")&&w.TownNeed(c,29)!=""&&w.BuildReason(c,World.KennelBuilding)=="","Wolf Riders wait for a Kennel, which an orc town may build ("+w.BuildReason(c,World.KennelBuilding)+")");
   c.buildings.Add(World.KennelBuilding);Check(w.WolfSupport(0)==World.WolvesPerKennel&&w.BeastReason(0,29)==""&&w.TownNeed(c,29)==""&&w.HorseSupport(0)==0,"a Kennel keeps "+World.WolvesPerKennel+" Wolf Rider formations with no horses");
   b.promotion=2;Check(w.UpgradeTarget(b)==30,"an Elite Warband becomes Berserkers");a.promotion=1;Check(w.UpgradeTarget(a)!=30,"a Veteran one does not");
   var bz=w.Add(0,30,c.x,c.y);w.units.RemoveAll(u=>u.type==32);bz.hp=10;int full=w.Strength(bz,foe,false);bz.hp=4;Check(w.Strength(bz,foe,false)-full==2,"a Berserker below half health attacks 2 harder");
   bz.fortified=false;int loose=w.Strength(bz,foe,true);bz.fortified=true;Check(w.Strength(bz,foe,true)==loose,"a Berserker gains nothing from fortifying");
   Check(w.TownNeed(c,31)!="","an Arena Champion needs a Colosseum");c.buildings.Add(42);w.Add(0,31,c.x,c.y);Check(w.TownNeed(c,31)==""&&w.BeastReason(0,31)!="","one Arena Champion for each such town ("+w.BeastReason(0,31)+")");
   World.ViewerRace=SpeciesPeoples.Orcs;var gains=World.ActiveTechBenefits(TechnologyCatalog.Index("horseback"));World.ViewerRace=0;Check(gains.Any(x=>x.Contains("Wolf Rider"))&&gains.Any(x=>x.Contains("Kennel"))&&!gains.Any(x=>x.Contains("Horseman")||x.Contains("Stag")),"an orc's research card for that technology names the Wolf Rider and the Kennel ("+string.Join("; ",gains)+")");}
  // Dwarves.
  {var w=Fresh(525,SpeciesPeoples.Dwarves);var c=w.cities.First(x=>x.owner==0);Know(w,"maths","engineering","medicine","horseback","chivalry");
   Check(w.Fielded(0,8)==35&&w.Fielded(0,5)==35&&w.Fielded(0,22)==35&&w.Fielded(0,16)==33&&w.Fielded(0,19)==36&&w.Fielded(0,21)==36&&w.Fielded(0,10)==37&&w.Fielded(0,2)==2,"what the dwarves field in the place of the common soldiers");
   Check(Enumerable.Range(0,n).Where(t=>!w.Barred(0,t)).All(t=>!World.Mounted(t)),"the dwarves have no rider of any kind");
   var hg=w.Add(0,33,c.x,c.y);var sw=new Unit{owner=0,type=16,hp=10,x=c.x,y=c.y};var foe=new Unit{owner=1,type=2,hp=10};
   int a0=w.Strength(hg,foe,true),b0=w.Strength(sw,foe,true);hg.fortified=true;sw.fortified=true;Check(w.Strength(hg,foe,true)-a0==2&&w.Strength(sw,foe,true)-b0==1,"a fortified Hearthguard gains 2 defence where a Swordsman gains 1");
   Check(w.TownNeed(c,33).Contains("Workshop"),"a Hearthguard is forged where there is a Workshop");c.buildings.Add(30);Check(w.TownNeed(c,33)==""&&w.TownNeed(c,36)==""&&w.TownNeed(c,37)!="","with a Workshop the Hearthguard and Forge Bombard; the Runesmith wants a University too");
   var rune=w.Add(0,37,c.x,c.y);hg.wear=3;hg.gear=0;w.RaceSoldiersTurn(0);Check(hg.wear==0&&hg.gear==2,"a Runesmith keeps the arms on its tile as new ("+hg.wear+", "+hg.gear+")");
   // The Sapper: three turns beside a walled enemy town.
   var rc=w.cities.FirstOrDefault(x=>x.owner==1);if(rc==null){var s=w.units.FirstOrDefault(u=>u.owner==1&&u.type==0)??w.Add(1,0,(c.x+12)%w.Width,c.y);rc=w.Found(s);}
   Check(rc!=null,"the rival has a town for the Sapper");rc.walls=true;w.war[1]=true;var near=w.Step(rc.x,rc.y,1,0);var sap=w.Add(0,34,near.x,near.y);
   w.RaceSoldiersTurn(0);w.RaceSoldiersTurn(0);Check(rc.walls&&sap.sap==2,"two turns do not bring the walls down");
   w.RaceSoldiersTurn(0);Check(!rc.walls&&sap.sap==0,"the third does");
   rc.walls=true;w.RaceSoldiersTurn(0);sap.x=c.x;sap.y=c.y;w.RaceSoldiersTurn(0);Check(sap.sap==0&&rc.walls,"a Sapper who leaves starts again");}
 }
}
}
