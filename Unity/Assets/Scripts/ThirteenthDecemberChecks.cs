using System;
using System.Linq;
namespace ParadigmRealm {
// The owner's reports of 13 Dec 2026 (run from ContentChecks): a fortified unit stays fortified when a wild animal or a raider
// strikes it; a neighbour's talk about land it wants for farming has no timber answer.
public static class ThirteenthDecemberChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("13 December: "+what);}
 public static void Run(){
  {var w=World.New(1313,"Fort",0,1,1,0,1,2,2,hex:true);
   var open=w.tiles.First(t=>t.realm==0&&t.terrain==0&&!w.units.Any(u=>u.x==t.x&&u.y==t.y)&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y));
   var guard=w.Add(0,2,open.x,open.y);guard.fortified=true;
   w.AnimalAttacks(new Animal{id=9001,kind=3,x=open.x,y=open.y},guard);
   Check(w.units.Contains(guard)&&guard.fortified,"a fortified Warrior struck by a wild animal stays fortified");
   Check(!w.UnitIdle(guard),"and is not counted as idle afterwards");
   guard.hp=10;w.RaiderStrikes(new Raider{id=9002,x=open.x,y=open.y},guard);
   Check(w.units.Contains(guard)&&guard.fortified,"a fortified Warrior struck by a raider stays fortified");
   // What was true before stays true: a sentry is woken, a unit on a route carries on.
   guard.hp=10;guard.fortified=false;guard.sentry=true;w.AnimalAttacks(new Animal{id=9003,kind=3,x=open.x,y=open.y},guard);
   Check(!guard.sentry&&!guard.fortified,"a sentry struck by an animal is woken, as before");
   guard.hp=10;guard.hasOrder=true;guard.destinationX=open.x;guard.destinationY=open.y;w.RaiderStrikes(new Raider{id=9004,x=open.x,y=open.y},guard);
   Check(guard.hasOrder,"a unit on a route struck by a raider keeps its route, as before");
   // Another civilisation's attack leaves the defender's stance alone too.
   System.Func<Tile,bool> free=t=>t!=null&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!w.units.Any(u=>u.x==t.x&&u.y==t.y)&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y);
   int[] sx={1,-1,0,0,1,-1},sy={0,0,1,-1,-1,1};Tile stand=null,beside=null;
   foreach(var t in w.tiles){if(t.realm!=0||t.terrain!=0||!free(t))continue;for(int k=0;k<6&&beside==null;k++){var n=w.Step(t.x,t.y,sx[k],sy[k]);if(free(n)&&n.terrain==0&&w.Distance(n.x,n.y,t.x,t.y)==1)beside=n;}if(beside!=null){stand=t;break;}}
   Check(stand!=null,"the test world has two open tiles side by side");
   guard.hasOrder=false;guard.hp=10;guard.x=stand.x;guard.y=stand.y;guard.fortified=true;var foe=w.Add(1,2,beside.x,beside.y);foe.hp=3;foe.moves=w.MaxMoves(foe);w.DeclareWar(1,0);w.Move(foe,stand.x,stand.y);
   Check(!w.units.Contains(guard)||guard.fortified,"a fortified Warrior attacked by another civilisation's soldier stays fortified");}
  // Cancelling the item in progress loses what was put into it (owner request, 13 Dec 2026).
  {var w=World.New(1314,"Cancel",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);var settler=w.units.First(u=>u.owner==0&&u.type==0);var c=w.Found(settler);Check(c!=null,"the test city is founded");w.nations[0].tech[TechnologyCatalog.Index("pottery")]=true;
   int worker=World.UnitBuild(1),scout=World.UnitBuild(3);c.build=worker;c.production=7;c.queue.Clear();c.queue.Add(scout);
   Check(w.AbandonLoss(c,false)[0]==7,"cancelling a unit names the shields that would be lost");
   Check(w.AbandonProject(c,false)&&c.production==0&&c.build==scout&&c.queue.Count==0,"a cancelled unit loses its shields and the next on the line takes its place");
   // The item in progress goes, not a second copy of it further down the line.
   c.build=worker;c.production=4;c.queue.Clear();c.queue.Add(scout);c.queue.Add(worker);
   Check(w.AbandonProject(c,false)&&c.production==0&&c.build==scout&&c.queue.Count==1&&c.queue[0]==worker,"with the same unit queued again, the one in progress is the one cancelled");
   w.EnableMaterials();int b=7;Check(w.BuildReason(c,b)==""&&w.BuildingGold(b)>0,"the test city can build a Granary for gold");w.nations[0].gold=w.gold=500;
   Check(w.ChooseProject(c,b,false)&&w.TryPayBuilding(c),"a building is started and paid for");int paid=c.paidGold,after=w.nations[0].gold;Check(paid>0&&after==500-paid,"its gold is paid at the start");
   Check(w.AbandonLoss(c,true)[0]==0&&w.AbandonProject(c,true)&&w.nations[0].gold==500&&c.buildingProject<0,"cancelled before any work, a building's payment comes back");
   Check(w.ChooseProject(c,b,false)&&w.TryPayBuilding(c),"it is started again");c.buildingProduction=5;c.paidTimber=2;var loss=w.AbandonLoss(c,true);
   Check(loss[0]==5&&loss[1]==paid&&loss[2]==2,"once work has gone in, the shields, gold and timber are named as lost");
   int timber=w.nations[0].timber;Check(w.AbandonProject(c,true)&&w.nations[0].gold==500-paid&&w.nations[0].timber==timber&&c.buildingProduction==0&&c.buildingProject<0&&c.paidFor<0,"and cancelling loses them");
   Check(!w.AbandonProject(c,true),"an empty line has nothing to cancel");}
 }
}
}
