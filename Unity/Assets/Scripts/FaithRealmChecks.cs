using System;
using System.Linq;
namespace ParadigmRealm {
// Checks for FaithRealms.cs: faith stays in its own world until a gateway between the two worlds is open.
public static class FaithRealmChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Faith and worlds: "+what);}
 public static void Run(){
  var w=World.New(7741,"Faith",0,1,1,0,1,2,3,hex:true);
  var gate=w.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0);Check(gate!=null,"a new world has a gateway on the home world");
  var twin=w.GateTwin(gate);Check(twin!=null&&twin.realm!=0,"the gateway leads to another world");
  var home=w.tiles.First(t=>t.realm==0&&t!=gate);var far=w.tiles.First(t=>t.realm==twin.realm&&t!=twin);var other=w.tiles.FirstOrDefault(t=>t.realm!=0&&t.realm!=twin.realm);
  Check(w.FaithCanPass(home.x,home.y,gate.x,gate.y),"faith passes freely inside one world");
  Check(!w.FaithCanPass(home.x,home.y,far.x,far.y)&&!w.FaithCanPass(far.x,far.y,home.x,home.y),"faith does not cross a sealed gateway");
  w.OpenGate(gate,"Check:");w.turn++;
  Check(w.FaithCanPass(home.x,home.y,far.x,far.y)&&w.FaithCanPass(far.x,far.y,home.x,home.y),"faith crosses once the gateway is open");
  if(other!=null)Check(!w.FaithCanPass(home.x,home.y,other.x,other.y),"and still not into a world whose gateway is shut");
  // The bar for a religious victory (owner decision 12 Dec 2026): 65% of the people, two thirds of rival capitals rounded up, 40 turns.
  Check(World.ReligiousPeopleShare(64,100)<1f&&World.ReligiousPeopleShare(65,100)>=1f&&World.ReligiousPeopleShare(50,100)<.8f&&World.ReligiousPeopleShare(10,0)==0f,"a religious victory needs 65% of the people");
  {int[] need={1,1,2,2,3,4,4,5};for(int rivals=0;rivals<need.Length;rivals++)Check(World.ReligiousCapitalsNeeded(rivals)==need[rivals],"a religious victory needs two thirds of "+rivals+" rival capitals, rounded up");}
  Check(World.ReligiousHoldTurns==40,"a religious victory is held for 40 turns");
  {var v=World.New(7743,"Faith",0,1,1,0,1,2,3,hex:true);v.modernRules=true;string line;float p=v.ReligiousProgress(0,out line);Check(p==0f&&line=="Found a faith to compete.","no faith, no progress");
   v.nations[0].founded=0;p=v.ReligiousProgress(0,out line);Check(p<.9f&&line.Contains("(65% needed)")&&line.Contains("of 40 turns"),"the victory line states the new bar");
   v.nations[0].faithHold=39;v.UpdateReligiousVictory();Check(v.result==""&&v.nations[0].faithHold==0,"a hold is lost the turn the bar is no longer met");}
 }
}
}
