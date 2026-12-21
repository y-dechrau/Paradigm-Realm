using System;
using System.Linq;
namespace ParadigmRealm {
// Stage one of the soldiers proposal (21 Dec 2026): the eight new soldiers, the Stable, the soft second resource, the refit
// lines and the rival's choice by role. Run with -ruleChecks; rule checks only, not a played game.
public static class SoldierChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Soldiers: "+what);}
 static World Fresh(int seed){var w=World.New(seed,"Soldiers",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);w.nationalForces=true;var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=12;c.entertainers=Math.Max(0,c.pop-w.ContentSlots(c));w.nations[0].gold=500;w.gold=500;return w;}
 static void Know(World w,int owner,params string[] ids){foreach(var id in ids)w.nations[owner].tech[TechnologyCatalog.Index(id)]=true;}
 public static void Run(){
  int n=World.UnitNames.Length;
  Check(n>=24&&World.UnitNames[16]=="Swordsman"&&World.UnitNames[17]=="Pikeman"&&World.UnitNames[18]=="Crossbowman"&&World.UnitNames[19]=="Trebuchet"&&World.UnitNames[20]=="Musketeer"&&World.UnitNames[21]=="Bombard"&&World.UnitNames[22]=="Cavalry"&&World.UnitNames[23]=="Frigate"&&World.UnitNames[15]=="Priest","the eight soldiers follow the Priest and no older number moved");
  Check(World.Attack.Length==n&&World.Defence.Length==n&&World.Moves.Length==n&&World.UnitCosts.Length==n&&World.UnitTech.Length==n&&World.UnitResource.Length==n&&World.UnitResource2.Length==n&&World.Upkeep.Length==n&&ForcesRules.Service.Length==n,"every unit table has "+n+" entries");
  Check(World.UnitTech.Skip(16).Take(8).All(t=>t>=0)&&World.UnitResource[20]==World.SaltpetreResource&&World.ResourceNames[World.SaltpetreResource]=="Saltpetre","the new soldiers have a technology each and the Musketeer asks for saltpetre ("+World.ResourceNames[World.SaltpetreResource]+")");
  for(int t=16;t<24;t++)Check(ForcesRules.Formation(t)&&World.Power[t]>0&&World.BuildUnit(World.UnitBuild(t))==t,World.UnitNames[t]+" is a formation raised by the nation");
  Check(World.IsNaval(23)&&World.IsWarship(23)&&!Enumerable.Range(15,8).Any(World.IsNaval),"the Frigate is a ship and nothing between the War Galley and it is");
  Check(World.IsRanged(18)&&World.IsRanged(19)&&World.IsRanged(21)&&World.IsSiege(19)&&World.IsSiege(21)&&!World.IsSiege(18)&&World.Mounted(22)&&ForcesRules.Mounted(22)&&!World.IsRanged(20),"ranged, siege and mounted are told by one rule each");
  // Refit lines.
  Func<int,string> line=t=>{string s=World.UnitNames[t];for(int k=0;k<8&&World.UpgradeOf(t)>=0;k++){t=World.UpgradeOf(t);s+=">"+World.UnitNames[t];}return s;};
  Check(line(2)=="Warrior>Swordsman>Musketeer>Rifleman>Infantry"&&line(7)=="Spearman>Pikeman>Musketeer>Rifleman>Infantry"&&line(4)=="Archer>Crossbowman>Musketeer>Rifleman>Infantry"&&line(8)=="Horseman>Knight>Cavalry>Tank"&&line(9)=="Catapult>Trebuchet>Bombard>Field Artillery"&&line(14)=="War Galley>Frigate>Ironclad>Battleship","the refit lines ("+line(2)+"; "+line(7)+"; "+line(4)+"; "+line(8)+"; "+line(9)+"; "+line(14)+")");
  // The card words.
  Check(string.Join(",",World.CardWords(21))=="Siege,Ranged"&&string.Join(",",World.CardWords(17))=="Against mounted"&&string.Join(",",World.CardWords(22))=="Mounted"&&string.Join(",",World.CardWords(16))=="Infantry"&&string.Join(",",World.CardWords(23))=="Warship"&&World.CardWords(0).Length==0,"the words on the cards");
  // The Pikeman's +2 against riders; none against foot.
  {var w=Fresh(411);var c=w.cities.First(x=>x.owner==0);var pike=w.Add(0,17,c.x,c.y);var horse=new Unit{owner=1,type=22,hp=10};var foot=new Unit{owner=1,type=16,hp=10};
   Check(w.Strength(pike,horse,true)-w.Strength(pike,foot,true)==2,"a Pikeman defends 2 better against Cavalry than against a Swordsman");}
  // The Stable.
  {var w=Fresh(412);var c=w.cities.First(x=>x.owner==0);Know(w,0,"horseback");w.MineBesideCapitalForChecks(0,ForcesRules.HorseResource);foreach(var ht in w.tiles)if(ht.resource==ForcesRules.HorseResource&&ht.owner==0&&ht.road)ht.farm=true;w.ResetNetworksForChecks();
   Check(Array.IndexOf(World.BuildingIds,World.StableBuilding)>=0&&World.BuildName(World.StableBuilding)=="Stable"&&w.BuildReason(c,World.StableBuilding)=="","a town can build a Stable with "+TechnologyCatalog.Called("horseback")+" ("+w.BuildReason(c,World.StableBuilding)+")");
   Check(w.HorseSupport(0)>0,"the test realm has horse support");
   string why=w.RaiseReason(0,8,c);Check(why.Contains("Stable"),"a Horseman is refused in a town with no Stable, saying so ("+why+")");Check(w.Raise(0,8,c)!="","and the order is not taken");
   Check(w.RaiseReason(0,2,c)=="","foot soldiers need no Stable ("+w.RaiseReason(0,2,c)+")");
   c.buildings.Add(World.StableBuilding);why=w.RaiseReason(0,8,c);Check(why=="","with a Stable the Horseman is raised ("+why+")");Check(w.Raise(0,8,c)==""&&w.ForceOrders(0).Count==1,"and the order joins the programme");
   // An order already given finishes even if the Stable is lost.
   c.buildings.Remove(World.StableBuilding);int before=w.units.Count(u=>u.owner==0&&u.type==8);for(int k=0;k<60&&w.ForceOrders(0).Count>0&&w.result=="";k++){foreach(int o in Enumerable.Range(1,w.civCount-1))w.Relation(0,o).peaceUntil=w.turn+10;w.EndTurn();}
   Check(w.units.Count(u=>u.owner==0&&u.type==8)==before+1,"an order already in the programme still finishes without the Stable");}
  // The second resource is soft: half as much again in arms without it.
  {var w=Fresh(413);var c=w.cities.First(x=>x.owner==0);Know(w,0,"military_science","iron");w.MineBesideCapitalForChecks(0,World.SaltpetreResource);
   int full=w.CostFor(c,World.UnitBuild(21));Check(w.LacksSecond(0,21)&&w.ArmsPrice(c,0,21)==(full*3+1)/2,"a Bombard without iron costs half as much again ("+w.ArmsPrice(c,0,21)+" for "+full+")");
   Check(w.RaiseReason(0,21,c)=="","and it can still be raised ("+w.RaiseReason(0,21,c)+")");Check(w.Raise(0,21,c)==""&&w.ForceOrders(0)[0].cost==(full*3+1)/2,"the order carries the dearer price");
   Check(!w.LacksSecond(0,20)&&w.ArmsPrice(c,0,20)==w.CostFor(c,World.UnitBuild(20)),"a Musketeer has no second resource");
   var w2=Fresh(414);var c2=w2.cities.First(x=>x.owner==0);Know(w2,0,"military_science");string no=w2.RaiseReason(0,21,c2);Check(no.Contains("Saltpetre"),"the first resource is still a lock ("+no+")");}
  // A refit goes to the first later soldier of the line that can be fielded.
  {var w=Fresh(415);var c=w.cities.First(x=>x.owner==0);Know(w,0,"feudalism","iron","rifling","military_science");w.MineBesideCapitalForChecks(0,World.IronResource);
   Check(w.RefitTargetFor(0,17)==6,"without saltpetre a Pikeman is refitted straight to a Rifleman ("+World.UnitNames[w.RefitTargetFor(0,17)]+")");
   Check(w.RefitTargetFor(0,2)==16,"a Warrior is refitted to a Swordsman");
   Know(w,0,"archery");Check(!w.IsObsolete(0,4)||w.nations[0].tech[World.UnitTech[18]],"an Archer stays on the list until a ranged soldier replaces it");
   Know(w,0,"engineering");Check(w.IsObsolete(0,4)&&!w.IsObsolete(0,18),"the Crossbowman replaces the Archer and is itself never replaced by a soldier who cannot shoot");}
  // A rival fills the role it is shortest of.
  {var w=Fresh(416);var rc=w.cities.FirstOrDefault(x=>x.owner==1);if(rc==null){var s=w.units.FirstOrDefault(u=>u.owner==1&&u.type==0);if(s==null){var u1=w.units.First(u=>u.owner==1);s=w.Add(1,0,u1.x,u1.y);}rc=w.Found(s);w.RebuildTerritory();}rc.pop=14;rc.entertainers=Math.Max(0,rc.pop-w.ContentSlots(rc));Know(w,1,"archery");rc.pop=20;rc.entertainers=0;rc.entertainers=Math.Max(0,rc.pop-w.ContentSlots(rc));w.nations[1].gold=2000;
   for(int k=0;k<3;k++)w.Add(1,2,rc.x,rc.y);int pick=w.FormationChoice(1);Check(pick==4,"a rival with Warriors and no bowmen raises an Archer next ("+(pick<0?"nothing: "+w.RaiseReason(1,4,null):World.UnitNames[pick])+")");
   for(int k=0;k<3;k++)w.Add(1,4,rc.x,rc.y);pick=w.FormationChoice(1);Check(pick==2,"and with as many Archers as Warriors it goes back to the line ("+(pick<0?"nothing":World.UnitNames[pick])+")");}
 }
}
}
