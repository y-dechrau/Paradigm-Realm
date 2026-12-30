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
  {var v=World.New(7743,"Faith",0,1,1,0,1,2,3,hex:true);v.modernRules=true;string line;float p=v.ReligiousProgress(0,out line);Check(p==0f&&line.StartsWith("Found a faith to compete.")&&line.Contains("Standard:")&&line.Contains("65%"),"no faith, no progress, and the line says what the game asks");
   v.nations[0].founded=0;v.nations[0].faithChoices=1;p=v.ReligiousProgress(0,out line);Check(p<.9f&&line.Contains("(65% needed)")&&line.Contains("of 40 turns"),"the victory line states the new bar");
   v.nations[0].faithHold=39;v.UpdateReligiousVictory();Check(v.result==""&&v.nations[0].faithHold==0,"a hold is lost the turn the bar is no longer met");
   // The player's choice on New Game: an older save and a plain new world have the standard bar.
   Check(v.religiousVictory==World.FaithStandard&&World.FaithStandard==0&&World.ReligiousChoices.Length==4&&World.ReligiousChoiceNames.Length==4&&World.ReligiousChoices.Distinct().Count()==4&&World.ReligiousChoiceNames[Array.IndexOf(World.ReligiousChoices,World.FaithStandard)]=="Standard","four choices, and a game that never chose has the standard bar");
   foreach(int rule in World.ReligiousChoices)Check(World.ReligiousChoiceText(rule).StartsWith(World.ReligiousChoiceNames[Array.IndexOf(World.ReligiousChoices,rule)]+":")&&World.ReligiousChoiceShort(rule)!="","every choice says what it means");
   // Early is the bar before the raise.
   Check(World.ReligiousPeopleShare(49,100,World.FaithEarly)<1f&&World.ReligiousPeopleShare(50,100,World.FaithEarly)>=1f&&World.ReligiousHoldFor(World.FaithEarly)==20&&World.ReligiousPercentFor(World.FaithEarly)==50,"Early asks half the people for 20 turns");
   {int[] need={1,1,1,2,2,3,3,4};for(int rivals=0;rivals<need.Length;rivals++)Check(World.ReligiousCapitalsNeeded(rivals,World.FaithEarly)==need[rivals],"Early asks half of "+rivals+" rival capitals, rounded up");}
   v.religiousVictory=World.FaithEarly;p=v.ReligiousProgress(0,out line);Check(line.Contains("(50% needed)")&&line.Contains("of 20 turns"),"the victory line states the early bar");
   // Late is the standard bar with an age to reach first.
   Check(World.ReligiousHoldFor(World.FaithLate)==40&&World.ReligiousPercentFor(World.FaithLate)==65&&World.ReligiousCapitalsNeeded(3,World.FaithLate)==World.ReligiousCapitalsNeeded(3),"Late keeps the standard bar");
   v.religiousVictory=World.FaithLate;Check(v.Era(0)<World.ReligiousLateEra&&v.ReligiousTooEarly(0),"at the start nobody has reached the Industrial Age");
   p=v.ReligiousProgress(0,out line);Check(p<.9f&&line.Contains("(65% needed)")&&line.Contains("Industrial Age"),"the victory line says a faith must wait for the Industrial Age");
   v.religiousVictory=World.FaithStandard;Check(!v.ReligiousTooEarly(0),"the standard bar has no age to wait for");p=v.ReligiousProgress(0,out line);Check(!line.Contains("Industrial Age"),"and its line does not mention one");
   // Off: no progress, no count and no result, whatever the faith holds.
   v.religiousVictory=World.FaithOff;p=v.ReligiousProgress(0,out line);Check(p==0f&&line.Contains("Switched off"),"switched off, the bar stays empty and says why");
   v.nations[0].faithHold=999;v.UpdateReligiousVictory();Check(v.result=="","switched off, no faith wins however long it has held");
   {float[] bars;var text=v.VictoryText(out bars);Check(text.Length==3&&text[2].Contains("Switched off")&&bars[2]==0f,"the victory screen says religion is switched off");}}
 }
}
}
