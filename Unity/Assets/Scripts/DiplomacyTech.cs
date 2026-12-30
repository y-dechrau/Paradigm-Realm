using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Diplomacy by technology (owner order, 21 Dec 2026; Unity/Design/Diplomacy-By-Technology-2026-12-21). Each kind of dealing
// waits for the knowledge behind it, for the player and rivals alike, and only for NEW dealings: what already stands, stands.
// On in games from the menu and on loading (EnableDiplomacyTech); off in World.New, so older checks keep their rules.
//   nothing: peace, gifts, rivalry, Withdraw / Make way / Stop a war / Send aid requests, talks over land
//   Bronze Working (either side): asking another to join a war
//   Writing: non-aggression pact (either side); an envoy at their court (the sender)
//   Code of Laws: open borders (either side); claims on towns (the claimant)
//   Currency (either side): payments by the turn and resources in a trade deal; the Share a resource request
//   Mathematics (either side): the exchange of maps (new)
//   Feudalism (both): defensive pact.   Education (both): research agreement.   Banking (both): commercial pact
public partial class DiplomaticPair {
 // Turn of the last exchange of maps + 1 (0: never). Loads as 0 from older saves.
 public int mapsTurn;
}
public partial class World {
 public bool diplomacyByTech;
 public const int MapExchangeWait=20,MapExchangeOpinion=10;
 public void EnableDiplomacyTech(){diplomacyByTech=true;}
 public const string EnvoyTech="writing",ClaimTech="laws",RecurringTech="currency",MapTech="maths",JoinWarTech="bronze";
 // The technology a standing pact waits for (null: none), and whether both sides must know it.
 public string PactTechNow(int k){
  if(!diplomacyByTech)return k==Pacts.Research?"writing":k==Pacts.Defensive?"laws":null;
  switch(k){case Pacts.NonAggression:return "writing";case Pacts.Borders:return "laws";case Pacts.Defensive:return "feudalism";case Pacts.Research:return "education";case Pacts.Commercial:return "banking";}return null;}
 public bool PactNeedsBoth(int k){return !diplomacyByTech||k==Pacts.Defensive||k==Pacts.Research||k==Pacts.Commercial;}
 public string PactTechProblem(int a,int b,int k){
  string tech=PactTechNow(k);if(tech==null)return "";bool ha=HasTech(a,tech),hb=HasTech(b,tech);
  if(PactNeedsBoth(k)){if(ha&&hb)return "";return !ha&&!hb?"Both sides need "+TechnologyCatalog.Called(tech)+".":!ha?(a==0?"You need ":NationName(a)+" needs ")+TechnologyCatalog.Called(tech)+".":(b==0?"You need ":NationName(b)+" does not yet know ")+TechnologyCatalog.Called(tech)+".";}
  return ha||hb?"":"One side must know "+TechnologyCatalog.Called(tech)+".";}
 bool EitherKnows(int a,int b,string tech){return HasTech(a,tech)||HasTech(b,tech);}
 public string RecurringTechProblem(int a,int b){return !diplomacyByTech||EitherKnows(a,b,RecurringTech)?"":"Payments by the turn and resources need "+TechnologyCatalog.Called(RecurringTech)+" on one side.";}
 public string RequestTechProblem(int a,int b,int kind){
  if(!diplomacyByTech)return "";
  if(kind==RequestKinds.JoinWar&&!EitherKnows(a,b,JoinWarTech))return "One side must know "+TechnologyCatalog.Called(JoinWarTech)+" to call another to war.";
  if(kind==RequestKinds.Resource&&!EitherKnows(a,b,RecurringTech))return "One side must know "+TechnologyCatalog.Called(RecurringTech)+" to share a resource.";
  return "";}
 public string EnvoyTechProblem(int a){return !diplomacyByTech||HasTech(a,EnvoyTech)?"":(a==0?"You need ":"Needs ")+TechnologyCatalog.Called(EnvoyTech)+" to keep an envoy at a court.";}
 public string ClaimTechProblem(int a){return !diplomacyByTech||HasTech(a,ClaimTech)?"":(a==0?"You need ":"Needs ")+TechnologyCatalog.Called(ClaimTech)+" to make a claim.";}
 // What a technology opens in diplomacy, for its research card ("" for none).
 public static string DiplomacyGain(string id){
  switch(id){case "bronze":return "Diplomacy: call another people to join a war";case "writing":return "Diplomacy: non-aggression pact, envoy at a court";case "laws":return "Diplomacy: open borders, claims on towns";case "currency":return "Diplomacy: payments by the turn and resources in trade";case "maths":return "Diplomacy: exchange of maps";case "feudalism":return "Diplomacy: defensive pact";case "education":return "Diplomacy: research agreement";case "banking":return "Diplomacy: commercial pact";}return "";}
 // ---- the exchange of maps ----
 public string MapExchangeReason(int a,int b){
  if(a==b||!HasContact(a,b))return "First contact required.";if(result!="")return "The game has ended.";if(AtWar(a,b))return "Not while at war.";if(Rivals(a,b))return "No dealings between rivals.";
  if(diplomacyByTech&&!EitherKnows(a,b,MapTech))return "One side must know "+TechnologyCatalog.Called(MapTech)+" to draw maps worth exchanging.";
  var p=Relation(a,b);if(p!=null&&p.mapsTurn>0&&turn-(p.mapsTurn-1)<MapExchangeWait)return "Maps were exchanged "+(turn-(p.mapsTurn-1))+" turns ago; the surveyors need "+(MapExchangeWait-(turn-(p.mapsTurn-1)))+" more.";
  if(MapNews(a,b)==0&&MapNews(b,a)==0)return "Neither side knows land the other does not.";
  return "";}
 // Why the one asked will not (""  if it will): a leader shows its maps to a people it has a pact with or thinks well of.
 public string MapExchangeRefusal(int asked,int asker){
  if(asked==0)return "";var p=Relation(asked,asker);if(p!=null&&p.pacts!=0)return "";
  int op=Opinion(asked,asker);return op>=MapExchangeOpinion?"":NationName(asked)+" will not show its maps to a people it does not trust (opinion "+op+", needs "+MapExchangeOpinion+" or any pact).";}
 bool MapTileGiven(int i){var t=tiles[i];return t.realm==0&&t.gateLink<=0;}
 // How many tiles of the home world `to` would learn from `from` (gateways are on nobody's map).
 public int MapNews(int to,int from){var kt=nations[to].known;var kf=nations[from].known;if(kt==null||kf==null)return 0;int n=0,len=Math.Min(tiles.Length,Math.Min(kt.Length,kf.Length));for(int i=0;i<len;i++)if(kf[i]&&!kt[i]&&MapTileGiven(i))n++;return n;}
 // Counts the exchanges that showed the player new land, so that the mini-map and the globe know they are out of date.
 [NonSerialized] public int mapsLearned;
 public bool ExchangeMaps(int a,int b){
  if(MapExchangeReason(a,b)!=""||MapExchangeRefusal(b,a)!=""||MapExchangeRefusal(a,b)!="")return false;
  var ka=(bool[])nations[a].known.Clone();var kb=(bool[])nations[b].known.Clone();int len=Math.Min(tiles.Length,Math.Min(ka.Length,kb.Length)),toA=0,toB=0;
  for(int i=0;i<len;i++){if(!MapTileGiven(i))continue;if(kb[i]&&!ka[i]){LearnTile(a,tiles[i]);toA++;}else if(ka[i]&&!kb[i]){LearnTile(b,tiles[i]);toB++;}}
  if(toA+toB>0)ResetLinks();/* a river just learned may carry trade (TradeNetwork.cs) */if(a==0&&toA>0||b==0&&toB>0)mapsLearned++;
  Relation(a,b).mapsTurn=turn+1;AddOpinion(a,b,OpinionMods.Dealings,2);AddOpinion(b,a,OpinionMods.Dealings,2);
  if(a==0||b==0){int other=a==0?b:a,got=a==0?toA:toB,gave=a==0?toB:toA;Note("Maps exchanged with "+NationName(other)+": your map gains "+got+" tile"+(got==1?"":"s")+", theirs "+gave+".");}
  return true;}
 // Rivals exchange maps among themselves now and then (every tenth turn, by their own number).
 public void MapExchangeAI(int owner){
  if(owner<=0||!diplomacyByTech||(turn+owner)%10!=0)return;
  for(int b=owner+1;b<civCount;b++){if(nations[b]==null||!HasContact(owner,b)||IsNativeNation(owner)!=IsNativeNation(b))continue;if(!EitherKnows(owner,b,MapTech))continue;ExchangeMaps(owner,b);}}
}
}
