using System;
using System.Linq;
namespace ParadigmRealm {
// Stage three of the soldiers proposal (21 Dec 2026): arms from research by refit, a word from the home town, under-supply.
// Run with -ruleChecks; rule checks only, not a played game.
public static class SoldierTieChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Soldier ties: "+what);}
 static World Fresh(int seed){var w=World.New(seed,"Ties",0,1,1,0,1,2,3,civChoice:-2,hex:true,natives:false,rations:true);w.nationalForces=true;var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=12;c.entertainers=Math.Max(0,c.pop-w.ContentSlots(c));w.nations[0].gold=500;w.gold=500;return w;}
 static void Know(World w,string id){w.nations[0].tech[TechnologyCatalog.Index(id)]=true;}
 // The town's land made level grass with no trees, so that a check decides what it is.
 static void Level(World w,City c){foreach(var t in w.Workable(c).Concat(w.RingForChecks(c.x,c.y))){if(World.WetForChecks(t.terrain))t.terrain=6;else{t.terrain=3;t.woods=0;}}w.At(c.x,c.y).terrain=3;w.TownWordsForChecks();}
 public static void Run(){
  // B. Arms from research.
  {var w=Fresh(531);var c=w.cities.First(x=>x.owner==0);var old=w.Add(0,2,c.x,c.y);var scout=w.Add(0,3,c.x,c.y);old.homeWord=World.WordNone;
   int a0=w.Strength(old,null,false),d0=w.Strength(old,null,true),sd=w.Strength(scout,null,true);
   Check(w.CarriesArms(old)&&!w.CarriesArms(scout)&&!w.ArmsDue(old),"a formation carries its arms; a Scout does not");
   Know(w,"military_science");Know(w,"feudalism");
   Check(w.Strength(old,null,false)==a0&&w.Strength(old,null,true)==d0,"research alone does not change a formation in the field ("+w.Strength(old,null,false)+" against "+a0+")");
   Check(w.Strength(scout,null,true)==sd+1,"a unit that is no formation has the benefit at once");
   Check(w.ArmsDue(old)&&w.ArmsDueText(old)=="attack +1, defence +1","the arms it is owed are named ("+w.ArmsDueText(old)+")");
   var fresh=w.Add(0,2,c.x,c.y);fresh.homeWord=World.WordNone;Check(w.Strength(fresh,null,false)==a0+1&&w.Strength(fresh,null,true)==d0+1&&!w.ArmsDue(fresh),"a new formation is issued everything known");
   Check(w.UpgradeTarget(old)!=old.type&&w.RefitGoal(old)==old.type,"with no later soldier to be had, the refit is a re-equipping ("+w.RefitGoal(old)+")");
   Check(w.RefitReason(0,old)=="","it may be ordered in a town ("+w.RefitReason(0,old)+")");int price=w.RefitCost(old,old.type);
   Check(price>=1&&price<=Math.Max(1,World.UnitCosts[2]/2),"for a part of the soldier's price ("+price+")");
   Check(w.Refit(0,old)==""&&old.refitting&&w.ForceOrders(0).Any(o=>o.kind==1&&o.unit==old.id&&o.type==old.type),"the order is the Refit order, to the same soldier");
   for(int k=0;k<40&&old.refitting;k++)w.ForcesTurnForChecks(0);
   Check(!old.refitting&&old.type==2&&w.Strength(old,null,false)==a0+1&&w.Strength(old,null,true)==d0+1&&!w.ArmsDue(old),"when it is done the formation has its arms and is the same soldier ("+w.Strength(old,null,false)+")");
   var away=w.Add(0,2,c.x,c.y);away.kitA=0;away.kitD=0;var far=w.Workable(c).First(t=>!World.WetForChecks(t.terrain)&&(t.x!=c.x||t.y!=c.y));away.x=far.x;away.y=far.y;
   Check(w.RefitReason(0,away).Contains("in one of your cities"),"a formation in the field must come to a town for them ("+w.RefitReason(0,away)+")");
   var saved=w.Add(0,2,c.x,c.y);saved.kit=0;saved.kitA=0;saved.kitD=0;saved.homeWord=World.WordNone;Check(w.Strength(saved,null,false)==a0+1&&saved.kit==1,"a formation from an older game is issued in full once");
   w.nationalForces=false;away.x=c.x;away.y=c.y;away.homeWord=World.WordNone;Check(w.Strength(away,null,false)==a0+1,"in a game without national forces research reaches every soldier at once, as before");}
  // 4. A word from the home town.
  {var w=Fresh(532);var c=w.cities.First(x=>x.owner==0);Level(w,c);
   Check(w.TownWord(c)==World.WordNone,"a town on level open ground gives no word ("+w.TownWord(c)+")");
   var plain=w.Add(0,2,c.x,c.y);plain.homeCity=c.id;w.GiveHomeWord(plain);Check(plain.homeWord==World.WordNone,"and its soldiers have none");
   var land=w.Workable(c).Where(t=>t.x!=c.x||t.y!=c.y).ToList();
   for(int k=0;k<World.RangerTiles;k++)land[k].terrain=1;w.TownWordsForChecks();Check(w.TownWord(c)==World.WordRanger,"six woodland tiles make a town of Rangers ("+w.TownWord(c)+")");
   var ranger=w.Add(0,2,c.x,c.y);ranger.homeCity=c.id;w.GiveHomeWord(ranger);Check(ranger.homeWord==World.WordRanger,"its soldier takes the word");
   {int a=w.Strength(ranger,null,false),d=w.Strength(ranger,null,true);ranger.x=land[0].x;ranger.y=land[0].y;plain.x=land[0].x;plain.y=land[0].y;
    Check(w.Strength(ranger,null,false)==w.Strength(plain,null,false)+1&&w.Strength(ranger,null,true)==w.Strength(plain,null,true)+1,"Rangers are 1 stronger in woodland than soldiers without the word");
    ranger.x=c.x;ranger.y=c.y;plain.x=c.x;plain.y=c.y;Check(w.Strength(ranger,null,false)==a&&w.Strength(ranger,null,false)==w.Strength(plain,null,false),"and no stronger in the open");}
   for(int k=0;k<World.HighlandTiles;k++)land[World.RangerTiles+k].terrain=2;w.TownWordsForChecks();Check(w.TownWord(c)==World.WordHighland,"four hills come before the woods: Highlanders ("+w.TownWord(c)+")");
   w.GiveHomeWord(ranger);Check(ranger.homeWord==World.WordRanger,"a word once taken is kept");
   var high=w.Add(0,7,c.x,c.y);high.homeCity=c.id;w.GiveHomeWord(high);var low=w.Add(0,7,c.x,c.y);low.homeWord=World.WordNone;var hill=land[World.RangerTiles];high.x=low.x=hill.x;high.y=low.y=hill.y;
   Check(high.homeWord==World.WordHighland&&w.Strength(high,null,true)==w.Strength(low,null,true)+1&&w.Strength(high,null,false)==w.Strength(low,null,false)+1,"Highlanders are 1 stronger on a hill");
   var engine=w.Add(0,9,c.x,c.y);engine.homeCity=c.id;w.GiveHomeWord(engine);var healer=w.Add(0,10,c.x,c.y);healer.homeCity=c.id;w.GiveHomeWord(healer);Check(engine.homeWord==0&&healer.homeWord==0&&!World.TakesHomeWord(World.FrigateUnit)&&!World.TakesHomeWord(1),"engines, healers, ships and Workers take no word");
   Level(w,c);var shore=w.RingForChecks(c.x,c.y).First(t=>t.x!=c.x||t.y!=c.y);shore.terrain=4;w.TownWordsForChecks();Check(w.TownWord(c)==World.WordMarine,"a town beside the sea gives Marines ("+w.TownWord(c)+")");
   var marine=w.Add(0,2,c.x,c.y);marine.homeCity=c.id;w.GiveHomeWord(marine);var foe=w.Add(1,2,c.x,c.y);var mate=w.Add(0,2,c.x,c.y);mate.homeWord=World.WordNone;
   Check(marine.homeWord==World.WordMarine&&w.Strength(marine,foe,false)==w.Strength(mate,foe,false)+1&&w.Strength(marine,foe,true)==w.Strength(mate,foe,true)&&w.Strength(marine,null,false)==w.Strength(mate,null,false),"Marines attack an enemy beside the sea 1 stronger, and gain nothing in defence");
   var inland=w.tiles.First(t=>!World.WetForChecks(t.terrain)&&!w.RingForChecks(t.x,t.y).Any(n=>n.terrain==4||n.terrain==12));foe.x=inland.x;foe.y=inland.y;Check(w.Strength(marine,foe,false)==w.Strength(mate,foe,false),"and nothing against an enemy inland");
   Check(World.HomeWordText(2).StartsWith("Highlanders")&&World.HomeWordText(3).StartsWith("Rangers")&&World.HomeWordText(4).StartsWith("Marines")&&w.TieText(marine).Contains("Marines"),"each word says its rule and shows on the card");}
  // 8. Upkeep in kind.
  {var w=Fresh(533);var c=w.cities.First(x=>x.owner==0);int copper=World.UnitResource[7];Check(copper>0,"the Spearman asks for a resource");
   foreach(var t in w.tiles)if(t.resource==copper||t.resource==ForcesRules.HorseResource)t.resource=0;
   var spear=w.Add(0,7,c.x,c.y);var war=w.Add(0,2,c.x,c.y);spear.homeWord=war.homeWord=World.WordNone;int a=w.Strength(spear,null,false),d=w.Strength(spear,null,true),count=w.units.Count;
   w.SoldierTiesTurn(0);
   Check(spear.shortSupply&&!war.shortSupply,"a Spearman with no copper reaching the capital is under-supplied; a Warrior needs nothing");
   Check(w.Strength(spear,null,false)==Math.Max(0,a-1)&&w.Strength(spear,null,true)==d,"it has 1 attack less and its defence as before ("+w.Strength(spear,null,false)+", "+w.Strength(spear,null,true)+")");
   Check(w.units.Count==count&&w.units.Contains(spear)&&w.SupplyLackText(spear).Contains(World.ResourceNames[copper])&&w.TieText(spear).Contains("under-supplied"),"nobody is disbanded, and the card and the Forces page say what is missing");
   w.MineBesideCapitalForChecks(0,copper);w.SoldierTiesTurn(0);Check(!spear.shortSupply&&w.Strength(spear,null,false)==a,"with copper joined again it fights at full strength");
   var h1=w.Add(0,8,c.x,c.y);var h2=w.Add(0,8,c.x,c.y);w.SoldierTiesTurn(0);Check(w.HorseSupport(0)==0&&h1.shortSupply&&h2.shortSupply,"riders with no pasture are under-supplied");
   w.MineBesideCapitalForChecks(0,ForcesRules.HorseResource);foreach(var t in w.tiles)if(t.resource==ForcesRules.HorseResource){t.farm=true;t.mine=false;}w.ResetNetworksForChecks();w.SoldierTiesTurn(0);int sup=w.HorseSupport(0);
   Check(sup>=1&&!h1.shortSupply&&(sup>=2||h2.shortSupply),"a pasture keeps as many as it supports, the oldest first ("+sup+")");
   w.nationalForces=false;spear.shortSupply=true;Check(w.Strength(spear,null,false)==a,"none of it applies without national forces");}
 }
}
}
