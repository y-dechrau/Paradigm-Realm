using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// "Learned from others" (owner order, 21 Dec 2026; Unity/Design/Military-Units-2026-12-21, section 5 row D). A people may
// learn the soldier of another race and raise its own, weaker, copy. Three ways:
//  1. fighting it: each exchange with that soldier in the hands of a people of its own race counts 1; at FightsToLearn, learned;
//  2. taking a town of that race that has a Barracks or was its capital: one soldier of that race, the first not yet known;
//  3. a defensive pact with a people of that race: one soldier for every MissionTurns turns the pact has stood.
// Learned soldiers are raised like any other (technology, service, the town's needs, beasts) and have 1 attack less than in
// their makers' hands. Copies teach nobody. With national forces only, for every people.
public partial class Nation {
 // Unit types learned from other races; types being studied with their count of fights; turns of standing pact by race.
 public List<int> learnedUnits=new List<int>(),studiedUnits=new List<int>(),studiedCount=new List<int>(),missionRaces=new List<int>(),missionTurns=new List<int>(),armsTowns=new List<int>();
}
public partial class World {
 public const int FightsToLearn=5,MissionTurns=10,CopyAttackLoss=1;
 public static bool Learnable(int type){return type>=0&&type<UnitRace.Length&&UnitRace[type]!=0&&ForcesRules.Formation(type)&&!PromotedOnly(type);}
 public static int[] LearnableOf(int race){return Enumerable.Range(0,UnitRace.Length).Where(t=>UnitRace[t]==race&&Learnable(t)).ToArray();}
 Nation ArmsNation(int owner){if(nations==null||owner<0||owner>=civCount||owner>=nations.Length)return null;var n=nations[owner];if(n==null)return null;
  if(n.learnedUnits==null)n.learnedUnits=new List<int>();if(n.studiedUnits==null)n.studiedUnits=new List<int>();if(n.studiedCount==null)n.studiedCount=new List<int>();if(n.missionRaces==null)n.missionRaces=new List<int>();if(n.armsTowns==null)n.armsTowns=new List<int>();if(n.missionTurns==null)n.missionTurns=new List<int>();
  while(n.studiedCount.Count<n.studiedUnits.Count)n.studiedCount.Add(0);while(n.missionTurns.Count<n.missionRaces.Count)n.missionTurns.Add(0);return n;}
 internal Nation ArmsNationForChecks(int owner){return ArmsNation(owner);}
 public bool Learned(int owner,int type){var n=ArmsNation(owner);return n!=null&&n.learnedUnits.Contains(type);}
 // A copy: a race's soldier in the hands of a people that is not of that race.
 public bool IsCopy(Unit u){return u!=null&&u.type>=0&&u.type<UnitRace.Length&&UnitRace[u.type]!=0&&UnitRace[u.type]!=RaceOf(u.owner);}
 public int Studied(int owner,int type){var n=ArmsNation(owner);if(n==null)return 0;int i=n.studiedUnits.IndexOf(type);return i<0?0:n.studiedCount[i];}
 // The people learns the soldier (false if it cannot or already has). how: the words after "learned" in the player's note.
 public bool Learn(int owner,int type,string how){
  var n=ArmsNation(owner);if(n==null||!nationalForces||!Learnable(type)||UnitRace[type]==RaceOf(owner)||n.learnedUnits.Contains(type))return false;
  n.learnedUnits.Add(type);int i=n.studiedUnits.IndexOf(type);if(i>=0){n.studiedUnits.RemoveAt(i);n.studiedCount.RemoveAt(i);}musterEpoch++;
  if(owner==0){string tech=UnitTech[type]>=0&&!n.tech[UnitTech[type]]?" They can be raised once you know "+TechnologyCatalog.Called(TechnologyCatalog.Ids[UnitTech[type]])+".":" They can be raised on Military > Forces.";Note("Your captains have learned the "+RaceWord(UnitRace[type])+"' "+UnitNames[type]+" "+how+". Your own will have "+CopyAttackLoss+" attack less than theirs."+tech);}
  return true;}
 int NextToLearn(int owner,int race){foreach(int t in LearnableOf(race))if(!Learned(owner,t))return t;return -1;}
 // 1. A real exchange between two units: each side studies the other's soldier if it is its makers' own.
 public void StudyFight(Unit a,Unit b){if(!nationalForces||a==null||b==null)return;StudyOne(a.owner,b);StudyOne(b.owner,a);}
 void StudyOne(int owner,Unit seen){
  var n=ArmsNation(owner);if(n==null||seen.owner<0||seen.owner>=civCount||!Learnable(seen.type)||IsCopy(seen)||UnitRace[seen.type]==RaceOf(owner)||n.learnedUnits.Contains(seen.type))return;
  int i=n.studiedUnits.IndexOf(seen.type);if(i<0){n.studiedUnits.Add(seen.type);n.studiedCount.Add(0);i=n.studiedUnits.Count-1;}
  n.studiedCount[i]++;int c=n.studiedCount[i];
  if(c>=FightsToLearn)Learn(owner,seen.type,"by fighting it");
  else if(owner==0&&c==1)Note("Your captains study the "+RaceWord(UnitRace[seen.type])+"' "+UnitNames[seen.type]+": 1 of "+FightsToLearn+" fights. After "+FightsToLearn+" you may raise your own.");}
 // 2. A town taken from a people of another race.
 public void StudyCapture(City c,int from,int to,bool wasCapital){
  if(!nationalForces||c==null||from<0||from>=civCount||to<0||to>=civCount)return;int race=RaceOf(from);if(race==0||race==RaceOf(to))return;
  if(!wasCapital&&!HasBuilding(c,32))return;var tn=ArmsNation(to);if(tn==null||tn.armsTowns.Contains(c.id))return;int t=NextToLearn(to,race);if(t>=0&&Learn(to,t,"from the "+(wasCapital?"armoury of their capital, ":"barracks of ")+c.name))tn.armsTowns.Add(c.id);if(false)Learn(to,t,"from the "+(wasCapital?"armoury of their capital, ":"barracks of ")+c.name);}
 // 3. Once a turn: a defensive pact with a people of another race teaches one soldier every MissionTurns turns.
 public void ForeignArmsTurn(int owner){
  var n=ArmsNation(owner);if(n==null||!nationalForces)return;int mine=RaceOf(owner);var allies=new List<int>();
  for(int o=0;o<civCount;o++){if(o==owner||nations[o]==null||!cities.Any(x=>x.owner==o))continue;int r=RaceOf(o);if(r==0||r==mine||allies.Contains(r)||!Allied(owner,o))continue;allies.Add(r);}
  for(int i=n.missionRaces.Count-1;i>=0;i--)if(!allies.Contains(n.missionRaces[i])){n.missionRaces.RemoveAt(i);n.missionTurns.RemoveAt(i);}
  foreach(int r in allies){int i=n.missionRaces.IndexOf(r);if(i<0){n.missionRaces.Add(r);n.missionTurns.Add(0);i=n.missionRaces.Count-1;}
   if(NextToLearn(owner,r)<0)continue;n.missionTurns[i]++;if(n.missionTurns[i]>=MissionTurns){n.missionTurns[i]=0;Learn(owner,NextToLearn(owner,r),"from the instructors your pact brought");}}}
 public int MissionLeft(int owner,int race){var n=ArmsNation(owner);if(n==null)return -1;int i=n.missionRaces.IndexOf(race);return i<0||NextToLearn(owner,race)<0?-1:MissionTurns-n.missionTurns[i];}
 // How a people that cannot raise a race's soldier could come to: the end of the reason on the Forces page.
 public string LearnHint(int owner,int type){if(!nationalForces||!Learnable(type))return "";int c=Studied(owner,type);return " It can be learned: fight it "+FightsToLearn+" times"+(c>0?" ("+c+" so far)":"")+", take a town of theirs with a Barracks, or hold a defensive pact with them for "+MissionTurns+" turns.";}
 // A rival wants one Kennel when it can field Wolf Riders: the orcs, and any people that has learned them (owner, 21 Dec 2026).
 public bool WantsKennel(City c){return c!=null&&(RaceOf(c.owner)==SpeciesPeoples.Orcs||Learned(c.owner,WolfRiderUnit))&&nations[c.owner].tech[TechnologyCatalog.Index("horseback")]&&!cities.Any(x=>x.owner==c.owner&&(HasBuilding(x,KennelBuilding)||x.buildingProject==KennelBuilding||x.buildingQueue.Contains(KennelBuilding)));}
 // One line for Military > Forces: what has been learned and what is being studied ("" when there is nothing to say).
 public string ForeignArmsLine(int owner){
  var n=ArmsNation(owner);if(n==null||!nationalForces)return "";var parts=new List<string>();
  if(n.learnedUnits.Count>0)parts.Add(n.learnedUnits.Count>3?"learned "+n.learnedUnits.Count+" soldiers":"learned "+string.Join(", ",n.learnedUnits.Select(t=>UnitNames[t]).ToArray()));
  for(int i=0;i<n.studiedUnits.Count;i++)parts.Add(UnitNames[n.studiedUnits[i]]+" "+n.studiedCount[i]+"/"+FightsToLearn+" fights");
  for(int i=0;i<n.missionRaces.Count;i++){int left=MissionLeft(owner,n.missionRaces[i]);if(left>0)parts.Add("instructors of the "+RaceWord(n.missionRaces[i])+" in "+left+" turn"+(left==1?"":"s"));}
  return parts.Count==0?"":"Foreign arms: "+string.Join(" · ",parts.ToArray());}
}
}
