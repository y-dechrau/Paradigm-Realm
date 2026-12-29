using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The land the playable tutorial is played on (owner order, 28 Dec 2026: "please create a full tutorial that can be played selected
// from the main game menu"). Every chapter begins on its own prepared copy of the same small country: the same hills, village, old
// site and town, a little later in its story. A chapter therefore never depends on how the one before it went (ChatGPT's advice, 28
// Dec 2026: fixed starting positions instead of mending whatever state a player arrives in), and any chapter can be begun cold.
public class TutorialPlaces {
 public Tile home,step,far,field,wood,hill,village,ruin,site,band,beast,camp,scout,meet,rival;
}
public partial class World {
 public const int TutorialChapters=9,TutorialSeed=4103;
 public const string TutorialPeople="Riverfold",TutorialTown="Hearthford";
 // While a chapter is played no wild animal, den or barbarian camp appears but those the lesson itself puts there.
 public void TutorialCalm(bool on){keepAnimalsFromSpawning=on;}
 bool TutorialGround(Tile t){return t!=null&&t.realm==0&&!IsWater(t.terrain)&&!IsImpassable(t.terrain)&&!Barren(t.terrain)&&t.terrain!=7&&t.gateLink==0;}
 // How many steps over land each tile is from one place: -1 where a walker cannot come.
 int[] TutorialSteps(Tile from){
  var far=Enumerable.Repeat(-1,tiles.Length).ToArray();var next=new Queue<Tile>();far[from.y*Width+from.x]=0;next.Enqueue(from);
  while(next.Count>0){var a=next.Dequeue();int d=far[a.y*Width+a.x];if(d>=26)continue;for(int k=0;k<6;k++){var n=Step(a.x,a.y,HexDi[k],HexDj[k]);if(!TutorialGround(n)||far[n.y*Width+n.x]>=0)continue;far[n.y*Width+n.x]=d+1;next.Enqueue(n);}}
  return far;}
 void TutorialLevel(Tile t,int terrain){t.terrain=terrain;t.woods=0;t.resource=0;t.cleared=terrain==0;t.village=false;t.villageOwner=-1;t.ruin=false;t.oldSite=0;t.oldDepths=false;t.farm=t.mine=t.road=t.fort=false;}
 // Finds a place for everything the lessons need, or nothing if this land will not do.
 TutorialPlaces TutorialFind(){
  var start=units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(start==null)return null;var home=At(start.x,start.y);var p=new TutorialPlaces{home=home};var walk=TutorialSteps(home);
  Func<Tile,int> steps=t=>walk[t.y*Width+t.x];
  // Direct ground: about as many steps as the crow flies, so that a marked place is reached the way it looks.
  var open=tiles.Where(t=>TutorialGround(t)&&steps(t)>0&&steps(t)<=Distance(home.x,home.y,t.x,t.y)+1&&t.owner<=0).OrderBy(steps).ThenBy(t=>t.y*Width+t.x).ToList();
  var ring=open.Where(t=>steps(t)==1).ToList();if(ring.Count<5)return null;
  p.hill=ring.FirstOrDefault(t=>t.terrain==2)??ring[0];p.field=ring.FirstOrDefault(t=>t!=p.hill&&(t.terrain==0||t.terrain==3))??ring.First(t=>t!=p.hill);
  p.step=ring.First(t=>t!=p.hill&&t!=p.field);p.wood=ring.First(t=>t!=p.hill&&t!=p.field&&t!=p.step);
  var used=new List<Tile>{home,p.hill,p.field,p.step,p.wood};
  Func<Func<Tile,bool>,int,Tile> pick=(want,apart)=>{var t=open.FirstOrDefault(a=>want(a)&&used.All(b=>b==a||Distance(a.x,a.y,b.x,b.y)>=apart));if(t!=null)used.Add(t);return t;};
  p.village=pick(t=>steps(t)==4&&t.resource==0,3);if(p.village==null)return null;
  p.ruin=pick(t=>steps(t)>=6&&steps(t)<=8&&OldSiteGround(t)&&Distance(t.x,t.y,p.village.x,p.village.y)<=6,4);if(p.ruin==null)return null;
  p.site=pick(t=>steps(t)>=5&&steps(t)<=6&&(t.terrain==0||t.terrain==3)&&Enumerable.Range(0,6).Count(k=>TutorialGround(Step(t.x,t.y,HexDi[k],HexDj[k])))>=4,3);if(p.site==null)return null;
  // The band of soldiers, with the beast and the camp each beside it.
  p.band=open.FirstOrDefault(t=>{if(steps(t)<5||steps(t)>8||used.Any(b=>Distance(t.x,t.y,b.x,b.y)<3))return false;var beside=Enumerable.Range(0,6).Select(k=>Step(t.x,t.y,HexDi[k],HexDj[k])).Where(TutorialGround).ToList();return beside.Count>=4;});if(p.band==null)return null;
  var near=Enumerable.Range(0,6).Select(k=>Step(p.band.x,p.band.y,HexDi[k],HexDj[k])).Where(TutorialGround).OrderByDescending(steps).ToList();p.camp=near[0];p.beast=near.Skip(1).OrderByDescending(t=>Distance(t.x,t.y,p.camp.x,p.camp.y)).First();
  p.far=open.Where(t=>steps(t)>=8&&steps(t)<=9&&Distance(t.x,t.y,home.x,home.y)>=8).FirstOrDefault();if(p.far==null)return null;
  // The one neighbour lives a long walk away.
  p.rival=tiles.Where(t=>TutorialGround(t)&&walk[t.y*Width+t.x]>=15&&Distance(home.x,home.y,t.x,t.y)>=13&&used.All(b=>Distance(t.x,t.y,b.x,b.y)>=8)&&Enumerable.Range(0,6).Count(k=>TutorialGround(Step(t.x,t.y,HexDi[k],HexDj[k])))>=4).OrderBy(t=>walk[t.y*Width+t.x]).ThenBy(t=>t.y*Width+t.x).FirstOrDefault();if(p.rival==null)return null;
  var toRival=TutorialSteps(p.rival);
  p.meet=tiles.Where(t=>TutorialGround(t)&&toRival[t.y*Width+t.x]==4&&Distance(t.x,t.y,p.rival.x,p.rival.y)==4).OrderBy(t=>walk[t.y*Width+t.x]<0?999:walk[t.y*Width+t.x]).FirstOrDefault();if(p.meet==null)return null;
  p.scout=tiles.Where(t=>TutorialGround(t)&&toRival[t.y*Width+t.x]>=8&&Distance(t.x,t.y,p.rival.x,p.rival.y)>=8&&Distance(t.x,t.y,p.meet.x,p.meet.y)<=5).OrderBy(t=>Distance(t.x,t.y,p.meet.x,p.meet.y)).FirstOrDefault();if(p.scout==null)return null;
  return p;}
 // The country as it stands before any chapter, and where things are in it.
 static World TutorialCountry(out TutorialPlaces places){
  for(int attempt=0;attempt<60;attempt++){
   var w=World.New(TutorialSeed+attempt,TutorialPeople,0,0,1,0,1,1,2,hex:true,natives:false,level:0,wild:true,rations:true,animalShare:100,worlds:0);
   var p=w.TutorialFind();if(p==null)continue;
   w.nationalForces=true;w.dormantWorlds=true;w.lifeways=false;/* its questions would come between the lessons; switched on if the land is kept */w.barbarians=true;w.EnableStatecraft();w.EnableDiplomacyTech();w.EnableGarrisons();w.EnableMaterials();w.EnableDimensions();
   w.TutorialCalm(true);w.animals.Clear();if(w.dens!=null)w.dens.Clear();w.EnsureBarbarianLists();w.camps.Clear();w.raiders.Clear();
   // The neighbour is set down at its place with a town and one guard.
   w.units.RemoveAll(u=>u.owner==1);w.cities.RemoveAll(c=>c.owner==1);w.nations[1].capital=-1;w.TutorialLevel(p.rival,0);var seat=w.Found(w.Add(1,0,p.rival.x,p.rival.y));if(seat==null)continue;w.Add(1,2,p.rival.x,p.rival.y);
   // Nothing else of note within sight of the lessons.
   foreach(var t in w.tiles)t.oldWay=0;/* no ancient highway: it changes how far units walk and asks before a field is laid (OldRoadRules.cs) */
   foreach(var t in w.tiles){if(t.realm!=0||w.Distance(t.x,t.y,p.home.x,p.home.y)>9)continue;t.village=false;t.villageOwner=-1;if(t.ruin||t.oldSite>0){t.ruin=false;t.oldSite=0;t.oldDepths=false;}}
   w.TutorialLevel(p.field,0);w.TutorialLevel(p.step,0);w.TutorialLevel(p.home,0);w.TutorialLevel(p.hill,2);w.TutorialLevel(p.wood,1);w.TutorialLevel(p.site,0);w.TutorialLevel(p.band,0);w.TutorialLevel(p.beast,0);w.TutorialLevel(p.camp,3);
   w.TutorialLevel(p.village,0);p.village.village=true;w.TutorialLevel(p.ruin,0);p.ruin.ruin=true;p.ruin.oldSite=OldWorld.Elevator;
   if(w.cities.Any(c=>c.owner==1&&c!=seat))continue;
   places=p;return w;}
  throw new Exception("No country fits the tutorial.");
 }
 void TutorialKnow(int owner,params string[] ids){foreach(var id in ids){int k=TechnologyCatalog.Index(id);if(k<0)throw new Exception("The tutorial names an unknown technology: "+id);nations[owner].tech[k]=true;}if(owner==0)tech=nations[0].tech;}
 City TutorialCity(TutorialPlaces p,int size){var c=Found(units.First(u=>u.owner==0&&u.type==0),TutorialTown);if(c==null)throw new Exception("The tutorial's town cannot stand.");c.pop=size;RebuildTerritory();return c;}
 void TutorialPurse(int coins,int wood,int rock){gold=nations[0].gold=coins;nations[0].timber=wood;nations[0].stone=rock;}
 void TutorialLearn(Tile t,int r){foreach(var a in TilesAround(t.x,t.y,r))LearnTile(0,a);}
 // Three of the first age's great technologies are known, one short of the four that complete it: Writing is left for the lesson.
 public const string TutorialNext="writing";
 public static readonly string[] TutorialKnown={"toolmaking","agriculture","bronze"};
 public static World TutorialWorld(int chapter,out TutorialPlaces places){
  TutorialPlaces p;var w=TutorialCountry(out p);places=p;var home=p.home;
  var warrior=w.units.First(u=>u.owner==0&&u.type==2);var worker=w.units.First(u=>u.owner==0&&u.type==1);
  warrior.x=home.x;warrior.y=home.y;worker.x=home.x;worker.y=home.y;
  w.TutorialPurse(120,60,40);w.turn=new[]{1,1,3,5,6,6,9,10,12}[chapter-1];
  if(chapter==1){warrior.x=p.step.x;warrior.y=p.step.y;var south=p.field;worker.x=south.x;worker.y=south.y;}
  if(chapter==2){warrior.x=p.step.x;warrior.y=p.step.y;worker.x=p.field.x;worker.y=p.field.y;w.TutorialKnow(0,"toolmaking","pottery");w.research=w.nations[0].research=TechnologyCatalog.Index("agriculture");w.TutorialPurse(400,80,60);}
  if(chapter>=3){
   var c=w.TutorialCity(p,chapter==3?3:chapter==4?5:4);w.TutorialKnow(0,TutorialKnown);warrior.fortified=true;w.TutorialLearn(home,5);
   if(chapter!=4)w.research=w.nations[0].research=w.AvailableTech(0).OrderByDescending(t=>w.ResearchCost(t,0)).First();
   if(chapter==4)w.nations[0].eraScore=8;/* an ordinary age follows, not a dark one */
   if(chapter==3){worker.x=p.step.x;worker.y=p.step.y;}
   if(chapter>=4){p.field.farm=true;p.field.road=true;p.hill.mine=true;p.hill.road=true;w.RebuildTerritory();}
   if(chapter==5){var scout=w.Add(0,3,p.step.x,p.step.y);scout.moves=w.MaxMoves(scout);}
   if(chapter==6){
    foreach(int b in new[]{30,32,33,36})if(!w.HasBuilding(c,b))c.buildings.Add(b);c.pop=6;w.units.Remove(warrior);/* the town stands unguarded, and has a place free for the guard the lesson raises */w.RebuildTerritory();
    p.hill.resource=World.IronResource;/* dug and joined to the town: the Swordsmen are supplied */
    w.camps.Add(new BarbarianCamp{id=w.nextId++,x=p.camp.x,y=p.camp.y,nextRaid=999,seen=true});
    for(int k=0;k<3;k++){var s=w.Add(0,World.SwordsmanUnit,p.band.x,p.band.y);s.victories=2;s.promotion=1;s.homeCity=c.id;s.fortified=true;}w.TutorialLearn(p.band,3);}
   if(chapter>=7)w.TutorialKnow(0,"wheel");
   if(chapter==7){
    c.pop=6;w.RebuildTerritory();w.TutorialLearn(p.site,3);var walk=w.TutorialSteps(p.site);var at=home;
    // The road already runs from the town to within two steps of the new site.
    while(walk[at.y*w.Width+at.x]>1){at.road=true;at=Enumerable.Range(0,6).Select(k=>w.Step(at.x,at.y,HexDi[k],HexDj[k])).Where(n=>w.TutorialGround(n)&&walk[n.y*w.Width+n.x]>=0).OrderBy(n=>walk[n.y*w.Width+n.x]).First();if(walk[at.y*w.Width+at.x]==2)break;}
    w.Add(0,0,at.x,at.y);w.Add(0,2,at.x,at.y);/* the Worker one tile back on the road, so that only the two of them share a tile */{var back=Enumerable.Range(0,6).Select(k=>w.Step(at.x,at.y,HexDi[k],HexDj[k])).Where(n=>w.TutorialGround(n)&&n.road).OrderBy(n=>w.Distance(n.x,n.y,home.x,home.y)).FirstOrDefault()??home;worker.x=back.x;worker.y=back.y;}w.TutorialPurse(150,60,40);}
   if(chapter==8||chapter==9){w.TutorialKnow(0,"writing");}
   if(chapter==8){w.TutorialKnow(1,"toolmaking","agriculture","pottery");var scout=w.Add(0,3,p.scout.x,p.scout.y);w.TutorialLearn(p.scout,3);w.nations[0].faith=0;}
   if(chapter==9){w.met[1]=true;}
   if(w.research<0&&chapter!=4||w.research>=0&&w.tech[w.research])w.research=w.nations[0].research=w.AvailableTech(0).First();
  }
  while(w.PendingEdict(0)>=0)w.ChooseEdict(0,w.PendingEdict(0),0);
  w.newContacts.Clear();foreach(var u in w.units)u.moves=w.MaxMoves(u);
  {var pair=w.Relation(0,1);if(pair!=null)pair.peaceUntil=Math.Max(pair.peaceUntil,w.turn+60);}
  w.Reveal();if(chapter!=8)w.newContacts.Clear();
  return w;}
}
}
