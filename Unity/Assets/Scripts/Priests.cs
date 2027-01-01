using System.Linq;
namespace ParadigmRealm {
// Priests since 30 Dec 2026 (owner order: one simple religion): faith spreads by itself, so a Priest no longer preaches or is bought.
// A city that follows a faith and has a Temple trains one.
// - It heals your units on and next to its tile by 2 more each turn (the Holy Imperium's Cathedral Bishop from two tiles away).
// - In one of your own cities it keeps 1 citizen content (once per city).
// - On a gateway it can perform the rite that unseals it (Realms.cs).
public partial class World {
 public const int PriestUnit=15;
 public string PriestReason(City c){if(c.religion<0)return "Requires a city that follows a faith";if(!HasBuilding(c,36))return "Requires a Temple";return "";}
 public int PriestContent(City c){return units.Any(p=>p.type==PriestUnit&&p.owner==c.owner&&p.x==c.x&&p.y==c.y)?1:0;}
 void PriestHealing(int owner){foreach(var p in units.Where(a=>a.owner==owner&&a.type==PriestUnit).ToList()){int reach=KingdomHealReach(p);foreach(var u in units.Where(a=>a.owner==owner&&a.type!=PriestUnit&&Distance(a.x,a.y,p.x,p.y)<=reach&&HushHarm(a,At(a.x,a.y))==0/* nobody heals on ground that harms */))u.hp=System.Math.Min(10,u.hp+2);}}
 // A rival's priest goes home and stays there, where it keeps the city content.
 void PriestAI(Unit u){
  var home=cities.Where(c=>c.owner==u.owner).OrderBy(c=>Distance(c.x,c.y,u.x,u.y)).ThenBy(c=>c.id).FirstOrDefault();
  if(home!=null&&!(home.x==u.x&&home.y==u.y))Order(u,home.x,home.y);else u.sentry=true;}
}
}
