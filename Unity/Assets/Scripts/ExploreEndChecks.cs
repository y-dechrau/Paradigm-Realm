using System;
using System.Linq;
namespace ParadigmRealm {
public static class ExploreEndChecks {
 // A Boat shut in by open sea: told to explore, it says why it cannot and keeps watch (1 Jan 2027).
 public static void Run(){
  var w=World.New(341,"Shore",0,1,1,0,1,2,3,hex:true,rations:true);var at=w.tiles.First(t=>t.realm==0&&t.y>8&&t.y<w.MainHeight-8);foreach(var t in w.TilesAround(at.x,at.y,5)){t.terrain=6;t.resource=0;w.nations[0].known[t.y*w.Width+t.x]=true;t.seen=true;}at.terrain=0;
  var by=w.TilesAround(at.x,at.y,1).First(t=>t!=at);var boat=w.Add(0,World.BoatUnit,by.x,by.y);boat.moves=6;w.AutoExplore(boat);
  if(boat.exploring||!boat.sentry||w.UnitIdle(boat))throw new Exception("Explore: a Boat with nothing left to find keeps watch");
  if(!w.log.Any(l=>l.Contains("A Boat must stay beside land")))throw new Exception("Explore: and says why");
  w.CancelActivity(boat);if(!w.UnitIdle(boat))throw new Exception("Explore: an order wakes it");}
}
}
