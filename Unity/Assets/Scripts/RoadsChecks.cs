using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Checks for the owner's orders of 21 Dec 2026: caravans keep to roads, a town builds one only when a road leads to another town,
// a town's card says how it is joined, and a worker in a town can lay the road that joins it. Run inside the built game with
// -ruleChecks (RuleChecksProbe.cs); no Unity types.
public static class RoadsChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Roads: "+what);}
 static bool Land(Tile t){return t!=null&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain);}
 static void Turn(World w,int n=1){for(int k=0;k<n&&w.result=="";k++){foreach(int o in Enumerable.Range(1,w.civCount-1))w.Relation(0,o).peaceUntil=w.turn+10;w.EndTurn();}}
 static IEnumerable<Tile> Next(World w,Tile t){for(int k=0;k<6;k++){var n=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);if(n!=null)yield return n;}}
 // Two towns of the player's five tiles apart on one stretch of the player's own land, no roads between, The Wheel known.
 internal static World TwoTowns(out City cap,out City town,int from){
  for(int seed=from;seed<from+40;seed++){
   var w=World.New(seed,"Roads",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);var c=w.Found(w.units.First(u=>u.owner==0&&u.type==0));c.pop=6;w.nations[0].gold=500;w.gold=500;
   var site=w.KeepTiles(c.y*w.Width+c.x,5).Where(t=>Land(t)&&t.terrain!=7&&w.Distance(t.x,t.y,c.x,c.y)==5).FirstOrDefault(t=>{int n=w.RoadCourse(0,c.x,c.y,t.x,t.y).Count;return n>0&&n<=7;});if(site==null)continue;
   foreach(var t in w.KeepTiles(c.y*w.Width+c.x,8))if(t.owner<0)t.owner=0;
   var second=w.Found(w.Add(0,0,site.x,site.y));if(second==null)continue;
   w.nations[0].tech[TechnologyCatalog.Index("wheel")]=true;if(World.UnitTech[World.CaravanUnit]>=0)w.nations[0].tech[World.UnitTech[World.CaravanUnit]]=true;w.tech=w.nations[0].tech;
   foreach(var t in w.KeepTiles(c.y*w.Width+c.x,8))if(t.owner<0)t.owner=0;
   foreach(var t in w.tiles)if(t.owner==0&&!w.cities.Any(q=>q.x==t.x&&q.y==t.y))t.road=false;w.ResetNetworksForChecks();foreach(var t in w.tiles)t.seen=true;
   cap=c;town=second;return w;}
  cap=null;town=null;return null;}
 // Owner, 29 Dec 2026: "Sharpen the roads". The map's own pictures: whole tones, nothing half clear, and each road reaching the very edge of its
 // tile with the next tile's going on from it.
 static void Sharp()
 {
  int F=PixelArt.RoadFine,W=PixelArt.HW*F,H=PixelArt.HH*F;var seen=new HashSet<string>();
  for(int era=0;era<PixelArt.RoadEras;era++)
  {
   for(int look=0;look<4;look++)foreach(int mask in new[]{9,18,36,21,63,1})
   {
    var road=PixelArt.HexRoad(mask,era,look,F);if(road.w!=W||road.h!=H)throw new Exception("a road is painted at the ground's own grain");
    if(road.p.Any(p=>p>>24!=0&&p>>24!=255))throw new Exception("age "+era+": a road has no soft edge");int tones=road.p.Where(p=>p!=0).Distinct().Count();if(tones>10)throw new Exception("age "+era+": a road is made of few tones ("+tones+")");
   }
   // East into west: the last column of one tile and the first of the next hold the same rows of road.
   var a=PixelArt.HexRoad(9,era,0,F);var b=PixelArt.HexRoad(9,era,2,F);int apart=0,wide=0;for(int y=0;y<H;y++){bool l=a.p[y*W+W-1]!=0,r=b.p[y*W]!=0;if(l)wide++;if(l!=r)apart++;}if(wide<3||apart>2)throw new Exception("age "+era+": roads meet at the edge of a tile ("+wide+" pixels wide, "+apart+" apart)");
   seen.Add(string.Join(",",a.p.Where(p=>p!=0).Distinct().OrderBy(p=>p).Select(p=>p.ToString("x")).ToArray()));
  }
  if(seen.Count!=PixelArt.RoadEras)throw new Exception("each age has its own road ("+seen.Count+")");
 }
 // The quick measure (block by block) gives the picture that measuring every point of the road does.
 static void Quick()
 {
  int F=PixelArt.RoadFine;try{foreach(int mask in new[]{1,9,18,21,63})for(int high=0;high<=64;high+=high==0?mask:Math.Max(1,64-mask)){PixelArt.ForgetRoads();var quick=PixelArt.HexRoad(mask,mask%6,mask%4,F,high);PixelArt.ForgetRoads();PixelArt.RoadPlainly=true;var plain=PixelArt.HexRoad(mask,mask%6,mask%4,F,high);PixelArt.RoadPlainly=false;if(!quick.p.SequenceEqual(plain.p))throw new Exception("a road measured quickly is the same road ("+mask+", highway "+high+")");}}finally{PixelArt.RoadPlainly=false;PixelArt.ForgetRoads();}
 }
 public static void Run(){Sharp();Quick();
  // 1. Caravans keep to the roads, and a town with no road to another town builds none.
  {City cap,town;var w=TwoTowns(out cap,out town,401);Check(w!=null,"two towns could be founded for the test");
   Check(!w.RoadToAnotherTown(cap)&&!w.RoadToAnotherTown(town),"with no road neither town leads to the other");
   Check(w.CaravanReason(cap).Contains("road")&&w.BuildReason(cap,100+World.CaravanUnit).Contains("road"),"so the capital may not build a Caravan, and says why ("+w.BuildReason(cap,100+World.CaravanUnit)+")");
   var course=w.RoadCourse(0,cap.x,cap.y,town.x,town.y);foreach(var t in course)t.road=true;w.ResetNetworksForChecks();
   Check(w.RoadToAnotherTown(cap)&&w.RoadToAnotherTown(town),"a road between them joins both");
   Check(!w.BuildReason(cap,100+World.CaravanUnit).Contains("road"),"and the Caravan may be built ("+w.BuildReason(cap,100+World.CaravanUnit)+")");
   var van=w.Add(0,World.CaravanUnit,cap.x,cap.y);var capTile=w.At(cap.x,cap.y);
   var onRoad=Next(w,capTile).First(n=>n.road);var off=Next(w,capTile).FirstOrDefault(n=>Land(n)&&!n.road&&!w.cities.Any(q=>q.x==n.x&&q.y==n.y));
   Check(w.Passable(van,onRoad,onRoad.terrain),"a caravan may step onto the road");if(off!=null){Check(!w.Passable(van,off,off.terrain),"and not onto open country");van.moves=4;Check(!w.Move(van,off.x,off.y)&&van.x==cap.x&&van.y==cap.y,"so it stays where it is when told to");}
   Check(w.Route(van,town.x,town.y).Count>0,"it finds its way to the other town");Check(w.Route(van,town.x,town.y).All(t=>t.road||w.cities.Any(q=>q.x==t.x&&q.y==t.y)),"and that way never leaves the road");
   Check(w.Order(van,town.x,town.y),"it takes the order");for(int k=0;k<12&&w.units.Contains(van)&&(van.x!=town.x||van.y!=town.y);k++){Turn(w);if(w.units.Contains(van)){var on=w.At(van.x,van.y);Check(on.road||w.cities.Any(q=>q.x==on.x&&q.y==on.y),"every step of the journey is on the road ("+van.x+","+van.y+")");}}
   Check(!w.units.Contains(van)||van.x==town.x&&van.y==town.y||w.Distance(van.x,van.y,town.x,town.y)<=1,"and it arrives");
   // One left in open country by an older save is not stranded: it walks to a road, and then keeps to it.
   var wild=w.KeepTiles(cap.y*w.Width+cap.x,4).FirstOrDefault(t=>Land(t)&&!t.road&&!w.cities.Any(q=>q.x==t.x&&q.y==t.y)&&Next(w,t).Any(n=>n.road)&&Next(w,t).Any(n=>Land(n)&&!n.road&&!w.cities.Any(q=>q.x==n.x&&q.y==n.y)));
   if(wild!=null){var lost=w.Add(0,World.CaravanUnit,wild.x,wild.y);var grass=Next(w,wild).First(n=>Land(n)&&!n.road&&!w.cities.Any(q=>q.x==n.x&&q.y==n.y));var road=Next(w,wild).First(n=>n.road);
    Check(w.Passable(lost,grass,grass.terrain)&&w.Passable(lost,road,road.terrain),"a caravan found off the road may walk until it reaches one");
    lost.moves=4;if(w.Move(lost,road.x,road.y)){var back=Next(w,road).FirstOrDefault(n=>Land(n)&&!n.road&&!w.cities.Any(q=>q.x==n.x&&q.y==n.y));if(back!=null)Check(!w.Passable(lost,back,back.terrain),"and once on a road it keeps to it");}}
   // A pillaged road takes the right away again.
   foreach(var t in course)if(!w.cities.Any(q=>q.x==t.x&&q.y==t.y))t.road=false;w.ResetNetworksForChecks();Check(w.CaravanReason(town)!="","with the road gone the town may build none again");}
  // 2. A town says how it is joined.
  {City cap,town;var w=TwoTowns(out cap,out town,441);Check(w!=null,"two towns for the joined line");
   Check(w.JoinLine(town).StartsWith("Cut off from "+cap.name),"a town with no road says it is cut off ("+w.JoinLine(town)+")");Check(w.JoinLine(cap)=="Capital: 0 of 1 town joined to it","the capital counts its towns ("+w.JoinLine(cap)+")");
   foreach(var t in w.RoadCourse(0,cap.x,cap.y,town.x,town.y))t.road=true;w.ResetNetworksForChecks();
   Check(w.JoinLine(town)=="Joined to "+cap.name+" by road","with the road it says by what it is joined ("+w.JoinLine(town)+")");Check(w.JoinLine(cap)=="Capital: 1 of 1 town joined to it","and the capital counts it ("+w.JoinLine(cap)+")");}
  // 3. A worker in a town lays the road that joins that town, and then stops.
  {City cap,town;var w=TwoTowns(out cap,out town,481);Check(w!=null,"two towns for the town road");
   var field=w.Add(0,1,cap.x,cap.y);var outside=Next(w,w.At(cap.x,cap.y)).First(n=>Land(n)&&w.Passable(field,n,n.terrain));field.x=outside.x;field.y=outside.y;
   Check(w.TownRoadReason(field)!="","outside a town the order is not offered ("+w.TownRoadReason(field)+")");w.units.Remove(field);
   var worker=w.Add(0,1,town.x,town.y);Check(w.TownRoadReason(worker)=="","in the cut-off town it is ("+w.TownRoadReason(worker)+")");
   int work=w.ConnectWork(town),before=w.tiles.Count(t=>t.road);string said=w.OrderTownRoad(worker);
   Check(worker.connectOrder&&worker.connectGoal>=0&&worker.connectCity==town.id&&!w.UnitIdle(worker),"the worker takes it and is not idle ("+said+")");Check(said.Contains(cap.name),"and is told where the road leads ("+said+")");
   for(int k=0;k<60&&worker.connectOrder&&w.units.Contains(worker);k++)Turn(w);
   Check(w.units.Contains(worker)&&!worker.connectOrder&&worker.connectGoal==-1,"the order ends by itself");Check(w.Connected(town)&&w.JoinedBy(town)=="road","with the town joined to the capital by road");
   int laid=w.tiles.Count(t=>t.road)-before;Check(laid>=1&&laid<=work+2,"and only that road laid ("+laid+" for "+work+")");
   worker.moves=4;if(worker.x!=town.x||worker.y!=town.y){worker.x=town.x;worker.y=town.y;}Check(w.TownRoadReason(worker).Contains("already has a road"),"asked again, the town has its road ("+w.TownRoadReason(worker)+")");
   // From the capital the same order reaches out to a town that has no road.
   foreach(var t in w.tiles)if(t.owner==0&&!w.cities.Any(q=>q.x==t.x&&q.y==t.y))t.road=false;w.ResetNetworksForChecks();var second=w.Add(0,1,cap.x,cap.y);
   Check(w.TownRoadReason(second)=="","a worker in the capital may lay the road out to a town without one ("+w.TownRoadReason(second)+")");w.OrderTownRoad(second);Check(second.connectOrder&&second.connectGoal>=0,"and takes the order");
   w.CancelActivity(second);Check(!second.connectOrder&&second.connectGoal==-1,"which any other order ends");}
 }
}
}
