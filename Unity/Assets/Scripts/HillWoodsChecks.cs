using System;
using System.Linq;
namespace ParadigmRealm {
// Wooded hills (21 Nov 2026): placed beside forest and jungle, +1 shield, cleared like groves, farms and mines wait for clearing.
public static class HillWoodsChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Wooded hills: "+what);}
 public static void Run(){
  // The owner's geography (14 Dec 2026): a rocky coastline only where land meets the sea, and hills a small part of the land.
  foreach(int seed in new[]{331,332,333}){var g=World.New(seed,"Geography",0,1,1,0,seed%3,2,3,hex:true,natives:false,rations:true);var home=g.tiles.Where(t=>t.realm==0).ToList();var sea=home.Where(t=>t.terrain==4||t.terrain==12||t.terrain==14).ToList();
   var stray=home.Where(t=>t.terrain==18&&!sea.Any(o=>g.Distance(o.x,o.y,t.x,t.y)<=1)).ToList();Check(stray.Count==0,"every rocky coastline has the sea beside it (seed "+seed+": "+stray.Count+" do not)");
   int land=home.Count(t=>!PixelArt.IsWater(t.terrain)),high=home.Count(t=>t.terrain==2);Check(high>0&&high*5<land,"hills are well under a fifth of the land (seed "+seed+": "+high+" of "+land+")");}
  var w=World.New(331,"Hills",0,1,1,0,2,2,3,hex:true,natives:false,rations:true);var hills=w.tiles.Where(t=>t.terrain==2).ToList();var wooded=hills.Where(World.HillWoods).ToList();
  Check(wooded.Count>0&&wooded.Count<hills.Count,"some hills are wooded ("+wooded.Count+" of "+hills.Count+")");Check(w.tiles.All(t=>t.woods==0||t.terrain==2),"only hills carry woods");
  Check(wooded.Any(t=>t.woods==2)||!w.tiles.Any(t=>t.terrain==11),"jungle hills appear where there is jungle");
  var h=wooded[0];int with=w.TileYield(h)[1];h.cleared=true;int bare=w.TileYield(h)[1];h.cleared=false;Check(with==bare+World.HillWoodsShields,"woods add a shield ("+bare+" to "+with+")");
  Check(World.Wooded(h),"wooded hills count as woodland, so Workers can clear them");
  var worker=w.Add(0,1,h.x,h.y);worker.moves=4;w.nations[0].tech[TechnologyCatalog.Index("agriculture")]=true;Check(w.JobReason(worker,2).Contains("Clear"),"a farm waits for the woods to be cleared ("+w.JobReason(worker,2)+")");
  h.cleared=true;Check(!World.HillWoods(h)&&!w.JobReason(worker,2).Contains("Clear the"),"once cleared the hill can be farmed");
  h.cleared=false;w.units.Remove(worker);
  // Ordered to farm wooded hills, a Worker clears them first and then builds the farm.
  {var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));var spot=Enumerable.Range(0,6).Select(k=>w.Step(c.x,c.y,World.HexDi[k],World.HexDj[k])).First(t=>t!=null&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain));spot.terrain=2;spot.woods=1;spot.cleared=false;spot.resource=0;spot.farm=false;spot.owner=0;foreach(var id in new[]{"toolmaking","agriculture"})w.nations[0].tech[TechnologyCatalog.Index(id)]=true;var wk=w.Add(0,1,spot.x,spot.y);wk.moves=4;
   Check(w.ClearsFirst(wk,2)&&w.StartJob(wk,2)&&wk.job==5&&wk.nextJob==2,"ordering a farm on wooded hills starts by clearing them");
   for(int k=0;k<20&&!spot.farm;k++){spot.owner=0;w.EndTurn();}Check(!World.HillWoods(spot)&&spot.farm,"the Worker clears the trees, then builds the farm (woods "+World.HillWoods(spot)+", farm "+spot.farm+", job "+wk.job+", next "+wk.nextJob+", alive "+w.units.Contains(wk)+", owner "+spot.owner+", farm reason \""+w.JobReason(wk,2)+"\")");}
  var copy=UnityEngine.JsonUtility.FromJson<World>(UnityEngine.JsonUtility.ToJson(w));Check(copy.tiles.Count(t=>t.woods>0)==w.tiles.Count(t=>t.woods>0),"woods are saved");
 }
}
}
