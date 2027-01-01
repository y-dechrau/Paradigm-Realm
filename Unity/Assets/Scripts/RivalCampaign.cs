using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Rival campaigns (owner, 29 Dec 2026: "other civs declare war but then never attack"). A rival went to war over a town it had
// once found, but its soldiers marched only on towns somebody of theirs could see at that moment, so most armies stayed at home
// (WarProbe.cs: four of five wars on the player never came within three tiles of a town). Now a war has a plan:
//   gather   the town of its own nearest the target calls in every soldier that can be spared (one stays in each town, two where
//            an enemy is close). This begins before the war is declared, so a massing host is a warning anyone can read.
//   march    they set out together once there are enough, or when their leader's patience ends (a bold one's is short). Those in
//            front wait for the middle of the host; a single straggler never holds it up.
//   siege    a town's defenders count three times over (Siege.cs), so the host masses on one tile beside it, on a hill if there
//            is one, and on the next best sides once that tile is full, and strikes together once that pays; its archers fire first and the rest burn the farms and roads. A leader who gets nowhere gives the town up, tires of the war sooner, and looks for another target.
//   withdraw a host cut to less than two fifths goes home, gathers again and thinks again.
// No hidden knowledge: a target is a town on land the rival has explored; its defenders are those it sees, or saw last. A target
// over the sea is left to the ships (NavalAI.cs). A plan is saved with the game; an older save simply makes a new one.
[Serializable] public class WarPlan{
 public int owner,foe,city,stage,since,staging=-1,seen,strongest,assault=-1,assault2=-1,assault3=-1,assault4=-1,best=999,bestTurn,lost=-1,lostUntil;
}
public static class WarStage{public const int Gather=0,March=1,Siege=2;public static readonly string[] Names={"gathering","marching","besieging"};}
public partial class World {
 public List<WarPlan> warPlans=new List<WarPlan>();
 public const int HostLeast=3;
 [NonSerialized] Dictionary<int,HashSet<int>> warHosts;[NonSerialized] Dictionary<int,int> warMiddle;[NonSerialized] int warHostTurn=-1;[NonSerialized] internal System.Text.StringBuilder warTrace;
 public WarPlan PlanOf(int owner){if(warPlans==null)warPlans=new List<WarPlan>();foreach(var p in warPlans)if(p.owner==owner)return p;return null;}
 City CityHere(int x,int y){foreach(var c in cities)if(c.x==x&&c.y==y)return c;return null;}
 int DefendersOf(City c){return units.Count(a=>a.owner==c.owner&&a.x==c.x&&a.y==c.y&&Power[a.type]>0);}
 // Bold leaders set out early, cautious ones wait for more.
 int GatherPatience(int owner){return Math.Max(3,9-Flavour(owner,DiplomacyFlavours.Boldness)*2/3);}
 int SiegePatience(int owner){return 7+Flavour(owner,DiplomacyFlavours.Boldness)/2;}
 // The town of foe (of any enemy when -1) this rival would march on over land: near, claimed, weakly held as far as it knows.
 City CampaignTarget(int a,int foe,WarPlan old){
  City best=null;int least=int.MaxValue;var mine=cities.Where(c=>c.owner==a).ToList();if(mine.Count==0)return null;
  foreach(var c in cities){if(c.owner==a||(foe>=0?c.owner!=foe:!AtWar(a,c.owner))||!KnowsCity(a,c)||old!=null&&old.lost==c.id&&turn<old.lostUntil)continue;
   int land=Landmass(c.x,c.y),near=int.MaxValue;foreach(var m in mine)if(Landmass(m.x,m.y)==land&&At(m.x,m.y).realm==At(c.x,c.y).realm)near=Math.Min(near,Distance(m.x,m.y,c.x,c.y));if(near>30)continue;
   int score=near*3+(VisibleTo(a,c.x,c.y)?DefendersOf(c)*4:4)-(HasClaim(a,c.id)?9:0)-Math.Min(12,GrudgeWeight(a,c.owner));
   if(score<least||score==least&&best!=null&&c.id<best.id){least=score;best=c;}}
  return best;
 }
 // Soldiers fit to leave on this war: not a town's last defender, nor its second while an enemy is close.
 List<Unit> SpareHost(int a,City target){
  var host=new List<Unit>();int land=Landmass(target.x,target.y);var keep=new HashSet<int>();LookForFoes(a);
  foreach(var c in cities){if(c.owner!=a)continue;bool danger=aiFoes.Any(f=>Power[f.type]>0&&Distance(f.x,f.y,c.x,c.y)<=5);
   foreach(var g in units.Where(u=>u.owner==a&&u.x==c.x&&u.y==c.y&&Power[u.type]>0&&!IsNaval(u.type)).OrderBy(u=>MilitaryValue(u.type)).ThenBy(u=>u.id).Take(danger?2:1))keep.Add(g.id);}
  foreach(var u in units){if(u.owner!=a||Power[u.type]<=0||IsNaval(u.type)||u.type==3||u.refitting||u.hp<5||keep.Contains(u.id)||AtSea(u)||Landmass(u.x,u.y)!=land)continue;host.Add(u);}
  return host;
 }
 // For the checks: why a war has or has not begun.
 internal string WarState(int a,int b){var t=CampaignTarget(a,b,null);var p=PlanOf(a);return "target "+(t==null?"none":t.name+", spare "+SpareHost(a,t).Count+", defenders "+DefendersOf(t))+", ready "+WarReady(a,b)+", soldiers "+SoldierCount(a)+", plan "+(p==null?"none":p.foe+" since "+p.since);}
 // Could a begin a war on b now and mean it: a host to send and a way to a town it knows, by land or with a port and ships.
 internal bool WarReady(int a,int b){
  if(!ActiveRival(a))return true;var target=CampaignTarget(a,b,null);
  if(target!=null)return SpareHost(a,target).Count>=Math.Max(HostLeast,VisibleTo(a,target.x,target.y)?Math.Min(6,DefendersOf(target)+1):HostLeast);
  var home=new HashSet<int>(cities.Where(c=>c.owner==a).Select(c=>Landmass(c.x,c.y)));/* ships are only sent to other lands (NavalAI.cs) */
  return cities.Any(c=>c.owner==a&&c.portLinked)&&cities.Any(c=>c.owner==b&&KnowsCity(a,c)&&!home.Contains(Landmass(c.x,c.y)))&&SoldierCount(a)>=HostLeast+cities.Count(c=>c.owner==a);}
 // Called while a leader walks towards war (DiplomacyDeals.cs): the host starts to gather.
 internal void PrepareWar(int a,int b){
  if(!ActiveRival(a))return;var p=PlanOf(a);if(p!=null&&(p.foe==b||AtWar(a,p.foe)||turn-p.since<10))return;/* one enemy at a time; a plan that comes to nothing makes way for the next */var target=CampaignTarget(a,b,null);if(target==null)return;
  if(p==null){p=new WarPlan{owner=a};warPlans.Add(p);}BeginPlan(p,target);}
 void BeginPlan(WarPlan p,City target){
  p.city=target.id;p.foe=target.owner;p.stage=WarStage.Gather;p.since=turn;p.seen=VisibleTo(p.owner,target.x,target.y)?DefendersOf(target):1;p.strongest=0;p.best=999;p.bestTurn=turn;
  int land=Landmass(target.x,target.y);var from=cities.Where(c=>c.owner==p.owner&&Landmass(c.x,c.y)==land).OrderBy(c=>Distance(c.x,c.y,target.x,target.y)).ThenBy(c=>c.id).FirstOrDefault();p.staging=from==null?-1:from.id;}
 // Once a turn for each rival, before its soldiers act.
 internal void CampaignAI(int a){
  if(!ActiveRival(a))return;if(warHosts==null||warHostTurn!=turn){warHosts=new Dictionary<int,HashSet<int>>();warMiddle=new Dictionary<int,int>();warHostTurn=turn;}
  bool war=AtWarWithAnyone(a);var p=PlanOf(a);
  if(p!=null&&!AtWar(a,p.foe)&&(war||turn-p.since>14||Friends(a,p.foe)||Relation(a,p.foe).peaceUntil>turn)){warPlans.Remove(p);p=null;}// the war never came, or another did
  if(!war&&p==null)return;
  var target=p==null?null:CityById(p.city);if(p!=null&&(target==null||target.owner!=p.foe)){target=null;}
  if(target==null){target=CampaignTarget(a,-1,p);if(target==null){if(p!=null&&turn>=p.lostUntil)warPlans.Remove(p);return;}if(p==null){p=new WarPlan{owner=a};warPlans.Add(p);}BeginPlan(p,target);}
  var staging=CityById(p.staging);if(staging==null||staging.owner!=a){BeginPlan(p,target);staging=CityById(p.staging);if(staging==null)return;}
  var host=SpareHost(a,target);var ids=new HashSet<int>(host.Select(u=>u.id));warHosts[a]=ids;if(host.Count==0)return;
  if(VisibleTo(a,target.x,target.y))p.seen=DefendersOf(target);
  var far=host.Select(u=>Distance(u.x,u.y,target.x,target.y)).OrderBy(d=>d).ToList();warMiddle[a]=far[far.Count/2];
  if(p.stage==WarStage.Gather){
   int here=host.Count(u=>Distance(u.x,u.y,staging.x,staging.y)<=3||Distance(u.x,u.y,target.x,target.y)<Distance(staging.x,staging.y,target.x,target.y)),want=Math.Max(HostLeast,Math.Min(8,p.seen+2));
   if(!AtWar(a,p.foe))return;// massing, not yet at war
   if(here>=want||here>=2&&turn-p.since>=GatherPatience(a)||here>=2&&here==host.Count&&host.Count>=HostLeast){p.stage=WarStage.March;p.since=turn;p.strongest=here;p.best=999;p.bestTurn=turn;HostSets(p,target,host);}
   return;}
  PickAssault(p,target,host);
  p.strongest=Math.Max(p.strongest,far.Count(d=>d<=6));
  int close=far.Count(d=>d<=3);
  if(p.stage==WarStage.March&&close>=2){p.stage=WarStage.Siege;p.since=turn;p.bestTurn=turn;}
  if(p.stage==WarStage.March){// getting nearer?
   if(warMiddle[a]<p.best){p.best=warMiddle[a];p.bestTurn=turn;}else if(turn-p.bestTurn>=6)GiveUp(p,target);return;}
  // The siege.
  if(close<2&&p.strongest>=3||host.Count*5<p.strongest*2){p.stage=WarStage.Gather;p.since=turn;AddExhaustion(a,p.foe,5);return;}// beaten back: home, and gather again
  bool storm=StormWorth(a,p,target,host);if(storm&&warHp>0)p.bestTurn=Math.Max(p.bestTurn,turn-3);if(warTrace!=null)warTrace.AppendLine("t"+turn+" "+a+" besieges "+target.name+" of "+p.foe+": host "+host.Count+", close "+close+", strongest "+p.strongest+", defenders "+p.seen+", hurt/hp "+warHurt+"/"+warHp+(storm?" STORM":""));
  if(storm){Storm(a,target,host);if(result!=""||target.owner!=p.foe||!cities.Contains(target))return;if(warHp==0&&turn-p.bestTurn>=SiegePatience(a)+4)GiveUp(p,target);/* an open gate nobody can reach */}
  else if(turn-p.bestTurn>=SiegePatience(a))GiveUp(p,target);
 }
 bool LineTroop(Unit u){return !IsRanged(u.type)&&!IsNaval(u.type);}
 // The tile beside the town where the host masses: where most of it already is, a hill before open ground, near the middle of it.
 void PickAssault(WarPlan p,City target,List<Unit> host){
  var sides=new List<KeyValuePair<int,int>>();foreach(var t in TilesAround(target.x,target.y,1)){if(Distance(t.x,t.y,target.x,target.y)!=1)continue;if(PixelArt.IsWater(t.terrain)||units.Any(u=>u.owner!=p.owner&&u.x==t.x&&u.y==t.y)||CityHere(t.x,t.y)!=null)continue;var one=host.FirstOrDefault(LineTroop);if(one==null||!Passable(one,t,t.terrain))continue;
   int cell=t.y*mapWidth+t.x,here=0,way=0,n=0;foreach(var u in host)if(LineTroop(u)){int d=Distance(u.x,u.y,t.x,t.y);if(d==0)here++;if(d<=6){way+=d;n++;}}
   int score=here*40+(IsHill(t)&&!IsHill(At(target.x,target.y))?25:0)-(n>0?way*10/n:0)+(cell==p.assault?15:0);sides.Add(new KeyValuePair<int,int>(cell,score));}
  sides=sides.OrderByDescending(s=>s.Value).ToList();Func<int,int> side=k=>k<sides.Count?sides[k].Key:-1;p.assault=side(0);p.assault2=side(1);p.assault3=side(2);p.assault4=side(3);}// three soldiers to a side since 1 Jan 2027, so up to four sides
 // The storm: archers fire, then each group beside the town strikes at its full strength, and when the last defender falls a
 // soldier who has not yet fought walks in.
 void Storm(int a,City target,List<Unit> host){
  int foe=target.owner;Func<bool> on=()=>result==""&&cities.Contains(target)&&target.owner==foe&&AtWar(a,foe);
  foreach(var u in host)if(IsRanged(u.type)&&on()&&units.Contains(u)&&u.moves>0&&DefendersOf(target)>0&&ShotOpen(u,target)){if(Distance(u.x,u.y,target.x,target.y)==1)Order(u,target.x,target.y);else{var e=BestDefender(u,target.x,target.y);if(e!=null)Ranged(u,e.id);}}
  // The side the storm was reckoned from strikes first: the others join its blow, so its hill counts for all of them (StormWorth).
  foreach(var group in host.Where(u=>LineTroop(u)&&Distance(u.x,u.y,target.x,target.y)==1).GroupBy(u=>u.y*mapWidth+u.x).OrderByDescending(g=>PlanOf(a)!=null&&g.Key==PlanOf(a).assault).ThenByDescending(g=>g.Count()).ThenBy(g=>g.Key).ToList()){
   if(!on()||DefendersOf(target)==0)break;var u=group.FirstOrDefault(m=>units.Contains(m)&&m.moves>0&&m.hp>0);if(u!=null&&(GoodFight(u,target)||group.Count()>=3))Order(u,target.x,target.y);}
  if(on()&&DefendersOf(target)==0)foreach(var u in host.Where(u=>units.Contains(u)&&LineTroop(u)&&u.moves>0&&u.hp>0&&Distance(u.x,u.y,target.x,target.y)<=2).OrderBy(u=>Distance(u.x,u.y,target.x,target.y)).ThenByDescending(u=>u.hp).ToList()){if(!on())break;Order(u,target.x,target.y);}
 }
 // Whether an archer can shoot at the town from where it stands: beside it, or two steps off with no wood or mountain between (Ranged).
 bool ShotOpen(Unit u,City c){int d=Distance(u.x,u.y,c.x,c.y);if(d<=1)return d==1;if(d>2||!VisibleTo(u.owner,c.x,c.y))return false;var mid=hexGrid?StepToward(u.x,u.y,c.x,c.y):Step(u.x,u.y,Math.Sign(DeltaX(u.x,c.x)),Math.Sign(c.y-u.y));return mid==null||!Wooded(mid.terrain)&&mid.terrain!=5;}
 public bool GoodFight(Unit u,City c){var e=BestDefender(u,c.x,c.y);if(e==null)return true;int dealt,taken;Exchange(u,e,out dealt,out taken);return dealt>=e.hp||dealt*AttackGroup(u,c.x,c.y).Count>=taken;}
 // Would the soldiers massed beside the town do real harm this turn? Archers in reach are counted first; bold leaders need less.
 bool StormWorth(int a,WarPlan p,City target,List<Unit> host){
  int hp=0;foreach(var g in units)if(g.owner==target.owner&&g.x==target.x&&g.y==target.y&&Power[g.type]>0)hp+=g.hp;warHp=hp;warHurt=0;if(hp==0)return host.Any(LineTroop);/* archers alone cannot walk in */
  int hurt=0,taken,dealt;foreach(var u in host)if(IsRanged(u.type)&&u.moves>0&&ShotOpen(u,target)){var e=BestDefender(u,target.x,target.y);if(e==null)continue;Exchange(u,e,out dealt,out taken);hurt+=dealt;}
  int lost=0,health=0;foreach(var u in host){if(!LineTroop(u)||u.moves<=0||u.y*mapWidth+u.x!=p.assault)continue;var e=BestDefender(u,target.x,target.y);if(e==null)continue;Exchange(u,e,out dealt,out taken);hurt+=Math.Min(dealt,e.hp);lost=taken;foreach(var m in AttackGroup(u,target.x,target.y))health+=m.hp;break;}
  warHurt=hurt;if(health==0)return false;int share=60-Flavour(a,DiplomacyFlavours.Boldness)*3;if(turn-p.bestTurn>=SiegePatience(a)-2)share-=15;
  return hurt*100>=Math.Min(hp,10)*share&&lost*2<=health;}
 [NonSerialized] int warHurt,warHp;
 void GiveUp(WarPlan p,City target){p.lost=target.id;p.lostUntil=turn+15;AddExhaustion(p.owner,p.foe,15);RememberStalled(p.owner,p.foe,target);var next=CampaignTarget(p.owner,-1,p);if(next!=null){BeginPlan(p,next);}else{p.city=-1;p.stage=WarStage.Gather;p.since=turn;}}
 // The player hears of a host on the road only when some of it is in sight.
 void HostSets(WarPlan p,City target,List<Unit> host){
  if(p.foe!=0)return;var seen=host.FirstOrDefault(u=>VisibleTo(0,u.x,u.y));if(seen==null)return;AddNews(NewsKinds.War,p.owner,seen.x,seen.y,"An army of "+NationName(p.owner)+" is on the march towards "+target.name+".");}
 // One soldier of the host. True when it has had its turn.
 bool HostUnit(Unit u){
  HashSet<int> ids;if(warHosts==null||warHostTurn!=turn||!warHosts.TryGetValue(u.owner,out ids)||!ids.Contains(u.id))return false;
  var p=PlanOf(u.owner);var target=p==null?null:CityById(p.city);if(target==null||target.owner==u.owner)return false;int d=Distance(u.x,u.y,target.x,target.y);bool war=AtWar(u.owner,target.owner);
  if(war){foreach(var foe in aiFoes.Where(f=>f.hp>0&&units.Contains(f)&&AtWar(u.owner,f.owner)&&Distance(u.x,u.y,f.x,f.y)<=3&&CityHere(f.x,f.y)==null).OrderBy(f=>Distance(u.x,u.y,f.x,f.y)).ThenBy(f=>f.id).Take(2)){if(!GoodFight(u,foe)||!WarWayOpen(u.owner,foe.id))continue;if(Order(u,foe.x,foe.y))return true;WarWayFailed(u.owner,foe.id);}}
  if(p.stage==WarStage.Gather||!war){var home=CityById(p.staging);if(home==null)return false;if(Distance(u.x,u.y,home.x,home.y)<=2){u.fortified=true;return true;}if(WarWayOpen(u.owner,-home.id)){if(Order(u,home.x,home.y))return true;WarWayFailed(u.owner,-home.id);}u.fortified=true;return true;}
  if(u.moves<=0)return true;
  if(p.stage==WarStage.Siege&&p.assault>=0&&d<=5){
   int ax=p.assault%mapWidth,ay=p.assault/mapWidth;bool line=LineTroop(u),there=u.x==ax&&u.y==ay;
   if(line&&!there)foreach(int cell in new[]{p.assault,p.assault2,p.assault3,p.assault4}){// the first group, then the others round the town
    if(cell<0)continue;int cx=cell%mapWidth,cy=cell/mapWidth;if(u.x==cx&&u.y==cy){there=true;break;}
    if(units.Count(m=>m.owner==u.owner&&m.x==cx&&m.y==cy&&Power[m.type]>0&&!IsNaval(m.type))>=SoldierRoom(u.owner,cx,cy)||!WarWayOpen(u.owner,-1000000-cell))continue;if(Order(u,cx,cy))return true;WarWayFailed(u.owner,-1000000-cell);}
   if(DefendersOf(target)==0&&line&&Order(u,target.x,target.y))return true;
   var at=At(u.x,u.y);if(!there&&at.owner==target.owner&&(at.farm||at.mine||at.road)&&u.moves>0&&Pillage(u))return true;
   if(d<=2){u.fortified=true;return true;}}
  int middle;if(d>3&&warMiddle.TryGetValue(u.owner,out middle)&&d<middle-2){u.fortified=true;return true;}// wait for the rest
  if(WarWayOpen(u.owner,-target.id)){if(Order(u,target.x,target.y))return true;WarWayFailed(u.owner,-target.id);}
  u.fortified=true;return true;}
}
}
