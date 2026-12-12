using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// The realm's recorded history (owner brief, 12 Dec 2026, "Historical trends"): one line of figures for the player's
// civilisation at the end of every turn, kept in the save, so the State of the Realm screen can draw real trends.
// Nothing in the rules reads it. No save version change: an older save loads with an empty record and the screen says from
// which turn the record runs; nothing is ever made up for the turns before.
// Each figure is the state at the start of the numbered turn, taken from the same functions the screens show:
// StatsFor, Yield, BudgetDetail. Events (a city gained or lost, a new age, war and peace, a new government; never a gateway
// opening, which the player may not know of) are read off the changes between one line and the next, so there is no second history to keep in step.
[Serializable] public class RealmPoint {
 public int turn,era,government,cities,land,food,goods,science,trade,gold,net,soldiers,strength,techs,disorder,approval,stress,wars,gates;
 public long people,urban;
}
public partial class World {
 public List<RealmPoint> realmHistory=new List<RealmPoint>();
 public const int HistoryMax=4000;
 // The player's civilisation as it stands now.
 public RealmPoint HistoryNow(){
  var s=StatsFor(0);var n=nations[0];
  var p=new RealmPoint{turn=turn,era=Era(0),government=n.government,cities=s.cities,land=s.land,goods=s.goods,science=s.science,trade=s.gnp,gold=gold,soldiers=s.soldiers,strength=s.strength,approval=s.approval,people=s.population,urban=s.urban};
  foreach(var c in cities)if(c.owner==0){p.food+=Yield(c)[0];if(Disorder(c))p.disorder++;}
  p.net=BudgetDetail(0).Net;p.techs=n.tech.Count(a=>a);var ruler=Ruler(0);p.stress=ruler==null?0:ruler.stress;
  for(int o=1;o<civCount;o++)if(AtWar(0,o))p.wars++;
  p.gates=openedGates==null?0:openedGates.Count;return p;
 }
 // Once at the end of every turn (TurnSteps), never twice for one turn.
 void RecordHistory(){
  if(realmHistory==null)realmHistory=new List<RealmPoint>();if(civCount<1||nations[0]==null)return;
  if(realmHistory.Count>0&&realmHistory[realmHistory.Count-1].turn>=turn)return;
  realmHistory.Add(HistoryNow());if(realmHistory.Count>HistoryMax)realmHistory.RemoveAt(0);
 }
 // What happened between two lines of the record, in words; empty when nothing of note did.
 public static string HistoryEvent(RealmPoint a,RealmPoint b){
  if(a==null||b==null)return "";var parts=new List<string>();
  if(b.cities>a.cities)parts.Add(b.cities-a.cities==1?"a city joins the realm ("+b.cities+" in all)":(b.cities-a.cities)+" cities join the realm ("+b.cities+" in all)");
  if(b.cities<a.cities)parts.Add(a.cities-b.cities==1?"a city is lost ("+b.cities+" left)":(a.cities-b.cities)+" cities are lost ("+b.cities+" left)");
  if(b.era>a.era&&b.era<TechnologyCatalog.EraNames.Length)parts.Add("the "+TechnologyCatalog.EraNames[b.era]+" begins");
  if(b.government!=a.government&&b.government>=0&&b.government<Governments.Length)parts.Add("a new government: "+Governments[b.government]);
  if(b.wars>a.wars)parts.Add("war begins");if(b.wars<a.wars)parts.Add(b.wars==0?"peace returns":"a war ends");
  return parts.Count==0?"":string.Join("; ",parts.ToArray());
 }
}
}
