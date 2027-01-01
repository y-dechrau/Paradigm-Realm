using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Sieges and stacks (owner request, 9 Nov 2026).
//  - A defender in its own city counts three times its strength (3:1 in its favour). An attacker standing on a hill brings that
//    down to 2:1, unless the city itself stands on a hill, when it stays 3:1.
//  - A stack attacks at the combined strength of its soldiers (ranged units fire on their own) and the damage it takes is shared
//    across them. Your stacks are the units you joined (G); rivals' soldiers on one tile attack together.
//  - A town is stormed from every side (1 Jan 2027, when a tile of open ground came to hold three soldiers and not six): when a
//    stack attacks a town, the same people's other stacks beside that town join in, up to six soldiers in all, and share the damage.
//    A soldier of yours that is in no stack, or that you have told to fortify or sleep, is left out.
//  - The advantage of attacking alone: Skirmish. A lone attacker keeps half its remaining movement, so it can pull back or press on,
//    and the rest of its stack can still act; a stack attack spends every member's move. (A flat +1 was tried first, but it upset
//    the designed matchups such as Spearman against Horseman.)
public partial class World {
 public const int CityDefenceRatio=3,HillAttackRatio=2,MaxAttackGroup=6;
 public static bool IsHill(Tile t){return t!=null&&t.terrain==2;}
 // How many times the defender's strength counts: 3 in its city (2 if the attacker is on a hill, 3 again if the city is on one).
 public int CityRatio(Unit attacker,Unit defender){
  if(attacker==null||defender==null)return 1;var city=cities.Find(c=>c.x==defender.x&&c.y==defender.y&&c.owner==defender.owner);if(city==null)return 1;
  if(IsHill(At(city.x,city.y)))return CityDefenceRatio;return IsHill(At(attacker.x,attacker.y))?HillAttackRatio:CityDefenceRatio;
 }
 // The soldiers that attack together with this one; for a town at tx, ty also those on the other tiles beside it.
 public List<Unit> AttackGroup(Unit u,int tx=-1,int ty=-1){
  var group=new List<Unit>{u};if(u==null||Power[u.type]==0||IsRanged(u.type))return group;
  IEnumerable<Unit> mates=u.owner==0?(u.stack!=0?StackOf(u):Enumerable.Empty<Unit>()):units.Where(a=>a.owner==u.owner);
  foreach(var m in mates){if(group.Count>=MaxAttackGroup)break;if(m==u||m.x!=u.x||m.y!=u.y||m.hp<=0||m.moves<=0||m.refitting||Power[m.type]==0||IsRanged(m.type)||IsNaval(m.type)!=IsNaval(u.type))continue;group.Add(m);}
  if(tx<0||IsNaval(u.type)||u.owner==0&&u.stack==0||group.Count>=MaxAttackGroup)return group;
  City town=null;foreach(var c in cities)if(c.x==tx&&c.y==ty&&c.owner!=u.owner)town=c;if(town==null||At(u.x,u.y)==null||AtSea(u))return group;
  foreach(var m in units.Where(a=>a.owner==u.owner&&(a.x!=u.x||a.y!=u.y)&&Distance(a.x,a.y,tx,ty)==1).OrderByDescending(a=>a.hp).ThenBy(a=>a.id)){if(group.Count>=MaxAttackGroup)break;
   if(m.hp<=0||m.moves<=0||m.unfed||m.refitting||Power[m.type]==0||IsRanged(m.type)||IsNaval(m.type)||AtSea(m))continue;if(u.owner==0?m.stack==0||m.fortified:m.hp<4)continue;
   var at=At(tx,ty);if(!Passable(m,at,at.terrain)||m.moves<StepCost(m,m.x,m.y,at))continue;group.Add(m);}
  return group;
 }
 public int GroupAttack(List<Unit> group,Unit defender){int a=0;foreach(var m in group)a+=Strength(m,defender,false);return a;}
 // Skirmish: a lone attacker keeps half the movement it had left.
 public static int SkirmishMoves(int movesBefore){return movesBefore/2;}
 // Damage shared as evenly as it goes, the strongest taking any remainder first.
 public void ShareDamage(List<Unit> group,int taken){
  if(group.Count==0||taken<=0)return;int each=taken/group.Count,rest=taken%group.Count;
  foreach(var m in group.OrderByDescending(m=>m.hp).ThenBy(m=>m.id)){m.hp-=each+(rest>0?1:0);if(rest>0)rest--;}
 }
 public string SiegeNote(Unit attacker,int x,int y){
  var group=AttackGroup(attacker,x,y);int beside=group.Count(m=>m.x!=attacker.x||m.y!=attacker.y);string s=beside>0?" "+group.Count+" soldiers on "+group.Select(m=>m.y*Width+m.x).Distinct().Count()+" sides of the town attack together and share the damage.":group.Count>1?" Your stack of "+group.Count+" attacks together and shares the damage.":" Alone: Skirmish, it keeps half its movement after the attack to pull back or press on.";
  var d=BestDefender(attacker,x,y);int r=CityRatio(attacker,d);if(r>1)s+=" The city's defenders count "+r+" times over"+(r==HillAttackRatio?" (you attack from a hill)":IsHill(At(x,y))?" (the city stands on a hill)":"")+".";
  return s;
 }
}
}
namespace ParadigmRealm {
public partial class World {
 // Every step a unit takes, for the map to animate (owner request, 9 Nov 2026): unit id, from x, y, to x, y. Not saved; the
 // interface empties it each frame, and it never holds more than a few thousand steps.
 [NonSerialized] public List<int[]> moveLog;
 // Every blow struck, for the screen to animate (owner request, 14 Nov 2026): attacker id and the tile it struck. Not saved.
 [NonSerialized] public List<int[]> strikeLog;
 void LogStrike(Unit u,int x,int y){if(strikeLog==null)strikeLog=new List<int[]>();if(strikeLog.Count<400)strikeLog.Add(new[]{u.id,x,y});}
 void LogStep(Unit u,int x,int y){if(moveLog==null)moveLog=new List<int[]>();if(moveLog.Count<4000)moveLog.Add(new[]{u.id,u.x,u.y,x,y});}
}
}
