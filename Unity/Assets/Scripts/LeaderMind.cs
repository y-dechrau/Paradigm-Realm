using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Leaders with a mind of their own (owner, 29 Dec 2026: "the other civs AI dont feel like real people"). Traits, agendas, flavours
// and opinion were all there, but a leader never said why, never spoke of what you had done together, and struck out of nowhere.
//   Memory     what happened between two peoples, with its name and year: a town taken, a pact broken, help in a war, a demand paid
//              or refused, a siege thrown back. It is quoted in what they say, and it weighs in whom they march on and how long they
//              fight. It never counts twice in their opinion of you: the marks of Diplomacy.cs do that.
//   Aim        what this leader wants out of life, from their agenda, and how far along they are; and a flaw that can be used.
//   Mood       one word and its reason, from what lately happened to them.
//   Demand     before a leader marches on you they say so, why, and what would stop it. Pay, and they stand down for DemandPeace turns.
//   Debt       a leader you helped comes back with help of their own, once for each kindness.
// All of it is read from what the leader knows; the words follow ConcealUnmet. Rivals get nothing from it that the player does not.
[Serializable] public class LeaderMemory{public int leader,other,kind,turn,times=1;public string what="";public bool repaid;public int city=-1;/* the town that was taken */}
[Serializable] public class LeaderDemand{public int id,from,turn,due,gold,status,city=-1;public string why="";[NonSerialized] public int asked;/* not saved: a loaded game asks again */}
public static class MemoryKinds{
 public const int TookTown=0,BrokePact=1,DeclaredWar=2,Helped=3,Gift=4,Abandoned=5,RefusedDemand=6,PaidDemand=7,ThrewBack=8,KeptWord=9,Count=10;
 public static readonly int[] Weight={12,8,5,-9,-3,6,4,-4,3,-4};// how much each turns the holder against the other
}
public static class DemandStatus{public const int Open=0,Paid=1,Refused=2,Lapsed=3;}
public partial class World {
 public List<LeaderMemory> leaderMemories=new List<LeaderMemory>();
 public List<LeaderDemand> demands=new List<LeaderDemand>();
 public const int DemandTurns=5,DemandPeace=25,MemoriesKept=160;
 public static int YearOf(int turn){int e=turn-1;return 1+Math.Min(e,50)*20+Math.Min(Math.Max(0,e-50),100)*10+Math.Min(Math.Max(0,e-150),50)*5+Math.Max(0,e-200);}
 bool Minded(int o){return o>=0&&o<civCount&&nations[o]!=null&&!IsNativeNation(o);}
 // ---------- memory ----------
 public void Remember(int leader,int other,int kind,string what){
  if(!livingWorld||leader==other||!Minded(leader)||!Minded(other))return;if(leaderMemories==null)leaderMemories=new List<LeaderMemory>();
  var same=leaderMemories.Find(m=>m.leader==leader&&m.other==other&&m.kind==kind&&(m.what==what||kind==MemoryKinds.Gift));
  if(same!=null){same.times++;same.turn=turn;same.repaid=false;/* a new debt */return;}
  leaderMemories.Add(new LeaderMemory{leader=leader,other=other,kind=kind,turn=turn,what=what??""});if(leaderMemories.Count>MemoriesKept)leaderMemories.RemoveAt(0);}
 // Called for every mark put on an opinion (Diplomacy.cs): the ones a person would tell stories about.
 void RememberMark(int observer,int other,int kind,int amount){
  if(kind==OpinionMods.Broken&&amount<=-8)Remember(observer,other,MemoryKinds.BrokePact,"");
  else if(kind==OpinionMods.Aid&&amount>0)Remember(observer,other,MemoryKinds.Helped,"");
  else if(kind==OpinionMods.Gifts&&amount>0)Remember(observer,other,MemoryKinds.Gift,"");
  else if(kind==OpinionMods.Abandoned&&amount<0)Remember(observer,other,MemoryKinds.Abandoned,"");}
 void RememberStalled(int attacker,int defender,City town){Remember(attacker,defender,MemoryKinds.ThrewBack,town.name);}
 public IEnumerable<LeaderMemory> MemoriesOf(int leader,int other){return leaderMemories==null?Enumerable.Empty<LeaderMemory>():leaderMemories.Where(m=>m.leader==leader&&m.other==other).OrderByDescending(m=>Math.Abs(MemoryKinds.Weight[m.kind])*100-(turn-m.turn)).ThenByDescending(m=>m.turn);}
 // How strongly what happened turns this leader against the other (below 0: a debt of thanks). It fades by half in sixty turns.
 public int GrudgeWeight(int leader,int other){if(leaderMemories==null)return 0;int sum=0;foreach(var m in leaderMemories)if(m.leader==leader&&m.other==other)sum+=MemoryKinds.Weight[m.kind]*Math.Min(2,m.times)*60/(60+turn-m.turn);if(sum>0&&Flavour(leader,DiplomacyFlavours.Forgiveness)>=7)sum/=2;return sum;}
 // The memory in the leader's own words about "you" (the other), or in the third person for the screen.
 public string MemoryWords(LeaderMemory m,bool spoken){
  string when="in Year "+YearOf(m.turn),you=spoken?"you":m.other==0?"you":NationName(m.other),us=spoken?"us":"them",our=spoken?"our":"their";
  switch(m.kind){
   case MemoryKinds.TookTown:return you+" took "+m.what+" from "+us+" "+when;
   case MemoryKinds.BrokePact:return you+" broke "+(spoken?"your":"a")+" word "+when+(m.times>1?", and not for the first time":"");
   case MemoryKinds.DeclaredWar:return you+" made war on "+us+" "+when;
   case MemoryKinds.Helped:return you+" helped "+us+" "+when+(m.times>1?", and more than once":"");
   case MemoryKinds.Gift:return you+" sent "+us+" gifts"+(m.times>1?", the last ":" ")+when;
   case MemoryKinds.Abandoned:return you+" left "+us+" to fight alone "+when;
   case MemoryKinds.RefusedDemand:return you+" turned "+our+" demand away "+when;
   case MemoryKinds.PaidDemand:return you+" paid what was asked "+when;
   case MemoryKinds.ThrewBack:return you+" held "+m.what+" against "+us+" "+when;
   default:return you+" kept "+(spoken?"your":"a")+" word "+when;}}
 static string Upper(string s){return string.IsNullOrEmpty(s)?s:char.ToUpperInvariant(s[0])+s.Substring(1);}
 // ---------- aim, flaw and mood ----------
 public string LeaderAim(int o){
  int a=Agenda(o),mine=cities.Count(c=>c.owner==o),most=Enumerable.Range(0,civCount).Where(k=>k!=o&&Minded(k)).Select(k=>cities.Count(c=>c.owner==k)).DefaultIfEmpty(0).Max();
  switch(a){
   case 0:return "To see goods move between every people they know.";
   case 1:return "To win back what was known before the fall, ahead of everyone else.";
   case 2:return "To see their faith kept in every town they can reach.";
   case 3:return "To raise works that will still stand in another thousand years.";
   case 4:return "To hold more towns than any other people"+(mine>most?" (they do now, and mean to keep it so).":".");
   case 5:return "To live in a world without war.";
   case 6:return "To keep every stranger well away from their borders.";
   case 7:return "To be feared by every neighbour.";
   default:return "To see their people live and grow.";}}
 public string LeaderFlaw(int o){
  int bold=Flavour(o,DiplomacyFlavours.Boldness),greed=Flavour(o,DiplomacyFlavours.Greed),kind=Flavour(o,DiplomacyFlavours.Forgiveness),loyal=Flavour(o,DiplomacyFlavours.Loyalty);
  if(bold>=8)return "Strikes before the time is right.";if(greed>=8)return "Gold turns their head.";if(kind<=3)return "Never lets an insult go.";if(loyal<=4)return "Keeps a promise only while it pays.";if(bold<=3)return "Waits too long to act.";if(kind>=8)return "Forgives too easily.";return "Trusts their own judgement a little too much.";}
 public string LeaderMood(int o,out string why){
  why="";LeaderMemory last=null;if(leaderMemories!=null)foreach(var m in leaderMemories)if(m.leader==o&&turn-m.turn<=15&&(m.other==0||Known(m.other))&&(last==null||m.turn>last.turn||m.turn==last.turn&&Math.Abs(MemoryKinds.Weight[m.kind])>Math.Abs(MemoryKinds.Weight[last.kind])))last=m;
  int worst=WarExhaustion(o);
  if(last!=null){why=MemoryWords(last,false);switch(last.kind){case MemoryKinds.TookTown:return "Bitter";case MemoryKinds.BrokePact:case MemoryKinds.DeclaredWar:return "Angry";case MemoryKinds.Abandoned:return "Let down";case MemoryKinds.Helped:case MemoryKinds.KeptWord:return "Grateful";case MemoryKinds.Gift:return "Pleased";case MemoryKinds.PaidDemand:return "Satisfied";case MemoryKinds.RefusedDemand:return "Insulted";case MemoryKinds.ThrewBack:return "Humbled";}}
  if(worst>=50){why="the war has gone on too long";return "Weary";}
  for(int b=0;b<civCount;b++)if(b!=o&&Minded(b)&&(b==0||Known(b))&&Threat(o,b)>=50){why=(b==0?"you grow":NationName(b)+" grows")+" too strong";return "Afraid";}
  if(nations[o].foodState<0){why="their people are hungry";return "Worried";}
  if(AtWarWithAnyone(o)){why="their people are at war";return "Grim";}
  why="their people are at peace";return "Calm";}
 // ---------- why this war ----------
 // The strongest reason, in the leader's own words to b.
 public string WarReasonWords(int a,int b){
  foreach(var m in MemoriesOf(a,b))if(MemoryKinds.Weight[m.kind]>=5&&m.kind!=MemoryKinds.ThrewBack)return Upper(MemoryWords(m,true))+".";
  if(nations[b].projectStage>=1||nations[b].projectCity>=0)return "What you are building would put every other people under your feet.";
  var claim=ClaimsOn(a,b).FirstOrDefault();int agenda=Agenda(a);
  if(claim!=null)return agenda==4?"Our people need room, and "+claim.name+" stands on land we want.":claim.name+" stands where it should not. That land is ours by right.";
  if(Threat(a,b)>=50)return "You grow stronger every year, and we will not wait to be next.";
  switch(agenda){case 2:return "Your people scorn all that we hold sacred.";case 4:return "The land does not wait for the slow, and yours is good land.";case 6:return "You have come too close to our borders.";case 7:return "The weak pay the strong. It has always been so.";default:return "There is no room left between our peoples.";}}
 public string WarSpeech(int a,int b){
  int bold=Flavour(a,DiplomacyFlavours.Boldness);string end=bold>=8?"Look to your walls.":bold<=4?"I would rather it had not come to this.":"Now it will be settled.";return Says(WarReasonWords(a,b)+" "+end);}
 // ---------- demands ----------
 public LeaderDemand OpenDemand(int from){return demands==null?null:demands.Find(d=>d.from==from&&d.status==DemandStatus.Open&&turn<=d.due);}
 // May this leader strike now? Another rival is not warned in words, but its host takes a turn or more to gather; you are told first.
 bool Warned(int a,int b){
  if(b!=0){var p=PlanOf(a);return p==null||p.foe==b&&turn>p.since;}
  if(demands==null)demands=new List<LeaderDemand>();var last=demands.LastOrDefault(d=>d.from==a);
  if(last==null||turn-last.turn>20){MakeDemand(a);return false;}
  return last.status==DemandStatus.Refused||last.status==DemandStatus.Lapsed||turn>=last.due;}
 internal LeaderDemand MakeDemand(int a){
  var target=PlanOf(a)==null?null:CityById(PlanOf(a).city);int can=Treasury(0),gold=Clamp(15+cities.Count(c=>c.owner==0)*8+Era(0)*20,15,120);if(Flavour(a,DiplomacyFlavours.Greed)>=8)gold=gold*3/2;gold=Math.Min(gold,Math.Max(10,can*2/3));gold-=gold%5;
  var d=new LeaderDemand{id=nextDiplomaticId++,from=a,turn=turn,due=turn+DemandTurns,gold=gold,city=target!=null&&target.owner==0?target.id:-1,why=WarReasonWords(a,0)};demands.Add(d);if(demands.Count>40)demands.RemoveAt(0);
  DiplomacyEvent(a,0,NationName(a)+" demanded "+gold+" gold, or war.");return d;}
 public string DemandText(LeaderDemand d){var c=CityById(d.city);int left=Math.Max(0,d.due-turn);return Says(d.why+" Pay "+d.gold+" gold"+(left<=0?" now":left==1?" before next turn":" within "+left+" turns")+", or our soldiers march on "+(c!=null&&c.owner==0?c.name:"your towns")+".");}
 public string DemandReason(LeaderDemand d){if(d==null||d.status!=DemandStatus.Open||turn>d.due)return "That demand has lapsed.";if(result!="")return "The game has ended.";if(AtWar(0,d.from))return "You are already at war.";return Treasury(0)<d.gold?"You have only "+Treasury(0)+" gold.":"";}
 public bool AnswerDemand(int id,bool pay){
  var d=demands==null?null:demands.Find(x=>x.id==id);if(d==null||d.status!=DemandStatus.Open)return false;int a=d.from;
  if(!pay){d.status=DemandStatus.Refused;Remember(a,0,MemoryKinds.RefusedDemand,"");DiplomacyEvent(a,0,"The demand was refused.");return true;}
  if(DemandReason(d)!="")return false;AddDiplomaticGold(0,-d.gold);AddDiplomaticGold(a,d.gold);d.status=DemandStatus.Paid;var p=Relation(a,0);p.peaceUntil=Math.Max(p.peaceUntil,turn+DemandPeace);
  claims.RemoveAll(c=>c.owner==a&&CityById(c.city)!=null&&CityById(c.city).owner==0);if(a==p.a)p.rivalA=-1;else p.rivalB=-1;networks=null;if(warPlans!=null)warPlans.RemoveAll(w=>w.owner==a&&w.foe==0);
  Remember(a,0,MemoryKinds.PaidDemand,"");AddOpinion(a,0,OpinionMods.Dealings,5);DiplomacyEvent(a,0,"The demand was paid: "+NationName(a)+" stands down for "+DemandPeace+" turns.");return true;}
 // A demand still open is put to you once a turn until it is answered (it also comes back after loading a game).
 internal void DemandCalls(){
  if(demands==null)return;foreach(var d in demands){if(d.status!=DemandStatus.Open)continue;if(turn>d.due||AtWar(0,d.from)||!Survives(d.from)){d.status=DemandStatus.Lapsed;continue;}
   if(d.asked==turn||rivalCalls!=null&&rivalCalls.Any(c=>c.demand==d.id))continue;d.asked=turn;if(rivalCalls==null)rivalCalls=new List<RivalCall>();rivalCalls.Add(new RivalCall{from=d.from,demand=d.id,text=ConcealUnmet(DemandText(d))});}}
 // ---------- debts of thanks ----------
 // A leader you helped sends what it can when you are at war or out of money: once for each time you helped.
 void RepayDebt(int a){
  if(leaderMemories==null||!HasContact(a,0)||AtWar(a,0)||Rivals(a,0)||Opinion(a,0)<0)return;bool need=false;for(int e=1;e<civCount&&!need;e++)need=AtWar(0,e)&&e!=a;if(!need&&Treasury(0)>=20)return;
  var m=leaderMemories.Find(x=>x.leader==a&&x.other==0&&x.kind==MemoryKinds.Helped&&!x.repaid);if(m==null)return;int spare=Math.Min(50,Treasury(a)/3);spare-=spare%5;if(spare<10)return;
  m.repaid=true;AddDiplomaticGold(a,-spare);AddDiplomaticGold(0,spare);DiplomacyEvent(a,0,NationName(a)+" sent "+spare+" gold in thanks for old help.");AddRivalCall(a,0,Says(Upper(MemoryWords(m,true))+". We have not forgotten. Take these "+spare+" gold, and stand fast."));}
 // ---------- words at the turning points of a war (WorldNews.cs collects them) ----------
 string VoiceTownTaken(int o,string town){int bold=Flavour(o,DiplomacyFlavours.Boldness);return Says(bold>=8?town+" is ours. You should have paid while you could.":bold<=4?"We hold "+town+" now. Let us talk before more of our people die.":town+" has fallen to us. Will you have peace, or shall we go on?");}
 string VoiceTownLost(int o,string town){int kind=Flavour(o,DiplomacyFlavours.Forgiveness);return Says(kind<=4?"You have taken "+town+". Our children's children will know your name, and curse it.":kind>=8?town+" is yours, then. I ask you to be gentle with its people.":"You have "+town+". Do not sleep too well there.");}
 string VoicePeace(int o){int kind=Flavour(o,DiplomacyFlavours.Forgiveness);return Says(kind>=7?"Enough have died. Let us mend what we can.":kind<=3?"There is peace. There is not forgiveness.":"The fighting is done. Let us see if you keep the peace better than you kept the war.");}
 // How long a leader fights on: pride and old wrongs lengthen a war, a gentle temper shortens it.
 int PeaceAt(int a,int b){return Clamp(60+Math.Min(15,GrudgeWeight(a,b))-(Flavour(a,DiplomacyFlavours.Forgiveness)-5)*4+(Flavour(a,DiplomacyFlavours.Boldness)-5)*2,40,90);}
 bool LeaderMindValid(){if(leaderMemories==null)leaderMemories=new List<LeaderMemory>();if(demands==null)demands=new List<LeaderDemand>();if(warPlans==null)warPlans=new List<WarPlan>();
  leaderMemories.RemoveAll(m=>m==null||m.leader<0||m.other<0||m.leader>=civCount||m.other>=civCount||m.kind<0||m.kind>=MemoryKinds.Count);demands.RemoveAll(d=>d==null||d.from<1||d.from>=civCount);warPlans.RemoveAll(p=>p==null||p.owner<1||p.owner>=civCount||p.foe<0||p.foe>=civCount);return true;}
}
}
