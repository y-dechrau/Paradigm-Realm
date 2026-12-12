using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Checks for RealmHistory.cs: one true line a turn, never two, kept by the save, empty (not invented) for an older save.
public static class RealmHistoryChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Realm history: "+what);}
 public static void Run(){
  var w=World.New(8123,"History",0,1,1,0,1,2,2,hex:true,natives:false,rations:true);var cap=w.Found(w.units.First(u=>u.owner==0&&u.type==0));Check(cap!=null,"the test capital is founded");
  Check(w.realmHistory!=null&&w.realmHistory.Count==0,"a new game starts with an empty record");
  for(int i=0;i<6;i++)w.EndTurn();
  Check(w.realmHistory.Count==6,"one line is recorded for each turn ended ("+w.realmHistory.Count+")");
  for(int i=1;i<w.realmHistory.Count;i++)Check(w.realmHistory[i].turn==w.realmHistory[i-1].turn+1,"the lines are for consecutive turns");
  var last=w.realmHistory[w.realmHistory.Count-1];var now=w.HistoryNow();var s=w.StatsFor(0);
  Check(last.turn==w.turn,"the newest line is for the turn now beginning");
  Check(now.people==s.population&&now.cities==s.cities&&now.goods==s.goods&&now.science==s.science&&now.strength==s.strength&&now.approval==s.approval,"the record's figures are the Civics figures");
  Check(now.food==w.cities.Where(c=>c.owner==0).Sum(c=>w.Yield(c)[0])&&now.net==w.BudgetDetail(0).Net&&now.gold==w.gold,"food, income and treasury are the rules' own");
  Check(last.people==now.people&&last.gold==now.gold&&last.food==now.food,"the line written at the end of a turn is the state the next turn starts with");
  string json=JsonUtility.ToJson(w);var back=SaveCompaction.FromSave(json);back.UpgradeSave();Check(back.Valid(),"a save with the record loads and is valid");
  Check(back.realmHistory!=null&&back.realmHistory.Count==6&&back.realmHistory[5].people==last.people&&back.realmHistory[5].turn==last.turn,"the record survives saving and loading");
  // A save from before the record existed: the same text with the field taken out.
  int at=json.IndexOf("\"realmHistory\":[");Check(at>0,"the record is in the save");int end=json.IndexOf("]",at);
  string old=json[end+1]==','?json.Remove(at,end-at+2):json.Remove(at-1,end-at+2);Check(!old.Contains("realmHistory"),"the older-save text was made");
  var older=SaveCompaction.FromSave(old);older.UpgradeSave();Check(older.Valid()&&older.realmHistory!=null&&older.realmHistory.Count==0,"a save from before the record loads with an empty one");
  older.EndTurn();Check(older.realmHistory.Count==1&&older.realmHistory[0].turn==older.turn,"and recording starts from the turn it is played, with nothing made up before");
  var a=new RealmPoint{cities=1,era=0,government=0,wars=0};var b=new RealmPoint{cities=2,era=1,government=0,wars=1};
  string ev=World.HistoryEvent(a,b);Check(ev.Contains("a city joins the realm")&&ev.Contains("begins")&&ev.Contains("war begins"),"turning points are read off the record: "+ev);
  Check(World.HistoryEvent(a,a)==""&&World.HistoryEvent(b,a).Contains("a city is lost")&&World.HistoryEvent(b,a).Contains("peace returns"),"losses and peace are told too, and a quiet turn says nothing");
 }
}
}
