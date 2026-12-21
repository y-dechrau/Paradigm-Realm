using System;
using System.Linq;
namespace ParadigmRealm {
// Stage four of the soldiers proposal (21 Dec 2026): Infantry, Field Artillery, Tank, Ironclad, Battleship.
// Run with -ruleChecks; rule checks only, not a played game.
public static class LateSoldierChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Late soldiers: "+what);}
 static World Fresh(int seed,int civ=-2){var w=World.New(seed,"Late",0,1,1,0,1,2,3,civChoice:civ,hex:true,natives:false,rations:true);if(civ>=0){w.nations[0].civ=civ;w.nations[0].homeBorn=true;}w.nationalForces=true;var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=20;c.entertainers=Math.Max(0,c.pop-w.ContentSlots(c));w.nations[0].gold=900;w.gold=900;return w;}
 static void Know(World w,params string[] ids){foreach(var id in ids)w.nations[0].tech[TechnologyCatalog.Index(id)]=true;}
 public static void Run(){
  int n=World.UnitNames.Length;
  Check(n==43&&World.UnitNames[38]=="Infantry"&&World.UnitNames[39]=="Field Artillery"&&World.UnitNames[40]=="Tank"&&World.UnitNames[41]=="Ironclad"&&World.UnitNames[42]=="Battleship"&&World.UnitNames[37]=="Runesmith","five soldiers appended after the Runesmith ("+n+")");
  Check(World.Attack.Length==n&&World.Defence.Length==n&&World.Moves.Length==n&&World.UnitCosts.Length==n&&World.UnitTech.Length==n&&World.UnitResource.Length==n&&World.UnitResource2.Length==n&&World.Upkeep.Length==n&&ForcesRules.Service.Length==n&&World.UnitRace.Length==n,"every unit table has "+n+" entries");
  Check(Enumerable.Range(38,5).All(t=>World.UnitTech[t]>=0&&World.BuildUnit(World.UnitBuild(t))==t&&ForcesRules.Formation(t)&&World.UnitRace[t]==0&&World.UnitRation(t)==2),"each has a technology, a build number, a service cost and double rations");
  Check(World.IsNaval(41)&&World.IsNaval(42)&&World.IsWarship(41)&&World.IsWarship(42)&&!World.IsNaval(38)&&!World.IsNaval(39)&&!World.IsNaval(40)&&!World.IsNaval(37),"the Ironclad and Battleship are warships; the other three are not ships");
  Check(World.IsSiege(39)&&World.IsRanged(39)&&World.IsRanged(42)&&!World.IsSiege(42)&&!World.IsRanged(38)&&!World.IsRanged(40)&&!World.Mounted(40)&&!ForcesRules.Mounted(40),"Field Artillery is a siege engine that shoots, the Battleship shoots, the Tank rides no horse");
  Check(World.CardWords(40).SequenceEqual(new[]{"Armoured"})&&World.CardWordText("Armoured",40).Contains("Factory")&&World.CardWords(42).Contains("Warship")&&World.CardWords(42).Contains("Ranged")&&World.CardWords(39).Contains("Siege")&&World.CardWords(38).SequenceEqual(new[]{"Infantry"}),"the words on their cards");
  Check(World.UpgradeOf(6)==38&&World.UpgradeOf(World.BombardUnit)==39&&World.UpgradeOf(World.ForgeBombardUnit)==39&&World.UpgradeOf(World.CavalryUnit)==40&&World.UpgradeOf(World.WarWagonUnit)==40&&World.UpgradeOf(World.FrigateUnit)==41&&World.UpgradeOf(41)==42&&World.UpgradeOf(38)==-1&&World.UpgradeOf(42)==-1,"the refit lines run on to them and end there");
  // Raising.
  {var w=Fresh(541);var c=w.cities.First(x=>x.owner==0);
   Check(w.RaiseReason(0,38,c).StartsWith("Requires ")&&w.RaiseReason(0,40,c).StartsWith("Requires "),"without the technology they are refused with a reason ("+w.RaiseReason(0,38,c)+")");
   Know(w,"industrialisation","rifling","chemistry","military_science");
   Check(w.RaiseReason(0,38,c).Contains(World.ResourceNames[World.IronResource])&&w.RaiseReason(0,40,c).Contains(World.ResourceNames[World.OilResource]),"Infantry ask for Iron and the Tank for Oil ("+w.RaiseReason(0,40,c)+")");
   w.MineBesideCapitalForChecks(0,World.IronResource);
   Check(w.RaiseReason(0,38,c)==""&&w.RaiseReason(0,39,c)=="","with Iron joined, Infantry and Field Artillery can be raised ("+w.RaiseReason(0,38,c)+"|"+w.RaiseReason(0,39,c)+")");
   int dear=w.ArmsPrice(c,0,38);Check(w.LacksSecond(0,38),"Infantry lack their second resource, Coal");w.MineBesideCapitalForChecks(0,World.CoalResource);Check(!w.LacksSecond(0,38)&&w.ArmsPrice(c,0,38)<dear,"and cost less arms once Coal is joined ("+dear+" to "+w.ArmsPrice(c,0,38)+")");
   w.MineBesideCapitalForChecks(0,World.OilResource);
   Check(w.RaiseReason(0,40,c).Contains("Factory"),"a Tank is built only in a town with a Factory ("+w.RaiseReason(0,40,c)+")");
   Check(!w.CanField(0,40)&&!w.IsObsolete(0,World.CavalryUnit),"and until there is one the Cavalry is not called outdated");
   c.buildings.Add(World.FactoryBuilding);Check(w.RaiseReason(0,40,c)==""&&w.CanField(0,40),"with a Factory it can be raised ("+w.RaiseReason(0,40,c)+")");
   Check(w.HorseSupport(0)==0,"and it asks for no horses");
   Check(w.IsObsolete(0,6)&&w.RefitTargetFor(0,6)==38&&w.RefitTargetFor(0,World.BombardUnit)==39&&w.RefitTargetFor(0,World.MusketeerUnit)==6,"Riflemen and Bombards have their successors; a Musketeer still becomes a Rifleman first ("+w.RefitTargetFor(0,World.MusketeerUnit)+")");
   // Strength on the wider scale: no overflow, and the fixed damage rule holds.
   var tank=w.Add(0,40,c.x,c.y);var foe=w.Add(1,2,c.x,c.y);int a=w.Strength(tank,foe,false),d=w.Strength(foe,tank,true);Check(a>=9&&World.Damage(a,d)>=1&&World.Damage(d,a)==1,"a Tank against a Warrior deals much and takes the least ("+a+" against "+d+")");
   var pike=w.Add(1,World.PikemanUnit,c.x,c.y);var horse=w.Add(0,World.CavalryUnit,c.x,c.y);Check(w.Strength(pike,horse,true)==w.Strength(pike,tank,true)+2,"pikes gain against riders and nothing against a Tank");
   // Under-supply (stage three) reaches the new soldiers.
   foreach(var t in w.tiles)if(t.resource==World.OilResource)t.resource=0;w.ResetNetworksForChecks();w.SoldierTiesTurn(0);Check(tank.shortSupply&&w.units.Contains(tank),"a Tank with no Oil is under-supplied, not disbanded");}
  // Elves do without Field Artillery; dwarves' Forge Bombard runs on to it.
  {int elf=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Elves).First(),dwarf=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Dwarves).First();
   var w=Fresh(542,elf);Check(w.Barred(0,39)&&w.RaiseReason(0,39,null).Contains("do not field")&&!w.Barred(0,38)&&!w.Barred(0,40)&&!w.Barred(0,42),"the elves field no Field Artillery and every other new soldier ("+w.RaiseReason(0,39,null)+")");
   var v=Fresh(543,dwarf);Check(!v.Barred(0,39)&&v.Fielded(0,39)==39&&!v.Barred(0,40),"the dwarves field it and the Tank");}
  // Warships.
  {var w=Fresh(544);var c=w.cities.First(x=>x.owner==0);Know(w,"industrialisation","chemistry","printing","engineering");w.MineBesideCapitalForChecks(0,World.IronResource);w.MineBesideCapitalForChecks(0,World.OilResource);
   string why=w.RaiseReason(0,41,c);Check(why==""||why.Contains("port"),"an Ironclad is raised at a port or refused for the want of one ("+why+")");
   Check(w.RefitTargetFor(0,World.FrigateUnit)==41&&w.RefitTargetFor(0,41)==42&&w.RefitTargetFor(0,World.WarGalleyUnit)==World.FrigateUnit,"a War Galley becomes a Frigate first, the Frigate an Ironclad, the Ironclad a Battleship ("+w.RefitTargetFor(0,World.WarGalleyUnit)+")");
   var sea=w.tiles.FirstOrDefault(t=>World.WetForChecks(t.terrain));if(sea!=null){var ship=w.Add(0,42,sea.x,sea.y);var mate=w.Add(0,41,sea.x,sea.y);Check(w.AttackGroup(ship).Count==1,"a Battleship shoots alone: ships beside it are not spent by its shot");Check(w.RefitReason(0,mate).Contains("port")||w.RefitReason(0,mate)=="","a warship away from port is told to come to one ("+w.RefitReason(0,mate)+")");}}
 }
}
}
