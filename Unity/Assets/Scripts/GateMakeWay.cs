using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Make way (owner request, 18 Dec 2026): "if the players or the ai civ has a unit occupying a gate tile, there should be a diplomatic
// mechanism to enforce the unit to move to allow the civ initialising the diplomacy to occupy the tile themselves".
// It is one more request (DiplomacyRequests.cs, kind MakeWay), so you and the rivals use the same rule and the same reckoning:
//  - asked of a civilisation whose unit stands on a gateway that is not open, by one that can see it and may walk there;
//  - agreed: every unit of theirs on the tile steps aside at once to the nearest free ground, and they keep off the tile for the term.
//    A rival keeps its word (a unit that strays back is moved off again); your own unit going back breaks yours;
//  - refused, or broken: the usual loss of opinion and the threat named in the request, and, for as long as their unit still stands
//    there (at most MakeWayCauseTurns), a just cause for war three turns later: "Would not make way at the <place>".
// The words shown never call the place a gateway: it is named as the map names it (LandmarkName).
public partial class World {
 public const int MakeWayCauseTurns=20,MakeWayReach=6;
 internal bool StandsOn(int owner,Tile g){if(g==null)return false;foreach(var u in units)if(u.owner==owner&&u.x==g.x&&u.y==g.y&&!IsNaval(u.type))return true;return false;}
 string MakeWayProblem(DiplomaticRequest r){
  var g=GateTileOf(r);if(g==null||g.gateLink<=0)return "Choose a place.";
  if(GateOpen(g))return "It stands open: nobody can stand on it.";
  if(!VisibleTo(r.from,g.x,g.y))return "You cannot see who stands there.";
  if(!StandsOn(r.to,g))return "None of their units stands there.";
  if(!CanEnter(r.from,g))return "You have no right of way to it.";
  return "";}
 void MakeWayScore(DiplomaticRequest r,List<KeyValuePair<string,int>> lines,ref int sum){
  var g=GateTileOf(r);Part(lines,ref sum,"Giving up their place there",-10);if(g==null)return;
  if(g.owner==r.from)Part(lines,ref sum,"It stands on your land",40);else if(g.owner==r.to)Part(lines,ref sum,"It stands on their land",-40);
  var s=StudyOf(r.to,g);if(s!=null&&(s.approach>0||!s.known&&s.turns>0))Part(lines,ref sum,"Their own people are at work there",-25);}
 // The nearest free ground beside the place for a unit that steps aside, or null.
 Tile AsideTile(Unit u){
  var here=At(u.x,u.y);Tile best=null;int least=int.MaxValue;
  for(int dy=-MakeWayReach;dy<=MakeWayReach;dy++)for(int dx=-MakeWayReach;dx<=MakeWayReach;dx++){
   var t=StepIn(u.x,u.y,dx,dy,MakeWayReach);if(t==null||t==here||t.realm!=here.realm||t.gateLink>0||IsWater(t.terrain)||IsImpassable(t.terrain)||!CanEnter(u.owner,t))continue;
   int d=Distance(u.x,u.y,t.x,t.y);if(d>least||d==least&&best!=null&&t.y*Width+t.x>=best.y*Width+best.x)continue;
   if(units.Any(a=>a.owner!=u.owner&&a.x==t.x&&a.y==t.y)||cities.Any(c=>c.owner!=u.owner&&c.x==t.x&&c.y==t.y)||WildHolds(t)||!Capacity(u,t.x,t.y))continue;
   least=d;best=t;}
  return best;}
 // Every unit of owner on the place steps aside. Returns how many could not (nowhere to go within reach).
 internal int StepAside(int owner,Tile g){
  int stuck=0,moved=0;foreach(var u in units.Where(u=>u.owner==owner&&u.x==g.x&&u.y==g.y&&!IsNaval(u.type)).ToList()){var to=AsideTile(u);if(to==null){stuck++;continue;}CancelOrder(u);u.fortified=false;u.stack=0;u.x=to.x;u.y=to.y;moved++;}
  if(moved>0){networks=null;if(owner==0)Reveal();}return stuck;}
 // Each turn while the promise holds, and once when it is given.
 void CheckMakeWay(DiplomaticRequest r){
  var g=GateTileOf(r);if(g==null||g.gateLink<=0){Cancel(r,"the place is gone");return;}
  if(GateOpen(g)){Fulfil(r);return;}
  // A rival keeps its word by itself; you have the same two turns of grace before a unit of yours standing there breaks yours.
  if(StandsOn(r.to,g)){if(r.to!=0)StepAside(r.to,g);if(StandsOn(r.to,g)&&turn-r.accepted>=RequestKinds.Grace){Fail(r,(r.to==0?"your unit stands on the ":"their unit stands on the ")+LandmarkName(g));return;}}
  if(turn>=r.deadline)Fulfil(r);}
 // A refusal or a broken promise is a cause for war while their unit still stands on the place (and, for you, while you can see it
 // there), from the same three turns after as a rivalry or a claim, for at most MakeWayCauseTurns.
 string MakeWayCause(int a,int b){
  if(requests==null)return "";foreach(var r in requests)if(r.kind==RequestKinds.MakeWay&&r.from==a&&r.to==b&&(r.status==RequestStatus.Refused||r.status==RequestStatus.Failed)&&turn-r.created<=MakeWayCauseTurns&&turn-r.created>=Pacts.CauseDelay){var g=GateTileOf(r);if(g!=null&&!GateOpen(g)&&(a!=0||Visible(g.x,g.y))&&StandsOn(b,g))return "Would not make way at the "+LandmarkName(g);}
  return "";}
 // A rival whose own unit waits beside a place another civilisation's unit stands on asks it to make way.
 void MakeWayAI(int a){
  List<Unit> mine=null;HashSet<long> asked=null;
  foreach(var u in units){if(u.owner==a||IsNaval(u.type))continue;int b=u.owner;if(b<0||b>=civCount)continue;var g=At(u.x,u.y);if(g==null||g.gateLink<=0||GateOpen(g))continue;
   if(!HasContact(a,b)||AtWar(a,b)||Gone(b)||!GateKnownTo(a,g))continue;
   if(asked==null)asked=new HashSet<long>();if(!asked.Add((long)b<<32|(uint)(g.y*Width+g.x)))continue;
   // Only when one of its own people who can read or open a seal waits beside it: a Scout, a Medic or a Priest.
   if(mine==null)mine=units.Where(x=>x.owner==a&&Investigator(x.type)).ToList();if(!mine.Any(x=>At(x.x,x.y).realm==g.realm&&Distance(x.x,x.y,g.x,g.y)<=2))continue;
   var ask=new DiplomaticRequest{from=a,to=b,kind=RequestKinds.MakeWay,gate=g.y*Width+g.x,duration=10,gold=Math.Min(30,Treasury(a)/5),consequence=Strength(a,a)>=Strength(a,b)?RequestConsequence.Remember:RequestConsequence.None};
   if(RequestProblem(ask)=="")Ask(ask);}}
}
}
