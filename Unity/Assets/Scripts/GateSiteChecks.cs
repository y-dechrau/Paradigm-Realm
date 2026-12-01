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
   // Shallow water beside land in several directions, and open water.
   Paint(w,t,0,0);var lake=N(w,t,3);lake.terrain=6;Check(w.DesignFits(6,t,3)&&!GateDesigns.Mirrored(6,3),"a lake on the west edge takes the Shoreline Iris facing west");
   lake.terrain=0;var east=N(w,t,0);east.terrain=6;Check(w.DesignFits(6,t,0)&&GateDesigns.Mirrored(6,0),"a lake on the east edge takes it mirrored");
   east.terrain=0;var south=N(w,t,2);south.terrain=4;Check(w.DesignFits(6,t,2),"sea on the south-west edge takes it too");
   for(int k=0;k<6;k++){var q=N(w,south,k);if(q!=t&&q!=null&&q.realm==0)q.terrain=4;}Check(!w.DesignFits(6,t,2),"deep open water touching the land at one point is not a shore");
   Paint(w,t,18,18);N(w,t,2).terrain=4;Check(!w.DesignFits(6,t,2),"the cliffs of a rocky coastline are not a shallow shore");
   Check(!w.DesignFits(6,N(w,t,2),-1),"the water is never the gate tile");
   // A terrain edit that would spoil a site is refused; one that leaves it true is allowed.
   Paint(w,t,1,1);foreach(int k in new[]{1,2,3,4})N(w,t,k).terrain=0;var g=w.HomeGates().First();Check(w.PlaceGateForChecks(g,t,1,-1),"a gate can be put on a forest tile with two forest neighbours");
   Check(!w.TerrainEditAllowed(N(w,t,0),0)&&w.TerrainEditAllowed(N(w,t,1),20),"clearing one of the two forest neighbours is refused; changing open land is not");
   for(int i=0;i<w.nations[0].tech.Length;i++)w.nations[0].tech[i]=true;N(w,t,0).owner=0;var worker=w.Add(0,1,N(w,t,0).x,N(w,t,0).y);worker.moves=3;Check(w.JobReason(worker,5).Contains("gateway"),"a worker is told why it may not clear those trees ("+w.JobReason(worker,5)+")");}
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
