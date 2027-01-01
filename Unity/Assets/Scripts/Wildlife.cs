using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Wild animals of the Ice Age (owner request, 6 Nov 2026), on the home world of new games. They belong to nobody. Carnivores hunt
// any civilisation's units they can sense; herbivores graze and strike only a unit standing right beside them, so one clear tile
// between you and a herbivore is safe. They never attack a unit inside a city, and they appear at random on open land away from
// everyone. They are kept in their own list, not as a nation, so they take no part in diplomacy or victory.
[Serializable] public class Animal {public int id,kind,x,y,hp=10;}
public static class AnimalCatalog {
 public static readonly string[] Names={"Cave lion","Smilodon","Cave bear","Dire wolf","Megatherium","Woolly mammoth","Woolly rhinoceros","Spotted hyena","Tiger","Crocodile","Aurochs","Bison","Red deer","Ember hare","Ashhorn","Bloodroot boar","Cinder hound","Glassback","Fen maw","Furnace cat","Glimmer hart","Shellback ox","Barrow wolf","Bellcap strider","Mire lurker","Dusk lynx","Lantern moth","Scree drake","Blackrunner","Spademouth","Steeple heron","Rattlejaw","Hillback"};// the last five: HushedLand.cs
 // Half the strength they had (owner request, 7 Nov 2026; was attack 3,4,3,2,2,4,5 and defence 2,2,3,1,4,5,4). Rebalanced
 // 26 Nov 2026 (owner: animals far too strong beside a civilisation's soldiers; was attack 2,2,2,1,1,2,3, defence 1,1,2,1,2,3,2):
 // no beast is stronger than a Warrior, only the smilodon strikes harder, and soldiers have HuntBonus against all of them.
 // The Megatherium (4) is no longer placed (owner request, 26 Nov 2026); its number stays so older saves still read.
 public static readonly int[] Attack={1,2,1,1,1,1,2,1,2,2,1,1,0, 0,1,1,1,1,2,2, 0,1,1,1,2,2,0,2, 0,2,1,2,2},Defence={1,1,2,0,1,2,1,0,1,2,1,2,0, 0,1,2,0,2,2,1, 0,2,0,1,2,1,0,2, 1,1,1,1,2},Steps={3,3,2,3,1,2,2,3,3,1,2,2,3, 3,2,2,3,1,1,3, 3,1,3,2,1,3,3,2, 3,1,1,3,1};
 // Seven creatures of the Infernal Depths (owner order, 22 Dec 2026; numbers 13-19 appended; InfernalDepths.cs): they live only
 // there. The fen maw keeps to the Soulfen as the crocodile keeps to warm water (Waterside); the ember hare never fights (Timid).
 // Six more (owner request, 11 Dec 2026; numbers 7-12 are appended, so saves still read): hyenas in pairs on the dry plains, the
 // tiger in jungle and forest, the crocodile at warm water's edge (Waterside: it never leaves it), aurochs, bison and the red
 // deer, which never fights and runs from anything that hunts (Timid).
 public static readonly bool[] Waterside={false,false,false,false,false,false,false,false,false,true,false,false,false, false,false,false,false,false,true,false, false,false,false,false,true,false,false,false, false,false,true,false,false};
 public static readonly bool[] Timid={false,false,false,false,false,false,false,false,false,false,false,false,true, true,false,false,false,false,false,false, true,false,false,false,false,false,true,false, true,false,false,false,false};
 // A civilisation's soldiers know how to hunt: +1 strength in every fight with a wild animal, attacking or defending.
 public const int HuntBonus=1;
 public const int Megatherium=4;
 public static readonly bool[] Carnivore={true,true,true,true,false,false,false,true,true,true,false,false,false, false,false,false,true,false,true,true, false,false,true,false,true,true,false,true, false,true,true,true,false};
 public const int Sense=7;
 // Where each is most at home; any open land will do at a pinch.
 public static readonly int[][] Homes={new[]{0,16,20},new[]{1,11,16},new[]{1,2,13},new[]{8,13,20},new[]{1,11,0},new[]{8,20,13},new[]{8,20,2},new[]{16,20,3},new[]{11,1,19},new[]{19,9,7,11,16},new[]{0,1,20},new[]{0,20,16},new[]{1,13,0}, new[]{20,10},new[]{20,10},new[]{1},new[]{20,1},new[]{2,10},new[]{9},new[]{2,10,20}, new[]{0,20,16},new[]{2,0,16},new[]{8,13,20},new[]{1,11},new[]{9,19,7},new[]{1,11,13},new[]{11,1,0},new[]{2,3,10}, new[]{20,1},new[]{20},new[]{9},new[]{1,20},new[]{1,9}};
}
public partial class World {
 public bool wildlife;public List<Animal> animals=new List<Animal>();
 // Older saves lose their Megatheriums (owner request, 26 Nov 2026).
 public void RetireMegatheriums(){if(animals!=null)animals.RemoveAll(a=>a.kind==AnimalCatalog.Megatherium);}
 internal void SpawnAnimalsForChecks(){SpawnAnimals(new Random(seed+turn));}
 internal void TickAnimalsForChecks(bool spawn){if(!spawn)keepAnimalsFromSpawning=true;turn++;AnimalsTurn();keepAnimalsFromSpawning=false;}
 bool keepAnimalsFromSpawning;
 public Animal AnimalAt(int x,int y){if(animals==null)return null;foreach(var a in animals)if(a.x==x&&a.y==y)return a;return null;}
 bool AnimalGround(Tile t){return t!=null&&(steppingKind<0?t.realm==0:Fauna.Of(steppingKind)==FaunaAt(t))&&!IsWater(t.terrain)&&!IsImpassable(t.terrain)&&t.gateLink==0&&!CityCentres().Contains(t.y*Width+t.x);}
 // Animals never step onto land inside any civilisation's borders (owner request, 7 Nov 2026).
 // While one animal is choosing its step, steppingKind is its kind: a waterside animal is offered only warm water's edge.
 [NonSerialized] int steppingKind=-1;
 public bool WarmWaterEdge(Tile t){if(t==null||t.terrain==8||t.terrain==13||t.terrain==14||t.terrain==15)return false;if(t.terrain==7||t.terrain==9||t.terrain==19)return true;for(int k=0;k<6;k++){var n=Step(t.x,t.y,HexOr(k,true),HexOr(k,false));if(n!=null&&(IsWater(n.terrain)||n.terrain==7))return true;}return false;}
 bool Bolt(Animal a){
  int tx=0,ty=0,least=3;foreach(var u in PreyNear(a.x,a.y)){int d=Distance(u.x,u.y,a.x,a.y);if(d<least){least=d;tx=u.x;ty=u.y;}}
  foreach(var o in animals){if(o.hp<=0||!AnimalCatalog.Carnivore[o.kind])continue;int d=Distance(o.x,o.y,a.x,a.y);if(d<least){least=d;tx=o.x;ty=o.y;}}
  if(least>2)return false;
  for(int step=0;step<AnimalSteps(a);step++){Tile best=null;int most=Distance(a.x,a.y,tx,ty);for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(!OpenToAnimal(n))continue;int d=Distance(n.x,n.y,tx,ty);if(d>most){most=d;best=n;}}if(best==null)break;a.x=best.x;a.y=best.y;}
  return true;}
 public bool BoltForChecks(Animal a){steppingKind=a.kind;bool b=Bolt(a);steppingKind=-1;return b;}
 bool OpenToAnimal(Tile t){return AnimalGround(t)&&(steppingKind<0||!AnimalCatalog.Waterside[steppingKind]||WarmWaterEdge(t))&&t.owner<0&&AnimalAt(t.x,t.y)==null&&(dens==null||dens.Count==0||DenAt(t.x,t.y)==null)&&(!barbarians||RaiderAt(t.x,t.y)==null&&CampAt(t.x,t.y)==null)&&!(preyCells!=null?preyCells.Contains(t.y*Width+t.x):units.Any(u=>u.x==t.x&&u.y==t.y));}
 // Units sorted into blocks of 8 x 8 tiles for the animals' turn, so a beast looks only at what is near it.
 [NonSerialized] Dictionary<int,List<Unit>> preyGrid;[NonSerialized] HashSet<int> preyCells;
 void IndexPrey(){preyGrid=new Dictionary<int,List<Unit>>();preyCells=new HashSet<int>();foreach(var u in units){int key=(u.y/8)*100000+u.x/8;List<Unit> list;if(!preyGrid.TryGetValue(key,out list)){list=new List<Unit>();preyGrid[key]=list;}list.Add(u);preyCells.Add(u.y*Width+u.x);}}
 IEnumerable<Unit> PreyNear(int x,int y){if(preyGrid==null){foreach(var u in units)yield return u;yield break;}int columns=(Width+7)/8;for(int r=y/8-1;r<=y/8+1;r++)for(int k=-1;k<=1;k++){int col=((x/8+k)%columns+columns)%columns;List<Unit> list;if(r>=0&&preyGrid.TryGetValue(r*100000+col,out list))foreach(var u in list)if(u.hp>0)yield return u;}}
 // How many may roam: one per hundred tiles of open land, more or fewer with the difficulty.
 // Until the first civilisation has passed the Medieval Age the wilds teem (owner request, 6 Nov 2026): three times as many,
 // arriving faster and from the very start. Animals never appear on land within any civilisation's borders.
 public const int LastWildEra=2,WildMultiple=3,HuntersFrom=8;
 public bool EarlyWilds(){foreach(var o in Enumerable.Range(0,civCount))if(!IsNativeNation(o)&&Era(o)>LastWildEra)return false;return true;}
 [NonSerialized] int openLandCount=-1;
 public int AnimalLimit(){if(!wildlife)return 0;if(openLandCount<0)openLandCount=tiles.Count(t=>t.realm==0&&t.blight==0&&!IsWater(t.terrain)&&!IsImpassable(t.terrain)&&t.gateLink==0);return Math.Max(2,openLandCount/40*DifficultyTable.Animals[Level]/100*animalShare/100)*(EarlyWilds()?WildMultiple:1);}
 void SpawnAnimals(Random r){
  if(keepAnimalsFromSpawning)return;bool early=EarlyWilds();if(!early&&turn<8)return;int limit=AnimalLimit();
  for(int n=early?Math.Max(3,limit/30):Math.Max(1,limit/100);n>0;n--)if(animals.Count-AwayAnimalCount()<limit&&(early||r.Next(3)==0))SpawnAnimal(r);steppingKind=-1;
 }
 // Grazers outnumber hunters three to one (owner request, 7 Nov 2026), as large plant-eaters always outnumber the beasts that hunt them.
 public const int GrazersPerHunter=3;
 // Mammoths and woolly rhinoceroses are rarer than ground sloths (owner request, 9 Nov 2026): one in six grazers each.
 // The fantasy world has its own creatures and the Depths theirs (Fauna, FantasyCreatures.cs): these are the home world's alone.
 static readonly int[] HunterKinds={0,1,2,3,7,8,9},GrazerKinds={5,6,10,10,11,11,12,12};
 void SpawnAnimal(Random r){
  int hunters=animals.Count(a=>!AwayCreature(a.kind)&&AnimalCatalog.Carnivore[a.kind]),grazers=animals.Count-AwayAnimalCount()-hunters;
  bool fey=FantasyLand;var pool=grazers<hunters*GrazersPerHunter+GrazersPerHunter?(fey?Fauna.Grazers:GrazerKinds):(fey?Fauna.Hunters:HunterKinds);int kind=LivingKind(pool[r.Next(pool.Length)],pool,r);var homes=AnimalCatalog.Homes[kind];
  // A waterside animal has far fewer places to appear, so it is given more tries.
  steppingKind=kind;int tries=AnimalCatalog.Waterside[kind]?400:40;
  for(int attempt=0;attempt<tries;attempt++){
   // Scavengers are drawn to graveyards.
   var grave=attempt<4&&r.Next(3)==0?GraveyardFor(r):null;var t=grave??tiles[r.Next(mapHeight*Width)];if(!OpenToAnimal(t)||t.owner>=0)continue;if(grave==null&&attempt<tries*5/8&&!homes.Contains(t.terrain))continue;
   if(units.Any(u=>Distance(u.x,u.y,t.x,t.y)<6)||cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<6))continue;
   animals.Add(new Animal{id=nextId++,kind=kind,x=t.x,y=t.y});
   // Dire wolves, hyenas and barrow wolves come in pairs.
   if(kind==3||kind==7||kind==Fauna.PackKind)for(int k=0;k<6;k++){var n=Step(t.x,t.y,HexOr(k,true),HexOr(k,false));if(OpenToAnimal(n)){animals.Add(new Animal{id=nextId++,kind=kind,x=n.x,y=n.y});break;}}
   return;
  }
 }
 int HexOr(int k,bool first){if(hexGrid)return first?HexDi[k]:HexDj[k];return first?new[]{1,0,-1,0,1,-1}[k]:new[]{0,1,0,-1,1,-1}[k];}
 // The strongest defender on the tile takes the blow, as in any battle. A unit in a city is safe, and so is one on water.
 Unit AnimalPrey(int x,int y){var t=At(x,y);if(t==null||IsWater(t.terrain)||t.owner>=0||cities.Any(c=>c.x==x&&c.y==y))return null;return units.Where(u=>u.x==x&&u.y==y).OrderByDescending(u=>Power[u.type]>0).ThenByDescending(u=>Strength(u,null,true)).ThenByDescending(u=>u.hp).ThenBy(u=>u.id).FirstOrDefault();}
 internal void AnimalAttacks(Animal a,Unit prey,bool far=false/* struck from where the unit cannot strike back */){
  LogAnimalStrike(a,prey.x,prey.y);int atk=AnimalCatalog.Attack[a.kind],def=Strength(prey,null,true)+(Power[prey.type]>0?AnimalCatalog.HuntBonus:0);prey.hp-=Damage(atk,def);if(Power[prey.type]>0&&!far)a.hp-=Damage(def,atk);string name=AnimalCatalog.Names[a.kind];
  // A unit under orders keeps going after the warning (owner request, 8 Nov 2026): one on a route carries on along it unless the
  // player orders otherwise, and an explorer gets away from the beast, heals if hurt, then explores on (ExploreStep). Only
  // sentries and working units are shaken out of what they were doing. A fortified unit stays fortified (owner request,
  // 13 Dec 2026: "if they are attacked this does not undo that order ... until the player/AI orders otherwise").
  bool holds=prey.fortified,carryOn=prey.hasOrder||prey.exploring;if(!holds){if(prey.exploring)prey.recover=true;if(!carryOn)CancelOrder(prey);else prey.sentry=false;}
  if(prey.owner==0)NoteAt(prey,prey.hp<=0?"A "+name+" killed your "+UnitName(prey)+".":"A "+name+" attacked your "+UnitName(prey)+(holds?"; it holds its position.":prey.exploring?"; it is getting away and will explore on.":prey.hasOrder?"; it carries on along its route.":"."));
  if(prey.hp<=0){units.Remove(prey);DrownStranded();}else if(a.hp<=0){/* no victory towards promotion: owner, 22 Dec 2026, "Remove it" (no hunting rewards of any kind) */if(prey.owner==0)NoteAt(prey,"Your "+UnitName(prey)+" killed the "+name+".");}
 }
 Unit NearestPrey(Animal a,int range){Unit best=null;int least=int.MaxValue;foreach(var u in PreyNear(a.x,a.y)){int d=Distance(a.x,a.y,u.x,u.y);if(d>range||d>=least||AnimalPrey(u.x,u.y)==null)continue;best=u;least=d;}return best==null?null:AnimalPrey(best.x,best.y);}
 void AnimalsTurn(){
  if(!wildlife)return;if(animals==null)animals=new List<Animal>();var r=new Random(seed*31+turn*7);IndexPrey();SpawnAnimals(r);SpawnInfernalAnimals(r);SpawnHushedAnimals(r);IceAgeFades(r);DensTurn(r);
  foreach(var a in animals.ToList()){
   if(!animals.Contains(a)||a.hp<=0)continue;a.hp=Math.Min(10,a.hp+1);steppingKind=a.kind;
   // Borders that grew round a creature left it standing inside them for good, since no step onto owned land is open to it (soak
   // test, 22 Dec 2026). It now walks out to the nearest open ground, or leaves the country altogether.
   {var on=At(a.x,a.y);if(on!=null&&on.owner>=0){LeaveBorders(a);continue;}}
   if(Hushed.Creature(a.kind)){HushedCreatureTurn(a,r);continue;}
   if(AnimalCatalog.Carnivore[a.kind]){
    for(int step=0;step<AnimalSteps(a)&&a.hp>0;step++){
     // Hunters of different kinds actively keep apart (owner request, 7 Dec 2026): one that finds another kind two tiles off
     // spends its first step moving away. Side by side they fight (HuntersClash, below).
     if(step==0&&ShunRival(a))continue;
     // The first turns give every people the chance to settle before the hunters find them. Hunters also stalk grazers, whichever
     // quarry is nearer.
     var prey=turn<HuntersFrom?null:NearestPrey(a,AnimalCatalog.Sense);if(WardedFrom(a,prey))prey=null;var meal=NearestGrazer(a,AnimalCatalog.Sense);
     // Barbarians are prey like anyone else (owner request, 16 Nov 2026): a raider nearer than any other quarry is hunted.
     var savage=turn<HuntersFrom?null:RaiderNearAnimal(a,AnimalCatalog.Sense);
     if(savage!=null&&(prey==null||Distance(a.x,a.y,savage.x,savage.y)<Distance(a.x,a.y,prey.x,prey.y))&&(meal==null||Distance(a.x,a.y,savage.x,savage.y)<Distance(a.x,a.y,meal.x,meal.y))){
      if(Distance(a.x,a.y,savage.x,savage.y)==1){AnimalAttacksRaider(a,savage);break;}
      Tile near=null;int nd=Distance(a.x,a.y,savage.x,savage.y);for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(!OpenToAnimal(n)||RivalHunterNear(a,n.x,n.y))continue;int d=Distance(n.x,n.y,savage.x,savage.y);if(d<nd){nd=d;near=n;}}
      if(near==null)break;a.x=near.x;a.y=near.y;continue;}
     if(prey==null&&meal==null){AnimalWander(a,r,false);continue;}
     bool unit=prey!=null&&(meal==null||Distance(a.x,a.y,prey.x,prey.y)<=Distance(a.x,a.y,meal.x,meal.y));int tx=unit?prey.x:meal.x,ty=unit?prey.y:meal.y;
     if(Distance(a.x,a.y,tx,ty)==1){if(unit)AnimalAttacks(a,prey);else HuntGrazer(a,meal);break;}
     Tile best=null;int least=Distance(a.x,a.y,tx,ty);for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(!OpenToAnimal(n)||RivalHunterNear(a,n.x,n.y))continue;int d=Distance(n.x,n.y,tx,ty);if(d<least){least=d;best=n;}}
     if(best==null)break;a.x=best.x;a.y=best.y;
    }
    if(a.hp>0)HuntersClash(a);
   }else if(AnimalCatalog.Timid[a.kind]){
    // The timid never fight: they bolt from a unit or a hunter within two tiles, and otherwise graze about.
    if(!Bolt(a)&&r.Next(2)==0)for(int step=0;step<AnimalSteps(a);step++)AnimalWander(a,r,true);
   }else{
    var close=NearestPrey(a,1);if(WardedFrom(a,close))close=null;var brute=close==null?RaiderNearAnimal(a,1):null;if(close!=null)AnimalAttacks(a,close);else if(brute!=null)AnimalAttacksRaider(a,brute);
    else if(r.Next(2)==0)for(int step=0;step<AnimalSteps(a);step++)AnimalWander(a,r,true);
   }
  }
  steppingKind=-1;animals.RemoveAll(a=>a.hp<=0);preyGrid=null;preyCells=null;
  CheckVictory();
 }
 void LeaveBorders(Animal a){Tile best=null;int least=int.MaxValue;const int reach=4;
  for(int dy=-reach;dy<=reach;dy++)for(int dx=-reach;dx<=reach;dx++){var n=StepIn(a.x,a.y,dx,dy,reach);if(n==null)continue;int d=Distance(a.x,a.y,n.x,n.y);if(d==0||d>reach||d>=least||!OpenToAnimal(n)||units.Any(u=>u.x==n.x&&u.y==n.y))continue;least=d;best=n;}
  if(best==null){a.hp=0;return;}a.x=best.x;a.y=best.y;}
 // Inside any civilisation's borders an animal moves at half speed (owner request, 6 Nov 2026); odd steps round up on alternate turns.
 public int AnimalSteps(Animal a){int steps=AnimalCatalog.Steps[a.kind];var t=At(a.x,a.y);if(t==null||t.owner<0)return steps;return (steps+((turn+a.id)&1))/2;}
 // A herbivore keeps a clear tile between itself and every unit, so it never wanders into a fight.
 void AnimalWander(Animal a,Random r,bool keepClear){
  for(int attempt=0;attempt<6;attempt++){int k=r.Next(6);var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(!OpenToAnimal(n))continue;if(AnimalCatalog.Carnivore[a.kind]&&RivalHunterNear(a,n.x,n.y))continue;if(keepClear&&PreyNear(n.x,n.y).Any(u=>Distance(u.x,u.y,n.x,n.y)<2))continue;a.x=n.x;a.y=n.y;return;}
 }
 // Hunters of different kinds keep out of each other's way (owner request, 7 Nov 2026); forced within a tile of one another, they fight.
 bool RivalHunterNear(Animal a,int x,int y){foreach(var o in animals)if(o!=a&&o.hp>0&&o.kind!=a.kind&&AnimalCatalog.Carnivore[o.kind]&&Distance(o.x,o.y,x,y)<=1)return true;return false;}
 // Steps to the open neighbour furthest from every other kind of hunter, if one is exactly two tiles away and none is beside it.
 bool ShunRival(Animal a){
  bool seen=false;foreach(var o in animals){if(o==a||o.hp<=0||o.kind==a.kind||!AnimalCatalog.Carnivore[o.kind])continue;int d=Distance(o.x,o.y,a.x,a.y);if(d<=1)return false;if(d==2)seen=true;}
  if(!seen)return false;Tile best=null;int most=2;
  for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(!OpenToAnimal(n))continue;int least=int.MaxValue;foreach(var o in animals){if(o==a||o.hp<=0||o.kind==a.kind||!AnimalCatalog.Carnivore[o.kind])continue;least=Math.Min(least,Distance(o.x,o.y,n.x,n.y));}if(least>most){most=least;best=n;}}
  if(best==null)return false;a.x=best.x;a.y=best.y;return true;}
 public bool ShunRivalForChecks(Animal a){return ShunRival(a);}
 void HuntersClash(Animal a){
  var foe=animals.FirstOrDefault(o=>o!=a&&o.hp>0&&o.kind!=a.kind&&AnimalCatalog.Carnivore[o.kind]&&Distance(o.x,o.y,a.x,a.y)<=1);if(foe==null)return;
  LogAnimalStrike(a,foe.x,foe.y);LogAnimalStrike(foe,a.x,a.y);
  foe.hp-=Damage(AnimalCatalog.Attack[a.kind],AnimalCatalog.Defence[foe.kind]);a.hp-=Damage(AnimalCatalog.Attack[foe.kind],AnimalCatalog.Defence[a.kind]);
  if(VisibleTo(0,a.x,a.y))Note("A "+AnimalCatalog.Names[a.kind]+" and a "+AnimalCatalog.Names[foe.kind]+" fight over hunting ground.");
 }
 Animal NearestGrazer(Animal a,int range){Animal best=null;int least=range+1;foreach(var o in animals){if(o.hp<=0||AnimalCatalog.Carnivore[o.kind]||Hushed.Creature(o.kind))continue;int d=Distance(a.x,a.y,o.x,o.y);if(d<least){least=d;best=o;}}return best;}
 // A grazer fights back with its weight; a hunter that kills one feeds and heals.
 void HuntGrazer(Animal a,Animal g){
  LogAnimalStrike(a,g.x,g.y);g.hp-=Damage(AnimalCatalog.Attack[a.kind],AnimalCatalog.Defence[g.kind]);a.hp-=Damage(AnimalCatalog.Attack[g.kind],AnimalCatalog.Defence[a.kind]);
  if(g.hp<=0){animals.Remove(g);if(a.hp>0)a.hp=Math.Min(10,a.hp+4);}
 }
 // A unit attacks an animal by moving onto it. Civilians cannot. Combat has no dice, so the result can be known in advance.
 public void AnimalExchange(Unit u,Animal a,out int dealt,out int taken){int own=Strength(u,null,false)+AnimalCatalog.HuntBonus;dealt=Damage(own,AnimalCatalog.Defence[a.kind]);taken=IsRanged(u.type)?0:Damage(AnimalCatalog.Defence[a.kind],own);}
 bool FightAnimal(Unit u,Animal a){if(a.kind==Hushed.Blackrunner)return DriveOff(u,a);
  if(Power[u.type]==0)return false;int dealt,taken;AnimalExchange(u,a,out dealt,out taken);LogStrike(u,a.x,a.y);a.hp-=dealt;u.hp-=taken;u.moves=0;string name=AnimalCatalog.Names[a.kind];
  if(u.owner==0)NoteAt(u,UnitName(u)+" fights a "+name+".");
  if(a.hp<=0){animals.Remove(a);/* killing a wild creature earns nothing, not even a victory towards promotion (owner, 22 Dec 2026) */if(u.owner==0)Note("The "+name+" is dead.");}
  if(u.hp<=0){if(u.owner==0)NoteAt(u,"The "+name+" killed your "+UnitName(u)+".");units.Remove(u);DrownStranded();}
  CheckVictory();return true;
 }
 public bool GoodHunt(Unit u,Animal a){int dealt,taken;AnimalExchange(u,a,out dealt,out taken);if(dealt>=a.hp)return true;return taken<u.hp&&dealt>=taken;}
 // Rival soldiers deal with animals close by when the fight favours them.
 bool HuntAnimalAI(Unit u){
  if(!wildlife||animals==null||animals.Count==0||IsNaval(u.type))return false;Animal best=null;int least=6;
  foreach(var a in animals){int d=Distance(u.x,u.y,a.x,a.y);if(d>=least||!GoodHunt(u,a)||!VisibleTo(u.owner,a.x,a.y))continue;best=a;least=d;}
  return best!=null&&Order(u,best.x,best.y);
 }
 bool AnimalThreat(int owner,int x,int y){if(!wildlife||animals==null)return false;foreach(var a in animals)if(AnimalCatalog.Carnivore[a.kind]&&Distance(a.x,a.y,x,y)<=3&&VisibleTo(owner,a.x,a.y))return true;return false;}
 public string AnimalLabel(Animal a){return AnimalCatalog.Names[a.kind]+" ("+(Hushed.Creature(a.kind)?Hushed.Ways[a.kind-Hushed.First]:AnimalCatalog.Carnivore[a.kind]?"hunter":AnimalCatalog.Timid[a.kind]?"timid, it runs from you":"keep one tile away")+"; attack "+AnimalCatalog.Attack[a.kind]+", defence "+AnimalCatalog.Defence[a.kind]+", health "+a.hp+")";}
}
public static partial class PixelArt {
 static readonly Dictionary<int,PixelCanvas> animalCache=new Dictionary<int,PixelCanvas>();
 // Side-on pictures drawn in code, 64 x 64, feet at about y=46 so they stand like the unit figures.
 public static PixelCanvas AnimalSprite(int kind){
  PixelCanvas cv;if(animalCache.TryGetValue(kind,out cv))return cv;cv=new PixelCanvas(64,64);
  uint[][] coats={Ramp(120,84,40,160,118,60,196,152,84,222,184,116,240,212,150),Ramp(110,66,30,150,96,44,190,130,62,216,164,92,236,198,130),Ramp(50,34,26,78,54,38,106,76,50,134,100,68,162,128,90),Ramp(60,62,68,92,94,100,126,128,132,160,162,164,198,198,198),Ramp(70,48,30,102,72,44,134,98,60,162,126,82,190,156,108),Ramp(58,34,22,92,56,32,124,80,44,154,108,62,182,138,88),Ramp(64,50,40,96,76,60,128,104,82,158,132,106,186,162,134)};
  var coat=coats[kind%coats.Length];uint dark=Rgb(22,18,16),bone=Rgb(236,226,200);
  Func<double,double,uint> fur=(dx,dy)=>Lit(coat,dx,dy);
  Action<int,int,int> leg=(x,w,bottom)=>RectFill(cv,x,34,x+w,bottom,RampPick(coat,.35));
  switch(kind){
   case 0:// cave lion: long low cat, no mane, tufted tail
    leg(20,4,47);leg(25,4,47);leg(40,4,47);leg(45,4,47);Ellipse(cv,32,32,17,8,fur);Ellipse(cv,50,27,7,7,fur);Poly(cv,new[]{P(52,29),P(60,30),P(52,33)},(X,Y)=>RampPick(coat,.6));cv.Set(52,25,dark);
    Poly(cv,new[]{P(46,21),P(48,17),P(50,21)},(X,Y)=>RampPick(coat,.5));for(int i=0;i<9;i++)cv.Set(15-i,30-i/2,RampPick(coat,.4));RectFill(cv,4,23,8,28,dark);break;
   case 1:// smilodon: heavy shoulders, short tail, long sabre teeth
    leg(20,5,47);leg(26,5,47);leg(39,5,47);leg(45,5,47);Ellipse(cv,31,31,16,9,fur);Ellipse(cv,42,28,9,10,fur);Ellipse(cv,52,26,7,7,fur);for(int y=30;y<40;y++){cv.Set(53,y,bone);cv.Set(56,y,bone);}cv.Set(53,24,dark);
    for(int i=0;i<4;i++)cv.Set(15-i,29,RampPick(coat,.4));for(int s=0;s<5;s++)cv.Set(24+s*4,27+s%2,RampPick(coat,.15));break;
   case 2:// cave bear: great humped bulk, domed brow
    leg(18,7,47);leg(26,6,47);leg(38,6,47);leg(45,7,47);Ellipse(cv,31,30,18,13,fur);Ellipse(cv,40,23,8,6,fur);Ellipse(cv,51,28,8,7,fur);Ellipse(cv,57,30,4,3,(dx,dy)=>RampPick(coat,.75));Ellipse(cv,47,21,2,2,fur);cv.Set(52,26,dark);cv.Set(60,30,dark);break;
   case 3:// dire wolf: lean, long legs, raised tail, grey
    leg(21,3,47);leg(26,3,47);leg(40,3,47);leg(44,3,47);Ellipse(cv,32,29,14,7,fur);Ellipse(cv,47,23,6,6,fur);Poly(cv,new[]{P(49,21),P(60,24),P(50,27)},(X,Y)=>RampPick(coat,.7));Poly(cv,new[]{P(44,19),P(46,12),P(49,18)},(X,Y)=>RampPick(coat,.5));Poly(cv,new[]{P(19,27),P(6,20),P(10,30)},(X,Y)=>RampPick(coat,.45));cv.Set(49,22,dark);cv.Set(60,24,dark);break;
   case 4:// megatherium: giant ground sloth rearing on thick hind legs, long claws
    RectFill(cv,20,34,29,47,RampPick(coat,.35));RectFill(cv,33,34,41,47,RampPick(coat,.35));Ellipse(cv,28,29,14,16,fur);Ellipse(cv,20,40,8,6,fur);Ellipse(cv,38,16,8,8,fur);Ellipse(cv,44,16,4,3,(dx,dy)=>RampPick(coat,.75));cv.Set(40,14,dark);RectFill(cv,38,25,46,28,RampPick(coat,.5));
    for(int k=0;k<3;k++)for(int i=0;i<5;i++)cv.Set(46+i,24+k*2+i/2,bone);break;
   case 5:// woolly mammoth: domed head, sloping back, curved tusks, trunk, shaggy skirt
    leg(16,7,47);leg(25,6,47);leg(35,6,47);leg(42,7,47);Ellipse(cv,28,28,16,12,fur);Ellipse(cv,40,20,10,11,fur);Ellipse(cv,48,23,6,7,fur);for(int y=26;y<44;y++){cv.Set(52+(y-26)/6,y,RampPick(coat,.45));cv.Set(53+(y-26)/6,y,RampPick(coat,.55));}
    for(int i=0;i<14;i++){int y=32+(int)(Math.Sin(i/14.0*Math.PI)*7);cv.Set(46+i,y,bone);cv.Set(46+i,y+1,bone);}cv.Set(46,21,dark);for(int x=14;x<45;x+=3)RectFill(cv,x,36,x+2,40+(x%2),RampPick(coat,.2));break;
   default:// woolly rhinoceros: low head, shoulder hump, two horns
    leg(17,6,47);leg(25,5,47);leg(38,5,47);leg(45,6,47);Ellipse(cv,30,30,17,11,fur);Ellipse(cv,38,23,7,6,fur);Ellipse(cv,51,32,8,7,fur);Poly(cv,new[]{P(55,27),P(60,14),P(59,29)},(X,Y)=>bone);Poly(cv,new[]{P(50,26),P(52,20),P(53,27)},(X,Y)=>bone);cv.Set(49,30,dark);for(int x=14;x<46;x+=3)RectFill(cv,x,37,x+2,41,RampPick(coat,.2));break;
  }
  Outline(cv,Ink);animalCache[kind]=cv;return cv;
 }
}
}
