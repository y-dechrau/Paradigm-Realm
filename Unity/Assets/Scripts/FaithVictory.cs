using System;
using System.Linq;
namespace ParadigmRealm {
// Winning the world by faith (modern rules). The bar was raised on 12 Dec 2026 after a hundred automated games in which rivals won this way
// in a third of them at about turn 232, and made plain on 30 Dec 2026 (owner: one simple religion): a share of the home world's people and
// a share of the rival capitals, both held for a number of turns. Only a people that founded its faith can win by it.
public partial class World {
 public const int ReligiousHoldTurns=40,ReligiousPeoplePercent=65;
 // The player's choice on New Game (owner request 12 Dec 2026), saved with the game; 0 in every older save, the standard bar. Late: the
 // standard bar, but not before the people reaches the Industrial Age. Early: half the people, half the capitals, 20 turns.
 public const int FaithStandard=0,FaithOff=1,FaithLate=2,FaithEarly=3,ReligiousLateEra=3;
 public int religiousVictory;
 // As New Game shows them, left to right.
 public static readonly int[] ReligiousChoices={FaithOff,FaithLate,FaithStandard,FaithEarly};
 public static readonly string[] ReligiousChoiceNames={"Off","Late","Standard","Early"};
 public static string ReligiousChoiceShort(int rule){return rule==FaithOff?"no faith can win":rule==FaithLate?"not before the "+TechnologyCatalog.EraNames[ReligiousLateEra]:rule==FaithEarly?"half the people, held "+ReligiousHoldFor(rule)+" turns":ReligiousPeoplePercent+"% of the people, held "+ReligiousHoldTurns+" turns";}
 public static string ReligiousChoiceText(int rule){
  return rule==FaithOff?"Off: no civilisation can win the game through its faith. Religion itself works as usual.":
   rule==FaithLate?"Late: a faith wins as under Standard ("+ReligiousPeoplePercent+"% of the home world's people, two thirds of the rival capitals, "+ReligiousHoldTurns+" turns), but not before its civilisation reaches the "+TechnologyCatalog.EraNames[ReligiousLateEra]+".":
   rule==FaithEarly?"Early: a faith wins with half the home world's people and half the rival capitals, both held for "+ReligiousHoldFor(rule)+" turns.":
   "Standard: a faith wins with "+ReligiousPeoplePercent+"% of the home world's people and two thirds of the rival capitals, both held for "+ReligiousHoldTurns+" turns.";}
 public static int ReligiousHoldFor(int rule){return rule==FaithEarly?20:ReligiousHoldTurns;}
 public static int ReligiousPercentFor(int rule){return rule==FaithEarly?50:ReligiousPeoplePercent;}
 public static float ReligiousPeopleShare(long mine,long world,int rule=FaithStandard){return world<=0?0f:Math.Min(1f,mine*100f/(world*(float)ReligiousPercentFor(rule)));}
 public static int ReligiousCapitalsNeeded(int rivals,int rule=FaithStandard){return rule==FaithEarly?Math.Max(1,(rivals+1)/2):Math.Max(1,(rivals*2+2)/3);}
 public bool ReligiousTooEarly(int owner){return religiousVictory==FaithLate&&Era(owner)<ReligiousLateEra;}
 public float ReligiousProgress(int owner,out string line){
  if(religiousVictory==FaithOff){line="Switched off for this game: no faith can win it.";return 0f;}
  int r=nations[owner].founded,rule=religiousVictory;
  if(!modernRules||r<0){line=OwnFaith(owner)>=0?"You joined a faith another people founded, so it cannot win the game for you.":"Found a faith to compete."+(modernRules?" The rule chosen for this game is "+ReligiousChoiceText(rule):"");return 0f;}
  int holdNeed=ReligiousHoldFor(rule),hold=nations[owner].faithHold;bool tooEarly=ReligiousTooEarly(owner);
  long world=cities.Where(HomeWorldCity).Sum(c=>CityPeople(c)),mine=WorldFollowers(r);float people=ReligiousPeopleShare(mine,world,rule);
  var others=Enumerable.Range(0,civCount).Where(o=>o!=owner&&!IsNativeNation(o)&&CapitalOf(o)!=null).ToList();/* a people with units and no city has no capital to win over */int capitals=others.Count(o=>{var cap=CapitalOf(o);return cap!=null&&cap.religion==r;}),needCaps=ReligiousCapitalsNeeded(others.Count,rule);float caps=others.Count==0?1f:Math.Min(1f,capitals/(float)needCaps);
  line=FaithName(r)+": "+(world==0?0:mine*100/world)+"% of the world's people ("+ReligiousPercentFor(rule)+"% needed) and the faith of "+capitals+" of "+needCaps+" rival capitals needed. Both together for "+hold+" of "+holdNeed+" turns."+(tooEarly?" No faith can win before its people reach the "+TechnologyCatalog.EraNames[ReligiousLateEra]+"; the count begins then.":"");
  // Short of the age the game asks for, the bar is never counted as met, so the hold cannot begin.
  float all=(people+caps)/2f;return all>=1f&&!tooEarly?Math.Min(1f,.9f+.1f*hold/holdNeed):Math.Min(all,.99f)*.9f;}
 public void UpdateReligiousVictory(){
  if(!modernRules||result!=""||PlayedOn||religiousVictory==FaithOff)return;
  for(int o=0;o<civCount;o++){if(IsNativeNation(o)||!Survives(o))continue;string line;float p=ReligiousProgress(o,out line);if(p>=.9f)nations[o].faithHold++;else nations[o].faithHold=0;
   if(nations[o].faithHold>=ReligiousHoldFor(religiousVictory)){result=o==0?"Religious victory! The world now follows "+TheFaith(nations[0].founded)+".":NationName(o)+"'s faith, "+TheFaith(nations[o].founded)+", has won the world. Defeat.";return;}}}
}
}
