using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// One faith, four choices, one page (owner order, 30 Dec 2026: "the religion aspect of the game is way to complex, there are too many
// submenus"; Design/Religion-Simple-2026-12-30/README.md). It replaces pantheons, the faith tree, church ranks, missionaries, councils,
// holy war, traditions, practices and vows.
//  - Faith is a bar, not money, and nothing but the bar is asked: no technology (waiting for Mysticism put every faith off past turn 120
//    in the test games, and then all four choices came at once). Cities, Shrines and Temples fill it; a full bar is one choice. There are four in a game, each dearer.
//  - The first choice is a faith: found one of the twenty-three, or join one that already lives in your cities. Its gift works in every
//    city that follows it, whoever owns the city. Only a people that founded its faith can win by it (FaithVictory.cs).
//  - The other three are teachings, one of three each time. They belong to the people that chose them.
//  - After the fourth choice the faith a people makes each turn helps its faith to spread.
//  - Faith spreads by itself: to near cities, more along roads and trade; a Temple sends it further and holds a city to its own.
//  - One switch: welcome other faiths, or keep to your own.
public static class Teachings {
 public const int Choices=4;
 public static readonly int[] Costs={60,150,300,500};
 // [which of the three teachings][option]
 public static readonly string[][] Names={new[]{"Shared Bread","Sacred Craft","Open Hearth"},new[]{"Keepers of Knowledge","Honest Measure","Travelling Voices"},new[]{"Golden Road","Great Library","Common Brotherhood"}};
 public static readonly string[][] Texts={
  new[]{"+1 food in your cities that follow your faith and have a Shrine.","+1 production in your cities that follow your faith and have a Shrine.","+1 content citizen in your cities that follow your faith and have a Shrine."},
  new[]{"+2 science in your cities that follow your faith and have a Temple.","+2 gold in your cities that follow your faith and have a Temple.","Your faith spreads a quarter faster."},
  new[]{"+1 gold a turn for each foreign city that follows your faith, up to 15.","+1 science a turn for each foreign city that follows your faith, up to 15.","+10 opinion with every people that shares your faith."}};
 public const int AbroadMost=15,SpreadMost=50;
}
// A faith somebody founded, and what an older save must still know of it: the name and gift of a branch.
[Serializable] public class FaithRecord {public int religion,founder=-1,turn,parent=-1,tenet=-1;public string name="";}
public partial class World {
 public List<FaithRecord> faithRecords=new List<FaithRecord>();
 public const int ShrineBuilding=45,MonasteryBuilding=46,CathedralBuilding=47;
 // Monasteries and Cathedrals stand only in games begun before 30 Dec 2026; no more are built.
 public static readonly int[] OldHolyBuildings={MonasteryBuilding,CathedralBuilding};
 public static readonly string[] OldHolyNames={"Monastery","Cathedral"};
 // ---------- the faiths ----------
 public FaithRecord Record(int r){if(faithRecords==null)return null;foreach(var f in faithRecords)if(f.religion==r)return f;return null;}
 public int FaithTenet(int r){var f=Record(r);return f!=null&&f.tenet>=0?f.tenet:ReligionCatalog.Tenet(r);}
 public static bool IsBranchSlot(int r){return r>=ReligionCatalog.FoundableCount&&r<ReligionCatalog.Count;}
 public int FounderOf(int r){if(r>=0)for(int o=0;o<civCount;o++)if(nations[o].founded==r)return o;return -1;}
 public string ReligionFounder(int r){int o=FounderOf(r);return o>=0?NationName(o):Record(r)!=null?"its founders are gone":"";}
 public bool ReligionTaken(int r){return FounderOf(r)>=0||Record(r)!=null;}
 public int Followers(int r){return cities.Count(c=>c.religion==r);}
 // The faith a people has chosen: the one it founded, or the one it joined.
 public int OwnFaith(int owner){if(owner<0||owner>=civCount)return -1;var n=nations[owner];return n.founded>=0?n.founded:n.joinedFaith-1;}
 // The faith others take a people to hold: its own, or that of its capital while it has chosen none.
 public int StateReligion(int owner){int own=OwnFaith(owner);if(own>=0||owner<0||owner>=civCount)return own;var cap=CapitalOf(owner);return cap!=null?cap.religion:-1;}
 public bool KeepsToOwn(int owner){return owner>=0&&owner<civCount&&nations[owner].keepOwn&&OwnFaith(owner)>=0;}
 bool KnowsNation(int owner){return met!=null&&owner<met.Length&&met[owner];}
 // Spoken of on the player's page: their own, one of a people they have met, or one that lives in their cities.
 public bool FaithKnown(int r){int o=FounderOf(r);return r>=0&&(r==OwnFaith(0)||o==0||o>0&&KnowsNation(o)||cities.Any(c=>c.owner==0&&ShareOf(c,r)>0));}
 // ---------- the bar ----------
 public int FaithYield(City c){
  if(Disorder(c))return 0;int f=1+PilgrimFaith(c)+(HasBuilding(c,ShrineBuilding)?1:0)+(HasBuilding(c,36)?2:0)+(HasBuilding(c,MonasteryBuilding)?2:0)+(HasBuilding(c,CathedralBuilding)?3:0);
  if(FaithTenet(c.religion)==5)f+=2;f=Math.Max(0,f+CivFaith(c)+AgeFaith(c));return f;}
 public int FaithPerTurn(int owner){return cities.Where(c=>c.owner==owner).Sum(FaithYield);}
 public int FaithChoices(int owner){return nations[owner].faithChoices;}
 // What the next choice costs; 0 when all four are made.
 public int FaithCost(int owner){int k=FaithChoices(owner);if(k>=Teachings.Choices)return 0;int cost=Teachings.Costs[k];return speed==0?cost*2/3:speed==2?cost*3/2:cost;}
 // "" when a choice can be made now.
 public string FaithWait(int owner){
  if(FaithChoices(owner)>=Teachings.Choices)return "All four choices are made.";
  int left=FaithCost(owner)-nations[owner].faith;if(left>0){int per=FaithPerTurn(owner);return left+" more faith is needed"+(per>0?", about "+((left+per-1)/per)+((left+per-1)/per==1?" turn.":" turns."):". Your cities make none.");}
  return "";}
 public bool FaithReady(int owner){return FaithWait(owner)=="";}
 void PayFaith(int owner){nations[owner].faith-=FaithCost(owner);nations[owner].faithChoices++;}
 // ---------- the first choice: a faith ----------
 public string FoundingReason(int owner,int r){
  if(OwnFaith(owner)>=0)return "Your people already have a faith.";if(IsNativeNation(owner))return "The peoples of the other worlds found no faiths.";
  if(r>=0){if(IsBranchSlot(r)||r>=ReligionCatalog.Count)return "That faith cannot be founded.";if(ReligionTaken(r))return "Already founded.";if(!FaithFits(r))return "The peoples of this world never knew what that faith remembers.";}
  if(!cities.Any(c=>c.owner==owner))return "Found a city first.";return FaithWait(owner);}
 public bool FoundReligion(int owner,int r){
  if(r<0||FoundingReason(owner,r)!="")return false;PayFaith(owner);olderFaiths.Remove(r);/* founded now, so by its own name */
  nations[owner].founded=r;faithRecords.Add(new FaithRecord{religion=r,founder=owner,turn=turn});TakeHold(owner,r,300);AddEraScore(owner,3,"Founded "+TheFaith(r));
  if(owner==0)Note("Your people founded "+TheFaith(r)+".");else if(KnowsNation(owner))Note(NationName(owner)+" founded "+TheFaith(r)+".");return true;}
 // A faith can be joined when it already lives in one of your cities, or when no new one is left to found.
 public string JoinReason(int owner,int r){
  if(OwnFaith(owner)>=0)return "Your people already have a faith.";if(r<0||r>=ReligionCatalog.Count||!ReligionTaken(r))return "Nobody follows that faith.";
  if(!cities.Any(c=>c.owner==owner))return "Found a city first.";
  if(!cities.Any(c=>c.owner==owner&&ShareOf(c,r)>=10)&&Enumerable.Range(0,ReligionCatalog.FoundableCount).Any(f=>!ReligionTaken(f)&&FaithFits(f)))return "It does not live in any of your cities.";
  return FaithWait(owner);}
 public bool JoinFaith(int owner,int r){
  if(JoinReason(owner,r)!="")return false;PayFaith(owner);nations[owner].joinedFaith=r+1;TakeHold(owner,r,150);
  if(owner==0)Note("Your people took "+TheFaith(r)+" for their own.");else if(KnowsNation(owner)&&FaithKnown(r))Note(NationName(owner)+" took "+TheFaith(r)+" for their own.");return true;}
 // A people's own faith begins in its capital and is already heard of in its other cities.
 void TakeHold(int owner,int r,int first){
  var home=CapitalOf(owner)??cities.Where(c=>c.owner==owner).OrderByDescending(c=>c.pop).ThenBy(c=>c.id).First();
  foreach(var c in cities){if(c.owner!=owner)continue;Grow(c);if(c==home){for(int q=0;q<c.faithPressure.Length;q++)if(q!=r)c.faithPressure[q]=Math.Min(c.faithPressure[q],PressureMost-first);c.faithPressure[r]=Math.Min(PressureMost,Math.Max(c.faithPressure[r],c.faithPressure.Max())+first);UpdateMajority(c,false);}else c.faithPressure[r]=Math.Min(PressureMost,c.faithPressure[r]+40);}}
 // A new city's people bring their faith with them.
 internal void BringFaith(City c){int r=OwnFaith(c.owner);if(r<0)return;Grow(c);c.faithPressure[r]+=100;c.religion=r;c.religionSince=turn;}
 // What the land suggests: a point for each tile near the people's cities that a faith speaks of, more for one its leader leans to.
 public List<int> SuggestedFaiths(int owner,int count=3){
  var open=Enumerable.Range(0,ReligionCatalog.FoundableCount).Where(r=>!ReligionTaken(r)&&FaithFits(r)).ToList();var score=new int[ReligionCatalog.FoundableCount];var near=new HashSet<int>();
  foreach(var c in cities)if(c.owner==owner)for(int dj=-3;dj<=3;dj++)for(int di=-3;di<=3;di++){var t=StepIn(c.x,c.y,di,dj,3);if(t!=null&&(owner!=0||t.seen))near.Add(t.y*Width+t.x);}
  foreach(int k in near){var t=tiles[k];
   if(t.terrain==7){score[9]+=3;score[5]++;}if(t.terrain==6)score[9]+=2;if(t.terrain==4||t.terrain==12||t.terrain==18)score[14]++;
   if(t.terrain==2){score[8]+=2;score[12]++;score[15]++;}if(t.terrain==5){score[8]+=2;score[10]++;score[12]+=2;}if(t.terrain==17)score[15]+=4;
   if(Forested(t.terrain)){score[6]+=2;score[4]+=2;score[20]++;}if(t.terrain==9||t.terrain==19){score[4]++;score[9]++;}
   if(t.terrain==0){score[5]++;score[18]++;score[20]++;}if(t.terrain==16||t.terrain==20||t.terrain==8)score[18]+=2;if(t.terrain==3){score[16]+=2;score[21]+=2;}if(t.terrain==10)score[19]+=3;
   if(t.oldSite>0){score[7]+=6;score[1]+=6;score[13]+=5;score[17]+=5;score[19]+=6;score[21]+=4;score[10]+=4;}if(t.oldWay>0)score[22]+=5;}
  int towns=cities.Count(c=>c.owner==owner);score[2]+=6;score[3]+=6;score[0]+=5+3*(met==null||owner!=0?0:Enumerable.Range(1,civCount-1).Count(KnowsNation));score[11]+=4+towns;
  var e=Civ(owner);if(e!=null)foreach(int r in e.Faiths)if(r>=0&&r<score.Length)score[r]+=8;
  // Three different gifts, so that there is a choice to make.
  var list=new List<int>();foreach(int r in open.OrderByDescending(r=>score[r]).ThenBy(r=>r))if(list.Count<count&&!list.Any(a=>ReligionCatalog.Tenet(a)==ReligionCatalog.Tenet(r)))list.Add(r);
  foreach(int r in open.OrderByDescending(r=>score[r]).ThenBy(r=>r))if(list.Count<count&&!list.Contains(r))list.Add(r);return list;}
 // ---------- the other three: teachings ----------
 // The option taken for teaching k (0 to 2), or -1.
 public int Teaching(int owner,int k){var n=nations[owner];return (k==0?n.teachA:k==1?n.teachB:n.teachC)-1;}
 public bool Teaches(int owner,int k,int option){return owner>=0&&owner<civCount&&Teaching(owner,k)==option;}
 public string TeachReason(int owner){return OwnFaith(owner)<0?"Your people have no faith yet.":FaithWait(owner);}
 public bool Teach(int owner,int option){
  if(option<0||option>2||TeachReason(owner)!="")return false;int k=FaithChoices(owner)-1;if(k<0||k>2)return false;PayFaith(owner);var n=nations[owner];if(k==0)n.teachA=option+1;else if(k==1)n.teachB=option+1;else n.teachC=option+1;
  if(owner==0)Note("Your people now teach "+Teachings.Names[k][option]+".");return true;}
 public string OpennessReason(int owner){return OwnFaith(owner)<0?"Your people have no faith yet.":"";}
 public bool SetKeepOwn(int owner,bool keep){if(OpennessReason(owner)!=""||nations[owner].keepOwn==keep)return false;nations[owner].keepOwn=keep;if(owner==0)Note(keep?"Your people keep to their own faith.":"Your people welcome other faiths.");return true;}
 bool TeachesHere(City c,int k,int option,int building){return Teaches(c.owner,k,option)&&c.religion>=0&&c.religion==OwnFaith(c.owner)&&(building<0||HasBuilding(c,building));}
 public int FollowersAbroad(int owner){int r=OwnFaith(owner);return r<0?0:cities.Count(c=>c.owner!=owner&&c.religion==r);}
 void ApplyReligionYields(City c,ref int f,ref int p,ref int s,ref int g){
  switch(FaithTenet(c.religion)){case 0:f++;break;case 1:p++;break;case 2:g+=2;break;case 3:s+=2;break;}
  if(TeachesHere(c,0,0,ShrineBuilding))f++;if(TeachesHere(c,0,1,ShrineBuilding))p++;if(TeachesHere(c,1,0,36))s+=2;if(TeachesHere(c,1,1,36))g+=2;
  if(nations[c.owner].teachC>0&&nations[c.owner].teachC<3&&CapitalOf(c.owner)==c){int abroad=Math.Min(Teachings.AbroadMost,FollowersAbroad(c.owner));if(Teaches(c.owner,2,0))g+=abroad;else if(Teaches(c.owner,2,1))s+=abroad;}}
 public int ReligionContent(City c){int own=OwnFaith(c.owner);return (FaithTenet(c.religion)==4?1:0)+(TeachesHere(c,0,2,ShrineBuilding)?1:0)+(own>=0&&c.religion>=0&&c.religion!=own&&!nations[c.owner].keepOwn?1:0);}
 internal void FaithOpinion(int o,int t,List<KeyValuePair<string,int>> lines,ref int sum){
  int mine=StateReligion(o),theirs=StateReligion(t);
  if(mine>=0&&mine==theirs){Part(lines,ref sum,"Shares our faith ("+TheFaith(mine)+")",5);if(Teaches(t,2,2)&&OwnFaith(t)==mine)Part(lines,ref sum,"Common Brotherhood",10);}
  else if(mine>=0&&KeepsToOwn(t))Part(lines,ref sum,"Keeps to its own faith",-5);
  int founded=nations[o].founded;if(founded>=0&&founded!=theirs&&OwnFaith(t)>=0&&!nations[t].keepOwn&&cities.Any(c=>c.owner==t&&ShareOf(c,founded)>=10))Part(lines,ref sum,"Welcomes our faith in its cities",5);}
 // ---------- spreading ----------
 public const int PressureMost=3000,MajorityAt=50,SpreadRange=10;// 50: what even the faintest neighbour (one a turn, less a fiftieth) comes to in the end
 // How strongly city s sends its faith each turn, before distance.
 int SpreadPower(City s,int[] bonus){
  int r=s.religion,power=4+(HasBuilding(s,36)?2:0),p=100;if(FaithTenet(r)==6)p=p*3/2;p=p*CivPressure(s.owner)/100;bool own=OwnFaith(s.owner)==r;int founder=FounderOf(r);
  if(own&&Teaches(s.owner,1,2)||founder>=0&&Teaches(founder,1,2))p=p*5/4;if(own&&FaithChoices(s.owner)>=Teachings.Choices)p=p*(100+bonus[s.owner])/100;return power*p;}
 // After the fourth choice each point of faith a turn is one percent more, up to fifty.
 public int SpreadBonus(int owner){return FaithChoices(owner)<Teachings.Choices?0:Math.Min(Teachings.SpreadMost,FaithPerTurn(owner));}
 // How open city t is to faith r (percent): an old faith holds, a Temple of another faith resists, a people that keeps to its own hears its own better.
 int Openness(City t,int r){int p=100;if(t.religion>=0&&t.religion!=r){p=Math.Max(50,100-(turn-t.religionSince)/2);if(HasBuilding(t,36))p=p*2/3;}if(KeepsToOwn(t.owner)&&OwnFaith(t.owner)==r)p=p*3/2;return p;}
 bool[,] TradingPeoples(){
  var on=new bool[civCount,civCount];Action<int,int> join=(a,b)=>{if(a!=b&&a>=0&&b>=0&&a<civCount&&b<civCount&&!AtWar(a,b))on[a,b]=on[b,a]=true;};
  if(contracts!=null)foreach(var c in contracts)join(c.from,c.to);if(tradeRoutes!=null)foreach(var x in tradeRoutes)if(RouteActive(x))join(x.originOwner,x.destinationOwner);
  if(diplomacy!=null)foreach(var x in diplomacy)if(x!=null&&(x.pacts&(1<<Pacts.Commercial))!=0)join(x.a,x.b);return on;}
 public void UpdateReligion(){foreach(int part in UpdateReligionSteps()){}}
 // Once a turn, in small steps (owner report, 15 Nov 2026: the end of a turn stuttered): faith is gathered, rivals choose, then faith spreads.
 public IEnumerable<int> UpdateReligionSteps(){
  for(int o=0;o<civCount;o++){var n=nations[o];if(n.faithChoices<Teachings.Choices){bool was=FaithReady(o);n.faith+=FaithPerTurn(o);if(o==0&&!was&&FaithReady(0))Note(OwnFaith(0)<0?"Your people are ready to choose a faith. Open Religion.":"A new teaching is ready. Open Religion.");}if(o>0)FaithAI(o);if(o%8==7)yield return 1;}
  yield return 2;int count=cities.Count,kinds=ReligionCatalog.Count;var list=cities.ToArray();var adds=new int[count][];var joined=new bool[count];var trade=TradingPeoples();
  // Asked once a turn for each people, not for each city.
  var bonus=new int[civCount];var seat=new int[civCount];for(int o=0;o<civCount;o++){bonus[o]=SpreadBonus(o);var cap=CapitalOf(o);seat[o]=cap==null?-1:cap.id;if(o%8==7)yield return 2;}
  for(int i=0;i<count;i++){adds[i]=new int[kinds];joined[i]=Connected(list[i]);if(i%16==15)yield return 3;}
  for(int i=0;i<count;i++){
   if(i%8==7)yield return 4;var s=list[i];int r=s.religion;if(r<0)continue;int power=SpreadPower(s,bonus);bool capital=seat[s.owner]==s.id;
   for(int k=0;k<count;k++){
    var t=list[k];if(k==i){adds[k][r]+=power*Openness(t,r)/10000;continue;}
    int d=Distance(s.x,s.y,t.x,t.y);bool near=d<=SpreadRange,partners=s.owner!=t.owner&&trade[s.owner,t.owner],far=!near&&capital&&partners&&seat[t.owner]==t.id;if(!near&&!far||!FaithCanPass(s.x,s.y,t.x,t.y))continue;
    int gain=far?power/2:power*(SpreadRange+1-d)/SpreadRange;if(near&&(partners||s.owner==t.owner&&joined[i]&&joined[k]))gain=gain*5/4;adds[k][r]+=Math.Max(1,gain*Openness(t,r)/10000);}}
  yield return 5;
  for(int i=0;i<count;i++){var c=list[i];Grow(c);var a=adds[i];for(int r=0;r<kinds;r++){int was=c.faithPressure[r];c.faithPressure[r]=Math.Min(PressureMost,was-was/50+a[r]);a[r]=c.faithPressure[r]-was;}c.faithGain=a;UpdateMajority(c,false);}
 }
 void UpdateMajority(City c,bool tell){
  Grow(c);int best=-1,top=MajorityAt-1;for(int r=0;r<ReligionCatalog.Count;r++)if(c.faithPressure[r]>top||c.faithPressure[r]==top&&r==c.religion&&best>=0){top=c.faithPressure[r];best=r;}
  if(best==c.religion)return;if(c.owner==0&&(tell||best>=0))Note(c.name+(best>=0?" now follows "+TheFaith(best)+".":" no longer has a majority faith."));
  c.religion=best;c.religionSince=turn;int founder=FounderOf(best);if(founder>=0&&nations[founder].capital!=c.id)AddEraScore(founder,2,c.name+" converted to "+TheFaith(best));}
 internal void UpdateMajorityForChecks(City c){UpdateMajority(c,false);}
 internal static void Grow(City c){if(c.faithPressure==null||c.faithPressure.Length!=ReligionCatalog.Count)c.faithPressure=Grow(c.faithPressure??new int[0],ReligionCatalog.Count);}
 // One short line on how a city stands with its people's faith, for the Religion page.
 public string FaithStanding(City c){
  int own=OwnFaith(c.owner);if(c.religion<0&&own<0)return "no faith yet";Grow(c);var gain=c.faithGain;Func<int,int> g=r=>gain!=null&&r<gain.Length?gain[r]:0;
  if(own<0)return "follows "+TheFaith(c.religion);
  if(c.religion==own){int rival=-1;for(int r=0;r<ReligionCatalog.Count;r++)if(r!=own&&c.faithPressure[r]>0&&(rival<0||c.faithPressure[r]>c.faithPressure[rival]))rival=r;
   if(rival>=0&&g(rival)>g(own)&&c.faithPressure[rival]*2>c.faithPressure[own])return TheFaith(rival)+" is gaining here"+(HasBuilding(c,36)?"":"; a Temple would help");return "steady";}
  int lead=c.religion>=0?c.faithPressure[c.religion]:MajorityAt,behind=Math.Max(1,lead-c.faithPressure[own]),speedUp=g(own)-(c.religion>=0?g(c.religion):0);
  if(speedUp>0){int turns=(behind+speedUp-1)/speedUp;if(turns<=60)return "turning to yours, about "+turns+(turns==1?" turn":" turns");}
  return c.religion>=0?"holds to "+TheFaith(c.religion):"your faith does not reach it yet";}
 // ---------- shares of the people ----------
 // Percent of a city's people in each faith, those with none last; those with none weigh 100.
 public int[] CityShares(City c){
  int n=ReligionCatalog.Count;var shares=new int[n+1];if(c.faithPressure==null)return shares;long total=100;for(int r=0;r<n&&r<c.faithPressure.Length;r++)total+=Math.Max(0,c.faithPressure[r]);
  int used=0;for(int r=0;r<n&&r<c.faithPressure.Length;r++){shares[r]=(int)(Math.Max(0,c.faithPressure[r])*100L/total);used+=shares[r];}shares[n]=100-used;return shares;}
 public int ShareOf(City c,int r){if(r<0||c.faithPressure==null||r>=c.faithPressure.Length||c.faithPressure[r]<=0)return 0;long total=100;foreach(int v in c.faithPressure)total+=Math.Max(0,v);return (int)(c.faithPressure[r]*100L/total);}
 public long WorldFollowers(int r){long n=0;foreach(var c in cities)if(HomeWorldCity(c))n+=CityPeople(c)*ShareOf(c,r)/100;return n;}
 // In tenths of a percent of the home world's people.
 public int WorldShare(int r){long all=cities.Where(HomeWorldCity).Sum(c=>CityPeople(c));return all<=0?0:(int)(WorldFollowers(r)*1000/all);}
 // ---------- rivals ----------
 void FaithAI(int o){
  if(!cities.Any(c=>c.owner==o))return;
  if(OwnFaith(o)>=0&&(turn+o)%10==0){int agenda=Civ(o)==null?-1:Civ(o).Agenda;bool keep=agenda==2||agenda==6;if(nations[o].keepOwn!=keep)SetKeepOwn(o,keep);}
  if(!FaithReady(o))return;var own=cities.Where(c=>c.owner==o).ToList();
  if(OwnFaith(o)<0){
   // More than half its people (not its towns) already share a faith: that one. Otherwise its own, the one its leader leans to first.
   int common=own.Where(c=>c.religion>=0).GroupBy(c=>c.religion).OrderByDescending(g=>g.Sum(c=>c.pop)).ThenBy(g=>g.Key).Where(g=>g.Sum(c=>c.pop)*2>own.Sum(c=>c.pop)||IsNativeNation(o)).Select(g=>g.Key).DefaultIfEmpty(-1).First();
   if(common>=0&&JoinFaith(o,common)||IsNativeNation(o))return;int wanted=PreferredFaith(o);if(wanted<0){var s=SuggestedFaiths(o,1);wanted=s.Count>0?s[0]:-1;}if(wanted>=0){FoundReligion(o,wanted);return;}
   int any=Enumerable.Range(0,ReligionCatalog.Count).Where(r=>JoinReason(o,r)=="").OrderByDescending(Followers).DefaultIfEmpty(-1).First();if(any>=0)JoinFaith(o,any);return;}
  int k=FaithChoices(o)-1,agendaNow=Civ(o)==null?-1:Civ(o).Agenda,pick;
  if(k==0)pick=own.Any(c=>Happiness(c)<1)?2:own.Count(c=>Yield(c)[0]<2)*2>own.Count?0:1;
  else if(k==1)pick=Budget(o)[2]<2?1:agendaNow==2?2:0;
  else pick=agendaNow==2||agendaNow==5?2:agendaNow==1?1:0;
  Teach(o,pick);}
 // ---------- saves ----------
 bool ReligionValid(){
  if(faithRecords==null||nations.Any(n=>n.faith<0||n.founded< -1||n.founded>=ReligionCatalog.Count||n.joinedFaith<0||n.joinedFaith>ReligionCatalog.Count||n.founded>=0&&n.joinedFaith>0||n.faithChoices<0||n.faithChoices>Teachings.Choices||n.teachA<0||n.teachA>3||n.teachB<0||n.teachB>3||n.teachC<0||n.teachC>3))return false;
  if(nations.Any(n=>(n.founded>=0||n.joinedFaith>0)!=(n.faithChoices>0)||(n.teachA>0)!=(n.faithChoices>1)||(n.teachB>0)!=(n.faithChoices>2)||(n.teachC>0)!=(n.faithChoices>3)))return false;
  var founded=nations.Where(n=>n.founded>=0).Select(n=>n.founded).ToList();if(founded.Distinct().Count()!=founded.Count)return false;
  return cities.All(c=>c.faithPressure!=null&&c.faithPressure.Length==ReligionCatalog.Count&&c.faithPressure.All(v=>v>=0)&&c.religion>=-1&&c.religion<ReligionCatalog.Count)&&tiles.All(t=>t.swayCiv>=-1&&t.swayCiv<civCount&&t.sway>=0&&t.sway<=100);}
 // Save version 22: a game from before there were faiths.
 void UpgradeReligion(){foreach(var n in nations){n.faith=0;n.founded=-1;}foreach(var c in cities){c.faithPressure=new int[ReligionCatalog.Count];c.religion=-1;}foreach(var t in tiles){t.swayCiv=-1;t.sway=0;}}
 // Save version 36: arrays made whole and the age of each city's faith.
 internal void UpgradeFaith(){if(faithRecords==null)faithRecords=new List<FaithRecord>();foreach(var c in cities){Grow(c);if(c.religionSince==0)c.religionSince=turn;}}
 // Save version 53: a people keeps the faith it founded, or takes that of its capital, and that counts as its first choice. The faith it
 // had gathered goes into the bar, so the teachings may be ready at once. The rest of the older religion is let go.
 void UpgradeSimpleFaith(){
  UpgradeFaith();foreach(var n in nations){n.joinedFaith=n.teachA=n.teachB=n.teachC=0;n.keepOwn=false;n.faith=Math.Max(0,n.faith);}
  for(int o=0;o<civCount;o++){var n=nations[o];if(n.founded<0){var cap=CapitalOf(o);if(cap!=null&&cap.religion>=0)n.joinedFaith=cap.religion+1;}n.faithChoices=n.founded>=0||n.joinedFaith>0?1:0;if(n.founded>=0&&Record(n.founded)==null)faithRecords.Add(new FaithRecord{religion=n.founded,founder=o,turn=turn});}
  if(units!=null)foreach(var u in units)u.charges=0;}
}
}
