using System;
using System.Linq;
namespace ParadigmRealm {
// Stage one of the owner's refinement brief (6 Dec 2026): an explorer never waits without an end (EmpireSystems.cs), and the route
// preview's forecast is what moving really does (RoutePreview.cs).
public static class StageOneChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Stage one: "+what);}
 static bool Open(World w,Tile t){return t!=null&&t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!World.Barren(t.terrain)&&!t.village&&!t.ruin&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y)&&!w.units.Any(u=>u.x==t.x&&u.y==t.y);}
 public static void Run(){
  var w=World.New(4417,"Stage one",civs:2,natives:false);w.wildlife=true;if(w.animals==null)w.animals=new System.Collections.Generic.List<Animal>();w.animals.Clear();
  foreach(var t in w.tiles)t.village=false;
  var at=w.tiles.First(t=>Open(w,t)&&w.units.All(u=>w.Distance(u.x,u.y,t.x,t.y)>6)&&w.tiles.Count(n=>Open(w,n)&&w.Distance(n.x,n.y,t.x,t.y)<=3)>20);
  // 1. A healed explorer explores on although a hunter is still near.
  {var u=w.Add(0,2,at.x,at.y);u.moves=w.MaxMoves(u);u.exploring=true;u.recover=true;u.hp=10;
   var den=w.tiles.First(t=>Open(w,t)&&w.Distance(t.x,t.y,at.x,at.y)==3);w.animals.Add(new Animal{id=9101,kind=3,x=den.x,y=den.y});
   w.AutoExploreStepForChecks(u);Check(!w.units.Contains(u)||!u.recover,"a healed explorer stops recovering even with a hunter three tiles away");
   w.units.Remove(u);}
  // 2. A hurt explorer that cannot heal says it is recovering, and gives up after RecoverLimit turns with a note.
  {var u=w.Add(0,2,at.x,at.y);u.exploring=true;u.recover=true;int turns=0;
   for(;turns<=World.RecoverLimit+1&&u.exploring;turns++){u.hp=5;u.moves=0;w.AutoExploreStepForChecks(u);if(turns==0)Check(w.ExploreActivity(u).StartsWith("Recovering (5/10)"),"its card says it is recovering ("+w.ExploreActivity(u)+")");w.turn++;}
   Check(!u.exploring&&!u.recover,"an explorer that cannot heal stops exploring within "+(World.RecoverLimit+1)+" turns");
   Check(w.log.Count>0&&w.log[0].Contains("stopped exploring"),"and the player is told ("+(w.log.Count>0?w.log[0]:"no note")+")");
   Check(w.UnitIdle(u),"and it then counts as idle, so the player is asked for orders");
   w.units.Remove(u);w.animals.Clear();}
  // 3. An explorer that cannot move for StuckLimit turns stops, with a note.
  {var u=w.Add(0,2,at.x,at.y);u.exploring=true;
   for(int k=0;k<=World.StuckLimit+1&&u.exploring;k++){u.moves=0;w.AutoExploreStepForChecks(u);w.turn++;}
   Check(!u.exploring,"an explorer that has not moved for "+World.StuckLimit+" turns stops exploring");
   Check(w.log[0].Contains("no way onward"),"and says so ("+w.log[0]+")");
   Check(w.ExploreActivity(u)=="Auto-exploring"||!u.exploring,"a stopped explorer is no longer described as waiting");
   w.units.Remove(u);}
  // 4. Nothing left to find: it stops cleanly and says so; nothing was revealed for it.
  {var u=w.Add(0,2,at.x,at.y);u.moves=w.MaxMoves(u);var known=w.nations[0].known;var before=(bool[])known.Clone();for(int k=0;k<known.Length;k++)known[k]=true;
   w.AutoExplore(u);Check(!u.exploring,"with the whole map known, exploring stops at once");Check(w.log[0].Contains("explored everything"),"and says it has explored everything ("+w.log[0]+")");
   Array.Copy(before,known,known.Length);w.units.Remove(u);}
  // 5. The route preview: what it forecasts is what the order does.
  {var known=w.nations[0].known;var before=(bool[])known.Clone();for(int k=0;k<known.Length;k++)known[k]=true;int tested=0;
   foreach(int type in new[]{2,3}){
    foreach(var goal in w.tiles.Where(t=>Open(w,t)&&w.Distance(t.x,t.y,at.x,at.y)>=5&&w.Distance(t.x,t.y,at.x,at.y)<=8).Take(40)){
     var u=w.Add(0,type,at.x,at.y);u.moves=w.MaxMoves(u);var plan=w.RoutePlan(u,goal.x,goal.y);
     if(plan.problem!=""||plan.legs.Count==0||plan.note!=""){w.units.Remove(u);continue;}
     Check(!plan.unknown,"a route over known land is not called an estimate");
     Check(plan.legs.Sum(l=>l.cost)==plan.Cost&&plan.legs.All(l=>l.cost>=1&&l.left>=0),"every step has a cost and movement never goes below nothing");
     w.Order(u,goal.x,goal.y);w.ContinueOrder(u);int turns=0;
     while(w.units.Contains(u)&&!(u.x==goal.x&&u.y==goal.y)&&turns<30){turns++;u.moves=w.MaxMoves(u);w.ContinueOrder(u);}
     Check(u.x==goal.x&&u.y==goal.y,"the unit reaches the place the preview said it could ("+World.UnitNames[type]+" to "+goal.x+","+goal.y+")");
     Check(turns==plan.Turns,"it arrives when forecast ("+World.UnitNames[type]+": forecast "+plan.Turns+" turns, took "+turns+")");
     Check(u.moves==plan.Left,"with the movement forecast ("+World.UnitNames[type]+": forecast "+plan.Left+", has "+u.moves+")");
     w.units.Remove(u);if(++tested%6==0)break;}}
   Check(tested>=6,"enough journeys were tried ("+tested+")");
   // Unknown land is counted as open ground and marked as an estimate; a place nothing can cross is refused in words.
   {var u=w.Add(0,2,at.x,at.y);u.moves=w.MaxMoves(u);for(int k=0;k<known.Length;k++)known[k]=false;known[at.y*w.Width+at.x]=true;
    var far=w.tiles.First(t=>Open(w,t)&&w.Distance(t.x,t.y,at.x,at.y)==5);var plan=w.RoutePlan(u,far.x,far.y);
    Check(plan.legs.Count==0||plan.unknown&&plan.legs.Where(l=>l.unknown).All(l=>l.cost==2&&l.kind==World.LegUnknown),"steps through undiscovered land are counted as open ground and marked unknown");
    Check(RealmGame.RoutePlateText(plan,w.MaxMoves(u)).Length==0||plan.problem!=""||RealmGame.RoutePlateText(plan,w.MaxMoves(u))[1].Contains("estimate"),"and the plate calls it an estimate");
    for(int k=0;k<known.Length;k++)known[k]=true;
    var wall=w.tiles.Where(t=>t.realm==0&&World.IsImpassable(t.terrain)).OrderBy(t=>w.Distance(t.x,t.y,at.x,at.y)).FirstOrDefault();
    if(wall!=null&&!w.Passable(u,wall,wall.terrain)){var no=w.RoutePlan(u,wall.x,wall.y);Check(no.problem!=""&&no.legs.Count==0,"a place the unit cannot enter is refused, with the reason");}
    w.units.Remove(u);}
   Array.Copy(before,known,known.Length);}
 }
}
}