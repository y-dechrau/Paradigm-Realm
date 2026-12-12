using System;
using System.Linq;
namespace ParadigmRealm {
// The owner's reports of 12 Dec 2026 (run from ContentChecks): a decided game can be played on; a Scout is never a city's guard;
// your own pact proposals are not limited to one a turn; agents go only to worlds your own people have found; farms are set into
// their land; and the guide character is gone from the lessons.
public static class TwelfthDecemberChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("12 December: "+what);}
 public static void Run(){
  // The end of a game.
  {var w=World.New(1212,"End",0,1,1,0,1,2,2,hex:true);
   Check(!w.PlayOn()&&!w.PlayedOn,"a game that has not ended cannot be 'played on'");
   w.result="Concord victory! Every surviving civilisation stands with you in friendship.";w.concordTurns=20;int at=w.turn;
   Check(World.IsWin(w.result)&&w.PlayOnReason()==""&&w.PlayOn(),"a won game can be played on");
   Check(w.result==""&&w.PlayedOn&&w.outcomeTurn==at&&World.IsWin(w.outcome)&&w.concordTurns==0,"the outcome is written down and the game is open again");
   Check(!World.IsWin("Your civilisation has fallen."),"a defeat is not a win");
   w.result="Your civilisation has fallen.";w.units.RemoveAll(u=>u.owner==0);w.cities.RemoveAll(c=>c.owner==0);
   Check(w.PlayerFallen()&&w.PlayOnReason()!=""&&!w.PlayOn(),"a fallen civilisation cannot play on");}
  // Who can guard a city.
  Check(!World.CanGuardCity(3)&&World.CanGuardCity(2)&&World.CanGuardCity(7)&&!World.CanGuardCity(0)&&!World.CanGuardCity(1),"a Warrior or Spearman guards a city; a Scout, Settler or Worker does not");
  {var w=World.New(1213,"Guard",0,1,1,0,1,2,2,hex:true);w.Found(w.units.First(u=>u.owner==0&&u.type==0));w.units.RemoveAll(u=>u.owner==0&&World.CanGuardCity(u.type));
   Check(w.GuardCount(0)==0&&w.DefenceAdvice()=="","where cities still train soldiers there is no such advice");
   w.nationalForces=true;Check(w.DefenceAdvice().Contains("Military > Forces"),"with national forces and no soldier the advice points to Military > Forces");}
  // Pact proposals.
  {var w=World.New(1214,"Pacts",0,1,1,0,1,2,2,hex:true);var p=w.Relation(0,1);p.lastA=w.turn;p.lastB=w.turn;
   var mine=new DiplomaticOffer{from=0,to=1,kind=TreatyKind.NonAggression};var theirs=new DiplomaticOffer{from=1,to=0,kind=TreatyKind.NonAggression};
   Check(w.ProposalWait(mine)=="","you may propose a second pact in the same turn");
   Check(w.ProposalWait(theirs)!="","a rival still proposes one pact a turn");}
  // Agents and other worlds.
  {var g=World.New(225,"Legends",0,1,1,0,1,2,4,hex:true);g.Found(g.units.First(u=>u.owner==0&&u.type==0));foreach(var t in g.tiles)t.seen=false;
   for(int o=0;o<g.civCount;o++)for(int i=0;i<g.tiles.Length;i++)if(!g.IsNativeNation(o))g.nations[o].known[i]=false;g.turn++;
   int people=Enumerable.Range(1,g.civCount-1).First(o=>g.IsNativeNation(o)&&CivilisationCatalog.NativeRealm(g.nations[o].civ)==1);
   var gate=g.tiles.First(t=>t.realm==0&&t.gateLink>0&&g.GateTwin(t).realm==1);var twin=g.GateTwin(gate);int pair=Math.Min(gate.y*g.Width+gate.x,twin.y*g.Width+twin.x);
   // A rival reads the seal; you have never seen the gateway.
   g.nations[1].known[gate.y*g.Width+gate.x]=true;g.gateStudies.Add(new GateStudy{owner=1,pair=pair,known=true});g.turn++;g.gold=500;g.nations[0].gold=500;
   Check(!g.WorldFoundByYou(1),"a world only a rival has found is not found by you");
   if(g.WorldKnownAtHome(1))Check(g.SpyReason(people)==World.NoWayThere&&!g.SendAgents(people)&&g.gold==500,"and no agents can be sent there, at no cost");
   else Check(g.SpyReason(people)!="","and its peoples stay out of reach");
   // You see the gateway and read it yourself.
   gate.seen=true;g.gateStudies.Add(new GateStudy{owner=0,pair=pair,known=true});g.turn++;
   Check(g.WorldFoundByYou(1)&&g.SpyReason(people)==""&&g.SendAgents(people),"once your own people have found the way, agents can go");}
  // Farms set into their land: a made-up picture of an olive lawn with a dark rim and a wheat field in the middle.
  {int W=96,H=64;var px=new uint[W*H];uint lawn=0xFF7C7A30u,rim=0xFF2A2412u,wheat=0xFFE8B020u;
   for(int y=0;y<H;y++)for(int x=0;x<W;x++){double dx=(x-47.5)/46.0,dy=(y-31.5)/30.0,d=dx*dx+dy*dy;if(d>1)continue;px[y*W+x]=d>.9?rim:Math.Abs(x-48)<16&&Math.Abs(y-32)<10?wheat:lawn;}
   byte[] isLawn;var cut=FarmGround.Blend(px,W,H,out isLawn);
   Check(FarmGround.IsFarm("farm-2-3")&&!FarmGround.IsFarm("city-1"),"farm pictures are told from the others");
   Check(FarmGround.LastLawn>800&&isLawn[32*W+20]==255&&isLawn[32*W+48]==0,"the lawn is found, the field is not lawn");
   Check(cut[32*W+2]>>24==0&&cut[32*W+48]==wheat,"the dark rim is gone and the field keeps every pixel");
   Check(cut[32*W+30]>>24==255&&cut[32*W+5]>>24<255,"the lawn is whole beside the field and dissolves toward the edge");
   var sand=FarmGround.Tint(cut,isLawn,226,205,150);
   Check(sand[32*W+48]==wheat&&(sand[32*W+30]>>16&255)>(cut[32*W+30]>>16&255)+40&&(sand[32*W+30]&255)>(cut[32*W+30]&255)+40,"on sand the lawn turns sandy and the field does not change");
   var plain=new uint[W*H];for(int i=0;i<plain.Length;i++)plain[i]=px[i]==lawn||px[i]==rim?0xFF8A5A3Cu:px[i];
   byte[] none;var same=FarmGround.Blend(plain,W,H,out none);Check(FarmGround.LastLawn==0&&same[32*W+2]==plain[32*W+2],"a picture with no lawn is left as drawn");}
 }
}
}
