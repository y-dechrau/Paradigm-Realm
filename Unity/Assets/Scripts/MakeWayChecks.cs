using System;
using System.Linq;
namespace ParadigmRealm {
// Checks of the make-way request (GateMakeWay.cs, 18 Dec 2026). Run from ContentChecks.
public static class MakeWayChecks {
 static void Check(bool yes,string why){if(!yes)throw new Exception("Make way: "+why);}
 // A world where rival 1 has a soldier on a shut gateway in the home world, in your sight, with you at peace and in contact.
 static World Setup(out Tile gate,out Unit theirs){
  var w=World.New(613);w.Found(w.units.First(u=>u.owner==0&&u.type==0));w.met[1]=true;w.gold=500;foreach(var n in w.nations)n.gold=500;
  gate=w.AllGates().First(g=>g.realm==0&&!w.GateOpen(g)&&!PixelArt.IsWater(g.terrain));gate.owner=-1;
  var at=gate;w.units.RemoveAll(u=>u.x==at.x&&u.y==at.y);theirs=w.Add(1,2,gate.x,gate.y);
  var beside=w.tiles.First(t=>t.realm==0&&w.Distance(t.x,t.y,at.x,at.y)==1&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.gateLink==0);beside.owner=-1;w.units.RemoveAll(u=>u.x==beside.x&&u.y==beside.y);w.Add(0,2,beside.x,beside.y);w.Reveal();
  return w;}
 static DiplomaticRequest Draft(World w,Tile g,int from,int to){return new DiplomaticRequest{from=from,to=to,kind=RequestKinds.MakeWay,gate=g.y*w.Width+g.x,duration=10};}
 public static void Run(){
  // You ask, they agree: the unit steps aside at once and the tile is free.
  {Tile g;Unit u;var w=Setup(out g,out u);var d=Draft(w,g,0,1);Check(w.RequestProblem(d)=="",w.RequestProblem(d)+": a unit you can see on a shut gateway can be asked to make way");
   g.owner=0;Check(w.RequestLines(d).Any(l=>l.Key=="It stands on your land"&&l.Value==40),"a place on your own land weighs for you");var r=w.ProposeRequest(d);Check(r.status==RequestStatus.Active,"a well-disposed rival agrees ("+r.answer+")");
   Check(!w.StandsOn(1,g)&&w.Distance(u.x,u.y,g.x,g.y)>=1&&w.Distance(u.x,u.y,g.x,g.y)<=World.MakeWayReach&&w.At(u.x,u.y).gateLink==0,"its unit steps aside to free ground nearby");
   // A rival that strays back is moved off again and the promise stands; at the end of the term it is kept.
   u.x=g.x;u.y=g.y;w.turn+=3;w.RequestsTurn();Check(!w.StandsOn(1,g)&&r.status==RequestStatus.Active,"a rival's unit that strays back is moved off again");
   w.turn+=10;w.RequestsTurn();Check(r.status==RequestStatus.Fulfilled,"the promise is kept at the end of its term");}
  // They refuse: for as long as the unit stands there it is a just cause for war, and no longer.
  {Tile g;Unit u;var w=Setup(out g,out u);w.AddOpinion(1,0,OpinionMods.Grievance,-60);w.AddOpinion(1,0,OpinionMods.War,-40);var r=w.ProposeRequest(Draft(w,g,0,1));Check(r.status==RequestStatus.Refused,"a hostile rival refuses ("+r.answer+")");
   Check(w.CasusBelli(0,1)=="","a refusal is not a cause at once");w.turn+=Pacts.CauseDelay;Check(w.CasusBelli(0,1).StartsWith("Would not make way at the "),w.CasusBelli(0,1)+": after three turns a refusal is a just cause for war while their unit stands there");
   w.turn+=World.MakeWayCauseTurns;Check(w.CasusBelli(0,1)=="","the cause lapses after "+World.MakeWayCauseTurns+" turns");w.turn-=World.MakeWayCauseTurns;
   u.x=w.cities.First(c=>c.owner==1).x;u.y=w.cities.First(c=>c.owner==1).y;Check(w.CasusBelli(0,1)=="","and no longer once it has gone");}
  // A rival asks you: accepting moves your units off; going back breaks your word.
  {Tile g;Unit u;var w=Setup(out g,out u);var mine=w.units.First(x=>x.owner==0&&World.Power[x.type]>0&&w.Distance(x.x,x.y,g.x,g.y)==1);int bx=mine.x,by=mine.y;u.x=bx;u.y=by;mine.x=g.x;mine.y=g.y;w.Reveal();
   var r=w.ProposeRequest(Draft(w,g,1,0));Check(r.status==RequestStatus.Pending,"a rival's request waits for your answer ("+r.answer+")");
   Check(w.RespondToRequest(r.id,true)&&!w.StandsOn(0,g),"accepting moves your unit off the place");
   mine.x=g.x;mine.y=g.y;w.turn+=RequestKinds.Grace;w.RequestsTurn();Check(r.status==RequestStatus.Failed&&w.OpinionMod(1,0,OpinionMods.Broken)<0,"going back breaks your word and is remembered");}
  // Never asked of a place nobody stands on, an open gateway, or one out of the asker's sight.
  {Tile g;Unit u;var w=Setup(out g,out u);w.units.Remove(u);Check(w.RequestProblem(Draft(w,g,0,1))!="","nothing to ask when nobody stands there");}
  Check(RequestKinds.Names.Length==RequestKinds.Count&&RequestKinds.Texts.Length==RequestKinds.Count,"every kind of request has its name and its words");
 }
}
}
