using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Distant peoples after the last gateway opens (owner, 17 Dec 2026; Documentation/Turn-Speed-2026-12-17). While any gateway is sealed the
// peoples of other worlds plan one turn in three; all of them used to go to full pace at once when the last one opened, which doubled
// End Turn. Now a people with nothing to do with the home world keeps a slower pace: it plans four turns in thirteen, its idle
// troops look round one of those times in four, and its whole view is refreshed when it plans. Its economy, research and works in hand run
// every turn. This is pace only: who may fight, meet, trade or win is still decided by gatesLocked and is not touched here.
public partial class World {
 // Quiet: gateways all open, at peace with everyone, nobody of the home world's in its world, none of its own outside it, and no promise
 // to keep that needs its soldiers. Worked out from the state of the game alone, never from what the player is looking at.
 public static bool QuietOn=true;// off only in the measuring tool, to compare whole games (WorldsProbe -probeNoQuiet 1)
 public bool Quiet(int owner){
  if(!QuietOn||gatesLocked||turn<40||!IsNativeNation(owner)||AtWarWithAnyone(owner))return false;int realm=CivilisationCatalog.NativeRealm(nations[owner].civ);
  if(requests!=null)foreach(var r in requests)if(r.to==owner&&r.status==RequestStatus.Active)return false;
  foreach(var u in units){if(u.owner!=owner&&IsNativeNation(u.owner))continue;var t=At(u.x,u.y);if(t!=null&&(u.owner==owner)!=(t.realm==realm))return false;}
  foreach(var c in cities){if(c.owner!=owner&&IsNativeNation(c.owner))continue;var t=At(c.x,c.y);if(t!=null&&(c.owner==owner)!=(t.realm==realm))return false;}
  if(colonies!=null)foreach(var c in colonies){var t=At(c.x,c.y);if(t!=null&&t.realm==realm)return false;}
  return true;
 }
 // Three turns apart, then four: thirteen shares no factor with the turn counts units and caravans go by ((turn+id)%3, 4 and 5), so every
 // one of them gets its turn. With a plain one in three, two workers in three would never be asked.
 public bool QuietPlans(int owner){int m=(turn+owner)%13;return m<12&&m%3==0;}
 // Set for the people now planning, so each of its units need not ask again.
 [NonSerialized] bool planningQuiet;
}
}
