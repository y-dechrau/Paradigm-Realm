using System;
using System.Collections.Generic;
namespace ParadigmRealm {
// Soldiers and a city's mood (owner request, 7 Dec 2026; research in Design/Garrisons-2026-12-11). After Civilization II-IV,
// Alpha Centauri and Total War: a garrison keeps unhappy citizens quiet, it never makes anyone happy; the effect is capped and
// depends on how the realm is governed; a large city with no soldier near it is uneasy; a captured city needs holding.
// Every number is here. Nothing is saved: the rules read where the soldiers stand.
public static class GarrisonRules {
 public const int FearSize=6,GreatFearSize=13;// a city this large with no soldier within GuardReach loses 1 (2) content places
 public const int GuardReach=2;               // a soldier this near, inside or beside the city, reassures it
 public const int OccupationRelief=2;         // soldiers in a captured city each cancel 1 of its 3 lost places, up to this many
 // Soldiers in the city that each keep one citizen content, by government (EmpireSystems.Governments):
 // Tribal rule 2, Monarchy 3, Republic 0, Democracy 0, Collectivism 3.
 public static readonly int[] MartialUnits={2,3,0,0,3};
}
public partial class World {
 [NonSerialized] public bool garrisonRules;[NonSerialized] public int garrisonEpoch;
 [NonSerialized] Dictionary<int,int> garrisonIn;[NonSerialized] HashSet<int> garrisonNear;[NonSerialized] long garrisonKey=-1;
 public void EnableGarrisons(){garrisonRules=true;garrisonKey=-1;}
 // Where every land soldier stands, gathered once and kept until a unit moves, joins or leaves, or the turn changes.
 void GarrisonIndex(){
  long key=((long)turn<<42)^((long)units.Count<<22)^((long)cities.Count<<34)^(uint)garrisonEpoch;if(key==garrisonKey&&garrisonIn!=null)return;garrisonKey=key;
  garrisonIn=new Dictionary<int,int>();garrisonNear=new HashSet<int>();
  var count=new Dictionary<long,int>();foreach(var u in units){if(Power[u.type]<=0||IsNaval(u.type))continue;long k=((long)u.owner<<32)|(uint)(u.y*Width+u.x);int n;count.TryGetValue(k,out n);count[k]=n+1;}
  if(count.Count==0)return;
  foreach(var c in cities){
   long own=(long)c.owner<<32;int inside;if(count.TryGetValue(own|(uint)(c.y*Width+c.x),out inside)){garrisonIn[c.id]=inside;garrisonNear.Add(c.id);continue;}
   foreach(var t in TilesAround(c.x,c.y,GarrisonRules.GuardReach))if(count.ContainsKey(own|(uint)(t.y*Width+t.x))&&Distance(c.x,c.y,t.x,t.y)<=GarrisonRules.GuardReach){garrisonNear.Add(c.id);break;}}
 }
 // Land soldiers standing in the city.
 public int GarrisonSoldiers(City c){GarrisonIndex();int n;return garrisonIn.TryGetValue(c.id,out n)?n:0;}
 // A soldier in the city or within GuardReach of it.
 public bool Guarded(City c){GarrisonIndex();return garrisonNear.Contains(c.id);}
 public int FearContent(City c){if(!garrisonRules||Guarded(c))return 0;return c.pop>=GarrisonRules.GreatFearSize?-2:c.pop>=GarrisonRules.FearSize?-1:0;}
 public int OccupationRelief(City c){return garrisonRules&&c.occupation>0?Math.Min(GarrisonSoldiers(c),GarrisonRules.OccupationRelief):0;}
 public int MartialLimit(int owner){int g=nations[owner].government;return g>=0&&g<GarrisonRules.MartialUnits.Length?GarrisonRules.MartialUnits[g]:0;}
 // Citizens kept content by the garrison: one a soldier, up to the government's limit, never more than half the city.
 public int MartialContent(City c){if(!garrisonRules)return 0;int free=GarrisonSoldiers(c)-OccupationRelief(c);return Math.Max(0,Math.Min(Math.Min(free,MartialLimit(c.owner)),(c.pop+1)/2));}
 public int GarrisonContent(City c){return garrisonRules?FearContent(c)+OccupationRelief(c)+MartialContent(c):0;}
}
}
