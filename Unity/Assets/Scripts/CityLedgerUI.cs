using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The Imperial City Ledger (owner brief, 12 Dec 2026, section 3): the Cities screen remade so it answers which cities are
// growing, which need attention and what can be done about it. A fixed title, the realm's totals, shortcuts to the Atlas,
// Gates and colonies and the Military adviser, the cities as cards (or as a compact ledger for a large empire, in any
// order), and the wonders of the world.
// Nothing in the rules changed and nothing the old table did is gone: a city's name opens its screen, each of its two
// lines opens the same list of what it may make, a click chooses and Ctrl-click adds to the queue (World.ChooseProject).
// Every figure is the rules' own: Yield, CityPeople, GrowthTurns, GrowthLimitReason, LineTurns (which, unlike the old
// table, allows for a unit and a building sharing the city's shields), PayReason and MaterialBrief for work that waits,
// Disorder, FearContent, CutOff, and enemy soldiers or raiders only where the player's people can see them.
// Not shown, because the game holds no such figure: a city's "strategic importance", and rivals' progress on a wonder.
public partial class RealmGame {
 static readonly string[] LedgerSorts={"Founded","Name","Size","Growth","Production","Attention"};
 sealed class CityLine{public City c;public int[] y;public int growth,weight;public bool capital;public List<string> issues;public string resources;public long people;}
 internal int ledgerSort;internal bool ledgerCompact;bool ledgerCompactChosen;Vector2 ledgerScroll;float ledgerHeight=300;
 List<CityLine> ledger;World ledgerWorld;int ledgerTurn=-1;float ledgerAt;bool ledgerGateKnown;World.BudgetLines ledgerBudget;
 internal readonly Dictionary<int,Rect> ledgerUnitRects=new Dictionary<int,Rect>(),ledgerBuildingRects=new Dictionary<int,Rect>();internal Rect ledgerFirstOption;
 const int ThreatReach=4;
 // What is truly wrong or pressing at a city, most serious first; weight orders the ledger by need.
 List<string> CityIssues(City c,int[] y,out int weight){
  var list=new List<string>();weight=0;
  if(world.Disorder(c)){list.Add("In disorder");weight+=100;}
  int foes=0,raiders=0;foreach(var u in world.units)if(u.owner>0&&World.Power[u.type]>0&&world.AtWar(0,u.owner)&&world.Distance(c.x,c.y,u.x,u.y)<=ThreatReach&&world.Visible(u.x,u.y))foes++;
  if(world.barbarians&&world.raiders!=null)foreach(var r in world.raiders)if(world.Distance(c.x,c.y,r.x,r.y)<=ThreatReach&&world.Visible(r.x,r.y))raiders++;
  if(foes>0){list.Add(Several(foes,"enemy soldier")+" within "+ThreatReach+" tiles");weight+=90;}if(raiders>0){list.Add(Several(raiders,"raider")+" within "+ThreatReach+" tiles");weight+=70;}
  if(y[0]<0){list.Add("Food "+y[0]+" a turn: the stores are running down");weight+=80;}
  if(c.build<0&&c.buildingProject<0){list.Add("Making nothing");weight+=60;}
  if(c.buildingProject>=0){string pay=world.PayReason(c,c.buildingProject),wait=pay!=""?pay:world.MaterialBrief(c,true);if(pay!=""||wait.StartsWith("Waiting")){list.Add(world.BuildNameFor(0,c.buildingProject)+": "+char.ToLower(wait[0])+wait.Substring(1));weight+=40;}}
  if(c.build>=0){string wait=world.MaterialBrief(c,false);if(wait.StartsWith("Waiting")){list.Add(world.BuildNameFor(0,c.build)+": "+char.ToLower(wait[0])+wait.Substring(1));weight+=40;}}
  if(world.garrisonRules&&world.FearContent(c)<0){list.Add("No soldier near: "+Several(-world.FearContent(c),"citizen")+" fewer content");weight+=30;}
  if(ledgerBudget!=null&&ledgerBudget.cutOff>0&&world.CutOff(c)){list.Add("Not joined to the other cities");weight+=20;}
  if(c.pop>=world.GrowthLimit(c)){string why=world.GrowthLimitReason(c);list.Add(why.StartsWith("Build ")?"At its size limit: b"+why.Substring(1).TrimEnd('.'):why.StartsWith("Maximum")?"At its greatest size":"At its size limit until your scholars learn more");weight+=10;}
  return list;
 }
 // The resources a city is working, by name, and how many more lie in reach unworked (from the rules' own lines).
 string LedgerResources(City c){
  var lines=world.ResourceLines(c);var used=lines.Where(l=>l.Contains(": +")&&!l.Contains("different resources in use")).Select(l=>l.Split(':')[0]).Distinct().ToArray();int idle=lines.Count(l=>l.EndsWith("in reach but not worked"));
  return used.Length==0?(idle>0?Several(idle,"resource")+" in reach, none worked":""):string.Join(", ",used)+(idle>0?"  (+"+idle+" not worked)":"");
 }
 void LedgerRefresh(bool force=false){
  if(!force&&ledger!=null&&ledgerWorld==world&&ledgerTurn==world.turn&&Time.realtimeSinceStartup-ledgerAt<.5f)return;
  ledgerWorld=world;ledgerTurn=world.turn;ledgerAt=Time.realtimeSinceStartup;ledgerBudget=world.BudgetDetail(0);var capital=world.CapitalCity(0);ledger=new List<CityLine>();
  foreach(var c in world.cities)if(c.owner==0){var y=world.Yield(c);int weight;var issues=CityIssues(c,y,out weight);
   ledger.Add(new CityLine{c=c,y=y,growth=world.GrowthTurns(c),weight=weight,issues=issues,capital=capital!=null&&capital.id==c.id,people=world.CityPeople(c),resources=LedgerResources(c)});}
  switch(ledgerSort){
   case 1:ledger=ledger.OrderBy(l=>l.c.name).ToList();break;case 2:ledger=ledger.OrderByDescending(l=>l.c.pop).ThenBy(l=>l.c.id).ToList();break;
   case 3:ledger=ledger.OrderBy(l=>l.growth<0?int.MaxValue:l.growth).ThenBy(l=>l.c.id).ToList();break;case 4:ledger=ledger.OrderByDescending(l=>l.y[1]).ThenBy(l=>l.c.id).ToList();break;
   case 5:ledger=ledger.OrderByDescending(l=>l.weight).ThenBy(l=>l.c.id).ToList();break;default:break;}
  if(!ledgerCompactChosen)ledgerCompact=ledger.Count>6;
  ledgerGateKnown=false;foreach(var t in world.tiles)if(t.gateLink>0&&t.seen&&world.GateExplained(0,t)){ledgerGateKnown=true;break;}
 }
 // One production line of a city in words: what it makes and when, or why it waits, or that nothing is chosen.
 string LedgerLineText(City c,bool building,out bool idle,out float done){
  int current=building?c.buildingProject:c.build;var queue=building?c.buildingQueue:c.queue;idle=current<0;done=0;if(idle)return building?"Choose a building":"Choose a unit";
  int cost=Math.Max(1,world.CostFor(c,current));done=Mathf.Clamp01((building?c.buildingProduction:c.production)/(float)cost);
  string pay=building?world.PayReason(c,current):"",wait=pay!=""?pay:world.MaterialBrief(c,building);bool held=pay!=""||wait.StartsWith("Waiting");
  var turns=world.LineTurns(c,building);string when=held?char.ToLower(wait[0])+wait.Substring(1):turns.Count>0?Several(turns[0],"turn"):"";
  return world.BuildNameFor(0,current)+"   •   "+when+(queue.Count>0?"   •   then "+NamesOf(queue.Select(q=>world.BuildNameFor(0,q)),2):"");
 }
 // Turns a newly chosen item would take on that line as the city stands (a unit and a building under way share its shields).
 int LedgerOptionTurns(City c,int p,bool building){
  int output=Math.Max(1,world.Yield(c)[1]),army=building?0:world.ArmyShields(c,p);bool other=building?c.build>=0:c.buildingProject>=0;int share=output+army;
  if(world.modernRules&&other){int half=output/2;share=Math.Max(1,building?half:output-half+army);}
  int have=!building&&p==c.build?c.production:0;return Math.Max(1,(Math.Max(1,world.CostFor(c,p)-have)+share-1)/share);
 }
 bool LedgerLineButton(Rect r,City c,bool building,bool open){
  bool idle;float done;string text=LedgerLineText(c,building,out idle,out done);bool over=KitOver(r);
  KitBox(r,open?KitHex(0x38696D,.5f):over?KitSurface:KitHex(0x081421,.75f),open?KitActiveEdge:idle?KitWarn:over?KitEdgeLit:KitEdge);
  KitText(new Rect(r.x+8,r.y,62,r.height),building?"Building":"Unit",kitLabel,KitGold);KitText(new Rect(r.x+74,r.y,r.width-74-22,r.height),text,kitLine,idle?KitWarn:KitIvory,10);
  if(!idle&&done>0)Fill(new Rect(r.x+1,r.yMax-3,(r.width-2)*done,2),KitGood);KitArrow(new Rect(r.xMax-15,r.center.y-5,7,10),false,over||open?KitGold:KitHex(0xC7A76C,.6f));
  return KitClick(r);
 }
 void LedgerToggle(City c,bool building){bool open=citiesPick==c.id&&citiesPickBuilding==building;citiesPick=open?-1:c.id;citiesPickBuilding=building;}
 // The list of what a line may make, as the old table gave it; a click chooses, Ctrl-click adds to the queue.
 float LedgerPicker(float x,float y,float w,City c){
  bool building=citiesPickBuilding;int current=building?c.buildingProject:c.build;var queue=building?c.buildingQueue:c.queue;
  var options=(building?World.BuildingIds:Enumerable.Range(0,World.UnitNames.Length).Select(World.UnitBuild).ToArray()).Where(p=>world.TechAllows(c,p)&&world.BuildReason(c,p)==""&&!(building&&(p==current||queue.Contains(p)))).ToList();
  float top=y;KitText(new Rect(x,y,w,20),options.Count==0?(building?"Nothing more can be built here yet.":"No unit can be trained here just now."):"Click to make it now. Hold Ctrl and click to add it to the queue instead.",kitLine,KitMuted);y+=24;
  float cw=(w-3*8)/4f;ledgerFirstOption=default(Rect);
  for(int i=0;i<options.Count;i++){int p=options[i];var r=new Rect(x+(i%4)*(cw+8),y+(i/4)*34,cw,30);if(i==0)ledgerFirstOption=r;
   if(KitPrimary(r,world.BuildNameFor(0,p)+"  ("+Several(LedgerOptionTurns(c,p,building),"turn")+")")){bool ok=world.ChooseProject(c,p,Event.current.control);status=ok?c.name+" will make "+world.BuildNameFor(0,p)+".":"That could not be added.";citiesPick=-1;ledgerAt=0;GUIUtility.ExitGUI();}}
  y+=((options.Count+3)/4)*34+6;return y-top;
 }
 // The Gates & Colonies shortcut would give other worlds away, so it waits until the player has found one: another world seen,
 // a colony held, or a gateway whose seal has been read or seen open. Worked out once a turn (seeing a world scans its tiles).
 int gatesShownTurn=-1;bool gatesShownNow;World gatesShownWorld;
 bool GatesShortcutShown(){if(world==null||!world.HasRealms)return false;  if(gatesShownWorld==world&&gatesShownTurn==world.turn)return gatesShownNow;
  bool yes=world.ColoniesOf(0).Count>0||KnownRealms().Count>1;
  if(!yes&&world.gatesFound!=null)foreach(int i in world.gatesFound)if(i>=0&&i<world.tiles.Length&&world.GateExplained(0,world.tiles[i])){yes=true;break;}
  gatesShownWorld=world;gatesShownTurn=world.turn;gatesShownNow=yes;return yes;}
 void DrawCityLedger(){
  KitStyles();LedgerRefresh();var n=world.nations[0];
  RealmFrame(new Rect(24,60,1232,724),1f,false,false,true);
  KitText(new Rect(54,72,760,40),"Imperial City Ledger",kitTitle,KitGold);
  KitText(new Rect(56,110,900,20),world.NationName(0)+"   •   "+TechnologyCatalog.EraNames[world.Era(0)]+"   •   Turn "+world.turn,kitLine,KitMuted);
  if(KitBack(new Rect(1146,80,82,28))){detailsScreen="";GUI.FocusControl(null);GUIUtility.ExitGUI();}
  var body=new Rect(52,140,1176,630);GUI.BeginGroup(body);
  // The realm's totals, and the ways out to the wider administration.
  float tw=132;long urban=ledger.Sum(l=>l.people);int food=ledger.Sum(l=>l.y[0]),goods=ledger.Sum(l=>l.y[1]);
  KitTile(new Rect(0,0,tw,76),3,"Settlements",ledger.Count.ToString(),ledger.Count==0?"none founded":"under your rule",KitMuted,null,false);
  KitTile(new Rect(tw+8,0,tw,76),37,"Townsfolk",urban.ToString("N0"),"in the cities",KitMuted,null,false);
  KitTile(new Rect(2*(tw+8),0,tw,76),16,"Food",Signed(food),"a turn to spare",food<0?KitBad:food==0?KitWarn:KitGood,null,false);
  KitTile(new Rect(3*(tw+8),0,tw,76),17,"Production",goods.ToString("N0"),"shields a turn",KitMuted,null,false);
  float sx=4*(tw+8)+8,sw=(body.width-sx-16)/3f;
  // The three ways out share one size of name, set so the longest is whole.
  {int keepName=kitName.fontSize;kitName.fontSize=15;
   bool gatesShown=GatesShortcutShown();bool atlas=KitRow(new Rect(sx,0,sw,76),Icon(5),"World Atlas","Realms and maps"),gates=gatesShown&&KitRow(new Rect(sx+sw+8,0,sw,76),Icon(18),"Gates & Colonies","Other worlds"),army=KitRow(new Rect(sx+(gatesShown?2:1)*(sw+8),0,sw,76),Icon(4),"Military Adviser","Forces and units");
   kitName.fontSize=keepName;if(atlas)OpenDetails("Atlas");if(gates)OpenDetails("Dimensions");if(army)OpenDetails("Military");}
  // The order of the list, and its two forms.
  KitText(new Rect(0,88,70,24),"Order by",kitLabel,KitGold);
  for(int i=0;i<LedgerSorts.Length;i++)if(KitChip(new Rect(72+i*100,88,94,24),LedgerSorts[i],ledgerSort==i)){ledgerSort=i;LedgerRefresh(true);}
  if(KitChip(new Rect(body.width-242,88,104,24),"Cards",!ledgerCompact)){ledgerCompact=false;ledgerCompactChosen=true;}if(KitChip(new Rect(body.width-132,88,132,24),"Compact ledger",ledgerCompact)){ledgerCompact=true;ledgerCompactChosen=true;}
  // The cities.
  float listTop=120,listH=body.height-listTop-150,w=body.width-18;var view=new Rect(0,listTop,body.width,listH);
  if(ledger.Count==0){KitBox(view,KitPanel,KitEdge);KitText(new Rect(16,listTop+14,body.width-32,60),"No city has been founded yet. Select your Settler on the map and found one.",kitBody,KitMuted);}
  else{
   if(ledgerCompact){float hy=listTop;KitText(new Rect(10,hy,200,18),"City",kitLabel,KitGold);KitText(new Rect(214,hy,50,18),"Size",kitLabel,KitGold);KitText(new Rect(264,hy,60,18),"Food",kitLabel,KitGold);KitText(new Rect(324,hy,60,18),"Shields",kitLabel,KitGold);KitText(new Rect(388,hy,110,18),"Next citizen",kitLabel,KitGold);KitText(new Rect(506,hy,300,18),"Unit",kitLabel,KitGold);KitText(new Rect(816,hy,300,18),"Building",kitLabel,KitGold);view=new Rect(0,listTop+20,body.width,listH-20);}
   ledgerUnitRects.Clear();ledgerBuildingRects.Clear();
   ledgerScroll=GUI.BeginScrollView(view,ledgerScroll,new Rect(0,0,w,Mathf.Max(view.height,ledgerHeight)));float y=0;
   foreach(var l in ledger){
    var c=l.c;bool openUnit=citiesPick==c.id&&!citiesPickBuilding,openBuilding=citiesPick==c.id&&citiesPickBuilding;Rect unitRect,buildingRect;
    if(ledgerCompact){
     var r=new Rect(0,y,w,34);KitBox(r,KitPanel,l.weight>=60?KitHex(0xAD5956,.8f):KitEdge);var name=new Rect(1,y+1,208,32);if(KitOver(name))Fill(name,KitSurface);if(l.capital)DrawIcon(15,new Rect(8,y+8,18,18));
     KitText(new Rect(l.capital?30:10,y,208-(l.capital?30:10),34),c.name,kitName,KitIvory,10);if(KitClick(name))OpenCity(c);
     KitText(new Rect(214,y,50,34),c.pop.ToString(),kitLine,KitIvory);KitText(new Rect(264,y,60,34),Signed(l.y[0]),kitLine,l.y[0]<0?KitBad:KitGood);KitText(new Rect(324,y,60,34),l.y[1].ToString(),kitLine,KitIvory);
     KitText(new Rect(388,y,112,34),l.growth<0?"not growing":Several(l.growth,"turn"),kitLine,l.growth<0?KitWarn:KitIvory);
     unitRect=new Rect(506,y+3,302,28);buildingRect=new Rect(816,y+3,w-816-8,28);y+=38;
    }else{
     var r=new Rect(0,y,w,104);KitBox(r,KitPanel,l.weight>=60?KitHex(0xAD5956,.8f):KitEdge);
     // Who and how big; the name opens the city.
     var name=new Rect(1,y+1,262,102);bool over=KitOver(name);if(over)Fill(name,KitSurface);DrawIcon(l.capital?15:3,new Rect(12,y+12,30,30));
     KitText(new Rect(50,y+8,190,28),c.name,kitName,KitIvory,10);KitArrow(new Rect(246,y+17,7,10),false,over?KitGold:KitHex(0xC7A76C,.6f));
     KitText(new Rect(12,y+46,244,20),(l.capital?"Capital   •   ":"")+"Size "+c.pop+"   •   "+World.PeopleText(l.people),kitLine,KitMuted);
     KitText(new Rect(12,y+70,244,22),l.growth<0?(l.y[0]<0?"Shrinking":"Not growing"):"Size "+(c.pop+1)+" in "+Several(l.growth,"turn"),kitLine,l.growth<0?KitWarn:KitGood);if(KitClick(name))OpenCity(c);
     // What it yields, its mood and what it has.
     float x=276;int[] icons={16,17,10,9};for(int k=0;k<4;k++){DrawIcon(icons[k],new Rect(x+k*56,y+10,18,18));KitText(new Rect(x+k*56+21,y+8,34,22),k==0?Signed(l.y[0]):l.y[k].ToString(),kitLine,k==0&&l.y[0]<0?KitBad:KitIvory);}
     int content=world.ContentCitizens(c),unhappy=world.UnhappyCitizens(c);bool riot=world.Disorder(c);
     KitText(new Rect(x,y+40,226,20),riot?"In disorder":content+" content, "+unhappy+" unhappy",kitLine,riot?KitBad:unhappy>content?KitWarn:KitGood);
     KitText(new Rect(x,y+66,226,26),l.resources==""?"No resources in use":l.resources,kitLine,KitMuted,9);
     // What needs attention.
     float ix=514;if(l.issues.Count==0)KitText(new Rect(ix,y+8,250,22),"Nothing needs attention",kitLine,KitMuted);
     for(int k=0;k<Math.Min(4,l.issues.Count);k++){Fill(new Rect(ix,y+15+k*22,5,5),k==0&&l.weight>=60?KitBad:KitWarn);KitText(new Rect(ix+12,y+7+k*22,240,22),k==3&&l.issues.Count>4?"and "+(l.issues.Count-3)+" more":l.issues[k],kitLine,KitIvory,9);}
     unitRect=new Rect(776,y+9,w-776-10,40);buildingRect=new Rect(776,y+55,w-776-10,40);y+=110;
    }
    ledgerUnitRects[c.id]=unitRect;ledgerBuildingRects[c.id]=buildingRect;
    if(LedgerLineButton(unitRect,c,false,openUnit))LedgerToggle(c,false);if(LedgerLineButton(buildingRect,c,true,openBuilding))LedgerToggle(c,true);
    if(citiesPick==c.id)y+=LedgerPicker(22,y,w-44,c)+4;
   }
   ledgerHeight=y;GUI.EndScrollView();
  }
  // The wonders of the world.
  float wy=body.height-140;KitHeading(new Rect(0,wy,body.width,24),"World Wonders");var wonders=World.BuildingIds.Where(World.IsWonder).ToList();float ww=(body.width-(wonders.Count-1)*8)/Math.Max(1,wonders.Count);
  for(int i=0;i<wonders.Count;i++)DrawWonderCard(new Rect(i*(ww+8),wy+30,ww,110),wonders[i]);
  GUI.EndGroup();
 }
 string WonderEffect(int id){
  switch(id){case 60:return "+3 science in every city of the realm that holds it.";case 61:return "+2 content in every city of the realm that holds it.";case 62:return "+3 gold in every city of the realm that holds it.";case 63:return "Units trained or raised by the realm that holds it begin with a promotion.";
   case World.GateKeyWonder:return ledgerGateKnown?"Opens the nearest sealed gateway within "+World.GateKeyRange+" tiles of its city.":"Needs an ancient place nearby. Its purpose is not yet known.";default:return "";}
 }
 void DrawWonderCard(Rect r,int id){
  var done=world.cities.Find(c=>world.HasBuilding(c,id));var own=world.cities.Where(c=>c.owner==0).ToList();string state;Color tone;bool ours=done!=null&&done.owner==0;
  if(done!=null){bool seen=world.Visible(done.x,done.y),met=done.owner<world.met.Length&&world.met[done.owner];state=ours?"Completed in "+done.name:seen?"Completed in "+done.name+(met?" — "+world.NationName(done.owner):""):"Completed in a distant city";tone=ours?KitGood:KitMuted;}
  else{var making=own.FirstOrDefault(c=>c.buildingProject==id);var queued=own.FirstOrDefault(c=>c.buildingQueue.Contains(id));var can=own.FirstOrDefault(c=>world.TechAllows(c,id)&&world.BuildReason(c,id)=="");
   if(making!=null){var t=world.LineTurns(making,true);string pay=world.PayReason(making,id),wait=pay!=""?pay:world.MaterialBrief(making,true);bool held=pay!=""||wait.StartsWith("Waiting");state="Under way in "+making.name+(held?": "+char.ToLower(wait[0])+wait.Substring(1):t.Count>0?": "+Several(t[0],"turn"):"");tone=KitWarn;}
   else if(queued!=null){state="Waiting in "+queued.name+"'s queue";tone=KitWarn;}
   else if(can!=null){state="Can be begun in "+can.name;tone=KitIvory;}
   else{int i=Array.IndexOf(World.BuildingIds,id);int tech=i>=0?World.BuildingTech[i]:-1;bool knows=tech<0||world.nations[0].tech[tech];var cap=world.CapitalCity(0);string why=cap==null?"No city yet":knows?world.BuildReason(cap,id):"Needs "+World.TechNames[tech];
    state=why==""?"Cannot be begun yet":why;tone=KitMuted;}}
  KitBox(r,ours?KitHex(0x38696D,.35f):KitPanel,ours?KitActiveEdge:KitEdge);
  KitText(new Rect(r.x+10,r.y+6,r.width-(ours?40:20),24),World.BuildName(id),kitName,done!=null&&!ours?KitMuted:KitIvory,10);if(ours)KitTick(new Rect(r.xMax-26,r.y+9,16,14),KitIvory);
  KitText(new Rect(r.x+10,r.y+32,r.width-20,42),WonderEffect(id),kitSmall,KitMuted,9);KitText(new Rect(r.x+10,r.yMax-28,r.width-20,22),state,kitLine,tone,9);
 }
}
}
