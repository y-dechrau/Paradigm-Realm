using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The Hushed Land (HushedLand.cs). Run with -ruleChecks [-only "hushed"].
public static class HushedChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Hushed Land: "+what);}
 static World Make(int seed,int size=2,int shape=2,int land=0,int rule=Hushed.Always,int civs=4){return World.New(seed,"Test",land,1,1,0,size,shape,civs,hex:true,natives:false,worlds:0,hushed:rule);}
 static void Teach(World w,int owner){w.LearnForChecks(owner,Hushed.Tech);}
 public static void Run(){
  // 1. The land itself, over several seeds, sizes and shapes of land.
  string line="";int k0=0,noRoots=0,noPines=0;
  foreach(int size in new[]{1,2,3})for(int seed=1;seed<=5;seed++){
   int shape=seed%4==0?1:2,kind=seed%3;var w=Make(seed*71+size,size,shape,kind);string at="size "+size+" seed "+seed+" shape "+shape+" land "+kind+": ";k0++;
   var land=w.tiles.Where(t=>t.blight>0).ToList();Check(w.Valid(),at+"fit to be saved ("+w.WhyInvalid()+")");line+=" "+land.Count;
   Check(land.Count>=12,at+"there is one ("+land.Count+" tiles)");Check(land.All(t=>t.realm==0&&!World.WetForChecks(t.terrain)),at+"all of it dry land of the home world");
   var open=land.Where(t=>t.terrain!=5).ToList();foreach(int b in new[]{Hushed.Combwood,Hushed.WhiteSea,Hushed.Streets})Check(open.Count(t=>t.terrain==b)*100/open.Count>=15,at+Hushed.LandName(b)+" is a good part of it");Check(open.All(t=>Hushed.LandName(t.terrain)!=""),at+"and it has no other land but mountains");
   // Apart from everybody else's.
   foreach(var u in w.units)Check(land.All(t=>w.Distance(t.x,t.y,u.x,u.y)>=3),at+"nobody begins on it or beside it");
   foreach(var t in land)for(int k=0;k<6;k++){var n=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);Check(n==null||n.blight>0||World.WetForChecks(n.terrain)||n.terrain==14||n.terrain==15||n.terrain==5,at+"it is a land of its own, with sea round it");}
   var q=new List<Tile>{land[0]};var seen=new HashSet<int>{land[0].y*w.Width+land[0].x};for(int i=0;i<q.Count;i++)for(int k=0;k<6;k++){var n=w.Step(q[i].x,q[i].y,World.HexDi[k],World.HexDj[k]);if(n!=null&&(n.blight>0||n.terrain==14||n.terrain==15)&&seen.Add(n.y*w.Width+n.x))q.Add(n);}Check(q.Count(t=>t.blight>0)>=land.Count*8/10,at+"in one piece");
   // What is on it.
   int sites=land.Count(t=>t.oldSite>0),dead=land.Count(t=>t.blight==Hushed.Dead);Check(sites>=2,at+"old works stand there ("+sites+" on "+land.Count+", mountains "+land.Count(t=>t.terrain==5)+", sizes so far"+line+")");Check(sites*100/land.Count>=2*w.tiles.Count(t=>t.oldSite>0&&t.blight==0)*100/Math.Max(1,w.tiles.Count(t=>t.realm==0&&t.blight==0&&!World.WetForChecks(t.terrain))),at+"at least twice as thick as elsewhere");
   Check(land.Where(t=>t.oldSite>0).All(t=>t.blight==Hushed.Dead),at+"each on dead ground");Check(dead*100/land.Count<=30,at+"most of the land is only sick ("+dead+" dead of "+land.Count+")");
   Check(land.All(t=>t.resource==0||t.resource==Hushed.HeavySand)&&land.Count(t=>t.resource>0)>=2&&w.tiles.All(t=>t.blight>0||t.resource!=Hushed.HeavySand),at+"Heavy Sand lies there and nowhere else, and nothing else lies there");
   Check(!land.Any(t=>t.village||t.gateLink>0||World.HillWoodsOf(t)>0),at+"no villages, no gateways");
   if(!land.Any(t=>w.StranglerAt(t)))noRoots++;if(!land.Any(t=>w.NeedleAim(t)!=null))noPines++;
   if(seed==1){var without=Make(seed*71+size,size,shape,kind,Hushed.Never);Check(without.tiles.All(t=>t.blight==0&&t.resource!=Hushed.HeavySand)&&without.HushedAnimalLimit()==0,at+"a game that refuses it has none");var back=JsonUtility.FromJson<World>(JsonUtility.ToJson(w));Check(Enumerable.Range(0,w.tiles.Length).All(i=>back.tiles[i].blight==w.tiles[i].blight),at+"it is saved and comes back");Check(back.LandName(land[0].terrain,land[0].x,land[0].y)==w.LandName(land[0].terrain,land[0].x,land[0].y),at+"with its names");}}
  Check(noRoots<=3&&noPines<=3,"nearly every one has stranglers and needle pines (none in "+noRoots+" and "+noPines+" of "+k0+")");
  Debug.Log("HUSHED land, tiles by world:"+line);
  {int come=Enumerable.Range(1,20000).Count(s=>Hushed.Comes(Hushed.Surprise,s*7919));Check(come>800&&come<1200,"by surprise it comes once in twenty worlds ("+come+" of 20000)");Check(!Hushed.Comes(Hushed.Never,5)&&Hushed.Comes(Hushed.Always,5),"and always or never when asked");}
  {var fantasy=World.New(77,"Test",0,1,1,0,1,2,3,hex:true,natives:false,worlds:0,fantasyRivals:true,hushed:Hushed.Always);Check(!fantasy.HasHushedLand,"the fantasy world has none");}

  // 2. What the ground does. A made-up patch, so that nothing depends on a seed.
  var g=Make(99);foreach(var t in g.tiles)if(t.blight>0){t.terrain=Hushed.WhiteSea;t.blight=Hushed.Sick;t.resource=0;t.ruin=t.oldDepths=false;t.oldSite=0;t.cleared=true;}g.wildlife=false;g.barbarians=false;g.animals=new List<Animal>();
  {var land=g.tiles.Where(t=>t.blight>0).ToList();var deep=land.OrderByDescending(t=>g.DepthInBlight(t)).First();Check(g.DepthInBlight(deep)>=2&&land.Any(t=>g.DepthInBlight(t)==1),"a shore and an inland");
   var u=g.Add(0,2,deep.x,deep.y);Func<int,int> after=hp=>{u.hp=hp;u.moves=2;g.HushTurnForChecks(u);return u.hp;};
   Check(after(10)==9&&after(5)==4,"sick ground takes one health a turn");Check(after(1)==1,"never the last");
   deep.blight=Hushed.Dead;Check(after(10)==8,"dead ground takes two");int had=g.units.Count;Check(after(2)<=0&&g.units.Count==had-1,"and kills");deep.blight=Hushed.Sick;
   u=g.Add(0,2,deep.x,deep.y);deep.cleared=false;bool strangles=g.StranglerAt(deep);
   var tree=land.FirstOrDefault(t=>{t.cleared=false;bool yes=g.StranglerAt(t);if(!yes)t.cleared=true;return yes&&t!=deep;});deep.cleared=true;
   if(tree!=null){u.x=tree.x;u.y=tree.y;Check(after(10)==7,"a night under a strangler costs three in all");Check(after(3)==1,"and the sickness in it never takes the last point");{int there=g.units.Count;Check(after(2)<=0&&g.units.Count==there-1,"but the roots can");u=g.Add(0,2,tree.x,tree.y);}u.x=deep.x;u.y=deep.y;tree.cleared=true;Check(!g.StranglerAt(tree),"cleared, it is gone");}
   // Too weak to go on.
   var inner=deep;Tile outer=null;for(int k=0;k<6;k++){var n=g.Step(inner.x,inner.y,World.HexDi[k],World.HexDj[k]);if(n!=null&&n.blight>0&&g.DepthInBlight(n)<g.DepthInBlight(inner))outer=n;}
   Check(outer!=null,"a tile nearer the shore");u.hp=2;u.x=outer.x;u.y=outer.y;Check(g.HushTooWeak(u,outer,inner),"at two health a unit goes no deeper");Check(!g.HushTooWeak(u,inner,outer),"but it may turn back");u.moves=4;int stood=u.x*1000+u.y;Check(!g.Move(u,inner.x,inner.y)&&u.x*1000+u.y==stood,"and an order to go on is refused");u.hp=3;Check(!g.HushTooWeak(u,outer,inner),"at three it may still choose");
   u.moves=4;Check(g.Move(u,inner.x,inner.y),"a stronger one walks in");
   // A whole turn's end, with one that dies of it and one in a group.
   {var end=JsonUtility.FromJson<World>(JsonUtility.ToJson(g));var spot=end.At(inner.x,inner.y);spot.blight=Hushed.Dead;var ill=end.Add(0,2,spot.x,spot.y);ill.hp=2;var well=end.Add(0,2,outer.x,outer.y);well.hp=9;end.EndTurn();Check(!end.units.Any(z=>z.id==ill.id)&&end.Valid(),"one that dies of the ground is gone when the turn ends ("+end.WhyInvalid()+")");Check(end.units.First(z=>z.id==well.id).hp==8,"and another beside it only weakens");}
   // Building and settling.
   var worker=g.Add(0,1,inner.x,inner.y);worker.moves=2;Check(g.JobReason(worker,1)!=""&&g.HushSiteReason(0,inner)!="","nobody lives or works there before "+TechnologyCatalog.Called(Hushed.Tech));
   Teach(g,0);Check(g.HushSiteReason(0,inner)==""&&after(6)==6||u.hp>=6,"with it the sick ground is harmless");Check(g.HushHarm(u,inner)==0,"and costs nothing");inner.blight=Hushed.Dead;Check(g.HushHarm(u,inner)==1&&g.HushSiteReason(0,inner)!="","dead ground then costs one and is never built on");inner.blight=Hushed.Sick;
   int plain=g.TileYield(inner)[0];inner.farm=true;int sick=g.TileYield(inner)[0];Check(sick==plain+1,"a farm there gives half");inner.farm=false;
   Check(g.HushGain(inner,40,false)==50&&g.HushGain(inner,40,true)==70&&g.HushGain(g.tiles.First(t=>t.blight==0),40,true)==40,"finds are a quarter richer, depths three quarters");}

  // 3. The needle pine.
  {var w=Make(171,3);Tile pine=null,aim=null;foreach(var t in w.tiles){var a=w.NeedleAim(t);if(a!=null&&a.terrain!=5&&a.oldSite==0){pine=t;aim=a;break;}}Check(pine!=null,"a needle pine on a large world");w.wildlife=false;w.barbarians=false;w.animals=new List<Animal>();
   Check(w.NeedlesOver(aim)&&w.Distance(pine.x,pine.y,aim.x,aim.y)==1,"it points at the tile beside it");Tile from=null;for(int k=0;k<6;k++){var n=w.Step(aim.x,aim.y,World.HexDi[k],World.HexDj[k]);if(n!=null&&n.blight>0&&n.terrain!=5&&!w.NeedlesOver(n))from=n;}Check(from!=null,"a safe tile beside it");
   var u=w.Add(0,2,from.x,from.y);w.LearnPlaceForChecks(0,from.x,from.y,3);u.moves=6;u.hp=10;
   var plan=w.RoutePlan(u,aim.x,aim.y);Check(plan.note.Contains("health"),"the way there says what it costs ("+plan.note+")");
   Check(w.Move(u,aim.x,aim.y)&&u.hp==8,"its spears cost two health ("+u.hp+")");u.moves=6;Check(u.needled==1,"remembered until its movement comes back");Check(w.Move(u,from.x,from.y),"away again");u.moves=6;w.Move(u,aim.x,aim.y);Check(u.hp==8,"once a turn and no more");
   // The one who stands first in line may die of it.
   var weak=w.Add(0,2,from.x,from.y);weak.moves=6;weak.hp=3;aim.blight=from.blight=Hushed.Sick;w.Move(weak,aim.x,aim.y);Check(!w.units.Contains(weak)||weak.hp>0,"nobody is left standing with no health");}

  // 4. The creatures.
  for(int k=Hushed.First;k<Hushed.First+Hushed.Kinds;k++){Check(Fauna.Of(k)==Fauna.Blighted&&!World.InfernalCreature(k)&&AnimalCatalog.Attack[k]<=2&&AnimalCatalog.Defence[k]<=2,AnimalCatalog.Names[k]+" belongs to this land alone and is no stronger than a Warrior");Check(AnimalCatalog.Homes[k].All(h=>Hushed.LandName(h)!=""),AnimalCatalog.Names[k]+" is at home there");}
  Check(Hushed.Ways.Length==Hushed.Kinds,"and the card says what each does");
  {var w=Make(171,3);w.wildlife=true;w.animalShare=100;w.turn=60;w.SpawnHushedAnimalsForChecks(60);int n=w.HushedAnimalCount();Check(n>=4&&n<=w.HushedAnimalLimit(),"they fill it to its limit ("+n+" of "+w.HushedAnimalLimit()+")");
   Check(w.animals.Where(a=>Hushed.Creature(a.kind)).All(a=>w.At(a.x,a.y).blight>0)&&w.animals.Where(a=>!Hushed.Creature(a.kind)).All(a=>w.At(a.x,a.y).blight==0),"and keep to it, as the others keep off");
   Check(Enumerable.Range(Hushed.First,Hushed.Kinds).Count(k=>w.animals.Any(a=>a.kind==k))>=4,"of all sorts");
   for(int i=0;i<12;i++){w.EndTurn();Check(w.Valid(),"twelve turns with them stay fit to save ("+w.WhyInvalid()+")");Check(w.animals.Where(a=>Hushed.Creature(a.kind)).All(a=>w.At(a.x,a.y).blight>0),"nor do they leave it");}
   Check(w.hushTrail.All(c=>w.tiles[c].terrain==Hushed.Combwood),"a Hillback's trail lies in the Combwood");
   // Each does its own.
   var land=w.tiles.Where(t=>t.blight>0&&t.terrain!=5).ToList();var mid=land.OrderByDescending(t=>Enumerable.Range(0,6).Count(k=>{var a=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);return a!=null&&a.blight>0&&a.terrain!=5;})*100+w.DepthInBlight(t)).First();Func<int,Tile> ring=d=>land.Where(t=>w.Distance(t.x,t.y,mid.x,mid.y)==d&&w.units.All(z=>z.x!=t.x||z.y!=t.y)).OrderBy(t=>t.y*w.Width+t.x).FirstOrDefault();
   w.units.RemoveAll(z=>w.At(z.x,z.y).blight>0);w.turn=60;
   Func<int,int,int,Animal> set=(kind,d,hp)=>{w.animals.Clear();w.units.RemoveAll(z=>w.At(z.x,z.y).blight>0);var z0=w.Add(0,2,mid.x,mid.y);z0.hp=hp;var spot=ring(d);Check(spot!=null,"ground at "+d+" tiles");var a=new Animal{id=w.nextId++,kind=kind,x=spot.x,y=spot.y,hp=10};w.animals.Add(a);return a;};
   Func<Unit> prey=()=>w.units.First(z=>z.x==mid.x&&z.y==mid.y);
   var run=set(Hushed.Blackrunner,2,10);for(int i=0;i<6;i++){w.HushedTurnForChecks(run,i);Check(prey().hp==10,"a Blackrunner never fights");int d=w.Distance(run.x,run.y,mid.x,mid.y);Check(d>=1&&d<=Hushed.CallReach,"it circles within its reach ("+d+")");}Check(w.CalledTo(prey()),"and the beasts hear it");
   {var s=prey();s.moves=2;int before=w.animals.Count;Check(w.FightForChecks(s,run)&&w.animals.Count==before-1&&s.hp==10&&s.moves==0,"a soldier drives it off with his move and no harm");}
   var mouth=set(Hushed.Spademouth,3,10);w.HushedTurnForChecks(mouth,1);Check(w.Distance(mouth.x,mouth.y,mid.x,mid.y)==1&&prey().hp==10,"a Spademouth comes up beside its prey and does not strike yet");w.HushedTurnForChecks(mouth,2);Check(!w.units.Any(z=>z.x==mid.x&&z.y==mid.y&&z.hp==10),"and strikes the turn after");
   if(ring(4)!=null){var far=set(Hushed.Spademouth,4,10);w.HushedTurnForChecks(far,0);Check(w.Distance(far.x,far.y,mid.x,mid.y)>=3,"from four tiles it cannot");}
   var rattle=set(Hushed.Rattlejaw,2,10);w.HushedTurnForChecks(rattle,3);Check(prey().hp==10,"a Rattlejaw leaves the healthy alone");rattle=set(Hushed.Rattlejaw,2,5);w.HushedTurnForChecks(rattle,3);Check(!w.units.Any(z=>z.x==mid.x&&z.y==mid.y&&z.hp==5),"and goes for the wounded");
   var hill=set(Hushed.Hillback,3,10);w.At(hill.x,hill.y).terrain=Hushed.Combwood;int cell=hill.y*w.Width+hill.x;w.HushedTurnForChecks(hill,4);Check(w.hushTrail.Contains(cell)&&w.TroddenDown(w.tiles[cell]),"a Hillback treads the Combwood down where it walks");}
  // 5. Rivals, and the player's own explorers, stay out until they know how to live there.
  {var w=Make(171,3);var t=w.tiles.First(x=>x.blight>0&&x.terrain!=5&&Enumerable.Range(0,6).Any(k=>{var n=w.Step(x.x,x.y,World.HexDi[k],World.HexDj[k]);return n!=null&&n.blight==0;}));Tile shore=null;for(int k=0;k<6;k++){var n=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(n!=null&&n.blight==0)shore=n;}shore.terrain=0;
   var rival=w.Add(1,2,shore.x,shore.y);Check(!w.PassableForChecks(rival,t),"a rival does not walk into it");w.units.Remove(rival);var mine=w.Add(0,2,shore.x,shore.y);Check(w.PassableForChecks(mine,t),"you may send a soldier in");mine.exploring=true;Check(!w.PassableForChecks(mine,t),"but one who explores by himself stays out");mine.exploring=false;Teach(w,1);w.units.Remove(mine);rival=w.Add(1,2,shore.x,shore.y);Check(w.PassableForChecks(rival,t),"a rival that knows the protection goes in");}
 }
}
}
