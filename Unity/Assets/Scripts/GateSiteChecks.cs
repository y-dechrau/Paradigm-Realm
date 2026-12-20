using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The twelve gateway designs fitted to the land (owner request, 1 Dec 2026; GateSites.cs, GateArt.cs).
public static class GateSiteChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Gateway designs: "+what);}
 static World Hex(int seed){return World.New(seed,"Gatewright",civs:2,natives:false,hex:true);}
 // A home tile whose six neighbours are all home land, away from the map's edge, with nothing on it.
 static Tile Inland(World w,int skip=0){return w.tiles.Where(t=>t.realm==0&&t.gateLink==0&&t.x>4&&t.x<w.Width-5&&t.y>4&&t.y<w.MainHeight-5&&!w.cities.Any(c=>c.x==t.x&&c.y==t.y)&&!w.units.Any(u=>u.x==t.x&&u.y==t.y)&&Enumerable.Range(0,6).All(k=>{var n=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);return n!=null&&n.realm==0&&n.gateLink==0;})).Skip(skip).First();}
 static Tile N(World w,Tile t,int k){return w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);}
 static void Paint(World w,Tile t,int centre,int around){t.terrain=centre;t.woods=0;for(int k=0;k<6;k++){var n=N(w,t,k);n.terrain=around;n.woods=0;}}
 static string Sites(World w){return string.Join(";",w.tiles.Where(t=>t.gateLink>0).Select(t=>{var s=w.SiteOf(t);return (t.y*w.Width+t.x)+":"+(s==null?"none":s.design+"/"+s.facing);}));}
 public static void Run(){
  // ---- The rule, case by case, on real tiles ----
  {var w=Hex(5101);var t=Inland(w);
   Paint(w,t,0,0);Check(w.GateOptions(t).Count==0,"plain grassland takes no design");
   Paint(w,t,2,0);Check(w.DesignFits(2,t)&&w.DesignFits(9,t),"a grassy hill takes the Sunken Steps and the Unsealed Barrow");
   N(w,t,0).terrain=3;Check(!w.DesignFits(2,t)&&!w.DesignFits(9,t),"a hill beside desert is not a grassy hill");
   Paint(w,t,1,1);Check(w.DesignFits(1,t)&&w.DesignFits(7,t)&&!w.DesignFits(5,t),"temperate forest takes the Broken Arch and the Old Shaft, not the Jungle Blades");
   Paint(w,t,11,11);Check(w.DesignFits(5,t)&&!w.DesignFits(1,t)&&!w.DesignFits(7,t),"jungle takes the Jungle Blades, not the woodland designs");
   Paint(w,t,3,3);Check(w.DesignFits(8,t)&&!w.DesignFits(4,t)&&!w.DesignFits(11,t),"sandy desert takes the Buried Frames, not the stony designs");
   Paint(w,t,10,10);Check(w.DesignFits(4,t)&&w.DesignFits(11,t)&&!w.DesignFits(8,t),"stony waste takes the Broken Ring and the Deep Lift, not the Buried Frames");
   // A rock face against a river, against a lake, and inland rock.
   Paint(w,t,2,2);N(w,t,0).terrain=7;Check(w.DesignFits(10,t,0)&&!w.DesignFits(10,t,3),"a hill with a river on its east edge takes the Drowned Passage facing east only");
   N(w,t,0).terrain=6;Check(!w.DesignFits(10,t,0),"a lake is not a river");
   Paint(w,t,10,10);N(w,t,4).terrain=5;Check(w.DesignFits(3,t,4)&&!w.DesignFits(12,t,4)&&!w.DesignFits(10,t,4)&&!w.DesignFits(10,t,0),"inland rock under one mountain takes the Mountain Shutter, not the sheer seal or the river passage");
   N(w,t,5).terrain=5;Check(w.DesignFits(12,t,4)&&w.DesignFits(12,t,5)&&w.DesignFits(3,t,5),"rock under two mountains takes the Weightless Seal too");
   Check(!w.DesignFits(3,N(w,t,4),-1)&&!World.GateLand(5),"the mountain itself is never a gate tile");
   // The Shoreline Iris stands in the water (owner request, 2 Dec 2026): out at sea, or a spit with land on one side only.
   Paint(w,t,4,4);Check(w.DesignFits(6,t)&&w.GateOptions(t).Count==1&&w.GateOptions(t)[0].design==6,"water with water all round takes the Shoreline Iris out at sea, and nothing else");
   Check(!w.DesignFits(6,t,3),"the Iris faces no edge");
   N(w,t,3).terrain=0;Check(w.DesignFits(6,t),"water with land on one side only takes it as a spit from the shore");
   N(w,t,0).terrain=0;Check(!w.DesignFits(6,t),"water with land on two sides does not");
   N(w,t,0).terrain=4;N(w,t,3).terrain=5;Check(!w.DesignFits(6,t),"water whose one neighbour is a mountain is not beside a shore");
   Paint(w,t,6,6);Check(w.DesignFits(6,t),"a lake takes it too");
   Paint(w,t,0,0);N(w,t,3).terrain=6;Check(!w.DesignFits(6,t)&&w.GateOptions(t).Count==0,"a land tile on the shore no longer takes it");
   // A terrain edit that would spoil a site is refused; one that leaves it true is allowed.
   Paint(w,t,1,1);foreach(int k in new[]{1,2,3,4})N(w,t,k).terrain=0;var g=w.HomeGates().First();Check(w.PlaceGateForChecks(g,t,1,-1),"a gate can be put on a forest tile with two forest neighbours");
   Check(!w.TerrainEditAllowed(N(w,t,0),0)&&w.TerrainEditAllowed(N(w,t,1),20),"clearing one of the two forest neighbours is refused; changing open land is not");
   for(int i=0;i<w.nations[0].tech.Length;i++)w.nations[0].tech[i]=true;N(w,t,0).owner=0;var worker=w.Add(0,1,N(w,t,0).x,N(w,t,0).y);worker.moves=3;Check(w.JobReason(worker,5).Contains("gateway"),"a worker is told why it may not clear those trees ("+w.JobReason(worker,5)+")");}
  // ---- The Iris placed: land a unit can stand on, drawn as the water; kept by a save; an Iris from before is sited again ----
  {var w=Hex(5102);var t=Inland(w,10);Paint(w,t,4,4);var shore=N(w,t,3);shore.terrain=0;var g=w.HomeGates().First();
   Check(w.PlaceGateForChecks(g,t,6,-1)&&w.SiteValid(t),"a gate can be put on the water as a spit from the shore");
   Check(World.GateLand(t.terrain)&&w.SeaOf(t)==4&&w.ShownTerrain(t,t.terrain)==4,"its tile is land underneath and is drawn as the sea it was");
   Check(w.GateOptions(t).Count==1&&!w.TerrainEditAllowed(t,1),"the made tile takes only the Iris and cannot be changed");
   for(int i=0;i<w.nations[0].tech.Length;i++)w.nations[0].tech[i]=true;
   var walker=w.Add(0,2,shore.x,shore.y);walker.moves=w.MaxMoves(walker);w.Move(walker,t.x,t.y);
   Check(walker.x==t.x&&walker.y==t.y||w.RealmOf(walker.x,walker.y)!=0,"a warrior on the shore steps onto it");
   t.owner=0;var worker=w.Add(0,1,t.x,t.y);worker.moves=3;Check(w.JobReason(worker,2).Contains("water"),"nothing can be built on it ("+w.JobReason(worker,2)+")");
   var a=SaveCompaction.FromSave(JsonUtility.ToJson(w));a.UpgradeSave();var at=a.tiles[t.y*a.Width+t.x];
   Check(a.Valid()&&a.SeaOf(at)==4&&a.SiteValid(at)&&Sites(a)==Sites(w),"a save keeps it in the water");
   // A version-47 save whose Iris stood on a shore tile leaning over the water.
   var b=Hex(2207);var end=b.tiles.First(q=>q.gateLink>0&&q.realm==0);var s=b.SiteOf(end);s.design=6;s.facing=3;s.sea=0;b.version=47;
   var old=SaveCompaction.FromSave(JsonUtility.ToJson(b));old.UpgradeSave();
   Check(old.version==World.SaveVersion&&old.Valid()&&old.gateSites.All(q=>q.design!=6||q.sea>0)&&old.tiles.Where(q=>q.gateLink>0).All(q=>old.SiteValid(q)||old.unresolvedGates.Contains(q.y*old.Width+q.x)),"an Iris from before 2 Dec is sited again");}
  // ---- One gateway, one picture (20 Dec 2026) ----
  {var p=Hex(2207);var ends=p.tiles.Where(q=>q.gateLink>0).ToList();var before=Sites(p);
   Check(ends.Count>0&&ends.All(q=>{var tw=p.GateTwin(q);return tw!=null&&p.ShownDesign(q)>0&&p.ShownDesign(q)==p.ShownDesign(tw)&&p.LandmarkName(q)==p.LandmarkName(tw);}),"both ends of every gateway show and name one design");
   Check(ends.Where(q=>q.realm==0&&p.SiteValid(q)).All(q=>{var tw=p.GateTwin(q);var far=p.SiteOf(tw);return far!=null&&far.design==6&&far.sea>0||p.ShownDesign(q)==p.SiteOf(q).design;}),"the home end decides (an Iris in the water aside)");
   Check(Sites(p)==before,"showing a pair changes no recorded site");}
  // ---- Seeded maps: every committed gate fits its design; the same seed gives the same sites ----
  foreach(int seed in new[]{811,2207,4413}){
   var w=Hex(seed);var ends=w.tiles.Where(t=>t.gateLink>0).ToList();
   Check(ends.Count>0&&ends.All(t=>w.SiteValid(t)&&World.GateLand(t.terrain)&&w.GateTwin(w.GateTwin(t))==t),"seed "+seed+": every gate end stands on land with a design that fits it ("+Sites(w)+")");
   Check(ends.Count(t=>t.realm==0)+w.gateShortfall==World.RealmCount,"seed "+seed+": each world has a home gate or a recorded shortfall");
   Check(Sites(Hex(seed))==Sites(w),"seed "+seed+": the same seed gives the same places, designs and facings");}
  // ---- Saving and loading: sites are kept, never chosen again ----
  {var w=Hex(811);string before=Sites(w);var json=JsonUtility.ToJson(w);var a=SaveCompaction.FromSave(json);a.UpgradeSave();var b=SaveCompaction.FromSave(JsonUtility.ToJson(a));b.UpgradeSave();
   Check(a.Valid()&&Sites(a)==before&&Sites(b)==before&&b.gateSites.Count==w.gateSites.Count,"a save keeps every site, and loading twice changes nothing");}
  // ---- An older save (version 46, no sites): resolved in place, or moved with everything that names it ----
  {var w=Hex(2207);var home=w.HomeGates().First();var twin=w.GateTwin(home);
   // A gate end on ground no design fits, already open, studied and found.
   var bare=Inland(w,40);Paint(w,bare,0,0);Check(w.PlaceGateForChecks(home,bare,1,-1)==false,"the rule refuses a design that does not fit");
   home.gateLink=0;bare.gateLink=twin.y*w.Width+twin.x+1;twin.gateLink=bare.y*w.Width+bare.x+1;w.ForgetSiteForChecks(home);w.ResetSiteIndex();
   w.OpenGate(bare);var study=new GateStudy{owner=0,pair=Math.Min(bare.y*w.Width+bare.x,twin.y*w.Width+twin.x),known=true};w.gateStudies.Add(study);w.gatesFound.Add(bare.y*w.Width+bare.x);
   foreach(var t in w.tiles)if(t.gateLink>0)w.ForgetSiteForChecks(t);w.version=46;var json=JsonUtility.ToJson(w);
   var old=SaveCompaction.FromSave(json);old.UpgradeSave();var again=SaveCompaction.FromSave(json);again.UpgradeSave();
   var moved=old.GateTwin(old.tiles[twin.y*old.Width+twin.x]);
   Check(old.version==World.SaveVersion&&old.Valid()&&Sites(old)==Sites(again),"an older save is given sites, the same each time it is loaded");
   Check(moved!=null&&moved!=old.tiles[bare.y*old.Width+bare.x]&&old.SiteValid(moved)&&old.Distance(moved.x,moved.y,bare.x,bare.y)<=6,"a gate on ground no design fits moves to the nearest fitting free tile");
   int pair=Math.Min(moved.y*old.Width+moved.x,twin.y*old.Width+twin.x);
   Check(old.GateSteady(moved)&&old.gateStudies.Any(s=>s.owner==0&&s.pair==pair&&s.known)&&old.gatesFound.Contains(moved.y*old.Width+moved.x)&&!old.gatesFound.Contains(bare.y*old.Width+bare.x),"its opening, study and discovery go with it");
   Check(old.tiles.Where(t=>t.gateLink>0).All(t=>old.SiteValid(t))&&old.unresolvedGates.Count==0,"no end is left without a fitting design");
   // Travel through the moved, open gate.
   var side=old.tiles.First(t=>t.realm==0&&old.Distance(t.x,t.y,moved.x,moved.y)==1&&World.GateLand(t.terrain)&&!old.units.Any(u=>u.x==t.x&&u.y==t.y));
   var walker=old.Add(0,2,side.x,side.y);walker.moves=old.MaxMoves(walker);old.Move(walker,moved.x,moved.y);
   Check(old.RealmOf(walker.x,walker.y)==twin.realm,"a warrior walks through the open gate to the world beyond");}
 }
}
}
