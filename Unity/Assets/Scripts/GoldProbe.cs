using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (owner question, 20 Dec 2026: "why does the gold per turn fluctuate between -1 and +87 in one turn?"):
// "-goldProbe <save> <folder>" loads a saved game in the real build and writes <folder>/gold.txt: every line of the player's
// budget as it stands, what it would be with the forces programme empty and with each rate of the military priority, which
// towns are in disorder or cut off, and then, over four End Turns, the lowest and highest figure the top bar could have shown
// while the turn ran and the figure after it. Autosaves go to <folder>, never beside the player's saves.
public partial class RealmGame {
 string GoldLine(){
  var b=world.BudgetDetail(0);var n=world.nations[0];
  return "net "+b.Net+" = income "+b.Income+" (cities "+b.cityGold+", joined and palace "+b.cityBonus+", ports "+b.ports+", routes "+b.routes+", treaties "+b.treaties+", tribute "+b.tribute+") - expense "+b.Expense+" (city upkeep "+b.cityUpkeep+", buildings "+b.buildingUpkeep+", army "+b.army+", civilians "+b.civilians+", luxury "+b.luxury+", treaty costs "+b.treatyCost+", roads "+b.roads+", expansion "+b.expansion+", over service "+b.forceShortfall+"); gold "+n.gold+", rates science "+n.scienceRate+" military "+n.militaryRate+" tax "+n.tax+", programme working "+world.ArmsWorking(0)+" ("+world.ForceOrders(0).Count+" orders), disorder in "+world.cities.Count(c=>c.owner==0&&world.Disorder(c))+" of "+world.cities.Count(c=>c.owner==0)+" towns, cut off "+world.cities.Count(c=>c.owner==0&&world.CutOff(c));
 }
 void GoldTowns(StringBuilder log){var cap=world.CapitalCity(0);log.AppendLine("  capital "+(cap==null?"none":cap.name));foreach(var c in world.cities.Where(c=>c.owner==0).OrderBy(c=>c.id)){var y=world.Yield(c);log.AppendLine("  "+c.name+" size "+c.pop+": gold "+y[3]+", science "+y[2]+", shields "+y[1]+", trade "+world.Trade(c)+", link "+world.LinkTrade(c)+", workers "+world.Workers(c)+" merchants "+c.merchants+" focus "+c.focus+(world.Disorder(c)?", IN DISORDER":"")+(world.CutOff(c)?", cut off":"")+", content "+world.ContentCitizens(c)+" unhappy "+world.UnhappyCitizens(c)+", build "+c.build);}}
 IEnumerator GoldProbe(string save,string folder){
  var log=new StringBuilder();yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;autoSaveFolder=folder;
  if(world==null){File.WriteAllText(Path.Combine(folder,"gold.txt"),"could not load: "+status);Application.Quit();yield break;}
  mainMenu=false;nameSetup=false;log.AppendLine("turn "+world.turn+": "+GoldLine());
  GoldTowns(log);
  {var n=world.nations[0];var kept=n.forceOrders;n.forceOrders=new System.Collections.Generic.List<ForceOrder>();log.AppendLine("with the forces programme empty: net "+world.BudgetDetail(0).Net);n.forceOrders=kept;}
  yield return Frames(20);
  for(int t=0;t<8;t++){
   int low=int.MaxValue,high=int.MinValue,shownLow=int.MaxValue,shownHigh=int.MinValue;EndTurn();
   while(turnRunning){int v=world.Budget(0)[2];low=Math.Min(low,v);high=Math.Max(high,v);RefreshHudNumbers();shownLow=Math.Min(shownLow,hudBudget);shownHigh=Math.Max(shownHigh,hudBudget);yield return null;}
   for(int f=0;f<30;f++){RefreshHudNumbers();shownLow=Math.Min(shownLow,hudBudget);shownHigh=Math.Max(shownHigh,hudBudget);yield return null;}
   log.AppendLine("while the turn ran the budget read "+low+" to "+high+", the top bar "+shownLow+" to "+shownHigh);log.AppendLine("turn "+world.turn+": "+GoldLine());GoldTowns(log);
  }
  File.WriteAllText(Path.Combine(folder,"gold.txt"),log.ToString());Application.Quit();
 }
}
}
