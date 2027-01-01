using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Rivals overseas (RivalSeas.cs). Run with -ruleChecks [-only "overseas"].
public static class RivalSeasChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Rivals overseas: "+what);}
 // Three islands in an empty sea: the rival's, a free one some way off, and the player's far from both.
 static World Islands(out City town,out Tile far,int reach=3){
  var w=World.New(4242,"Test",0,1,1,0,1,2,2,hex:true,natives:false,worlds:0,rations:true);w.Found(w.units.First(u=>u.owner==0&&u.type==0));var mine=w.cities.First(c=>c.owner==0);
  w.units.RemoveAll(u=>u.owner==1&&u.type!=0);var s=w.units.FirstOrDefault(u=>u.owner==1&&u.type==0);if(s!=null)w.Found(s);var rc=w.cities.First(c=>c.owner==1);w.units.RemoveAll(u=>u.owner!=0||w.Distance(u.x,u.y,mine.x,mine.y)>1);
  Tile spot=null;foreach(var t in w.tiles)if(t.realm==0&&t.y>12&&t.y<w.tiles.Where(a=>a.realm==0).Max(a=>a.y)-12&&Math.Abs(w.Distance(t.x,t.y,rc.x,rc.y)-15)<=1&&w.Distance(t.x,t.y,mine.x,mine.y)>=12){spot=t;break;}
  Check(spot!=null,"room for three islands");
  foreach(var t in w.tiles){if(t.realm!=0)continue;int a=w.Distance(t.x,t.y,rc.x,rc.y),b=w.Distance(t.x,t.y,spot.x,spot.y),c=w.Distance(t.x,t.y,mine.x,mine.y);
   t.terrain=a<=2||b<=reach||c<=2?0:4;t.resource=0;t.village=false;t.ruin=false;t.oldSite=0;t.oldWay=0;t.road=a<=1||c==0;}
  w.LearnForChecks(1,"sailing");w.LearnForChecks(1,"engineering");w.LearnForChecks(1,"fire");w.RebuildTerritory();for(int i=0;i<w.tiles.Length;i++)w.nations[1].known[i]=w.Distance(w.tiles[i].x,w.tiles[i].y,rc.x,rc.y)<=4;
  w.nations[1].gold=400;w.difficultyLevel=0;w.wildlife=false;w.barbarians=false;rc.buildings.Add(World.PortBuilding);w.UpdatePortLinks();Check(rc.portLinked,"the port works");town=rc;far=spot;return w;}
 static void Show(World w,Tile about,int reach){for(int i=0;i<w.tiles.Length;i++)if(w.Distance(w.tiles[i].x,w.tiles[i].y,about.x,about.y)<=reach)w.nations[1].known[i]=true;}
 static Tile Water(World w,int x,int y){return w.tiles.First(t=>t.realm==0&&t.terrain==4&&w.Distance(t.x,t.y,x,y)==3);}
 static World Copy(World w){w.OnBeforeSerialize();return SaveCompaction.FromSave(JsonUtility.ToJson(w));}
 static int Seen(World w){return w.nations[1].known.Count(k=>k);}
 static string Story(World w){return string.Join("; ",w.seaDiary)+" | "+string.Join(", ",w.units.Where(u=>u.owner==1).Select(u=>World.UnitNames[u.type]+" "+u.x+","+u.y))+" | "+w.SeaTownProblem(1);}
 public static void Run(){
  bool old=RivalSeaRules.Old;RivalSeaRules.Old=false;try{Body();}finally{RivalSeaRules.Old=old;}}
 static void Body(){
  City rc;Tile far;World w;Check(RivalSeaRules.SeaTowns.Length==DifficultyTable.Names.Length,"a number of towns overseas for every level");
  // 1. A rival's Boat sails along its shore, and a Galley finds the other island.
  w=Islands(out rc,out far);for(int i=0;i<w.tiles.Length;i++)w.nations[1].known[i]=w.Distance(w.tiles[i].x,w.tiles[i].y,rc.x,rc.y)<=2||w.Distance(w.tiles[i].x,w.tiles[i].y,rc.x,rc.y)==3&&w.tiles[i].x>=rc.x;
  var water=Water(w,rc.x,rc.y);var boat=w.Add(1,World.BoatUnit,water.x,water.y);int before=Seen(w),bx=boat.x,by=boat.y;bool sailed=false;for(int t=0;t<5;t++){w.EndTurn();sailed|=boat.x!=bx||boat.y!=by;}Check(sailed&&Seen(w)>before,"a rival's Boat goes looking along the shore ("+before+" to "+Seen(w)+" tiles)");
  w=Islands(out rc,out far);Check(w.FarSite(1)==null&&w.SeaTownProblem(1)!="","nobody plans for a coast nobody has seen");
  Check(w.SeaScoutWantedForChecks(1)&&w.AINavalBuild(rc)==World.UnitBuild(World.GalleyUnit),"a port town builds a Galley to look across the sea");
  w.units.RemoveAll(u=>u.owner==1);water=Water(w,rc.x,rc.y);var ship=w.Add(1,World.GalleyUnit,water.x,water.y);int found=-1;for(int t=0;t<70&&found<0;t++){w.EndTurn();if(w.nations[1].known[far.y*w.Width+far.x])found=t;}Check(found>=0&&w.At(ship.x,ship.y).terrain==4,"it finds the island in the end");
  // 2. A Settler inland walks to the quay, sails and founds.
  w=Islands(out rc,out far);w.seaDiary=new List<string>();Show(w,far,13);var goal=w.FarSite(1);Check(goal!=null&&w.Distance(goal.x,goal.y,far.x,far.y)<=3,"the known coast is the place to go");
  water=Water(w,rc.x,rc.y);ship=w.Add(1,World.GalleyUnit,water.x,water.y);var settler=w.Add(1,0,rc.x,rc.y);int towns=w.cities.Count(c=>c.owner==1);
  World half=null;for(int t=0;t<40&&w.cities.Count(c=>c.owner==1)==towns;t++){w.EndTurn();if(half==null&&w.units.Any(u=>u.owner==1&&u.type==0&&w.At(u.x,u.y).terrain==4))half=Copy(w);}
  Check(w.cities.Any(c=>c.owner==1&&w.Distance(c.x,c.y,far.x,far.y)<=3)&&w.SeaTownsHeld(1)==1,"its Settler founds a town on the other island ("+Story(w)+")");Check(w.Valid(),"fit to be saved");
  // 3. Saved and loaded in mid-voyage: nothing of the plan is kept, and it still arrives.
  Check(half!=null&&half.Valid(),"a copy from the voyage");half.seaDiary=new List<string>();for(int t=0;t<40&&half.SeaTownsHeld(1)==0;t++)half.EndTurn();Check(half.SeaTownsHeld(1)==1,"a loaded game's Settler arrives too ("+Story(half)+")");
  // 4. What lies in the fog stays unknown; once a ship has seen it, nobody sails there.
  w=Islands(out rc,out far);w.seaDiary=new List<string>();Show(w,far,13);w.Add(0,0,far.x,far.y);{var theirs=w.units.Last(u=>u.owner==0&&u.type==0);theirs.moves=4;w.Found(theirs);}Check(w.cities.Any(c=>c.owner==0&&c.x==far.x&&c.y==far.y),"the player has settled there");
  Check(w.FarSite(1)!=null,"a rival who has not seen the town does not know of it");
  water=w.tiles.First(t=>t.realm==0&&t.terrain==4&&w.Distance(t.x,t.y,far.x,far.y)==4);ship=w.Add(1,World.GalleyUnit,water.x,water.y);w.Add(1,0,water.x,water.y);for(int t=0;t<25;t++)w.EndTurn();
  Check(w.FarSite(1)==null&&w.SeaTownsHeld(1)==0,"once it is seen nobody goes there ("+Story(w)+")");var back=w.units.FirstOrDefault(u=>u.owner==1&&u.type==0);Check(back==null||w.At(back.x,back.y).terrain!=4,"and the Settler comes home, not left at sea ("+Story(w)+")");
  // A people whose towns have fallen: a Settler at sea finds a shore, and ships alone do not keep it in the game.
  w=Islands(out rc,out far);w.seaDiary=new List<string>();Show(w,far,13);water=w.tiles.First(t=>t.realm==0&&t.terrain==4&&w.Distance(t.x,t.y,far.x,far.y)==6);w.Add(1,World.GalleyUnit,water.x,water.y);w.Add(1,0,water.x,water.y);w.cities.Remove(rc);w.RebuildTerritory();
  for(int t=0;t<15&&!w.cities.Any(c=>c.owner==1);t++)w.EndTurn();Check(w.cities.Any(c=>c.owner==1),"a Settler at sea whose home has fallen founds on the nearest shore ("+Story(w)+")");
  w=Islands(out rc,out far);w.Add(1,World.GalleyUnit,water.x,water.y);w.cities.Remove(rc);w.RebuildTerritory();w.EndTurn();w.EndTurn();Check(!w.Survives(1),"a lone ship does not keep a fallen people alive");
  // 5. Who and when.
  w=Islands(out rc,out far);Show(w,far,13);Check(!w.SeaRival(0)&&w.SeaRival(1),"rivals only");w.nations[1].gold=5;Check(w.SeaTownProblem(1)!="","not without means");RivalSeaRules.Old=true;Check(w.FarSite(1)==null,"and the old way can still be measured");RivalSeaRules.Old=false;
 }
}
}
