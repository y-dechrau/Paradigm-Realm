using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// When one of your cities finishes a unit or building a small message says so and offers what to make next (owner request,
// 6 Nov 2026). It waits on the map without stopping play, and any left unanswered go when you end the next turn.
public sealed class BuildNotice {public int city;public string text;public bool building;}
// Another leader wants your attention (owner request, 6 Nov 2026): a proposal waiting for your answer, a denunciation or a
// declaration of war. offer is the proposal's id, or 0 when there is nothing to answer.
public sealed class RivalCall {public int from,offer,demand;/* demand: LeaderMind.cs */public string text;}
public partial class World {
 [NonSerialized] public List<BuildNotice> buildNotices=new List<BuildNotice>();
 void AddBuildNotice(City c,int b,bool building,string verb){if(c.owner!=0)return;if(buildNotices==null)buildNotices=new List<BuildNotice>();buildNotices.Add(new BuildNotice{city=c.id,building=building,text=c.name+" "+verb+" "+BuildNameFor(0,b)+"."});}
 [NonSerialized] public List<RivalCall> rivalCalls=new List<RivalCall>();
 void AddRivalCall(int from,int offer,string text){if(from<=0||from>=civCount)return;if(rivalCalls==null)rivalCalls=new List<RivalCall>();rivalCalls.Add(new RivalCall{from=from,offer=offer,text=text});}
 // A call about a proposal lapses when the proposal has been answered or has run out.
 [NonSerialized] bool demandsAsked;/* after loading, an open demand is put to you at once */
 public RivalCall NextRivalCall(){if(!demandsAsked){demandsAsked=true;DemandCalls();}if(rivalCalls==null)return null;rivalCalls.RemoveAll(c=>c.demand>0&&!demands.Any(d=>d.id==c.demand&&d.status==DemandStatus.Open));rivalCalls.RemoveAll(c=>c.offer>0&&!offers.Any(o=>o.id==c.offer&&o.status==0));return rivalCalls.Count>0?rivalCalls[0]:null;}
 public static string CallText(DiplomaticOffer o){return o.kind==TreatyKind.Peace?"offers peace.":o.kind==TreatyKind.Trade?"proposes a trade.":o.kind==TreatyKind.Access?"asks for open borders.":o.kind==TreatyKind.NonAggression?"offers a non-aggression pact.":o.kind==TreatyKind.Defensive?"proposes a defensive pact.":o.kind==TreatyKind.Research?"proposes a research agreement.":o.kind==TreatyKind.Commercial?"proposes a commercial pact.":o.kind==TreatyKind.GateAccess?"proposes gate access.":"wants to talk.";}
 // What this city might make next on that line, and why; -1 if nothing is called for.
 public int SuggestNext(City c,bool building,out string why){
  why="";if(c==null)return -1;
  // Another unit is only suggested when the city has nothing else lined up on either line (owner request, 6 Nov 2026).
  if(!building&&(c.build>=0||c.queue.Count>0||c.buildingProject>=0||c.buildingQueue.Count>0))return -1;
  if(building){
   int b=PreferredBuilding(c);if(b<0)return -1;var v=Yield(c);
   why=(b==36||b==33||b==42)&&Happiness(c)<1?"Its citizens are close to unrest.":(b==37||b==41)&&c.pop>=GrowthLimit(c)-1?"It is near its growth limit.":b==7?"It stores food, so the city grows faster.":(b==31||b==34||b==39)&&Budget(0)[2]<2?"Your treasury is tight.":b==9?(Pressure(c)>0?"Foreign soldiers are close.":"Walls make it harder to take."):b==43&&v[0]<=0?"The city is short of food.":b==PortBuilding?"It opens the sea to you.":b==30||b==40?"It raises production here.":b==8||b==38?"It raises science here.":"It is the next useful building here.";
   return b;
  }
  // A Scout is never offered as a defender (owner report, 12 Dec 2026: "Next: Scout? Your cities need defending."): it explores and
  // cannot hold a wall, and with national forces it was the only unit with any strength a city could make.
  var options=Choices(c);int mine=cities.Count(a=>a.owner==0),soldiers=GuardCount(0);
  if(AtWarWithAnyone(0)||soldiers<mine){var best=options.Where(b=>BuildUnit(b)>=2&&CanGuardCity(BuildUnit(b))&&!IsRanged(BuildUnit(b))&&MilitaryValue(BuildUnit(b))>0).OrderByDescending(b=>MilitaryValue(BuildUnit(b))).DefaultIfEmpty(-1).First();if(best>=0){why=AtWarWithAnyone(0)?"You are at war.":"Your cities need defending.";return best;}}
  if(units.Count(u=>u.owner==0&&u.type==1)<mine&&options.Contains(UnitBuild(1))){why="You have fewer Workers than cities.";return UnitBuild(1);}
  if(mine<5&&!units.Any(u=>u.owner==0&&u.type==0)&&options.Contains(UnitBuild(0))&&c.pop>=3){why="There may be room for another city.";return UnitBuild(0);}
  return -1;
 }
 // A unit that can stand guard in a city: a land soldier, never a Scout.
 public static bool CanGuardCity(int type){return type>=0&&type<Power.Length&&Power[type]>0&&!IsNaval(type)&&type!=3;}
 public int GuardCount(int owner){return units.Count(u=>u.owner==owner&&CanGuardCity(u.type));}
 // Where soldiers come from the nation and not from a city, the advice to defend points at Military > Forces; "" when none is due.
 public string DefenceAdvice(){
  if(!nationalForces||result!="")return "";int mine=cities.Count(a=>a.owner==0);if(mine==0)return "";
  if(AtWarWithAnyone(0))return "You are at war. Soldiers are raised on Military > Forces.";
  if(GuardCount(0)<mine)return "You have fewer soldiers than cities. Soldiers are raised on Military > Forces.";
  return "";}
}
}
