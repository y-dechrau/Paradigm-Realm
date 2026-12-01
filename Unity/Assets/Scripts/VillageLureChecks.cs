using System;
using System.Linq;
namespace ParadigmRealm {
// Explorers detour to tribal villages (owner request, 1 Dec 2026; World.VillageLure in EmpireSystems.cs).
public static class VillageLureChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Village detour: "+what);}
 static bool Open(World w,Tile t){return t!=null&&t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!World.Barren(t.terrain)&&!t.village&&!t.ruin&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y)&&!w.units.Any(u=>u.x==t.x&&u.y==t.y);}
 public static void Run(){
  var w=World.New(4417,"Wanderers",civs:2,natives:false);
  foreach(var t in w.tiles)t.village=false;
  // A Scout on open land with a known, unvisited village four tiles away that it can walk to.
  Unit scout=null;Tile village=null;
  foreach(var s in w.tiles.Where(t=>Open(w,t))){
   var cand=w.tiles.FirstOrDefault(t=>Open(w,t)&&w.Distance(s.x,s.y,t.x,t.y)==4);if(cand==null)continue;
   var u=w.Add(0,3,s.x,s.y);if(w.Route(u,cand.x,cand.y).Count is int n&&n>0&&n<=8){scout=u;village=cand;break;}w.units.Remove(u);}
  Check(scout!=null,"a test place was found");
  village.village=true;village.villageOwner=-1;
  var known=w.nations[0].known;foreach(var t in w.tiles)known[t.y*w.Width+t.x]=w.Distance(scout.x,scout.y,t.x,t.y)<=6;
  for(int turn=0;turn<6&&village.villageOwner<0;turn++){scout.moves=w.MaxMoves(scout);if(turn==0)w.AutoExplore(scout);else if(scout.exploring)w.AutoExploreStepForChecks(scout);}
  Check(village.villageOwner==0,"the exploring Scout visited the village ("+scout.x+","+scout.y+" against "+village.x+","+village.y+")");
  Check(scout.exploring&&w.units.Contains(scout),"and is still exploring afterwards");
  // A village another civilisation already holds is not a lure (winning it over is a choice, not an errand).
  {var t=w.tiles.First(x=>Open(w,x)&&w.Distance(scout.x,scout.y,x.x,x.y)==3);t.village=true;t.villageOwner=1;known[t.y*w.Width+t.x]=true;
   Check(w.VillageLureForChecks(scout)==null,"a village held by another civilisation is not a detour");}
 }
}
}
