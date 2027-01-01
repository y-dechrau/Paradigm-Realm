using System;
using System.Linq;
namespace ParadigmRealm {
// Checks of the trade network (owner order, 18 Dec 2026): roads, rivers and the sea join towns to the capital.
public static class TradeNetworkChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Trade network: "+what);}
 static void Learn(World w,int o,string id){w.nations[o].tech[TechnologyCatalog.Index(id)]=true;if(o==0)w.tech=w.nations[0].tech;w.ResetLinks();}
 static void Forget(World w,int o,string id){w.nations[o].tech[TechnologyCatalog.Index(id)]=false;if(o==0)w.tech=w.nations[0].tech;w.ResetLinks();}
 public static void Run(){
  var w=World.New(253,"Links",0,1,1,0,1,1,3,natives:false,rations:true);var a=w.Found(w.units.First(u=>u.owner==0&&u.type==0));
  var land=w.tiles.First(t=>!World.IsImpassable(t.terrain)&&!PixelArt.IsWater(t.terrain)&&w.Distance(t.x,t.y,a.x,a.y)==7&&!w.cities.Any(c=>w.Distance(c.x,c.y,t.x,t.y)<6));
  var b=w.Found(w.Add(0,0,land.x,land.y));w.RebuildTerritory();w.ResetLinks();
  var walker=w.Add(0,3,a.x,a.y);var path=w.Route(walker,b.x,b.y,true);w.units.Remove(walker);var between=path.Where(t=>!(t.x==a.x&&t.y==a.y)&&!(t.x==b.x&&t.y==b.y)).ToList();
  Check(between.Count>=3,"the two towns stand apart");foreach(var t in between)t.owner=0;
  // A river through your land joins towns only with Sailing.
  var was=between.Select(t=>t.terrain).ToList();foreach(var t in between)t.terrain=7;Learn(w,0,"wheel");
  Check(w.Isolated(b)&&!w.Connected(b),"a river does not join towns without Sailing");
  w.nations[0].tech[TechnologyCatalog.Index("sailing")]=true;w.tech=w.nations[0].tech;/* no reset: learning it must be enough */Check(!w.Isolated(b)&&w.LinkTrade(b)==1&&w.Connected(b)&&w.JoinedBy(b)=="river"&&w.JoinedGold(b)>0,"with Sailing the river joins the town to the capital");
  // Over land nobody owns the river joins them as well, explored or not, and through another people's land unless they are at war.
  {foreach(var t in between){t.owner=-1;w.nations[0].known[t.y*w.Width+t.x]=true;}w.ResetLinks();Check(w.Connected(b)&&w.JoinedBy(b)=="river","a river over unclaimed land joins the towns");
   Check(w.ConnectCourse(b).Count==0,"and a worker has no road to lay for it");
   w.nations[0].known[between[1].y*w.Width+between[1].x]=false;w.ResetLinks();Check(w.Connected(b),"also along a stretch its people have never seen");w.nations[0].known[between[1].y*w.Width+between[1].x]=true;
   between[1].owner=1;w.ResetLinks();Check(w.Connected(b)&&w.JoinedBy(b)=="river","and through another people's land");w.war[1]=true;w.ResetLinks();Check(w.Isolated(b),"but not in a war with them");w.war[1]=false;
   // A town beside the river is on it as well: the tile next to the town carries it, whoever owns that.
   between[between.Count-1].owner=1;w.ResetLinks();Check(w.Connected(b),"and a town beside the river is joined by it");
   // A town one tile short of that river is joined by a road to it, not by a longer one round.
   {var gap=between[between.Count-1];gap.owner=0;gap.terrain=0;foreach(var t in between)if(t!=gap)t.owner=1;w.ResetLinks();var course=w.ConnectCourse(b);Check(w.Isolated(b)&&course!=null&&w.ConnectWork(b)==1&&course.Contains(gap),"a worker joins a town to a river in others' land");gap.terrain=7;foreach(var t in between)t.owner=0;between[1].owner=1;}
   {var road=between[1];road.terrain=0;road.road=true;w.ResetLinks();Check(w.Isolated(b),"while a road through their land still joins nothing");road.terrain=7;road.road=false;}foreach(var t in between)t.owner=0;w.ResetLinks();}
  // An enemy unit on the way cuts it.
  {w.war[1]=true;var foe=w.Add(1,2,between[1].x,between[1].y);w.ResetLinks();Check(w.Isolated(b),"an enemy unit standing on the river cuts the town off");w.units.Remove(foe);w.war[1]=false;w.ResetLinks();Check(!w.Isolated(b),"and it is joined again when the enemy is gone");}
  for(int k=0;k<between.Count;k++)between[k].terrain=was[k];w.ResetLinks();Check(w.Isolated(b),"with the river gone the town is cut off again");
  // A road joins it, and the gold follows its size.
  foreach(var t in between)t.road=true;w.ResetLinks();Check(!w.Isolated(b)&&w.JoinedBy(b)=="road","a road joins the town");
  b.pop=9;Check(w.JoinedGold(b)==Math.Min(TradeRules.JoinedGoldCap,TradeRules.JoinedGoldBase+9/TradeRules.JoinedGoldPerSize),"a joined town pays by its size");b.pop=30;Check(w.JoinedGold(b)==TradeRules.JoinedGoldCap,"up to the cap");b.pop=1;
  foreach(var t in between)t.road=false;w.ResetLinks();
  // The capital never loses trade; before The Wheel and Sailing nobody does.
  Check(!w.Isolated(a)&&w.IsolationLoss(a,10)==0&&w.IsolationLoss(b,10)==5&&w.IsolationLoss(b,7)==3&&w.IsolationLoss(b,1)==0,"a cut-off town keeps half its trade, rounded up; the capital all of it");
  Forget(w,0,"wheel");Forget(w,0,"sailing");Check(!w.Isolated(b)&&w.IsolationLoss(b,10)==0,"before The Wheel and Sailing no town is held to be cut off");
  // The sea: two coastal towns on the same sea, with Sailing; too far apart without a Harbour; a warship blockades.
  var g=World.New(311,"Sea",0,1,1,0,1,1,3,hex:true,natives:false,rations:true);var first=g.Found(g.units.First(u=>u.owner==0&&u.type==0));
  Func<Tile,bool> shore=t=>!World.IsImpassable(t.terrain)&&!PixelArt.IsWater(t.terrain)&&!World.Barren(t.terrain)&&t.gateLink==0&&t.realm==0&&g.NextToBigWater(t.x,t.y);
  var coast=g.tiles.Where(shore).ToList();Tile p=null,q=null,far=null;
  foreach(var s in coast){var near=coast.FirstOrDefault(o=>g.Distance(s.x,s.y,o.x,o.y)>=5&&g.Distance(s.x,s.y,o.x,o.y)<=TradeRules.SeaReach&&g.SameSeaForChecks(s,o));if(near==null)continue;var distant=coast.FirstOrDefault(o=>g.Distance(s.x,s.y,o.x,o.y)>TradeRules.SeaReach+3&&g.Distance(near.x,near.y,o.x,o.y)>TradeRules.SeaReach+3&&g.SameSeaForChecks(s,o));if(distant==null)continue;p=s;q=near;far=distant;break;}
  Check(p!=null,"the test world has three places on one sea");
  foreach(var c in g.cities.ToList())g.cities.Remove(c);g.units.Clear();
  var home=g.Found(g.Add(0,0,p.x,p.y));var port=g.Found(g.Add(0,0,q.x,q.y));var outpost=g.Found(g.Add(0,0,far.x,far.y));g.nations[0].capital=home.id;g.RebuildTerritory();
  foreach(var t in g.tiles)if(t.owner==0){t.road=g.cities.Any(c=>c.x==t.x&&c.y==t.y);if(t.terrain==7)t.terrain=0;}
  Learn(g,0,"wheel");Check(g.Isolated(port)&&g.Isolated(outpost),"coastal towns are not joined by sea without Sailing");
  Learn(g,0,"sailing");Check(!g.Isolated(port)&&g.JoinedBy(port)=="sea","with Sailing two coastal towns on one sea are joined");
  Check(g.Isolated(outpost),"a coastal town beyond the sea reach is not joined without a Harbour");
  outpost.buildings.Add(43);g.ResetLinks();Check(!g.Isolated(outpost)&&g.JoinedGold(outpost)>=TradeRules.JoinedGoldBase+TradeRules.HarbourGold,"a Harbour joins it at any distance and adds gold");
  {g.war[1]=true;var water=Enumerable.Range(0,6).Select(k=>g.Step(port.x,port.y,World.HexDi[k],World.HexDj[k])).First(t=>t!=null&&PixelArt.IsWater(t.terrain));var ship=g.Add(1,World.WarGalleyUnit,water.x,water.y);g.ResetLinks();Check(g.Blockaded(port)&&g.Isolated(port)&&!g.Isolated(outpost),"an enemy warship beside a coastal town blockades its sea lanes, and only its own");
   g.units.Remove(ship);g.ResetLinks();Check(!g.Isolated(port),"the blockade ends when the warship leaves");g.war[1]=false;}
  // Sailing counts for the age it is shown in; an age whose edict is chosen stays complete (old saves).
  {var n=World.New(77,"Ages",0,1,1,0,1,1,3,natives:false,rations:true);int sail=TechnologyCatalog.Index("sailing");for(int t=0;t<n.nations[0].tech.Length;t++)n.nations[0].tech[t]=false;
   n.nations[0].tech[sail]=true;Check(n.KnownInEra(0,0)==1&&n.KnownInEra(0,1)==0,"Sailing counts towards the Dawn Age, not the Classical");
   int dawn=0;for(int t=0;t<TechnologyCatalog.KeystoneCount&&dawn<World.EraThreshold-1;t++)if(TechnologyCatalog.Eras[t]==0&&t!=sail){n.nations[0].tech[t]=true;dawn++;}Check(n.EraComplete(0,0)&&n.Era(0)==1,"Sailing and three more Dawn discoveries complete the Dawn Age");
   int cl=0;for(int t=0;t<TechnologyCatalog.KeystoneCount&&cl<World.EraThreshold-1;t++)if(TechnologyCatalog.Eras[t]==1){n.nations[0].tech[t]=true;cl++;}Check(!n.EraComplete(0,1),"three Classical discoveries do not complete the Classical Age");
   n.nations[0].edicts[1]=0;Check(n.EraComplete(0,1)&&n.Era(0)==2,"a saved game that had already chosen its Classical edict keeps its age");
   Check(Enumerable.Range(0,TechnologyCatalog.KeystoneCount).Count(t=>TechnologyCatalog.Eras[t]==1)>=World.EraThreshold,"the Classical Age still holds enough great technologies to be completed");}
  // One of everything adds up on the city screen.
  foreach(var c in g.cities)for(int k=0;k<4;k++)Check(g.YieldBreakdown(c,k).Sum(x=>x.Value)==g.Yield(c)[k],"the parts of a total still add up");
 }
}
}
