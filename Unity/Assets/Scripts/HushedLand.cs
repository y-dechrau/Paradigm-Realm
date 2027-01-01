using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The Hushed Land (owner order, 1 Jan 2027: "make the mutated continent a rare surprise or a New Game option"; design, numbers and
// pictures in Unity/Design/Hushed-Land-2027-01-01): one landmass of the home world that the old world poisoned, eerie and overgrown.
// Three lands on existing terrain numbers, told apart by Tile.blight: the Combwood (1), the White Sea (20), the Drowned Streets (9).
//   sick ground (blight 1): a unit that ends its turn there loses 1 health and does not heal; it never takes the last point, but a unit
//     at 2 or less goes no further in, only back towards clean land or the shore;
//   dead ground (blight 2), round the works of the old world: 2 a turn, and it kills.
// Chemistry makes sick ground harmless, to live on as well; dead ground then costs 1 and is never built on.
// Two trees kill: the strangler (White Sea; ending a turn under it costs 2) and the needle pine (Combwood; entering the one tile its
// spears point at costs 2, once a turn). Both follow from the tile's place, so nothing of them is saved, and both go when the land is worked.
public static class Hushed {
 public const int Never=0,Surprise=1,Always=2,OneIn=20;
 public const int Sick=1,Dead=2;
 public const int Combwood=1,WhiteSea=20,Streets=9;
 public const int Weak=2,NeedleHarm=2,StranglerHarm=2;
 public const string Tech="chemistry";
 public const int HeavySand=128;
 public const int First=28,Kinds=5,Blackrunner=28,Spademouth=29,Heron=30,Rattlejaw=31,Hillback=32;
 public const int CallReach=3,Wounded=7;
 // What each does, for the tile card.
 public static readonly string[] Ways={"never fights, but calls the beasts to any unit within 3 tiles; a soldier can drive it off","comes up out of the ground beside a unit up to 3 tiles away","strikes across a tile of water","follows wounded units only","slow; the Combwood is easy to cross where it has walked"};
 public static bool Creature(int kind){return kind>=First&&kind<First+Kinds;}
 public static string LandName(int terrain){return terrain==Combwood?"Combwood":terrain==WhiteSea?"White Sea":terrain==Streets?"Drowned Streets":"";}
 public static int Hash(int x,int y,int k){unchecked{uint h=(uint)(x*73856093)^(uint)(y*19349663)^(uint)(k*83492791);h^=h>>13;h*=0x5bd1e995;h^=h>>15;return (int)(h&0x7fffffff);}}
 // Worlds with one, out of a hundred, for the New Game page's words.
 public static bool Comes(int rule,int seed){return rule==Always||rule==Surprise&&Hash(seed,seed>>7,4855)%OneIn==0;}
}
public partial class World {
 [SerializeField] List<int> blightCells=new List<int>();// tile * 4 + blight
 public List<int> hushTrail=new List<int>();// where a Hillback has trodden the Combwood down, oldest first
 public int hushSeen;// the turn the player's people first saw it; 0: not yet
 [NonSerialized] int[] blightDepth;[NonSerialized] int blightLand=-1;
 void PackBlight(){blightCells=new List<int>();if(tiles!=null)for(int i=0;i<tiles.Length;i++)if(tiles[i]!=null&&tiles[i].blight>0)blightCells.Add(i*4+tiles[i].blight);}
 void UnpackBlight(){blightDepth=null;blightLand=-1;if(blightCells!=null)foreach(int s in blightCells)if(s>=0&&(s>>2)<tiles.Length&&tiles[s>>2]!=null)tiles[s>>2].blight=s&3;}
 bool BlightValid(){if(hushTrail==null||hushSeen<0)return false;foreach(var t in tiles)if(t!=null&&t.blight!=0&&(t.blight<0||t.blight>Hushed.Dead||t.realm!=0))return false;return true;}
 public int BlightLand(){if(blightLand<0)blightLand=tiles.Count(t=>t.blight>0);return blightLand;}
 public bool HasHushedLand{get{return BlightLand()>0;}}
 bool HushProof(int owner){return owner>=0&&owner<nations.Length&&HasTech(owner,Hushed.Tech);}

 // ---------- where it lies ----------
 // Before the sea's resources: a whole landmass apart from everybody's, or an island raised in open ocean. Only the choice is made here.
 void ChooseHushedLand(){
  if(FantasyLand||IsEarth)return;var r=new System.Random(unchecked(seed*131+0x4855));int n=tiles.Length,land=0;var part=new int[n];var parts=new List<List<int>>{null};
  for(int i=0;i<n;i++){if(IsWater(tiles[i].terrain))continue;land++;if(part[i]!=0)continue;var q=new List<int>{i};part[i]=parts.Count;
   for(int k=0;k<q.Count;k++)foreach(int j in HushBeside(q[k]))if(part[j]==0&&!IsWater(tiles[j].terrain)){part[j]=parts.Count;q.Add(j);}parts.Add(q);}
  Func<int,bool> people=i=>units.Any(u=>Distance(u.x,u.y,i%Width,i/Width)<4)||cities.Any(c=>Distance(c.x,c.y,i%Width,i/Width)<5);
  Func<int,bool> fit=i=>!Barren(tiles[i].terrain)||tiles[i].terrain==5;int least=Math.Min(40,Math.Max(18,n/60)),most=Math.Max(least+10,Math.Min(170,land/4));
  var open=parts.Skip(1).Where(p=>{int good=p.Count(fit);return good>=least&&good<=most&&good>=p.Count*3/4&&!p.Any(people);}).ToList();
  if(open.Count>0){foreach(int i in open[r.Next(open.Count)])if(fit(i))tiles[i].blight=Hushed.Sick;blightLand=-1;return;}
  // None lies apart: one is raised where the ocean is widest, as large as the room allows, never within 3 tiles of other land.
  // Islets nobody lives on count as open water there, and become part of it.
  var islets=new HashSet<int>(Enumerable.Range(1,parts.Count-1).Where(p=>parts[p].Count<least&&!parts[p].Any(people)));
  for(int size=7;size>=3;size--){
   var at=tiles.Where(t=>t.realm==0&&t.terrain==4&&t.y>size&&t.y<mapHeight-size-1).OrderBy(t=>Lattice(seed+4855,t.x,t.y,size)).FirstOrDefault(t=>HushRoom(t,size+(size>4?3:2),part,islets));
   if(at==null)continue;
   for(int dj=-size;dj<=size;dj++)for(int di=-size;di<=size;di++){var t=StepIn(at.x,at.y,di,dj,size);if(t==null||t.terrain!=4&&t.terrain!=12)continue;
    if(Distance(t.x,t.y,at.x,at.y)>size*(.5+.75*HushNoise(seed+71,t,7)))continue;t.terrain=0;t.resource=0;t.blight=Hushed.Sick;}
   var raised=tiles.Where(t=>t.blight>0).ToList();foreach(int p in islets)if(parts[p].Any(i=>HushBeside(i).Any(j=>part[j]==0&&tiles[j].blight>0)))foreach(int i in parts[p])if(fit(i))tiles[i].blight=Hushed.Sick;
   blightLand=-1;if(BlightLand()>=12)return;foreach(var t in raised)t.terrain=4;foreach(var t in tiles)t.blight=0;blightLand=-1;}
 }
 IEnumerable<int> HushBeside(int i){for(int k=0;k<6;k++){var n=Step(i%Width,i/Width,HexOr(k,true),HexOr(k,false));if(n!=null)yield return n.y*Width+n.x;}}
 bool HushRoom(Tile c,int reach,int[] part,HashSet<int> islets){for(int dj=-reach;dj<=reach;dj++)for(int di=-reach;di<=reach;di++){var t=StepIn(c.x,c.y,di,dj,reach);if(t==null)continue;if(t.terrain!=4&&t.terrain!=12&&!islets.Contains(part[t.y*Width+t.x]))return false;}return true;}
 double HushNoise(int s,Tile t,double fine){if(mapShape!=2)return Fbm(s,t.x/(40/fine),t.y/(40/fine),.5,3);double x,y,z;SpherePoint(t.x,t.y,out x,out y,out z);return Fbm(s,x*fine+9,y*fine+9,z*fine+9,3);}
 // After the climate, the coasts and the hills' woods are final: its three lands. Mountains stay; rivers and hills do not.
 void DressHushedLand(){
  if(BlightLand()==0)return;var depth=BlightDepth();var all=tiles.Where(t=>t.blight>0).ToList();
  foreach(var t in all){t.resource=0;t.woods=0;t.village=false;if(t.terrain==14||t.terrain==15||IsWater(t.terrain))t.blight=0;}blightLand=-1;
  all=all.Where(t=>t.blight>0&&t.terrain!=5).ToList();
  // The drowned town lies low, by the shore; the wood and the grass part the rest between them.
  var low=all.OrderByDescending(t=>HushNoise(seed+401,t,6)+(depth[t.y*Width+t.x]<=1?.16:depth[t.y*Width+t.x]==2?.07:0)).ThenBy(t=>t.y*Width+t.x).Take(all.Count*29/100).ToList();foreach(var t in low)t.terrain=Hushed.Streets;
  var high=all.Except(low).OrderByDescending(t=>HushNoise(seed+433,t,5)).ThenBy(t=>t.y*Width+t.x).ToList();for(int k=0;k<high.Count;k++)high[k].terrain=k<high.Count*55/100?Hushed.Combwood:Hushed.WhiteSea;blightDepth=null;// ice and water have left it
 }
 // After the world's own sites and highways: its works of the old world, far more than elsewhere, the dead ground round them, the sand.
 void SeedHushedLand(){
  if(BlightLand()==0)return;var depth=BlightDepth();var all=tiles.Where(t=>t.blight>0).ToList();
  int want=Math.Max(3,all.Count/30),made=0;int[] kinds={OldWorld.Power,OldWorld.City,OldWorld.Vault,OldWorld.Station,OldWorld.City,OldWorld.Elevator,OldWorld.Glass};
  foreach(int apart in new[]{5,4,3}){foreach(var t in all.OrderByDescending(t=>Math.Min(3,depth[t.y*Width+t.x])).ThenBy(t=>Hushed.Hash(t.x,t.y,seed+5))){
   if(made>=want)break;if(t.terrain==5||t.ruin||t.oldSite>0||t.oldWay>0||tiles.Any(o=>o.oldSite>0&&Distance(o.x,o.y,t.x,t.y)<apart))continue;
   t.ruin=true;t.oldSite=kinds[made%kinds.Length];t.oldDepths=false;made++;t.blight=Hushed.Dead;}}
  int dead=Math.Max(made*2,all.Count/10);
  foreach(var t in all.Where(t=>t.terrain!=5&&t.blight==Hushed.Sick&&HushBeside(t.y*Width+t.x).Any(i=>tiles[i].oldSite>0&&tiles[i].blight>0)).OrderBy(t=>Hushed.Hash(t.x,t.y,seed+6)).Take(Math.Max(0,dead-made)).ToList())t.blight=Hushed.Dead;
  foreach(var t in all.Where(t=>t.blight==Hushed.Sick&&(t.terrain==Hushed.WhiteSea||t.terrain==Hushed.Streets)&&t.oldSite==0&&t.oldWay==0&&!StranglerAt(t)).OrderBy(t=>Hushed.Hash(t.x,t.y,seed+7)).Take(Math.Max(2,all.Count/40)).ToList())t.resource=Hushed.HeavySand;
 }
 // How far a tile lies from clean land or the water's edge: 1 beside it, 0 off the Hushed Land altogether.
 int[] BlightDepth(){
  if(blightDepth!=null)return blightDepth;var d=new int[tiles.Length];var q=new Queue<int>();
  for(int i=0;i<tiles.Length;i++)if(tiles[i].blight>0){if(HushBeside(i).Any(j=>tiles[j].blight==0&&!Shut(tiles[j]))){d[i]=1;q.Enqueue(i);}else d[i]=99;}
  while(q.Count>0){int i=q.Dequeue();if(tiles[i].terrain==5)continue;foreach(int j in HushBeside(i))if(d[j]>d[i]+1){d[j]=d[i]+1;q.Enqueue(j);}}
  return blightDepth=d;}
 static bool Shut(Tile t){return t.terrain==5;}
 public int DepthInBlight(Tile t){return t==null||t.blight==0?0:BlightDepth()[t.y*Width+t.x];}

 // ---------- the two trees ----------
 static bool Wild(Tile t){return !t.cleared&&!t.road&&!t.farm&&!t.mine&&!t.fort&&t.oldSite==0&&t.oldWay==0&&t.resource==0&&t.owner<0;}
 public bool StranglerAt(Tile t){return t!=null&&t.blight>0&&t.terrain==Hushed.WhiteSea&&Hushed.Hash(t.x,t.y,11)%6==0&&Wild(t);}
 public bool NeedlePineAt(Tile t){return t!=null&&t.blight>0&&t.terrain==Hushed.Combwood&&Hushed.Hash(t.x,t.y,12)%6==0&&Wild(t);}
 // The one tile its spears point at; null where it has nothing to point at.
 public Tile NeedleAim(Tile t){if(!NeedlePineAt(t))return null;int from=Hushed.Hash(t.x,t.y,13)%6;for(int q=0;q<6;q++){int k=(from+q)%6;var n=Step(t.x,t.y,HexOr(k,true),HexOr(k,false));if(n!=null&&n.blight>0&&!IsImpassable(n.terrain)&&!IsWater(n.terrain)&&!NeedlePineAt(n))return n;}return null;}
 public bool NeedlesOver(Tile t){if(t==null||t.blight==0)return false;for(int k=0;k<6;k++){var n=Step(t.x,t.y,HexOr(k,true),HexOr(k,false));var aim=n==null||n.blight==0?null:NeedleAim(n);if(aim!=null&&aim.x==t.x&&aim.y==t.y)return true;}return false;}

 // ---------- what the ground does ----------
 // Health lost by a unit that ends its turn on t; 0 where it is safe (a town of its own shelters it, and so does a ship).
 public int HushHarm(Unit u,Tile t){
  if(u==null||t==null||t.blight==0||IsNaval(u.type)||IsWater(t.terrain))return 0;foreach(var c in cities)if(c.owner==u.owner&&c.x==t.x&&c.y==t.y)return 0;
  bool proof=HushProof(u.owner);return (t.blight==Hushed.Dead?proof?1:2:proof?0:1)+(StranglerAt(t)?Hushed.StranglerHarm:0);}
 // The health left after such a turn: dead ground and the strangler can take the last point, the sickness cannot.
 int HushAfter(Unit u,Tile t,int hp){int harm=HushHarm(u,t);if(harm<=0)return hp;int sick=t.blight==Hushed.Sick&&!HushProof(u.owner)?1:0;hp=Math.Max(0,hp-(harm-sick));return hp>0&&sick>0?Math.Max(1,hp-1):hp;}
 // At the end of a turn. True when the unit was hurt, so that it does not heal as well.
 bool HushTurn(Unit u,Tile on){
    int harm=HushHarm(u,on);if(harm<=0)return false;int before=u.hp;u.hp=HushAfter(u,on,u.hp);if(u.hp==before)return true;
  string what=StranglerAt(on)?"The strangler's roots closed round your ":on.blight==Hushed.Dead?"The dead ground eats at your ":"The sick ground weakens your ";
  if(u.hp<=0){if(u.owner==0)NoteAt(u,what+UnitName(u)+", and it did not live.");units.Remove(u);return true;}
  if(u.owner==0&&(harm>1||u.hp<=4||before==10))NoteAt(u,what+UnitName(u)+": "+u.hp+" health left.");return true;}
 // Stepping onto a tile that a needle pine points at. May kill: the caller looks at u.hp.
 void HushEnter(Unit u){
  if(IsNaval(u.type)||u.needled>0)return;var t=At(u.x,u.y);if(!NeedlesOver(t))return;u.needled=1;u.hp-=Hushed.NeedleHarm;
  if(u.owner==0)NoteAt(u,"A needle pine let its spears fall on your "+UnitName(u)+(u.hp<=0?", and killed it.":": "+u.hp+" health left."));
  if(u.hp<=0){u.hp=0;u.moves=0;u.hasOrder=false;units.Remove(u);}}
 // Whether a unit is too weak to go on into the sick land: it may keep to the same depth or turn back, never go deeper or on to dead ground.
 public bool HushTooWeak(Unit u,Tile from,Tile to){
  if(u==null||from==null||to==null||to.blight==0||u.hp>Hushed.Weak||IsNaval(u.type)||HushProof(u.owner))return false;
  return DepthInBlight(to)>DepthInBlight(from)||to.blight==Hushed.Dead&&from.blight!=Hushed.Dead;}
 // What a route avoids where it can, in movement: needles fall, dead ground.
 int HushDetour(Unit u,Tile t){return t.blight==0||IsNaval(u.type)?0:(NeedlesOver(t)?6:0)+(t.blight==Hushed.Dead?4:0);}
 // Rivals send nobody in before they know the protection; nor does a unit of yours that explores by itself go in unasked.
 bool HushClosed(Unit u,Tile t){if(t.blight==0||u.owner==0&&!u.exploring||IsNaval(u.type))return false;var on=At(u.x,u.y);return on!=null&&on.blight==0&&!HushProof(u.owner);}
 internal int HushGain(Tile t,int gain,bool deep){return t.blight==0?gain:deep?gain*7/4:gain*5/4;}
 public string HushSiteReason(int owner,Tile t){
  if(t.blight==0)return "";if(t.blight==Hushed.Dead)return "This ground is dead; nothing can ever be built on it.";
  return HushProof(owner)?"":"The ground here makes people sick; nobody can live or work on it until "+TechnologyCatalog.Called(Hushed.Tech)+" is known.";}
 // For the tile card: what the player's people know of the ground, and the trees.
 public string HushText(Tile t){
  if(t==null||t.blight==0||IsWater(t.terrain))return "";bool proof=HushProof(0);string s=t.blight==Hushed.Dead?"Dead ground: -"+(proof?1:2)+" health a turn":proof?"Sick ground, harmless to your people":"Sick ground: -1 health a turn, no healing";
  if(StranglerAt(t))s+=", a strangler: -"+Hushed.StranglerHarm+" health to end a turn here";if(NeedlePineAt(t))s+=", a needle pine";if(NeedlesOver(t))s+=", under a needle pine's spears: -"+Hushed.NeedleHarm+" health to enter";return s;}
 // What the way would cost a unit in health, turn by turn, over ground its people know; "" where it costs nothing.
 string HushRouteText(Unit u,List<RouteLeg> legs){
  if(legs.Count==0||IsNaval(u.type))return "";int lost=0,needles=-1;bool dies=false;int hp=u.hp;if(u.needled>0)needles=0;
  if(legs[0].turn>0){hp=HushAfter(u,At(u.x,u.y),hp);lost=u.hp-hp;if(hp<=0)return "It would not live to set out.";}// it waits a turn where it stands
  for(int i=0;i<legs.Count;i++){var l=legs[i];if(l.unknown)continue;if(needles!=l.turn&&NeedlesOver(l.tile)){needles=l.turn;lost+=Hushed.NeedleHarm;hp-=Hushed.NeedleHarm;}
   if(hp<=0){dies=true;break;}bool last=i==legs.Count-1;if(last||legs[i+1].turn>l.turn){int now=HushAfter(u,l.tile,hp);lost+=hp-now;hp=now;if(hp<=0){dies=true;break;}}}
  return dies?"It would not live to get there.":lost>0?"Costs "+lost+" health; "+hp+" left on arrival.":"";}
 // Told once, in the words of people who do not know what it is.
 void HushSighted(Tile t){if(hushSeen>0||t.blight==0)return;hushSeen=Math.Max(1,turn);
  Note("Your people have seen a land where no bird sings. The trees lean the wrong way, and old towers stand among them. The ground itself makes people sick: whoever stays there grows weaker every turn and does not heal. They call it the Hushed Land. Go in strong, and turn back while there is health for the way home.",t.y*Width+t.x);}

 // ---------- the five creatures ----------
 public int HushedAnimalCount(){int n=0;if(animals!=null)foreach(var a in animals)if(Hushed.Creature(a.kind))n++;return n;}
 // Creatures that do not count towards the home world's own number.
 public int AwayAnimalCount(){return InfernalAnimalCount()+HushedAnimalCount();}
 public static bool AwayCreature(int kind){return InfernalCreature(kind)||Hushed.Creature(kind);}
 public int HushedAnimalLimit(){if(!wildlife||BlightLand()==0||animalShare<=0)return 0;return Math.Max(6,BlightLand()/6*DifficultyTable.Animals[Level]/100*animalShare/100);}
 // As many of the plain hunters as of the two large ones together.
 static readonly int[] HushShare={0,2,2,2,1};
 void SpawnHushedAnimals(System.Random r){
  int limit=HushedAnimalLimit();if(keepAnimalsFromSpawning||limit==0)return;
  int nowhere=0;/* kinds with no ground left, as bits */for(int n=Math.Max(1,limit/4);n>0&&HushedAnimalCount()<limit;n--){
   // The kind there is least of for its share; one Blackrunner to every eight of the rest.
   int kind=-1;double least=double.MaxValue;for(int k=0;k<Hushed.Kinds;k++){if((nowhere>>k&1)!=0)continue;double share=k==0?.8:HushShare[k];double have=animals.Count(a=>a.kind==Hushed.First+k)/share+r.NextDouble()*.4;if(have<least){least=have;kind=Hushed.First+k;}}
   if(kind<0)break;steppingKind=kind;var homes=AnimalCatalog.Homes[kind];var ground=tiles.Where(t=>t.blight>0&&OpenToAnimal(t)&&!units.Any(u=>Distance(u.x,u.y,t.x,t.y)<6)&&!cities.Any(c=>Distance(c.x,c.y,t.x,t.y)<6)).ToList();var best=ground.Where(t=>homes.Contains(t.terrain)).ToList();if(best.Count>0)ground=best;
   if(ground.Count==0){nowhere|=1<<(kind-Hushed.First);n++;continue;}var at=ground[r.Next(ground.Count)];animals.Add(new Animal{id=nextId++,kind=kind,x=at.x,y=at.y});}
  steppingKind=-1;}
 public void SpawnHushedAnimalsForChecks(int times){if(animals==null)animals=new List<Animal>();var r=new System.Random(seed*31+9);IndexPrey();for(int k=0;k<times;k++)SpawnHushedAnimals(r);preyGrid=null;preyCells=null;steppingKind=-1;}
 // For the checks only.
 public void HushTurnForChecks(Unit u){HushTurn(u,At(u.x,u.y));}
 public void HushedTurnForChecks(Animal a,int salt){var r=new System.Random(salt);steppingKind=a.kind;IndexPrey();HushedCreatureTurn(a,r);preyGrid=null;preyCells=null;steppingKind=-1;}
 public void LearnPlaceForChecks(int owner,int x,int y,int d){foreach(var t in tiles)if(Distance(t.x,t.y,x,y)<=d)LearnTile(owner,t);}
 public bool FightForChecks(Unit u,Animal a){return FightAnimal(u,a);}
 public bool PassableForChecks(Unit u,Tile t){return Passable(u,t,t.terrain);}
 public void LearnForChecks(int owner,string id){nations[owner].tech[TechnologyCatalog.Index(id)]=true;if(owner==0)tech=nations[0].tech;}
 // While a Blackrunner circles within its reach, the beasts come to a unit from twice as far.
 public bool CalledTo(Unit u){if(animals!=null&&u!=null)foreach(var a in animals)if(a.kind==Hushed.Blackrunner&&a.hp>0&&Distance(a.x,a.y,u.x,u.y)<=Hushed.CallReach)return true;return false;}
 Unit HushPrey(Animal a,int range,bool wounded){
  if(turn<HuntersFrom)return null;Unit best=null;int least=int.MaxValue;foreach(var u in PreyNear(a.x,a.y)){if(wounded&&u.hp>Hushed.Wounded)continue;int d=Distance(a.x,a.y,u.x,u.y);if(d>=least||d>Math.Min(8,range*2)||d>range&&!CalledTo(u)||AnimalPrey(u.x,u.y)==null)continue;best=u;least=d;}
  return best==null?null:wounded?best:AnimalPrey(best.x,best.y);}
 bool HushStep(Animal a,int tx,int ty,bool away){Tile best=null;int d0=Distance(a.x,a.y,tx,ty);for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(!OpenToAnimal(n))continue;int d=Distance(n.x,n.y,tx,ty);if(away?d>d0:d<d0){best=n;d0=d;}}if(best==null)return false;a.x=best.x;a.y=best.y;return true;}
 void HushedCreatureTurn(Animal a,System.Random r){
  switch(a.kind){
   case Hushed.Blackrunner:{
    Unit near=null;int least=9;if(turn>=HuntersFrom)foreach(var u in PreyNear(a.x,a.y)){int d=Distance(a.x,a.y,u.x,u.y);if(d<least&&AnimalPrey(u.x,u.y)!=null){least=d;near=u;}}
    for(int s=0;s<AnimalSteps(a);s++){if(near==null){AnimalWander(a,r,true);continue;}int d=Distance(a.x,a.y,near.x,near.y);
     if(d>Hushed.CallReach){if(!HushStep(a,near.x,near.y,false))break;}else if(d<2){if(!HushStep(a,near.x,near.y,true))break;}
     else{var ring=new List<Tile>();for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(OpenToAnimal(n)){int q=Distance(n.x,n.y,near.x,near.y);if(q>=2&&q<=Hushed.CallReach)ring.Add(n);}}if(ring.Count==0)break;var to=ring[r.Next(ring.Count)];a.x=to.x;a.y=to.y;}}
    break;}
   case Hushed.Spademouth:{
    var prey=HushPrey(a,3,false);if(prey==null){if(r.Next(3)==0)AnimalWander(a,r,true);break;}
    if(Distance(a.x,a.y,prey.x,prey.y)==1){AnimalAttacks(a,prey);break;}
    // Under the ground: it is beside the unit, and strikes the turn after.
    var spots=new List<Tile>();for(int k=0;k<6;k++){var n=Step(prey.x,prey.y,HexOr(k,true),HexOr(k,false));if(OpenToAnimal(n))spots.Add(n);}
    if(spots.Count==0)break;var up=spots[r.Next(spots.Count)];a.x=up.x;a.y=up.y;if(prey.owner==0)NoteAt(prey,"The ground heaves beside your "+UnitName(prey)+": a Spademouth has come up.");break;}
   case Hushed.Heron:{
    var prey=HushPrey(a,2,false);if(prey==null){if(r.Next(2)==0)AnimalWander(a,r,true);break;}
    for(int s=0;s<=AnimalSteps(a);s++){int d=Distance(a.x,a.y,prey.x,prey.y);if(d==1){AnimalAttacks(a,prey);break;}if(d==2&&WaterBetween(a,prey)){AnimalAttacks(a,prey,true);break;}if(s==AnimalSteps(a)||!HushStep(a,prey.x,prey.y,false))break;}
    break;}
   case Hushed.Rattlejaw:{
    var prey=HushPrey(a,5,true);if(prey==null){for(int s=0;s<AnimalSteps(a);s++)AnimalWander(a,r,true);break;}
    for(int s=0;s<=AnimalSteps(a);s++){if(Distance(a.x,a.y,prey.x,prey.y)==1){var hit=AnimalPrey(prey.x,prey.y);if(hit!=null)AnimalAttacks(a,hit);break;}if(s==AnimalSteps(a)||!HushStep(a,prey.x,prey.y,false))break;}
    break;}
   default:{
    TreadDown(a);var close=HushPrey(a,1,false);if(close!=null&&Distance(a.x,a.y,close.x,close.y)==1)AnimalAttacks(a,close);else if(r.Next(3)>0){AnimalWander(a,r,true);TreadDown(a);}
    break;}}}
 bool WaterBetween(Animal a,Unit u){for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexOr(k,true),HexOr(k,false));if(n!=null&&IsWater(n.terrain)&&Distance(n.x,n.y,u.x,u.y)==1)return true;}return false;}
 const int TrailMost=60;
 void TreadDown(Animal a){var t=At(a.x,a.y);if(t==null||t.blight==0||t.terrain!=Hushed.Combwood)return;int cell=t.y*Width+t.x;hushTrail.Remove(cell);hushTrail.Add(cell);if(hushTrail.Count>TrailMost)hushTrail.RemoveAt(0);}
 public bool TroddenDown(Tile t){return t.blight>0&&t.terrain==Hushed.Combwood&&hushTrail!=null&&hushTrail.Contains(t.y*Width+t.x);}
 // A soldier spends his move to drive a Blackrunner off; it is gone from the land for a while.
 bool DriveOff(Unit u,Animal a){if(Power[u.type]==0)return false;LogStrike(u,a.x,a.y);u.moves=0;u.fortified=false;animals.Remove(a);if(u.owner==0)NoteAt(u,"Your "+UnitName(u)+" drove the Blackrunner off. The beasts have lost their caller.");return true;}
}
}
