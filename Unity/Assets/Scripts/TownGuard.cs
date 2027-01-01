using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Who protects a town (owner, 1 Jan 2027: the screen that asks which town raises soldiers "should show how many units are protecting
// each settlement that way the player knows what city to assign a warrior to"): the fighting land units that stand in it, by name,
// then how many of its people's stand near enough to reassure it (GarrisonRules.GuardReach), and how many are on their way.
public partial class RealmGame {
 readonly Dictionary<int,string> guardLines=new Dictionary<int,string>();int guardAt=-1;
 // Read again a few times a second, not at every pass of the page.
 string TownGuardLine(City c){int now=Time.frameCount/15;if(now!=guardAt){guardAt=now;guardLines.Clear();}string line;if(!guardLines.TryGetValue(c.id,out line))guardLines[c.id]=line=world.TownGuardText(c);return line;}
}
public partial class World {
 static bool Guards(Unit u){return Power[u.type]>0&&!IsNaval(u.type);}
 public int TownGuards(City c){return units.Count(u=>u.owner==c.owner&&Guards(u)&&u.x==c.x&&u.y==c.y);}
 public string TownGuardText(City c){
  var own=units.Where(u=>u.owner==c.owner&&Guards(u)).ToList();var inside=own.Where(u=>u.x==c.x&&u.y==c.y).ToList();
  int beside=own.Count(u=>!(u.x==c.x&&u.y==c.y)&&Distance(u.x,u.y,c.x,c.y)<=GarrisonRules.GuardReach),coming=own.Count(u=>u.hasOrder&&u.destinationX==c.x&&u.destinationY==c.y&&Distance(u.x,u.y,c.x,c.y)>GarrisonRules.GuardReach);
  string line=inside.Count==0?beside>0?"No unit inside":"No unit protects it":"Protected by "+inside.Count+(inside.Count==1?" unit: ":" units: ")+string.Join(", ",inside.GroupBy(u=>UnitNameFor(u.owner,u.type)).OrderByDescending(g=>g.Count()).ThenBy(g=>g.Key).Select(g=>g.Key+(g.Count()>1?" x"+g.Count():"")).ToArray());
  if(beside>0)line+=" · "+beside+" close by";if(coming>0)line+=" · "+coming+" on the way";return line;}
}
}
