using System;
using System.Linq;
namespace ParadigmRealm {
// Stage 1a of the gods (Gods.cs, Design/GODS-DESIGN-2026-12-03.md): the test position, deeds and grievances, one-way drift,
// offerings that only make amends, wrath that is local and ends, the text written from the numbers, and older saves untouched.
public static class GodsChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Gods: "+what);}
 static World Twin(World w){return UnityEngine.JsonUtility.FromJson<World>(UnityEngine.JsonUtility.ToJson(w));}
 public static void Run(){
  // The table is complete, and the text the player reads carries the same numbers as the rules.
  int P=ReligionCatalog.PantheonNames.Length;
  Check(new[]{GodRules.Wants.Length,GodRules.Hates.Length,GodRules.Mends.Length,GodRules.BoonNames.Length,GodRules.BoonTexts.Length,GodRules.WrathNames.Length,GodRules.WrathTexts.Length,GodRules.They.Length}.All(n=>n==P),"every patron has wants, hates, mends, a boon and a wrath");
  Check(GodRules.Wants[0].Contains("+"+GodRules.Grew)&&GodRules.Hates[0].Contains(GodRules.Starved.ToString())&&GodRules.Wants[1].Contains("+"+GodRules.Wonder),"the text is written from the numbers");
  Check(GodRules.Mood(-60)==0&&GodRules.Mood(-59)==1&&GodRules.Mood(-20)==1&&GodRules.Mood(-19)==2&&GodRules.Mood(19)==2&&GodRules.Mood(20)==3&&GodRules.Mood(60)==4,"the five moods have the agreed bounds");
  // The hand-played test position.
  var w=World.GodsScenario();var cap=w.cities.First(c=>c.owner==0);
  Check(w.Valid()&&w.gods&&w.nations[0].pantheon==0&&cap.pop==2,"the test position is valid, with the Harvest Mother and a capital of 2");
  Check(w.Choices(cap).Contains(World.UnitBuild(0))&&w.BuildReason(cap,World.UnitBuild(0))=="","a Settler can be built at once");
  var scout=w.units.First(u=>u.owner==0&&u.type==3);var site=w.At(scout.x,scout.y);Check(site.owner<0&&w.Distance(site.x,site.y,cap.x,cap.y)>=4,"a Scout marks an unclaimed site nearby");
  var g=w.GodOf(0);if((w.turn)%GodRules.Review==0)w.turn++;
  // Deeds and grievances.
  g.favour=0;w.GodCityGrew(cap);Check(g.favour==GodRules.Grew,"a city that grows pleases the Harvest Mother");
  g.favour=0;for(int k=0;k<5;k++)w.GodCityStarved(cap);Check(GodRules.Mood(g.favour)==1&&g.grievance.Contains(cap.name)&&w.GodLine(0).Contains("since "+cap.name),"starving makes her Displeased, and says since when ("+w.GodLine(0)+")");
  Check(w.GodNeeds(0).Contains("To mend it"),"an angry god says how to mend it");
  // Drift goes one way.
  g.favour=40;w.GodsTurn();Check(g.favour==40-GodRules.Drift,"a blessing fades without fresh deeds ("+g.favour+")");
  g.favour=19;w.GodsTurn();Check(g.favour==19,"fading stops at Watchful");
  g.favour=-40;w.GodsTurn();Check(g.favour==-40,"displeasure does not fade by itself");
  // Offerings make amends one band, never above Watchful, once per review.
  w.nations[0].faith=1000;g.lastOffering=-99;for(int k=0;k<g.faithHistory.Length;k++)g.faithHistory[k]=20;
  Check(w.OfferingPrice(0)==Math.Max(GodRules.OfferingPerEra*(w.Era(0)+1),60),"the price is three turns of average faith income, at least the era minimum ("+w.OfferingPrice(0)+")");
  Check(w.OfferingReason(0)==""&&w.OfferingLabel(0).Contains("restore Watchful"),"an offering is open to a Displeased god and shows its result");
  int before=w.nations[0].faith,price=w.OfferingPrice(0);Check(w.MakeOffering(0)&&g.favour==-19&&w.nations[0].faith==before-price&&g.grievance=="","the offering restores Watchful and clears the grievance");
  Check(w.OfferingReason(0)!="","an offering is not possible at Watchful or again so soon");
  g.favour=-80;g.lastOffering=-99;Check(w.OfferingLabel(0).Contains("ease to Displeased")&&w.MakeOffering(0)&&g.favour==-59,"from Wrathful an offering eases only to Displeased");
  // Wrath is local and ends.
  {var t=Twin(w);var tc=t.cities.First(c=>c.owner==0);var tg=t.GodOf(0);int food=t.Yield(tc)[0];tg.effect=-1;tg.effectTurns=3;tg.struck.Clear();tg.struck.Add(tc.id);
   Check(t.Yield(tc)[0]==food-1,"blight takes 1 food from a struck city");if((t.turn)%GodRules.Review==0)t.turn++;
   for(int k=0;k<3;k++){t.GodsTurn();t.turn++;if((t.turn)%GodRules.Review==0)t.turn++;}Check(tg.effect==0&&t.Yield(tc)[0]==food,"wrath ends after its turns, and the food returns");}
  // A boon is a real gift.
  {var t=Twin(w);var tc=t.cities.First(c=>c.owner==0);var tg=t.GodOf(0);int food=t.Yield(tc)[0];tg.effect=1;tg.effectTurns=5;Check(t.Yield(tc)[0]==food+1,"years of plenty add 1 food");}
  // Ten real turns of the test position stay valid, and favour stays within its bounds for every civilisation.
  {var t=Twin(w);for(int k=0;k<10;k++)t.EndTurn();Check(t.Valid()&&t.godStates.All(s=>s.favour>=-100&&s.favour<=100),"ten turns with gods stay valid");}
  // Without gods (the public build and every older save) nothing is kept and nothing changes.
  {var old=World.New(4411,natives:false);var oc=old.Found(old.units.First(u=>u.owner==0&&u.type==0));old.nations[0].pantheon=0;int food=old.Yield(oc)[0];
   old.GodCityGrew(oc);old.GodCityStarved(oc);old.GodsTurn();Check(!old.gods&&old.godStates.Count==0&&old.Yield(oc)[0]==food&&old.Valid(),"without gods nothing is kept or changed");
   var back=Twin(old);Check(!back.gods&&back.Valid(),"a save without gods loads without them");}
 }
}
}
