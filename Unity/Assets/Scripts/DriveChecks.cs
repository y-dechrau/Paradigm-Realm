using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Rule checks for the owner's order of 29 Dec 2026: the player's goals (RealmGoals.cs), the leaders' memories and demands
// (LeaderMind.cs), and wars that march (RivalCampaign.cs).
public static class DriveChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception(what);}
 static World Game(int seed){return World.New(seed,"",0,1,1,0,1,2,4,civChoice:0,hex:true,natives:false,rations:true);}
 static World Again(World w){var again=SaveCompaction.FromSave(JsonUtility.ToJson(w));again.UpgradeSave();return again;}
 public static void Goals(){
  Check(GoalBook.All.Select(g=>g.Id).Distinct().Count()==GoalBook.All.Count,"every goal has its own number");
  for(int c=0;c<=3;c++)for(int ch=c==0?1:2;ch<=(c==0?1:GoalBook.Last);ch++){var l=GoalBook.All.Where(g=>g.Calling==c&&g.Chapter==ch).ToList();Check(l.Count==3,"three goals in "+GoalBook.ChapterName(c,ch)+" ("+l.Count+")");string end=GoalBook.End(c,ch);Check(end.Length>120,"its page is written");foreach(var word in new[]{"gateway","pact","God"})Check((end+string.Join(" ",l.Select(g=>g.Text+g.How).ToArray())).IndexOf(word,StringComparison.OrdinalIgnoreCase)<0,"it does not speak of a "+word);}
  var w=Game(971);Check(!w.goalsOn&&!w.CheckGoals()&&w.GoalsNow().Count==0,"a game that did not ask for goals has none");int gold=w.gold;
  w.StartGoals(false);Check(w.GoalsNow().Count==3&&w.NextGoal().Id==1&&w.NextGoal().Where(w)!=null,"a new game begins with a first town to found, and can show where");
  Check(!w.CheckGoals()&&w.gold==gold,"nothing is paid for nothing");w.Found(w.units.First(u=>u.owner==0&&u.type==0));
  Check(w.CheckGoals()&&w.GoalDone(1)&&w.gold==gold+w.GoalPay(1),"founding it pays once");Check(!w.CheckGoals()&&w.gold==gold+w.GoalPay(1),"and only once");Check(w.NextGoal().Id==2,"the ruin is next");
  var a=Again(w);Check(a.Valid()&&a.GoalDone(1)&&a.goalsOn&&a.NextGoal().Id==2,"goals are kept in a save");
  w.goalSearched=1;w.cities.First(c=>c.owner==0).pop=3;w.CheckGoals();Check(w.goalPage==1&&w.goalChapter==2&&w.GoalsWaiting&&w.NextGoal()==null,"the third goal closes the chapter and asks what the people are for");
  Check(!w.ChooseCalling(4)&&w.goalPage==1,"there are three callings");w.CloseGoalPage();Check(w.goalPage==1,"the question stays until it is answered");
  foreach(int calling in new[]{1,2,3}){var g=Again(w);Check(g.ChooseCalling(calling)&&!g.ChooseCalling(calling)&&g.goalPage==0&&g.GoalsNow().Count==3&&g.GoalsNow().All(x=>x.Calling==calling),"to "+GoalBook.Callings[calling].ToLower()+" has goals of its own");
   for(int ch=2;ch<=GoalBook.Last;ch++){foreach(var x in g.GoalsNow()){Check(x.Need(g)>=1&&x.Have(g)>=0,x.Text+" can be counted");if(x.Where!=null)x.Where(g);if(!g.GoalDone(x.Id))g.goalsDone.Add(x.Id);}g.CheckGoals();Check(g.goalPage==ch,"chapter "+ch+" closes");g.CloseGoalPage();}
   Check(g.GoalsFinished&&g.NextGoal()==null&&g.Valid()&&!g.CheckGoals()&&g.result=="","after the last chapter the game goes on");}
  var old=Game(972);old.Found(old.units.First(u=>u.owner==0&&u.type==0));old.turn=80;int had=old.gold;old.StartGoals(true);Check(old.GoalsWaiting&&old.goalPage==1&&old.gold==had,"an older game goes straight to the question, without pay");
  // A search by the player's unit counts, a rival's does not.
  var s=Game(973);s.StartGoals(false);var site=s.tiles.First(t=>t.ruin&&t.oldSite>0&&t.oldSite!=OldWorld.Sunken);s.ExploreRuinForCheck(s.Add(1,3,site.x,site.y));Check(s.goalSearched==0,"a rival's search is not yours");var other=s.tiles.First(t=>t.ruin&&!t.oldDepths&&t.oldSite>0&&t.oldSite!=OldWorld.Sunken);s.ExploreRuinForCheck(s.Add(0,3,other.x,other.y));Check(s.goalSearched==1,"yours is counted");
 }
 // What ChatGPT's review of 29 Dec found, and the lasting gift of a calling.
 public static void Reviewed(){
  var w=Game(975);var town=w.Found(w.units.First(u=>u.owner==0&&u.type==0));w.StartGoals(false);w.goalSearched=1;town.pop=3;w.CheckGoals();
  foreach(int k in new[]{1,2}){var g=Again(w);var c=g.cities.First(a=>a.owner==0);int stat=k==1?1:2,plain=g.Yield(c)[stat];g.ChooseCalling(k);Check(g.CallingLevel==1&&g.Yield(c)[stat]==plain+2,"the capital makes 2 more from the day "+GoalBook.Callings[k]+" is chosen");g.goalChapter=6;Check(g.Yield(c)[stat]==plain+6,"and 6 when the work is done");Check(g.YieldBreakdown(c,stat).Sum(p=>p.Value)==g.Yield(c)[stat],"the parts add up");}
  {var g=Again(w);for(int o=1;o<4;o++)g.met[o]=true;int was=g.Opinion(1,0),between=g.Opinion(1,2);g.ChooseCalling(3);Check(g.Opinion(1,0)==Math.Min(100,was+4)&&g.Opinion(1,2)==between,"Unite makes others think better of you, and only of you");}
  {var g=Again(w);g.ChooseCalling(2);var left=g.tiles.Where(t=>t.realm==0&&t.ruin&&!t.oldDepths&&t.oldSite>0).ToList();foreach(var t in left.Skip(1)){t.ruin=false;t.oldSite=0;}foreach(var t in g.tiles)if(t.oldDepths){t.oldDepths=false;t.ruin=false;t.oldSite=0;}Check(GoalBook.Of(35).Need(g)==2&&GoalBook.Of(36).Need(g)==1,"a goal asks for no more ruins than there are ("+GoalBook.Of(35).Need(g)+", "+GoalBook.Of(36).Need(g)+")");}
  {var g=Again(w);for(int o=1;o<4;o++)g.met[o]=true;var c=g.cities.First(a=>a.owner==1);c.owner=0;g.CityCaptured(c,1,0);Check(g.GoalTook(1)!=g.AtWar(0,1),"a taken town counts");c.owner=1;Check(!g.GoalTook(1),"until it is lost again");}
  {var g=Again(w);for(int o=1;o<4;o++)g.met[o]=true;var d=g.MakeDemand(1);g.DemandCalls();var kept=Again(g);var call=kept.NextRivalCall();Check(d!=null&&call!=null&&call.demand==d.id,"a loaded game puts an open demand to you at once");}
  {var g=Again(w);g.Remember(1,0,MemoryKinds.Helped,"");var m=g.MemoriesOf(1,0).First();m.repaid=true;g.Remember(1,0,MemoryKinds.Helped,"");Check(!m.repaid&&m.times==2,"helping again is a new debt");}
 }
 public static void Leaders(){
  var w=Game(974);for(int o=1;o<4;o++)w.met[o]=true;w.turn=60;
  w.Remember(1,0,MemoryKinds.TookTown,"Ashford");w.Remember(1,0,MemoryKinds.Gift,"");Check(w.MemoriesOf(1,0).Count()==2,"a leader remembers what you did");
  string words=string.Join(" ",w.MemoriesOf(1,0).Select(m=>w.MemoryWords(m,false)).ToArray());Check(words.Contains("Ashford"),"and says it by name: "+words);
  for(int o=1;o<4;o++){string why;Check(w.LeaderAim(o)!=""&&w.LeaderFlaw(o)!=""&&w.LeaderMood(o,out why)!=""&&why!="","every leader wants something, fails at something and is in some mood");}
  Check(w.GrudgeWeight(1,0)>w.GrudgeWeight(2,0),"a taken town weighs more than nothing");
  var again=Again(w);Check(again.Valid()&&again.MemoriesOf(1,0).Count()==2,"memories are kept in a save");
  // A demand: paid, the leader stands down; refused, it is remembered.
  foreach(bool pay in new[]{true,false}){var g=Again(w);g.gold=500;g.nations[0].gold=500;g.nations[1].gold=0;var d=g.MakeDemand(1);Check(d!=null&&g.OpenDemand(1)==d&&g.Valid(),"a leader makes a demand");Check(g.DemandText(d)!=""&&!g.DemandText(d).Contains("{"),"in words: "+g.DemandText(d));
   var kept=Again(g);Check(kept.Valid()&&kept.OpenDemand(1)!=null,"which a save keeps");int before=g.gold;Check(g.AnswerDemand(d.id,pay),"it can be answered");Check(pay?g.gold==before-d.gold:g.gold==before,pay?"paying costs what was asked":"refusing costs nothing now");Check(g.OpenDemand(1)==null,"and is then closed");
   Check(g.MemoriesOf(1,0).Any(m=>m.kind==(pay?MemoryKinds.PaidDemand:MemoryKinds.RefusedDemand)),"the leader remembers the answer");Check(!g.AnswerDemand(d.id,pay),"it is answered once");}
 }
}
}
