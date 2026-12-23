using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Stage one of the soldiers proposal (owner order, 21 Dec 2026; Unity/Design/Military-Units-2026-12-21): eight more soldiers,
// appended after the Priest so saved unit numbers keep their meaning: Swordsman 16, Pikeman 17, Crossbowman 18, Trebuchet 19,
// Musketeer 20, Bombard 21, Cavalry 22, Frigate 23. The plain tables (names, attack, defence, moves, cost, technology, first
// resource, upkeep, service) are extended where they stand in World.cs and Forces.cs; what is new as a rule is here:
//  - a second resource that is not a lock: without it the formation costs half as much again in arms (ArmsPrice);
//  - riders are raised only in a town with a Stable (building 48); orders already in the programme still finish;
//  - a refit goes to the first later soldier of its line that can really be fielded (RefitTargetFor), so a people without
//    saltpetre can still take Pikemen on to Riflemen;
//  - the words on a soldier's card (CardWords), each of which names a rule that exists.
public partial class World {
 public const int SwordsmanUnit=16,PikemanUnit=17,CrossbowmanUnit=18,TrebuchetUnit=19,MusketeerUnit=20,BombardUnit=21,CavalryUnit=22,FrigateUnit=23;
 public const int StableBuilding=48,SaltpetreResource=98;
 // Stage four (21 Dec 2026): the soldiers after Rifling, appended after the Runesmith (37).
 public const int InfantryUnit=38,FieldArtilleryUnit=39,TankUnit=40,IroncladUnit=41,BattleshipUnit=42,FactoryBuilding=40,CoalResource=92,OilResource=93;
 // The second resource of a unit type (0: none). Soft: see ArmsPrice.
 public static readonly int[] UnitResource2={0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0, 0,0,0,0,0,IronResource,0,IronResource, 0,0,0,0, 0,0,0,0,0, 0,0,0,0,0, CoalResource,0,IronResource,CoalResource,IronResource};
 public static bool IsSiege(int type){return type==9||type==TrebuchetUnit||type==BombardUnit||type==ForgeBombardUnit||type==FieldArtilleryUnit;}
 public static bool AgainstMounted(int type){return type==7||type==PikemanUnit||type==WarWagonUnit;}
 public static bool IsWarship(int type){return type==WarGalleyUnit||type==FrigateUnit||type==IroncladUnit||type==BattleshipUnit;}
 public bool LacksSecond(int owner,int type){int r=type>=0&&type<UnitResource2.Length?UnitResource2[type]:0;return r>0&&!HasResource(owner,r);}
 // Arms for a formation raised at a town: the town's cost, half as much again while the second resource is not connected.
 public int ArmsPrice(City at,int owner,int type){int cost=at!=null?CostFor(at,UnitBuild(type)):UnitCosts[type];return KingdomArms(owner,type,Math.Max(1,LacksSecond(owner,type)?(cost*3+1)/2:cost));}
 public static bool NeedsStable(int type){return ForcesRules.Mounted(type);}
 // Why this town cannot be the home of a new formation of this type ("" if it can): a port for warships, a Stable for riders.
 public string HomeReason(City c,int type){var why=DeployReason(c,type);return why!=""?why:TownNeed(c,type);}
 // The soldier a formation of this type is refitted to: the first later one of its line whose technology is known and whose
 // first resource is connected; if none is, the next of the line, so that the screen can say what is missing.
 public int RefitTargetFor(int owner,int type){int first=-1,race=RaceOf(owner);for(int c=UpgradeOf(type),guard=0;c>=0&&guard<10;c=UpgradeOf(c),guard++){int t=Fielded(owner,c);if(t<0||t==type||UnitRace[t]!=0&&UnitRace[t]!=race)continue;if(first<0)first=t;if(UnitTech[t]>=0&&!nations[owner].tech[UnitTech[t]])continue;int r=UnitResource[t];if(r<=0||r==ForcesRules.HorseResource||HasResource(owner,r))return t;}return first;}
 // The words on a soldier's card. Each names a rule in force: Ranged (strikes from two tiles and takes no blow back, cannot take
 // a town), Mounted (needs horse support and a Stable), Against mounted (+2 defence against riders), Siege (knocks down walls).
 public static string[] CardWords(int type){{var own=RaceCardWords(type);if(own!=null)return own;}var w=new List<string>();if(IsWarship(type))w.Add("Warship");if(IsSiege(type))w.Add("Siege");if(IsRanged(type))w.Add("Ranged");if(Mounted(type))w.Add("Mounted");if(AgainstMounted(type))w.Add("Against mounted");if(type==TankUnit)w.Add("Armoured");if(w.Count==0&&Power[type]>0)w.Add("Infantry");return w.ToArray();}
 public static string CardWordText(string word,int type=-1){{var own=type>=0?RaceCardText(type,word):null;if(own!=null)return own;}switch(word){case "Ranged":return "Ranged: strikes from two tiles away and takes no blow in return; cannot take a town.";case "Mounted":return "Mounted: needs horse support and is raised in a town with a Stable.";case "Against mounted":return "Against mounted: +2 defence when a rider attacks.";case "Siege":return "Siege: its first shot at a walled town knocks the walls down.";case "Warship":return "Warship: raised at a town with a port.";case "Armoured":return "Armoured: needs no horses or Stable and is built in a town with a Factory; soldiers armed against riders gain nothing against it.";default:return "Infantry: fights hand to hand and can take a town.";}}
 // The role a rival counts a land soldier under when it chooses what to raise.
 public static int SoldierRole(int type){return IsSiege(type)?4:Mounted(type)?3:IsRanged(type)?2:AgainstMounted(type)?1:0;}
 static readonly int[] RoleShare={40,20,20,10,10};
}
}
namespace ParadigmRealm { public partial class World { internal void Orders0ForShots(){Orders(0).Clear();} } }
