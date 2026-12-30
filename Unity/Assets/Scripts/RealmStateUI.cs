using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// State of the Realm (owner brief, 12 Dec 2026, section 5 to 7): the Civics screen remade so it answers whether the
// civilisation is prospering, where it is weak, how it compares with the powers it knows, what to consider doing, and what
// is remembered. Six pages: Overview, Society, Economy, Military, The Court, Chronicles. Everything the old page showed is
// still here; nothing in the rules changed.
// Every figure comes from the rules' own functions (StatsFor, Yield, BudgetDetail, FoodBalance, ResearchTurns, Ruler,
// GrudgePenalty's rule) and every trend from World.realmHistory (RealmHistory.cs). Nothing is invented:
//  - Advisers are fixed rules over those figures (BuildAdvice). Each says what it sees, shows the figure, and offers the
//    screen where something can be done; none acts for the player.
//  - Other civilisations: nothing is compared until one is met. After that, civil figures are what the old page showed
//    (your place among those met, the best and the average), now marked as estimates and rounded. Foreign soldiers are
//    counted only where the player's people can see them this turn; total foreign army strength is never shown.
//  - The ruler's stress is explained with the same sums LivingTurn uses; traits that do nothing to a ruler say so.
//  - Imperial directives are the existing six priorities under the brief's names; each card states what ApplyPriority does.
public partial class RealmGame {
 static readonly string[] RealmTabs={"Overview","Society","Economy","Military","The Court","Chronicles"};
 static readonly string[] TrendNames={"People","Food","Production","Science","Treasury","Army","Approval"};
 static readonly string[] SpanNames={"10 turns","50 turns","This age","All"};
 static readonly string[] DirectiveNames={"Local Autonomy","Fortify the Realm","Feed the People","Expand the Borders","Pursue Knowledge","Encourage Commerce"};
 static readonly string[] DirectiveTags={"Cities follow their own needs","Defence","Food security and growth","Settlement and expansion","Science","Wealth and trade"};
 static readonly int[] DirectiveIcons={3,20,16,21,10,28};
 sealed class RealmAdvice{public string who,say,proof,action;public int weight,icon;public Color tone;public Action go;}
 internal int realmTab;int trendMeasure,trendSpan=3;Vector2 realmScroll;float realmMemoryHeight=400;
 internal readonly Rect[] realmTabRects=new Rect[6];internal readonly Rect[] realmDirectiveRects=new Rect[6];
 List<RealmAdvice> realmAdvice;RealmPoint realmNow;List<RealmPoint> realmRecord;World realmWorld;int realmTurn=-1;float realmAt;
 Dictionary<int,int> realmSeen;List<int> realmMet;World.BudgetLines realmBudget;readonly Dictionary<int,Texture2D> realmTrends=new Dictionary<int,Texture2D>();
 static string Signed(long v){return (v>=0?"+":"")+v.ToString("N0");}
 static string Placing(int n){int t=n%100;return n+(t>=11&&t<=13?"th":n%10==1?"st":n%10==2?"nd":n%10==3?"rd":"th");}
 static string Several(int n,string one){if(n==1)return "1 "+one;string many=one.EndsWith("man")?one.Substring(0,one.Length-3)+"men":one.EndsWith("y")&&!one.EndsWith("ey")?one.Substring(0,one.Length-1)+"ies":one+"s";return n+" "+many;}
 // A figure heard of others is an estimate: two leading digits, the rest rounded away.
 // How a foreign figure stands beside ours, in words: a rough measure, never the figure itself (no count of another realm's
 // cities, gold or learning is given away; ChatGPT's review, 12 Dec 2026).
 static string Measure(long theirs,long ours){if(theirs==ours)return "level with ours";double r=ours<=0?99:theirs/(double)ours;return r<.45?"far below ours":r<.87?"below ours":r<1.15?"about level with ours":r<1.6?"somewhat above ours":r<2.5?"about twice ours":"far above ours";}
 // Everyone the realm is at war with, by the rule the ruler's stress uses; a people not yet met is not named.
 List<int> RealmWars(){return Enumerable.Range(1,Math.Max(0,world.civCount-1)).Where(o=>world.AtWar(0,o)).ToList();}
 string KnownName(int o){return o>=0&&o<world.met.Length&&world.met[o]?world.NationName(o):"a people not yet met";}
 void RealmRefresh(){
  if(realmWorld!=world)civicsMine=null;RefreshCivics();
  if(realmAdvice!=null&&realmWorld==world&&realmTurn==world.turn&&Time.realtimeSinceStartup-realmAt<1f)return;
  realmWorld=world;realmTurn=world.turn;realmAt=Time.realtimeSinceStartup;realmBudget=world.BudgetDetail(0);realmNow=world.HistoryNow();realmTrends.Clear();
  realmRecord=new List<RealmPoint>();if(world.realmHistory!=null)foreach(var p in world.realmHistory)if(p.turn<world.turn)realmRecord.Add(p);realmRecord.Add(realmNow);
  realmMet=Enumerable.Range(1,Math.Max(0,world.civCount-1)).Where(o=>!world.IsNativeNation(o)&&world.met[o]&&world.cities.Any(c=>c.owner==o)).ToList();
  realmSeen=new Dictionary<int,int>();foreach(var u in world.units)if(u.owner>0&&u.owner<world.civCount&&World.Power[u.type]>0&&world.met[u.owner]&&world.Visible(u.x,u.y)){int k;realmSeen.TryGetValue(u.owner,out k);realmSeen[u.owner]=k+1;}
  realmAdvice=BuildAdvice();
 }
 // ---------- the record ----------
 static double TrendValue(RealmPoint p,int m){switch(m){case 0:return p.people;case 1:return p.food;case 2:return p.goods;case 3:return p.science;case 4:return p.gold;case 5:return p.strength;default:return p.approval;}}
 static Color TrendInk(int m){return m==0?KitIvory:m==1?KitGood:m==2?KitWarn:m==3?KitActiveEdge:m==4?KitGold:m==5?KitBad:KitGood;}
 List<RealmPoint> TrendPoints(int span){
  var all=realmRecord;if(span>=3)return all;
  if(span==2){int i=all.Count-1;while(i>0&&all[i-1].era==realmNow.era)i--;return all.GetRange(i,all.Count-i);}
  int from=world.turn-(span==0?10:50);return all.Where(p=>p.turn>=from).ToList();
 }
 Texture2D TrendPicture(int m,int span,int w,int h,bool zero,bool shade){
  int slot=m*100000+span*10000+w;Texture2D t;if(realmTrends.TryGetValue(slot,out t)&&t!=null)return t;
  var pts=TrendPoints(span);if(pts.Count<2)return null;var values=pts.Select(p=>TrendValue(p,m)).ToList();
  t=KitChart(world.seed+":"+world.turn+":"+m+":"+span+":"+w+"x"+h+":"+pts.Count+":"+values[values.Count-1]+(zero?"z":"")+(shade?"s":""),w,h,values,TrendInk(m),zero,shade);realmTrends[slot]=t;return t;
 }
 // ---------- the advisers ----------
 string ArmyWords(){
  var army=world.units.Where(u=>u.owner==0&&World.Power[u.type]>0).GroupBy(u=>u.type).OrderByDescending(g=>World.MilitaryValue(g.Key)).Select(g=>Several(g.Count(),World.UnitNames[g.Key])).ToArray();
  return army.Length==0?"no soldiers":army.Length==1?army[0]:string.Join(", ",army,0,army.Length-1)+" and "+army[army.Length-1];
 }
 static string NamesOf(IEnumerable<string> names,int most=3){var list=names.ToList();if(list.Count<=most)return string.Join(", ",list.ToArray());return string.Join(", ",list.Take(most).ToArray())+" and "+(list.Count-most)+" more";}
 List<RealmAdvice> BuildAdvice(){
  var list=new List<RealmAdvice>();var n=world.nations[0];var me=civicsMine;var b=realmBudget;var own=world.cities.Where(c=>c.owner==0).ToList();
  void Add(string who,int icon,int weight,Color tone,string say,string proof,string action=null,Action go=null){list.Add(new RealmAdvice{who=who,icon=icon,weight=weight,tone=tone,say=say,proof=proof,action=action,go=go});}
  Action cities=()=>OpenDetails("Cities"),treasury=()=>{empireTab=0;OpenDetails("Economy");},military=()=>OpenDetails("Military"),research=()=>OpenRailScreen("Research");
  if(own.Count==0){Add("Steward",21,100,KitWarn,"Our people have no home yet. A Settler can found the first city.","No city has been founded.");return list;}
  // The treasurer.
  string purse="Treasury "+world.gold.ToString("N0")+" gold, "+Signed(b.Net)+" a turn.";
  if(world.NeedsTreasurer(0)){var tip=world.DebtAdvice(0).FirstOrDefault();Add("Treasurer",9,95,KitBad,n.arrears>0?"The treasury is empty and the realm's debts are growing.":"The treasury will be empty after this turn.",purse+(tip==null?"":tip.text.Length<=70?"  First remedy: "+tip.text:"  The treasurer's remedies are set out on the treasury page."),"Open the treasury",treasury);}
  else if(b.Net<0)Add("Treasurer",9,60,KitWarn,"We spend more than we earn. At this rate the treasury is empty in "+Several(Math.Max(1,(world.gold-b.Net-1)/Math.Max(1,-b.Net)),"turn")+".",purse,"Open the treasury",treasury);
  else Add("Treasurer",9,10,KitGood,"The treasury is sound.",purse,"Open the treasury",treasury);
  // The steward of the fields.
  int surplus=realmNow.food,starving=own.Count(c=>world.Yield(c)[0]<0),unfed=world.UnfedUnits(0);string fields="Food across the cities "+Signed(surplus)+" a turn; the people are "+world.FoodStateName(0).ToLower()+".";
  if(unfed>0||n.rationShort>0)Add("Steward",16,90,KitBad,"Our fields cannot feed everyone under arms."+(unfed>0?" "+Several(unfed,"unit")+" without rations cannot act.":""),fields,"Open the cities",cities);
  else if(starving>0)Add("Steward",16,75,KitWarn,(starving==1?"One city eats":starving+" cities eat")+" more than the land gives, and the stores there are running down.",NamesOf(own.Where(c=>world.Yield(c)[0]<0).Select(c=>c.name+" "+world.Yield(c)[0]))+".","Open the cities",cities);
  else if(surplus>0){bool settler=own.Any(c=>world.TechAllows(c,World.UnitBuild(0))&&world.BuildReason(c,World.UnitBuild(0))=="");
   Add("Steward",16,settler?35:20,KitGood,"Our fields are producing a healthy surplus."+(settler?" This may be an opportunity to support growth or establish another settlement.":" It will feed the growth of our cities."),fields,"Open the cities",cities);}
  else Add("Steward",16,30,KitWarn,"Our fields give just enough to live on. The cities will not grow on this.",fields,"Open the cities",cities);
  // The master of works.
  var idle=own.Where(c=>c.build<0&&c.buildingProject<0).ToList();
  if(idle.Count>0)Add("Master of works",17,65,KitWarn,(idle.Count==1?"One city is":idle.Count+" cities are")+" making nothing at all.",NamesOf(idle.Select(c=>c.name))+": no unit in training and no building under way.","Open the cities",cities);
  // The marshal.
  var wars=RealmWars();string force="Our armed forces consist of "+ArmyWords()+".";
  if(wars.Count>0)Add("Marshal",4,85,KitBad,"We are at war with "+NamesOf(wars.Select(KnownName).Distinct())+".",force+"  Army strength "+me.strength+".","Open military",military);
  else if(me.soldiers==0)Add("Marshal",4,70,KitWarn,"We have no soldiers at all.","Army strength 0.","Open military",military);
  else if(realmMet.Count==0)Add("Marshal",4,25,KitGold,force+" The strength of foreign powers remains unknown.","Army strength "+me.strength+". No foreign power has been met.","Open military",military);
  else{int most=realmSeen.Count==0?0:realmSeen.Values.Max();int whose=most==0?-1:realmSeen.First(k=>k.Value==most).Key;
   Add("Marshal",4,20,KitGold,force+(most==0?" No foreign soldiers are in sight.":" The largest foreign force in sight is "+Several(most,"soldier")+" of "+world.NationName(whose)+"."),"Army strength "+me.strength+". Foreign forces are counted only where our people can see them.","Open military",military);}
  // The scholar.
  int known=n.tech.Count(a=>a);string learned=known==1?"One technology has been mastered. The foundations of our civilisation's development have only just been laid.":known+" technologies have been mastered.";
  if(world.research<0){if(world.AvailableTech().Count>0)Add("Scholar",10,80,KitWarn,"Our scholars have been given nothing to study.","Science "+me.science+" a turn; no research is chosen.","Choose research",research);else Add("Scholar",10,5,KitGood,learned,"Nothing more can be studied at present.");}
  else{int t=world.ResearchTurns(world.research,0);Add("Scholar",10,t<0?70:15,t<0?KitWarn:KitGood,t<0?"Our scholars study "+World.TechNames[world.research]+", but no science is coming in.":learned,World.TechNames[world.research]+(t<0?": no forecast":" in "+Several(t,"turn"))+"; science "+me.science+" a turn.","Open research",research);}
  // The chancellor.
  var riots=own.Where(world.Disorder).ToList();var ruler=world.livingWorld?world.Ruler(0):null;
  if(riots.Count>0)Add("Chancellor",33,88,KitBad,(riots.Count==1?"One city is":riots.Count+" cities are")+" in disorder.",NamesOf(riots.Select(c=>c.name))+". Approval across the realm "+me.approval+"%.","Open the cities",cities);
  else if(ruler!=null&&ruler.breakTurns>0)Add("Chancellor",15,80,KitBad,ruler.name+" has broken under the strain: "+World.BreakNames[ruler.breakKind].ToLower()+", for "+Several(ruler.breakTurns,"more turn")+".",ruler.breakKind==5?"While it lasts, every city has one citizen fewer content.":"A fifth of the treasury was spent when it began.","Open the Court",()=>{realmTab=4;});
  else if(ruler!=null&&ruler.stress>=60)Add("Chancellor",15,55,KitWarn,ruler.name+" is under great strain.","Stress "+ruler.stress+" of 100. At 85 a ruler breaks down for six turns.","Open the Court",()=>{realmTab=4;});
  else Add("Chancellor",31,5,KitGood,"The realm is in good order.","No city in disorder. Approval "+me.approval+"%.");
  return list.OrderByDescending(a=>a.weight).ToList();
 }
 // ---------- the screen ----------
 void DrawRealmState(){
  KitStyles();RealmRefresh();var n=world.nations[0];
  RealmFrame(new Rect(24,60,1232,724),1f,false,false,true);
  KitText(new Rect(54,72,760,40),"State of the Realm",kitTitle,KitGold);
  KitText(new Rect(56,110,900,20),world.NationName(0)+"   •   "+World.Governments[n.government]+"   •   "+TechnologyCatalog.EraNames[world.Era(0)]+"   •   Turn "+world.turn,kitLine,KitMuted);
  {var face=OwnFace(world.Era(0));if(face!=null){var pr=new Rect(1056,66,72,96);Fill(new Rect(pr.x-2,pr.y-2,pr.width+4,pr.height+4),CourtGold);DrawPortrait(pr,face);}}/* your own leader, in the dress of the age (AgeFaces.cs) */
  if(KitBack(new Rect(1146,80,82,28))){detailsScreen="";GUI.FocusControl(null);GUIUtility.ExitGUI();}
  for(int i=0;i<RealmTabs.Length;i++){var r=new Rect(52+i*150,136,146,30);realmTabRects[i]=r;if(KitTab(r,RealmTabs[i],realmTab==i)){realmTab=i;realmScroll=Vector2.zero;}}
  Fill(new Rect(52,166,1176,1),KitEdge);
  var body=new Rect(52,180,1176,590);GUI.BeginGroup(body);var a=new Rect(0,0,body.width,body.height);
  switch(realmTab){case 1:RealmSociety(a);break;case 2:RealmEconomy(a);break;case 3:RealmMilitary(a);break;case 4:RealmCourt(a);break;case 5:RealmChronicles(a);break;default:RealmOverview(a);break;}
  GUI.EndGroup();
 }
 void RealmOverview(Rect a){
  var me=civicsMine;var now=realmNow;var b=realmBudget;int unfed=world.UnfedUnits(0);bool war=RealmWars().Count>0;
  float tw=(a.width-48)/7f;Rect T(int i){return new Rect(i*(tw+8),0,tw,96);}
  Texture2D Small(int m){return TrendPicture(m,1,96,44,false,false);}
  if(KitTile(T(0),37,"People",me.population.ToString("N0"),Several(me.cities,"city")+", "+me.urbanShare+"% in them",KitMuted,Small(0)))realmTab=1;
  if(KitTile(T(1),16,"Food",Signed(now.food),world.FoodStateName(0)+(unfed>0?", "+Several(unfed,"unit")+" unfed":" across the cities"),unfed>0||now.food<0?KitBad:now.food==0?KitWarn:KitGood,Small(1)))realmTab=2;
  if(KitTile(T(2),17,"Production",now.goods.ToString("N0"),"shields a turn",KitMuted,Small(2)))realmTab=2;
  {string study=world.research<0?"no research chosen":World.TechNames[world.research];int t=world.research<0?-1:world.ResearchTurns(world.research,0);if(world.research>=0)study+=t<0?": no forecast":" in "+t;
   if(KitTile(T(3),10,"Science",now.science.ToString("N0"),study,world.research<0||t<0?KitWarn:KitMuted,Small(3)))realmTab=2;}
  if(KitTile(T(4),9,"Treasury",world.gold.ToString("N0"),Signed(b.Net)+" gold a turn",b.Net<0?KitBad:KitGood,Small(4)))realmTab=2;
  if(KitTile(T(5),4,"Army",Several(me.soldiers,"soldier"),"strength "+me.strength+(war?", at war":", at peace"),war?KitBad:KitMuted,Small(5)))realmTab=3;
  if(KitTile(T(6),now.disorder>0?33:me.approval>=50?31:32,"Approval",me.approval+"%",now.disorder==0?"no city in disorder":Several(now.disorder,"city")+" in disorder",now.disorder>0?KitBad:me.approval>=50?KitGood:KitWarn,Small(6)))realmTab=1;
  KitHeading(new Rect(0,108,696,24),"Imperial advisers");
  float y=138;foreach(var ad in realmAdvice.Take(4)){DrawAdvice(new Rect(0,y,696,104),ad);y+=112;}
  KitHeading(new Rect(712,108,464,24),"Among known powers");DrawStandings(new Rect(712,138,464,208),new[]{0,2,9,7,6,10},false);
  KitHeading(new Rect(712,358,464,24),"The realm over time");DrawTrend(new Rect(712,388,464,202));
 }
 void DrawAdvice(Rect r,RealmAdvice ad){
  KitBox(r,KitPanel,KitEdge);Fill(new Rect(r.x,r.y,3,r.height),ad.tone);DrawIcon(ad.icon,new Rect(r.x+14,r.y+12,30,30));
  float w=r.width-70-(ad.go!=null?176:0);
  KitText(new Rect(r.x+56,r.y+8,w,20),ad.who,kitHead,KitGold);KitText(new Rect(r.x+56,r.y+30,w,44),ad.say,kitBody,KitIvory,11);KitText(new Rect(r.x+56,r.y+77,w,22),ad.proof,kitLine,KitMuted);
  if(ad.go!=null&&KitPrimary(new Rect(r.xMax-170,r.center.y-16,156,32),ad.action))ad.go();
 }
 // What may be said of others for one row of the demographics. Soldiers and army strength only from what is in sight.
 void StandingCells(int row,out string you,out string place,out string best,out string mean){
  long mine=CivicValue(civicsMine,row);you=CivicText(row,mine);place=best=mean="—";if(civicsRivals.Count==0)return;
  if(row==10){int most=realmSeen.Count==0?0:realmSeen.Values.Max();best=most==0?"none in sight":most+" in sight";return;}
  if(row==11){best="not known";return;}
  var others=civicsRivals.Select(s=>CivicValue(s,row)).ToList();place=Placing(1+others.Count(v=>v>mine))+" of "+(others.Count+1);
  long top=others.Max();best=top<=mine?"ours":Measure(top,mine);mean=Measure((mine+others.Sum())/(others.Count+1),mine);
 }
 void DrawStandings(Rect r,int[] rows,bool alone){
  KitBox(r,KitPanel,KitEdge);bool none=civicsRivals.Count==0;string unknown="The wider world remains unknown. Our scholars have insufficient knowledge of foreign kingdoms to compare their prosperity, military strength or advancement with our own.";
  if(none&&!alone){KitText(new Rect(r.x+16,r.y+14,r.width-32,r.height-28),unknown,kitBody,KitIvory);return;}
  float note=none?64:46,top=r.y+8,rowH=Mathf.Min(26,(r.height-16-22-note)/rows.Length);
  // A narrow table (the overview's) keeps to the standing and the greatest; the full table on the Society page adds the average.
  bool wide=r.width>=600;float x0=r.x+14,x1=r.x+r.width*(wide?.27f:.31f),x2=r.x+r.width*(wide?.41f:.49f),x3=r.x+r.width*(wide?.55f:.67f),x4=wide?r.x+r.width*.775f:r.xMax;
  KitText(new Rect(x1,top,x2-x1-6,18),"You",kitLabel,KitGold);if(!none){KitText(new Rect(x2,top,x3-x2-6,18),"Standing",kitLabel,KitGold);KitText(new Rect(x3,top,x4-x3-6,18),"Greatest known",kitLabel,KitGold);if(wide)KitText(new Rect(x4,top,r.xMax-x4-8,18),"Average",kitLabel,KitGold);}
  for(int i=0;i<rows.Length;i++){
   float y=top+22+i*rowH;if(i%2==1)Fill(new Rect(r.x+1,y,r.width-2,rowH),KitHex(0x243548,.28f));string you,place,best,mean;StandingCells(rows[i],out you,out place,out best,out mean);
   KitText(new Rect(x0,y,x1-x0-6,rowH),CivicsRows[rows[i]],kitLine,KitMuted);KitText(new Rect(x1,y,x2-x1-6,rowH),you,kitLine,KitIvory);
   if(!none){KitText(new Rect(x2,y,x3-x2-6,rowH),place,kitLine,KitIvory);KitText(new Rect(x3,y,x4-x3-6,rowH),best,kitLine,KitIvory);if(wide)KitText(new Rect(x4,y,r.xMax-x4-8,rowH),mean,kitLine,KitIvory);}
  }
  KitText(new Rect(x0,r.yMax-note-4,r.width-28,note),none?unknown:"From what envoys and travellers report of the "+Several(civicsRivals.Count,"civilisation")+" you have met: an order and a rough measure beside your own, never a count. Foreign soldiers are counted only where your people can see them.",kitSmall,KitMuted);
 }
 void DrawTrend(Rect r){
  KitBox(r,KitPanel,KitEdge);int m=trendMeasure;
  // Each measure's chip is as wide as its name needs, so none is squeezed.
  {float total=0;foreach(string name in TrendNames)total+=name.Length+3;float unit=(r.width-20-24)/total,cx=r.x+10;for(int i=0;i<7;i++){float cw=unit*(TrendNames[i].Length+3);if(KitChip(new Rect(cx,r.y+8,cw,22),TrendNames[i],m==i))trendMeasure=i;cx+=cw+4;}}
  bool narrow=r.width<600;
  for(int i=0;i<4;i++)if(KitChip(new Rect(r.xMax-10-(4-i)*74+4,r.y+36,70,20),SpanNames[i],trendSpan==i))trendSpan=i;
  var pts=TrendPoints(trendSpan);var chart=new Rect(r.x+12,r.y+62,r.width-24,r.height-62-24);
  if(pts.Count<2){KitText(new Rect(r.x+12,r.y+36,r.width-24-300,20),TrendNames[m]+": "+TrendValue(realmNow,m).ToString("N0"),kitLine,KitIvory);
   KitText(chart,trendSpan<3&&realmRecord.Count>=2?"Nothing is recorded for this span yet.":"The record of this realm begins on turn "+realmRecord[0].turn+". Trends appear here as the turns pass.",kitBody,KitMuted);return;}
  double first=TrendValue(pts[0],m),last=TrendValue(pts[pts.Count-1],m),hi=Math.Max(0,pts.Max(p=>TrendValue(p,m))),lo=Math.Min(0,pts.Min(p=>TrendValue(p,m)));
  // In a narrow panel the change since the first turn shown goes under the chart, between the two turn labels.
  string change=Signed((long)(last-first))+" since turn "+pts[0].turn;
  KitText(new Rect(r.x+12,r.y+36,r.width-24-300,20),TrendNames[m]+": "+last.ToString("N0")+(m==6?"%":"")+(narrow?"":"   ("+change+")"),kitLine,KitIvory);
  Fill(chart,KitHex(0x081421,.7f));var tex=TrendPicture(m,trendSpan,Mathf.RoundToInt(chart.width*1.4f),Mathf.RoundToInt(chart.height*1.4f),true,true);if(tex!=null)GUI.DrawTexture(chart,tex,ScaleMode.StretchToFill,true);
  for(int i=1;i<pts.Count;i++){if(World.HistoryEvent(pts[i-1],pts[i])=="")continue;float x=chart.x+chart.width*i/(pts.Count-1);Fill(new Rect(x,chart.y,1,chart.height),KitHex(0xE8DFCA,.3f));Fill(new Rect(x-2,chart.y,5,3),KitGold);}
  KitOutline(chart,KitEdge);
  KitText(new Rect(chart.x+5,chart.y+2,160,16),hi.ToString("N0"),kitLabel,KitMuted);if(lo<0)KitText(new Rect(chart.x+5,chart.yMax-18,160,16),lo.ToString("N0"),kitLabel,KitMuted);
  if(narrow){KitText(new Rect(chart.x,chart.yMax+3,90,18),"Turn "+pts[0].turn,kitLine,KitMuted);var mid=new GUIStyle(kitLine){alignment=TextAnchor.MiddleCenter};KitText(new Rect(chart.x+90,chart.yMax+3,chart.width-180,18),change,mid,KitIvory);}
  else KitText(new Rect(chart.x,chart.yMax+3,300,18),"Turn "+pts[0].turn+(pts[0]==realmRecord[0]&&realmRecord[0].turn>2?" (the record begins here)":""),kitLine,KitMuted);
  KitText(new Rect(chart.xMax-90,chart.yMax+3,90,18),"Turn "+pts[pts.Count-1].turn,kitLineRight,KitMuted);
 }
 void RealmSociety(Rect a){
  var me=civicsMine;var n=world.nations[0];var own=world.cities.Where(c=>c.owner==0).ToList();var largest=own.OrderByDescending(c=>c.pop).ThenBy(c=>c.id).FirstOrDefault();
  KitHeading(new Rect(0,0,660,24),"Demographics");DrawStandings(new Rect(0,30,660,civicsRivals.Count==0?480:462),Enumerable.Range(0,CivicsRows.Length).ToArray(),true);
  float x=684,w=a.width-684,y=30;KitHeading(new Rect(x,0,w,24),"Society");
  var box=new Rect(x,30,w,300);KitBox(box,KitPanel,KitEdge);
  void Line(string name,string value,Color tone){KitPair(new Rect(x+14,y+8,w-28,24),name,value,tone);y+=26;}
  Line("Government",World.Governments[n.government],KitIvory);
  Line("Age",TechnologyCatalog.EraNames[world.Era(0)]+(world.AgeOf(0)!=World.AgeNormal?" ("+World.AgeNames[world.AgeOf(0)]+")":""),KitIvory);
  Line("Faith",n.founded>=0?world.FaithName(n.founded)+" (founder)":world.OwnFaith(0)>=0?world.FaithName(world.OwnFaith(0)):own.Any(c=>c.religion>=0)?world.FaithName(own.Where(c=>c.religion>=0).GroupBy(c=>c.religion).OrderByDescending(g=>g.Count()).First().Key):"None yet",KitIvory);
  Line("Largest city",largest==null?"none":largest.name+" (size "+largest.pop+")",KitIvory);
  int unrest=own.Count(world.Disorder);Line("Cities in disorder",unrest.ToString(),unrest>0?KitBad:KitGood);
  Line("Approval",me.approval+"%",me.approval>=50?KitGood:KitWarn);Line("Literacy",me.literacy+"%",KitIvory);Line("Life expectancy",me.lifeExpectancy+" years",KitIvory);
  Line("Technologies known",n.tech.Count(known=>known).ToString(),KitIvory);Line("Wonders",own.Sum(c=>c.buildings.Count(World.IsWonder)).ToString(),KitIvory);Line("Roads",me.roads+" tiles"+(world.HighwayTiles(0)>0?", "+world.HighwayTiles(0)+" of them highway":""),KitIvory);
  y=342;if(KitPrimary(new Rect(x,y,236,32),"Government and policies")){empireTab=0;OpenDetails("Economy");}
  if(KitPrimary(new Rect(x+248,y,w-248,32),"Religion"))OpenDetails("Religion");
  y=392;KitHeading(new Rect(x,y,w,24),"What the cities carry");y+=30;
  var scarred=own.Where(c=>c.scars!=null&&c.scars.Count>0).Select(c=>c.name+" remembers "+string.Join(", ",c.scars.Select(s=>LivingCatalog.Scars[s].ToLower()).ToArray())+".").ToList();
  KitText(new Rect(x,y,w,a.height-y),scarred.Count==0?"No city of yours bears an old wound.":string.Join("  ",scarred.ToArray())+"  A scarred city has one citizen fewer content for each wound, two at most.",kitBody,scarred.Count==0?KitMuted:KitIvory,10);
 }
 void RealmEconomy(Rect a){
  var me=civicsMine;var n=world.nations[0];var b=realmBudget;var own=world.cities.Where(c=>c.owner==0).ToList();
  KitHeading(new Rect(0,0,560,24),"Finances");var box=new Rect(0,30,560,a.height-30);KitBox(box,KitPanel,KitEdge);float y=38;
  KitText(new Rect(14,y,300,34),world.gold.ToString("N0")+" gold",kitValue,KitIvory);KitText(new Rect(320,y+6,226,24),Signed(b.Net)+" a turn"+(b.Net<0?", empty in "+Several(Math.Max(1,(world.gold-b.Net-1)/Math.Max(1,-b.Net)),"turn"):""),kitLineRight,b.Net<0?KitBad:KitGood);y+=38;
  if(world.DebtState(0)!=""){KitText(new Rect(14,y,532,22),world.DebtState(0),kitLine,KitBad);y+=24;}
  void Money(string name,int amount){if(amount==0)return;KitPair(new Rect(14,y,532,22),name,Signed(amount),amount>0?KitGood:KitBad);y+=22;}
  KitText(new Rect(14,y,300,18),"Income",kitLabel,KitGold);y+=20;
  Money("Foraging (no city yet)",b.foraging);Money("City trade and commerce",b.cityGold);Money("Markets and towns joined to the capital",b.cityBonus);Money("Ports",b.ports);Money("Trade routes",b.routes);Money("Treaties",b.treaties);Money("Villages and tithes",b.tribute);
  y+=6;KitText(new Rect(14,y,300,18),"Costs",kitLabel,KitGold);y+=20;
  Money("City upkeep",-b.cityUpkeep);Money("Building upkeep",-b.buildingUpkeep);Money("Army support",-b.army);Money("Civilian support",-b.civilians);Money("Highway upkeep ("+world.HighwayTiles(0)+" tiles)",-b.roads);Money("Cost of a large empire",-b.expansion);Money("Cities not joined to the others",-b.cutOff);Money("Luxuries",-b.luxury);Money("Treaty payments",-b.treatyCost);Money("Soldiers beyond what the realm can keep",-b.forceShortfall);
  float x=584,w=a.width-584;KitHeading(new Rect(x,0,w,24),"Work and learning");var right=new Rect(x,30,w,206);KitBox(right,KitPanel,KitEdge);y=38;
  void Line(string name,string value,Color tone){KitPair(new Rect(x+14,y,w-28,24),name,value,tone);y+=26;}
  Line("Priorities","Science "+n.scienceRate+"%   Military "+n.militaryRate+"%   Finance "+world.FinanceRate(0)+"%",KitIvory);
  Line("Production",me.goods+" shields a turn",KitIvory);Line("Trade",me.gnp+" a turn"+(own.Sum(c=>c.pop)==0?"":"  ("+(me.gnp/(float)own.Sum(c=>c.pop)).ToString("0.0")+" a citizen)"),KitIvory);
  Line("From cities joined by road, river or sea","+"+own.Sum(world.LinkTrade)+" Trade",KitIvory);Line("Science",me.science+" a turn",KitIvory);
  {string line;Color tone=KitIvory;if(world.research<0){line="none chosen";tone=KitWarn;}else{int t=world.ResearchTurns(world.research,0);line=World.TechNames[world.research]+(t<0?" (no science coming in)":" in "+Several(t,"turn"));if(t<0)tone=KitWarn;}Line("Next technology",line,tone);}
  Line("Technologies known",n.tech.Count(known=>known).ToString(),KitIvory);
  KitHeading(new Rect(x,248,w,24),"Food");var food=new Rect(x,278,w,136);KitBox(food,KitPanel,KitEdge);y=286;
  int need;int spare=world.FoodBalance(0,out need);int unfed=world.UnfedUnits(0);
  var lacking=own.Where(c=>world.Yield(c)[0]<0).ToList();int surplus=spare+need;
  Line("The people are",world.FoodStateName(0).ToLower(),n.foodState<0?KitBad:n.foodState>0?KitGood:KitIvory);
  Line("Spare food where cities have it","+"+surplus+" a turn"+(lacking.Count>0?"   ("+Several(lacking.Count,"city")+" short by "+(-lacking.Sum(c=>world.Yield(c)[0]))+")":""),lacking.Count>0?KitWarn:KitGood);
  if(world.foodRations){Line("Units eat beyond what the fields give",need+" a turn",KitIvory);Line(spare>=0?"Left for growth":"Short by",Math.Abs(spare)+" a turn",spare>=0?KitGood:KitBad);}
  if(unfed>0)Line("Units that cannot act",unfed.ToString(),KitBad);
  y=430;if(KitPrimary(new Rect(x,y,190,32),"Empire and priorities")){empireTab=0;OpenDetails("Economy");}if(KitPrimary(new Rect(x+200,y,190,32),"Cities and production"))OpenDetails("Cities");if(KitPrimary(new Rect(x+400,y,w-400,32),"Research"))OpenRailScreen("Research");
  KitText(new Rect(x,476,w,a.height-476),"Food is what every city grows less what its citizens eat. Production and Trade are the sums of every city's yield; the priorities split Trade between science, arms and gold.",kitSmall,KitMuted);
 }
 Vector2 realmForeignScroll;
 void RealmMilitary(Rect a){
  var me=civicsMine;var b=realmBudget;
  KitHeading(new Rect(0,0,560,24),"Our forces");var box=new Rect(0,30,560,a.height-30);KitBox(box,KitPanel,KitEdge);float y=40;
  var army=world.units.Where(u=>u.owner==0&&World.Power[u.type]>0).GroupBy(u=>u.type).OrderByDescending(g=>World.MilitaryValue(g.Key)).ToList();
  if(army.Count==0){KitText(new Rect(14,y,532,24),"No soldiers.",kitLine,KitWarn);y+=28;}
  float rowH=Mathf.Min(26,(a.height-40-230)/Math.Max(1,army.Count));
  foreach(var g in army){KitPair(new Rect(14,y,532,rowH),Several(g.Count(),World.UnitNames[g.Key]),"strength "+g.Sum(u=>World.MilitaryValue(u.type)+u.promotion*2),KitIvory);y+=rowH;}
  y+=8;Fill(new Rect(14,y,532,1),KitEdge);y+=8;
  KitPair(new Rect(14,y,532,24),"Soldiers",me.soldiers.ToString(),KitIvory);y+=26;KitPair(new Rect(14,y,532,24),"Army strength",me.strength.ToString(),KitIvory);y+=26;
  KitPair(new Rect(14,y,532,24),"Support",b.army+" gold a turn",b.army>0?KitWarn:KitIvory);y+=26;
  var wars=RealmWars().Select(KnownName).Distinct().ToArray();KitPair(new Rect(14,y,532,24),wars.Length==0?"At peace":"At war with",wars.Length==0?"":string.Join(", ",wars),wars.Length==0?KitGood:KitBad);y+=30;
  KitText(new Rect(14,y,532,40),"Army strength adds each soldier's attack and defence, and 2 for each promotion.",kitSmall,KitMuted);
  if(KitPrimary(new Rect(14,box.yMax-46,220,32),world.nationalForces?"Raise and refit forces":"Open the units list"))OpenDetails("Military");
  float x=584,w=a.width-584;KitHeading(new Rect(x,0,w,24),"Foreign forces in sight");
  if(realmMet.Count==0){var none=new Rect(x,30,w,110);KitBox(none,KitPanel,KitEdge);KitText(new Rect(x+16,44,w-32,84),"No foreign power has been met. The strength of foreign powers remains unknown; scouts and explorers are how our people learn of them.",kitBody,KitIvory);return;}
  float avail=a.height-30-56,h=Mathf.Clamp(avail/realmMet.Count-6,44,54),total=realmMet.Count*(h+6);bool scroll=total>avail+1;
  if(scroll)realmForeignScroll=GUI.BeginScrollView(new Rect(x,30,w,avail),realmForeignScroll,new Rect(0,0,w-18,total));
  float fx=scroll?0:x,fy=scroll?0:30,fw=scroll?w-18:w;
  foreach(int o in realmMet){int seen;realmSeen.TryGetValue(o,out seen);if(KitRow(new Rect(fx,fy,fw,h),FlagTexture(o),world.NationName(o),(seen==0?"No soldiers in sight":"At least "+Several(seen,"soldier")+" in sight")+(world.AtWar(0,o)?"   •   at war with us":"   •   at peace with us"))){if(scroll)GUI.EndScrollView();OpenDetails("Diplomacy");}fy+=h+6;}
  if(scroll)GUI.EndScrollView();
  KitText(new Rect(x,a.height-48,w,48),"Only soldiers our people can see this turn are counted, so each figure is the least they may have. Their true strength is not known.",kitSmall,KitMuted);
 }
 // The same sums LivingTurn and Stress use, in words; change is what next turn brings if nothing else changes.
 List<string> StressCauses(Character p,out int change){
  var n=world.nations[0];int war=Enumerable.Range(0,world.civCount).Count(o=>o!=0&&world.AtWar(0,o)),riots=world.cities.Count(c=>c.owner==0&&world.Disorder(c));var list=new List<string>();int load=0;
  if(n.arrears>0){load+=6;list.Add("+6   debts unpaid");}if(war>0){load+=3;list.Add("+3   the realm is at war");}if(riots>0){load+=riots*2;list.Add("+"+riots*2+"   "+Several(riots,"city")+" in disorder");}if(n.rationShort>0){load+=4;list.Add("+4   rations are short");}
  if(war>0&&World.HasTrait(p,LivingCatalog.Brave)){load-=3;list.Add("-3   brave: war troubles them less");}if(World.HasTrait(p,LivingCatalog.Paranoid)){load+=2;list.Add("+2   paranoid");}
  if(load>0){if(World.HasTrait(p,LivingCatalog.Stoic)){int was=load;load=(load+1)/2;list.Add("-"+(was-load)+"   stoic: troubles weigh half as much");}if(World.HasTrait(p,LivingCatalog.Neurotic)){int was=load;load=load*3/2;list.Add("+"+(load-was)+"   neurotic: troubles weigh half again as much");}}
  list.Add("-2   a turn's rest");change=load-2;return list;
 }
 static string RulerTraitEffect(int trait){return trait==LivingCatalog.Paranoid?"Adds 2 stress every turn.":trait==LivingCatalog.Stoic?"Troubles weigh half as much on them.":trait==LivingCatalog.Neurotic?"Troubles weigh half again as much on them.":trait==LivingCatalog.Brave?"War troubles them less: 3 less stress a turn while at war.":"Changes nothing about how they rule.";}
 void SetDirective(int pick){var me=world.nations[0];if(pick<0||pick>=DirectiveNames.Length||pick==me.priority)return;me.priority=pick;status="Imperial directive: "+DirectiveNames[pick]+".";}
 string DirectiveText(int i){
  string walls=world.BuildNameFor(0,9),granary=world.BuildNameFor(0,7),library=world.BuildNameFor(0,8),market=world.BuildNameFor(0,31);
  switch(i){
   case 1:return "Every city turns to production. A city whose building line stands empty begins "+walls+" if it can build them; a city training no unit trains its best defender, where it may train one.";
   case 2:return "Every city turns to food. A city whose building line stands empty begins a "+granary+" if it can build one.";
   case 3:return "Every city turns to food. A city of size 3 or more that is training no unit trains a Settler if it may, while the realm has none.";
   case 4:return "Every city turns to science. A city whose building line stands empty begins a "+library+" if it can build one.";
   case 5:return "Every city turns to commerce. A city whose building line stands empty begins a "+market+" if it can build one.";
   default:return "Each city keeps the focus it has and nothing is chosen for it.";}
 }
 void RealmCourt(Rect a){
  if(!world.livingWorld){KitText(new Rect(0,0,a.width,60),"This game was begun before rulers and their courts were part of the realm, so there is nothing to show here.",kitBody,KitMuted);return;}
  var me=world.nations[0];var ruler=world.Ruler(0);
  KitHeading(new Rect(0,0,404,24),"The ruler");var box=new Rect(0,30,404,a.height-30);KitBox(box,KitPanel,KitEdge);KitCorners(box);
  if(ruler==null)KitText(new Rect(16,44,372,40),"No ruler sits the throne.",kitBody,KitMuted);
  else{
   DrawIcon(15,new Rect(16,44,52,52));KitText(new Rect(80,42,310,34),ruler.name,kitValue,KitIvory,14);KitText(new Rect(80,76,310,20),"Ruler of "+world.NationName(0),kitLine,KitMuted);
   float y=112;foreach(int trait in new[]{ruler.traitA,ruler.traitB}){KitText(new Rect(16,y,372,22),LivingCatalog.Traits[trait],kitName,KitGold);KitText(new Rect(16,y+22,372,20),RulerTraitEffect(trait),kitLine,KitMuted);y+=48;}
   y+=4;KitPair(new Rect(16,y,372,22),"Stress",ruler.stress+" of 100",ruler.stress>=60?KitBad:ruler.stress>=35?KitWarn:KitGood);y+=26;
   KitMeter(new Rect(16,y,372,12),ruler.stress/100f,ruler.stress>=60?KitBad:ruler.stress>=35?KitWarn:KitGood,.85f);y+=20;
   KitText(new Rect(16,y,372,36),ruler.breakTurns>0?World.BreakNames[ruler.breakKind]+" for "+Several(ruler.breakTurns,"more turn")+": "+(ruler.breakKind==5?"every city has one citizen fewer content.":"a fifth of the treasury was spent when it began."):"At 85 a ruler breaks down for six turns: melancholy (every city has one citizen fewer content) or folly (a fifth of the treasury spent).",kitSmall,ruler.breakTurns>0?KitBad:KitMuted);y+=44;
   KitText(new Rect(16,y,372,18),"What weighs on them each turn",kitLabel,KitGold);y+=22;int change;var causes=StressCauses(ruler,out change);
   foreach(var line in causes){KitText(new Rect(16,y,372,20),line,kitLine,line.StartsWith("+")?KitBad:KitGood);y+=21;}
   y+=4;KitText(new Rect(16,y,372,22),"Next turn: "+(change==0?"no change":ruler.stress+change<=0?"falls to 0":ruler.breakTurns==0&&ruler.stress+change>=85?"reaches "+Math.Min(100,ruler.stress+change)+" and they break down; stress then returns to 45":"stress "+Signed(change)+", to "+Math.Min(100,ruler.stress+change))+", if nothing else changes.",kitLine,change>0?KitWarn:KitIvory);y+=28;
   if(box.yMax-y>40)KitText(new Rect(16,y,372,box.yMax-y-8),"Paying debts, ending wars, calming cities and feeding the army take those weights away.",kitSmall,KitMuted);
  }
  float x=428,w=a.width-428,cw=(w-12)/2f,ch=126;KitHeading(new Rect(x,0,w,24),"Imperial directive");
  for(int i=0;i<6;i++){var r=new Rect(x+(i%2)*(cw+12),30+(i/2)*(ch+10),cw,ch);realmDirectiveRects[i]=r;if(KitCard(r,Icon(DirectiveIcons[i]),DirectiveNames[i],DirectiveText(i),me.priority==i,DirectiveTags[i]))SetDirective(i);}
  float y2=30+3*(ch+10)+2;
  KitText(new Rect(x,y2,w,a.height-y2),"A directive sets every city's focus again each turn, including cities you manage by hand, and fills only a line that stands empty: work already chosen or waiting is never replaced. It costs nothing and can be changed at any time. Returning to Local Autonomy leaves each city's focus as the directive last set it.",kitSmall,KitMuted);
 }
 void RealmChronicles(Rect a){
  KitHeading(new Rect(0,0,684,24),"The realm over time");DrawTrend(new Rect(0,30,684,322));
  KitHeading(new Rect(0,364,684,24),"Turning points");var box=new Rect(0,394,684,a.height-394);KitBox(box,KitPanel,KitEdge);
  var turns=new List<string>();for(int i=realmRecord.Count-1;i>=1&&turns.Count<7;i--){string ev=World.HistoryEvent(realmRecord[i-1],realmRecord[i]);if(ev!="")turns.Add("Turn "+realmRecord[i].turn+":  "+char.ToUpper(ev[0])+ev.Substring(1)+".");}
  if(turns.Count==0)KitText(new Rect(14,404,656,box.height-20),"Cities gained and lost, new ages, new governments, and wars begun and ended are marked here and on the chart as they happen. The record of this realm begins on turn "+realmRecord[0].turn+".",kitBody,KitMuted);
  for(int i=0;i<turns.Count;i++)KitText(new Rect(14,402+i*25,656,24),turns[i],kitLine,KitIvory);
  float x=708,w=a.width-708;KitHeading(new Rect(x,0,w,24),"What is remembered");
  var view=new Rect(x,30,w,a.height-30-40);KitBox(view,KitPanel,KitEdge);
  realmScroll=GUI.BeginScrollView(new Rect(view.x+1,view.y+1,view.width-2,view.height-2),realmScroll,new Rect(0,0,w-22,Mathf.Max(view.height-4,realmMemoryHeight)));
  float y=10,tw=w-22-40;
  var held=world.livingWorld&&world.grudges!=null?world.grudges.Where(g=>g.holder==0||g.against==0).OrderByDescending(g=>g.turn).Take(24).ToList():new List<Grudge>();
  if(held.Count==0)y+=KitPara(14,y,tw+20,"No old wrongs lie between you and anyone yet.",kitBody,KitMuted)+12;
  foreach(var g in held){
   bool ours=g.holder==0;int other=ours?g.against:g.holder;float top=y;Fill(new Rect(13,y+5,7,7),ours?KitGold:KitBad);
   KitText(new Rect(32,y,tw,16),g.reason==2?"Before living memory":"Turn "+g.turn,kitLabel,KitGold);y+=18;
   y+=KitPara(32,y,tw,(ours?"Your people will not forgive "+KnownName(other):char.ToUpper(KnownName(other)[0])+KnownName(other).Substring(1)+" will not forgive you")+": "+g.text+".",kitBody,KitIvory)+2;
   y+=KitPara(32,y,tw,ours?"Held by your people. It changes nothing in what they think of you.":"Old wrongs cost you "+world.GrudgePenalty(g.holder,0)+" of their good opinion today: 10 for each wrong they remember (40 at most), and 10 for each graveyard of their dead that lies on your land (20 at most). They never fade.",kitSmall,KitMuted)+12;
   Fill(new Rect(16,top+14,1,y-top-12),KitEdge);
  }
  var scarred=world.cities.Where(c=>c.owner==0&&c.scars!=null&&c.scars.Count>0).ToList();
  if(scarred.Count>0){KitText(new Rect(14,y,tw+20,16),"What the cities carry",kitLabel,KitGold);y+=20;foreach(var c in scarred)y+=KitPara(14,y,tw+20,c.name+" remembers "+string.Join(", ",c.scars.Select(s=>LivingCatalog.Scars[s].ToLower()).ToArray())+".",kitSmall,KitIvory)+4;y+=8;}
  var dealings=world.HistoryFor().Take(10).ToList();
  if(dealings.Count>0){KitText(new Rect(14,y,tw+20,16),"Dealings on record",kitLabel,KitGold);y+=20;foreach(var d in dealings)y+=KitPara(14,y,tw+20,"Turn "+d.turn+":  "+d.text,kitSmall,KitIvory)+4;}
  realmMemoryHeight=y+10;GUI.EndScrollView();
  if(KitBack(new Rect(x,a.height-30,220,26),"Open the Chronicle",true))OpenDetails("Chronicle");
 }
}
}
