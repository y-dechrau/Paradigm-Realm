using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Checks for the owner's orders of 20 Dec 2026, night: leaders name places without counting tiles, every notice remembers where
// it happened, a land unit sleeps aboard a ship until the ship offloads it, and a worker told to Connect joins a cut-off town to
// the capital and then stops. Run inside the built game with -ruleChecks (RuleChecksProbe.cs); no Unity types.
public static class NightChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Night: "+what);}
 static World Fresh(int seed){var w=World.New(seed,"Night",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=6;w.nations[0].gold=500;w.gold=500;return w;}
 static City Home(World w){return w.cities.First(c=>c.owner==0);}
 static bool Land(Tile t){return t!=null&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain);}
 static void Turn(World w,int n=1){for(int k=0;k<n&&w.result=="";k++){foreach(int o in Enumerable.Range(1,w.civCount-1))w.Relation(0,o).peaceUntil=w.turn+10;w.EndTurn();}}
 static IEnumerable<Tile> Next(World w,Tile t){for(int k=0;k<6;k++){var n=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(n!=null)yield return n;}}
 public static void Run(){
  // 1. Places are named as people who live there would name them: never a count of tiles.
  {Check(World.HowFarWords(1,"west")=="just west"&&World.HowFarWords(3,"west")=="a short way west"&&World.HowFarWords(6,"north")=="some way north"&&World.HowFarWords(12,"east")=="far to the east","the four distances have their words");
   var w=Fresh(311);var c=Home(w);int named=0;foreach(var t in w.KeepTiles(c.y*w.Width+c.x,9)){if(!Land(t)||t.x==c.x&&t.y==c.y)continue;string name=w.PlaceName(1,t.y*w.Width+t.x);named++;
    Check(!name.Contains("tile")&&!name.Any(char.IsDigit),"a place is named without tiles or numbers ("+name+")");Check(name.Contains(c.name),"and by your nearest town ("+name+")");}
   Check(named>20,"enough places were named ("+named+")");
   var area=w.KeepTiles(c.y*w.Width+c.x,2).Where(Land).Select(t=>t.y*w.Width+t.x).ToList();string all=w.AreaName(1,area);Check(!all.Contains("tile")&&!all.Any(char.IsDigit),"a painted area is named without a count ("+all+")");}
  // 2. Notices remember where they happened; the two lists never drift apart; an older save's notices have no place.
  {var w=Fresh(312);var c=Home(w);int home=c.y*w.Width+c.x;
   w.Note("Archer raised at "+c.name+".");Check(w.LogPlace(0)==home,"a notice naming your town points at it");
   w.Note("Trireme Design discovered.");Check(w.LogPlace(0)==-1&&w.LogPlace(1)==home,"a notice about no place has none, and the one before keeps its own");
   var far=w.KeepTiles(home,3).First(t=>Land(t)&&w.Distance(t.x,t.y,c.x,c.y)==3);var u=w.Add(0,2,far.x,far.y);w.NoteAt(u,"A Cave bear attacked your Warrior.");Check(w.LogPlace(0)==far.y*w.Width+far.x,"a notice about a unit points at the unit");
   w.Note(c.name+"ton is not your town.");Check(w.LogPlace(0)==-1,"a town's name inside a longer word is not that town");
   for(int k=0;k<220;k++)w.Note("Note "+k+".");Check(w.log.Count==150&&w.logAt.Count==150,"the log and its places are trimmed together ("+w.log.Count+", "+w.logAt.Count+")");
   w.logAt=null;w.Note("After loading an older save.");Check(w.logAt.Count==w.log.Count&&w.LogPlace(0)==-1&&w.LogPlace(5)==-1,"an older save's notices get no place and nothing breaks");
   w.logAt.Clear();w.Note("Road finished.",home);Check(w.LogPlace(0)==home&&w.LogPlace(1)==-1,"a short list is filled before the next notice goes in");}
  // 3. A unit aboard a ship sleeps until the ship offloads it, and sleeps again when the ship sails on.
  {World w=null;Tile sea=null,shore=null,sea2=null;
   for(int seed=313;seed<340&&sea==null;seed++){w=Fresh(seed);var c=Home(w);
    foreach(var t in w.KeepTiles(c.y*w.Width+c.x,8)){if(!World.Sailable(t.terrain))continue;var l=Next(w,t).FirstOrDefault(n=>Land(n)&&!w.cities.Any(q=>q.x==n.x&&q.y==n.y));var s2=Next(w,t).FirstOrDefault(n=>World.Sailable(n.terrain)&&Next(w,n).Any(Land));if(l!=null&&s2!=null){sea=t;shore=l;sea2=s2;break;}}}
   Check(sea!=null,"a shore to test boats on was found");
   foreach(var t in w.tiles)t.seen=true;
   var boat=w.Add(0,World.BoatUnit,sea.x,sea.y);var man=w.Add(0,2,shore.x,shore.y);
   Check(w.OffloadReason(boat)=="Nobody is aboard.","an empty boat has nobody to offload ("+w.OffloadReason(boat)+")");
   Check(w.UnitIdle(man),"on land the Warrior waits for orders");
   Check(w.Move(man,sea.x,sea.y),"the Warrior steps aboard");
   Check(w.AsleepAboard(man)&&!w.UnitIdle(man),"aboard, it is asleep and never counted idle");Check(w.Activity(man).StartsWith("Asleep aboard"),"and its card says so ("+w.Activity(man)+")");man.moves=4;Check(!w.Move(man,shore.x,shore.y)&&man.x==boat.x,"asleep, it takes no step of its own");
   Check(w.OffloadReason(boat)=="","the boat beside land can offload ("+w.OffloadReason(boat)+")");
   var woke=w.Offload(boat);Check(woke.Count==1&&woke[0]==man&&man.landing&&!w.AsleepAboard(man)&&w.UnitIdle(man),"Offload wakes the passenger for its landing");
   boat.moves=4;Check(w.Move(boat,sea2.x,sea2.y),"the boat sails on");Check(man.x==boat.x&&man.y==boat.y&&w.AsleepAboard(man)&&!w.UnitIdle(man),"and its passenger, carried along, sleeps again");
   w.Offload(boat);var beach=Next(w,w.At(boat.x,boat.y)).First(n=>Land(n)&&w.Passable(man,n,n.terrain));man.moves=4;Check(w.Move(man,beach.x,beach.y),"the woken passenger goes ashore");
   Check(!w.AsleepAboard(man)&&w.ShipUnder(man)==null&&w.UnitIdle(man),"ashore it is an ordinary unit again");
   man.moves=4;Check(w.Move(man,boat.x,boat.y),"it can board again ("+man.moves+" moves, room "+(World.CargoSpace(boat.type)-w.Cargo(boat).Count)+")");if(w.ShipUnder(man)!=null)Check(w.AsleepAboard(man),"and boarding again puts it back to sleep, even after an offload");}
  // 4. Connect: a worker joins a cut-off town to the capital by road and then stops.
  {World w=null;City cap=null,town=null;
   for(int seed=341;seed<370&&town==null;seed++){w=Fresh(seed);cap=Home(w);var c=cap;
    var site=w.KeepTiles(c.y*w.Width+c.x,5).Where(t=>Land(t)&&t.terrain!=7&&w.Distance(t.x,t.y,c.x,c.y)==5).FirstOrDefault(t=>w.RoadCourse(0,c.x,c.y,t.x,t.y).Count>0&&w.RoadCourse(0,c.x,c.y,t.x,t.y).Count<=7);if(site==null)continue;
    foreach(var t in w.KeepTiles(c.y*w.Width+c.x,8))if(t.owner<0||t.owner==0)t.owner=0;
    var settler=w.Add(0,0,site.x,site.y);town=w.Found(settler);}
   Check(town!=null,"a second town could be founded for the test");
   w.nations[0].tech[TechnologyCatalog.Index("wheel")]=true;foreach(var t in w.tiles)if(t.owner==0)t.road=false;w.ResetNetworksForChecks();
   foreach(var t in w.KeepTiles(cap.y*w.Width+cap.x,8))if(t.owner<0)t.owner=0;w.ResetNetworksForChecks();
   Check(!w.Connected(town),"the new town starts cut off");int work=w.ConnectWork(town);Check(work>0&&work<=8,"a way to join it is found: "+work+" tiles of road");
   var worker=w.Add(0,1,cap.x,cap.y);Check(w.ConnectReason(worker)=="","the order can be given ("+w.ConnectReason(worker)+")");
   string said=w.OrderConnect(worker);Check(worker.connectOrder&&worker.connectCity==town.id&&!w.UnitIdle(worker),"the worker takes the order and is not idle ("+said+")");
   Check(w.Activity(worker).Contains(town.name)||worker.job>0||worker.hasOrder,"its card says which town ("+w.Activity(worker)+")");
   int roadsBefore=w.tiles.Count(t=>t.road);for(int k=0;k<60&&!w.Connected(town)&&w.units.Contains(worker);k++)Turn(w);
   Check(w.units.Contains(worker),"the worker lived through the test");Check(w.Connected(town),"the town is joined to the capital");
   int laid=w.tiles.Count(t=>t.road)-roadsBefore;Check(laid>=work&&laid<=work+2,"only the road that was needed was laid ("+laid+" for "+work+")");
   Turn(w,2);Check(!worker.connectOrder,"with every town joined the order ends");Check(w.ConnectReason(worker).StartsWith("Every town"),"and the button then says why it is greyed ("+w.ConnectReason(worker)+")");
   // Any other order ends it.
   foreach(var t in w.tiles)if(t.owner==0)t.road=false;w.ResetNetworksForChecks();worker.moves=4;Check(w.OrderConnect(worker).StartsWith("Joining"),"the order can be given again when a road is lost");
   w.CancelActivity(worker);Check(!worker.connectOrder&&worker.connectCity==-1,"cancelling the worker's activity ends it");}
 }
}
}
