using System;
using System.Linq;
namespace ParadigmRealm {
// Checks of the slower pace of distant peoples (QuietPeoples.cs), run from ContentChecks.
public static class QuietPeoplesChecks {
 public static void Run(Action<bool,string> check)
 {
  var w=World.New(341,"Quiet",0,1,1,0,1,2,3,hex:true,peoplesPerWorld:2,rations:true);int o=Enumerable.Range(1,w.civCount-1).First(k=>w.IsNativeNation(k)&&w.cities.Any(c=>c.owner==k)||w.IsNativeNation(k)&&w.units.Any(u=>u.owner==k));
  w.turn=60;check(!w.Quiet(o),"while a gateway is sealed the old pace stands");w.gatesLocked=false;check(w.Quiet(o),"a distant people at peace is quiet once every gateway is open");
  check(!w.Quiet(0)&&Enumerable.Range(1,w.civCount-1).Where(k=>!w.IsNativeNation(k)).All(k=>!w.Quiet(k)),"home civilisations are never quiet");
  var there=w.At(w.units.First(u=>u.owner==o).x,w.units.First(u=>u.owner==o).y);var mine=w.units.First(u=>u.owner==0);int x=mine.x,y=mine.y;
  mine.x=there.x;mine.y=there.y;check(!w.Quiet(o),"your unit in its world wakes it");mine.x=x;mine.y=y;
  var theirs=w.units.First(u=>u.owner==o);int a=theirs.x,b=theirs.y;theirs.x=x;theirs.y=y;check(!w.Quiet(o),"and so does its own unit in yours");theirs.x=a;theirs.y=b;
  w.war[o]=true;check(!w.Quiet(o),"and war");w.war[o]=false;
  if(w.requests==null)w.requests=new System.Collections.Generic.List<DiplomaticRequest>();var r=new DiplomaticRequest{from=0,to=o,status=RequestStatus.Active};w.requests.Add(r);check(!w.Quiet(o),"and a promise to keep");w.requests.Remove(r);check(w.Quiet(o),"and it is quiet again afterwards");
  // Every unit's number comes round, whichever of the usual counts it goes by.
  foreach(int every in new[]{3,4,5})for(int id=0;id<every;id++){bool once=false;for(int t=100;t<100+13*every&&!once;t++){w.turn=t;once=w.QuietPlans(o)&&(t+id)%every==0;}check(once,"unit "+id+" of "+every+" gets its turn");}
  // The same for workers while a gateway is sealed: at peace, at war with another distant people, and in a sleeping world.
  w.gatesLocked=true;var other=Enumerable.Range(1,w.civCount-1).First(k=>k!=o&&w.IsNativeNation(k));var worker=new Unit{owner=o,type=1};
  foreach(bool asleep in new[]{false,true})foreach(bool war in new[]{false,true})
  {
   w.dormantWorlds=asleep;if(war)w.Relation(o,other).atWar=true;
   for(int id=0;id<12;id++){int looks=0;worker.id=id;for(int t=100;t<160;t++){w.turn=t;if(!w.DormantSkips(o)&&!w.SealedRest(o)&&w.WorkerLooks(worker,false))looks++;}check(looks==5,"distant worker "+id+" looks for work every twelfth turn (asleep "+asleep+", war "+war+": "+looks+" of 60)");}
   if(war)w.Relation(o,other).atWar=false;
  }
 }
}
}
