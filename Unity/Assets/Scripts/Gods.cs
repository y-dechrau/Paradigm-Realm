using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Gods as living powers, stage 1a: your patron's favour (owner request, 3 Dec 2026; Design/GODS-DESIGN-2026-12-03.md).
// The pantheon a civilisation chose becomes its patron god. The god notices deeds: favour (-100..100) rises with what it values
// and falls with what offends it. The player sees a mood (Wrathful, Displeased, Watchful, Pleased, Blessed), never the number.
//  - Drift goes one way: favour above Watchful fades by 1 a turn back to 19 without fresh deeds; displeasure never fades by
//    itself, so a god's anger always has a cause (the named grievance: "since Ashford starved, turn 41").
//  - Every 10 turns (offset by civilisation) the god reviews: Pleased or Blessed may bring a boon, Displeased or Wrathful may
//    bring wrath. Each lasts 10 turns, is local and temporary, and destroys nothing.
//  - An offering makes amends: it lifts favour one band (to the bottom of the band above) and never above Watchful, once per
//    review, for three times the average faith income of the last 10 turns (at least 30 per era reached).
// Switched by World.gods: on only in a private test build started with -gods (RealmGame.GodsTest) and in the saves it makes.
// Older saves and the public build load with it off and nothing changes. Every number is in GodRules; the text the player
// reads is written from the same table, so the two cannot disagree.
[Serializable] public class NationGod {
 public int owner,favour,grievanceTurn=-1,effect,effectTurns,lastOffering=-99,lastTechs=-1,lastCapital=-1,lastRealms=-1,lastTechTurn,boons,wraths,offerings;
 public string grievance="";public int[] faithHistory=new int[GodRules.Review];public List<int> struck=new List<int>();public int bonus;
}
public static class GodRules {
 public const int Review=10,EffectTurns=10,DriftFloor=19,Drift=1,OfferingPerEra=30,OfferingTurnsOfIncome=3;
 public const int PleasedChance=25,BlessedChance=60,DispleasedChance=25,WrathfulChance=60;
 public static readonly string[] Moods={"Wrathful","Displeased","Watchful","Pleased","Blessed"};
 public static int Mood(int favour){return favour<=-60?0:favour<=-20?1:favour<=19?2:favour<=59?3:4;}
 // The patrons, in pantheon order (ReligionCatalog.PantheonNames): Harvest Mother, Forge God, God of Trade, Oracle,
 // Ancestor Spirits, Festival Gods.
 public static readonly string[] They={"She","He","He","She","They","They"},Them={"her","him","him","her","them","them"};
 // Deeds (per event unless "a turn").
 public const int Grew=3,FarmBuilt=2,FarmsKept=1,Starved=-4,FarmPillaged=-3;
 public const int Wonder=10,Improved=2,MinesKept=1,WonderLost=-8,Idle=-1;
 public const int Signed=4,CaravanTurn=1,CaravanCap=3,BrokeWord=-12;
 public const int Learned=4,Discovered=5,NoTechTurns=15,NoTech=-6;
 public const int OldCityAge=50,OldCityTurn=1,OldCityCap=3,CityLost=-12,CapitalMoved=-8,TendedAge=20,Tended=2;
 public const int CapitalCalm=1,CapitalUnrest=-3,StarvedAnywhere=-2,CapitalBuilt=2;
 public static readonly string[] Wants={
  "growing cities and full fields: a city that grows (+"+Grew+"), a new farm (+"+FarmBuilt+"), two farms for every city (+"+FarmsKept+" a turn)",
  "wonders and working land: a wonder (+"+Wonder+"), any farm, mine or camp finished (+"+Improved+"), a mine for every city (+"+MinesKept+" a turn)",
  "trade and kept bargains: an agreement signed (+"+Signed+"), each caravan on the road (+"+CaravanTurn+" a turn, at most "+CaravanCap+")",
  "knowledge and discovery: a technology (+"+Learned+"), a new world reached (+"+Discovered+")",
  "old cities held and tended: each city of "+OldCityAge+" turns or more (+"+OldCityTurn+" a turn, at most "+OldCityCap+"), a building in a city of "+TendedAge+" turns or more (+"+Tended+")",
  "a glad capital: more content than unhappy citizens there (+"+CapitalCalm+" a turn), a building finished in the capital (+"+CapitalBuilt+")"};
 public static readonly string[] Hates={
  "a city starving ("+Starved+"), a farm pillaged ("+FarmPillaged+")",
  "a wonder lost to a rival ("+WonderLost+"), a city with nothing to build ("+Idle+" a turn)",
  "an agreement broken by you ("+BrokeWord+")",
  Math.Abs(NoTech)+" favour lost for every "+NoTechTurns+" turns without a new technology",
  "a city lost ("+CityLost+"), the capital moved ("+CapitalMoved+")",
  "unrest in the capital ("+CapitalUnrest+" a turn), starvation anywhere ("+StarvedAnywhere+")"};
 public static readonly string[] Mends={"let a city grow, or work a new farm","finish a farm, mine or camp","sign an agreement, or send a caravan","learn a technology","finish a building in an old city","finish a building in the capital, or calm it"};
 public static readonly string[] BoonNames={"Years of plenty","The forge burns hot","Fair winds","A true prophecy","The dead stand watch","A great feast"};
 public static readonly string[] BoonTexts={"+1 food in every city","+2 production in every city building a wonder","+2 gold in the capital for each caravan","the research under way gains a quarter of its cost","+1 content in every city of 30 turns or more","+2 content in the capital and +1 in every other city"};
 public static readonly string[] WrathNames={"Blight","Cold forges","A market panic","Clouded sight","Restless dead","The feast days lapse"};
 public static readonly string[] WrathTexts={"-1 food in the two largest cities","-1 production in the two cities with the most mines","-1 gold in every city","-1 science in the capital","-1 content in the oldest city","-1 content in every city"};
}
public partial class World {
 public bool gods;
 public List<NationGod> godStates=new List<NationGod>();
 [NonSerialized] Dictionary<int,NationGod> godIndex;[NonSerialized] int godIndexCount=-1;
 public bool GodsOn(int owner){return gods&&owner>=0&&owner<civCount&&nations[owner].pantheon>=0&&nations[owner].pantheon<ReligionCatalog.PantheonNames.Length;}
 public NationGod GodOf(int owner){if(godStates==null)godStates=new List<NationGod>();if(godIndex==null||godIndexCount!=godStates.Count){godIndex=new Dictionary<int,NationGod>();foreach(var g in godStates)godIndex[g.owner]=g;godIndexCount=godStates.Count;}
  NationGod s;if(!godIndex.TryGetValue(owner,out s)){s=new NationGod{owner=owner,lastTechTurn=turn};godStates.Add(s);}if(s.faithHistory==null||s.faithHistory.Length!=GodRules.Review)s.faithHistory=new int[GodRules.Review];if(s.struck==null)s.struck=new List<int>();if(s.grievance==null)s.grievance="";return s;}
 public string GodName(int owner){return ReligionCatalog.PantheonNames[nations[owner].pantheon];}
 public string GodMood(int owner){return GodRules.Moods[GodRules.Mood(GodOf(owner).favour)];}
 // ---- Favour ----
 // Every change to favour goes through here, so a change of mood is told once, and a grievance remembers its cause.
 void Favour(int owner,int by,string cause,City at=null){
  if(!GodsOn(owner)||by==0)return;var g=GodOf(owner);int before=GodRules.Mood(g.favour);g.favour=Math.Max(-100,Math.Min(100,g.favour+by));int after=GodRules.Mood(g.favour);
  if(by<0&&cause!=""&&g.favour<=-20&&(g.grievance==""||before>=2||-by>=4)){g.grievance=cause;g.grievanceTurn=turn;}
  if(g.favour>-20)g.grievance="";
  if(after!=before&&owner==0)Note(GodName(0)+" is now "+GodRules.Moods[after]+(after<before&&cause!=""?": "+cause:"")+".");}
 // ---- Deeds the game tells the gods about (hooks; each does nothing unless the patron cares) ----
 public void GodCityGrew(City c){if(GodsOn(c.owner)&&nations[c.owner].pantheon==0)Favour(c.owner,GodRules.Grew,"",c);}
 public void GodCityStarved(City c){if(!GodsOn(c.owner))return;int p=nations[c.owner].pantheon;if(p==0)Favour(c.owner,GodRules.Starved,c.name+" starved",c);else if(p==5)Favour(c.owner,GodRules.StarvedAnywhere,c.name+" starved",c);}
 public void GodImproved(int owner,int job){if(!GodsOn(owner))return;int p=nations[owner].pantheon;if(p==0&&job==2)Favour(owner,GodRules.FarmBuilt,"");else if(p==1&&(job==2||job==3||job==CampJob))Favour(owner,GodRules.Improved,"");}
 public void GodPillaged(Tile t){if(t==null||!t.farm||!GodsOn(t.owner)||nations[t.owner].pantheon!=0)return;var c=cities.Where(a=>a.owner==t.owner).OrderBy(a=>Distance(a.x,a.y,t.x,t.y)).FirstOrDefault();Favour(t.owner,GodRules.FarmPillaged,"a farm"+(c!=null?" near "+c.name:"")+" was pillaged",c);}
 public void GodBuilt(City c,int b){if(!GodsOn(c.owner))return;int p=nations[c.owner].pantheon;
  if(p==1&&IsWonder(b))Favour(c.owner,GodRules.Wonder,"",c);
  else if(p==4&&c.age>=GodRules.TendedAge)Favour(c.owner,GodRules.Tended,"",c);
  else if(p==5&&nations[c.owner].capital==c.id)Favour(c.owner,GodRules.CapitalBuilt,"",c);}
 public void GodWonderLost(City c){if(GodsOn(c.owner)&&nations[c.owner].pantheon==1)Favour(c.owner,GodRules.WonderLost,"a wonder was lost to a rival at "+c.name,c);}
 public void GodSigned(int owner){if(GodsOn(owner)&&nations[owner].pantheon==2)Favour(owner,GodRules.Signed,"");}
 public void GodBrokeWord(int owner,int other){if(GodsOn(owner)&&nations[owner].pantheon==2)Favour(owner,GodRules.BrokeWord,"you broke an agreement with "+NationName(other));}
 public void GodCityLost(int owner,City c){if(GodsOn(owner)&&nations[owner].pantheon==4)Favour(owner,GodRules.CityLost,c.name+" was lost",c);}
 // ---- The turn ----
 public void GodsTurn(){if(!gods)return;for(int o=0;o<civCount;o++)if(GodsOn(o)&&cities.Any(c=>c.owner==o))GodTurn(o);}
 void GodTurn(int o){
  var g=GodOf(o);var n=nations[o];int p=n.pantheon;var mine=cities.Where(c=>c.owner==o).ToList();
  g.faithHistory[turn%GodRules.Review]=FaithPerTurn(o);
  int techs=n.tech==null?0:n.tech.Count(a=>a);if(g.lastTechs<0){g.lastTechs=techs;g.lastTechTurn=turn;}
  var capital=mine.FirstOrDefault(c=>c.id==n.capital);
  switch(p){
   case 0:{int farms=tiles.Count(t=>t.owner==o&&t.farm);if(farms>=2*mine.Count)Favour(o,GodRules.FarmsKept,"");break;}
   case 1:{int mines=tiles.Count(t=>t.owner==o&&t.mine);if(mines>=mine.Count)Favour(o,GodRules.MinesKept,"");var idle=mine.FirstOrDefault(c=>c.build<0&&c.buildingProject<0);if(idle!=null)Favour(o,GodRules.Idle,idle.name+" was left with nothing to build",idle);break;}
   case 2:{int caravans=units.Count(u=>u.owner==o&&u.type==11);if(caravans>0)Favour(o,Math.Min(GodRules.CaravanCap,caravans)*GodRules.CaravanTurn,"");break;}
   case 3:{if(techs>g.lastTechs)Favour(o,(techs-g.lastTechs)*GodRules.Learned,"");if(techs>g.lastTechs)g.lastTechTurn=turn;else if(turn-g.lastTechTurn>=GodRules.NoTechTurns){Favour(o,GodRules.NoTech,GodRules.NoTechTurns+" turns passed without a new technology");g.lastTechTurn=turn;}break;}
   case 4:{int old=mine.Count(c=>c.age>=GodRules.OldCityAge);if(old>0)Favour(o,Math.Min(GodRules.OldCityCap,old)*GodRules.OldCityTurn,"");if(g.lastCapital>=0&&n.capital!=g.lastCapital&&cities.Any(c=>c.id==g.lastCapital&&c.owner==o))Favour(o,GodRules.CapitalMoved,"the capital was moved",capital);break;}
   case 5:{if(capital!=null){if(Disorder(capital))Favour(o,GodRules.CapitalUnrest,"unrest in "+capital.name,capital);else if(ContentCitizens(capital)>UnhappyCitizens(capital))Favour(o,GodRules.CapitalCalm,"");}break;}
  }
  g.lastTechs=techs;g.lastCapital=n.capital;
  // Blessings fade without fresh deeds; displeasure does not.
  if(g.favour>GodRules.DriftFloor)g.favour=Math.Max(GodRules.DriftFloor,g.favour-GodRules.Drift);
  if(g.effectTurns>0&&--g.effectTurns==0){if(o==0)Note((g.effect>0?GodRules.BoonNames[p]:GodRules.WrathNames[p])+" is over.");g.effect=0;g.struck.Clear();}
  if((turn+o)%GodRules.Review==0)GodReview(o,g,mine);
  if(o!=0&&GodRules.Mood(g.favour)<=1&&OfferingReason(o)=="")MakeOffering(o);}
 void GodReview(int o,NationGod g,List<City> mine){
  int p=nations[o].pantheon;
  if(p==3){int realms=0;for(int r=1;r<=RealmsHere;r++)if(RealmDiscovered(o,r))realms++;if(g.lastRealms>=0&&realms>g.lastRealms)Favour(o,(realms-g.lastRealms)*GodRules.Discovered,"");g.lastRealms=realms;}
  int mood=GodRules.Mood(g.favour);int chance=mood==4?GodRules.BlessedChance:mood==3?GodRules.PleasedChance:mood==1?GodRules.DispleasedChance:mood==0?GodRules.WrathfulChance:0;
  if(chance==0||g.effectTurns>0)return;var rnd=new Random(seed+turn*31+o*7919);if(rnd.Next(100)>=chance)return;
  g.effect=mood>=3?1:-1;g.effectTurns=GodRules.EffectTurns;g.struck.Clear();g.bonus=0;
  if(g.effect>0){g.boons++;
   if(p==2)g.bonus=2*units.Count(u=>u.owner==o&&u.type==11);
   if(p==3){var n=nations[o];if(n.research>=0&&n.progress!=null&&n.research<n.progress.Length)n.progress[n.research]+=ResearchCost(n.research,o)/4;}}
  else{g.wraths++;
   if(p==0)g.struck.AddRange(mine.OrderByDescending(c=>c.pop).ThenBy(c=>c.id).Take(2).Select(c=>c.id));
   if(p==1)g.struck.AddRange(mine.OrderByDescending(c=>tiles.Count(t=>t.owner==o&&t.mine&&Distance(t.x,t.y,c.x,c.y)<=3)).ThenBy(c=>c.id).Take(2).Select(c=>c.id));
   if(p==4)g.struck.AddRange(mine.OrderByDescending(c=>c.age).ThenBy(c=>c.id).Take(1).Select(c=>c.id));}
  if(o==0)Note("Your priests report: "+GodName(0)+" is "+GodRules.Moods[mood]+". "+(g.effect>0?GodRules.BoonNames[p]+": "+GodRules.BoonTexts[p]:GodRules.WrathNames[p]+": "+GodRules.WrathTexts[p])+", for "+GodRules.EffectTurns+" turns.");}
 // ---- What the god's mood does to a city (Religion.cs adds these) ----
 void GodYields(City c,ref int f,ref int p,ref int s,ref int g){
  if(!GodsOn(c.owner))return;var st=GodOf(c.owner);if(st.effectTurns<=0||st.effect==0)return;int pan=nations[c.owner].pantheon;bool capital=nations[c.owner].capital==c.id;
  if(st.effect>0){if(pan==0)f++;else if(pan==1&&c.buildingProject>=0&&IsWonder(c.buildingProject))p+=2;else if(pan==2&&capital)g+=st.bonus;}
  else{if(pan==0&&st.struck.Contains(c.id))f--;else if(pan==1&&st.struck.Contains(c.id))p--;else if(pan==2)g--;else if(pan==3&&capital)s--;}}
 int GodContent(City c){
  if(!GodsOn(c.owner))return 0;var st=GodOf(c.owner);if(st.effectTurns<=0||st.effect==0)return 0;int pan=nations[c.owner].pantheon;bool capital=nations[c.owner].capital==c.id;
  if(st.effect>0){if(pan==4&&c.age>=30)return 1;if(pan==5)return capital?2:1;}
  else{if(pan==4&&st.struck.Contains(c.id))return -1;if(pan==5)return -1;}
  return 0;}
 // ---- Offerings ----
 public int OfferingPrice(int owner){var g=GodOf(owner);int sum=0,n=0;for(int k=0;k<g.faithHistory.Length;k++)if(g.faithHistory[k]>0){sum+=g.faithHistory[k];n++;}
  int average=n==0?FaithPerTurn(owner):(int)Math.Round(sum/(double)n);return Math.Max(GodRules.OfferingPerEra*(Era(owner)+1),GodRules.OfferingTurnsOfIncome*average);}
 public string OfferingReason(int owner){if(!GodsOn(owner))return "No patron.";var g=GodOf(owner);if(GodRules.Mood(g.favour)>=2)return "Offerings only make amends: earn a blessing with deeds.";
  if(turn-g.lastOffering<GodRules.Review)return "One offering every "+GodRules.Review+" turns (next on turn "+(g.lastOffering+GodRules.Review)+").";
  int price=OfferingPrice(owner);return nations[owner].faith<price?"Needs "+price+" faith ("+nations[owner].faith+" now).":"";}
 public string OfferingLabel(int owner){int mood=GodRules.Mood(GodOf(owner).favour);return "Offer "+OfferingPrice(owner)+" faith: "+(mood==0?"ease to Displeased":"restore Watchful");}
 public bool MakeOffering(int owner){if(OfferingReason(owner)!="")return false;var g=GodOf(owner);int price=OfferingPrice(owner);nations[owner].faith-=price;g.lastOffering=turn;g.offerings++;
  Favour(owner,(g.favour<=-60?-59:-19)-g.favour,"");return true;}
 // ---- The line on the Religion page ----
 public string GodLine(int owner){var g=GodOf(owner);int p=nations[owner].pantheon;string mood=GodRules.Moods[GodRules.Mood(g.favour)];
  string line=GodName(owner)+" is "+mood+(g.grievance!=""&&g.favour<=-20?" since "+g.grievance+" (turn "+g.grievanceTurn+")":"")+".";
  if(g.effectTurns>0&&g.effect!=0)line+="  "+(g.effect>0?GodRules.BoonNames[p]+": "+GodRules.BoonTexts[p]:GodRules.WrathNames[p]+": "+GodRules.WrathTexts[p])+" ("+g.effectTurns+" turns left).";
  return line;}
 public string GodNeeds(int owner){int p=nations[owner].pantheon;var mood=GodRules.Mood(GodOf(owner).favour);
  return GodRules.They[p]+" "+(p>=4?"want ":"wants ")+GodRules.Wants[p]+". Angered by "+GodRules.Hates[p]+"."+(mood<=1?" To mend it: "+GodRules.Mends[p]+".":"");}
 // A small world for the hand-played test (Design/GODS-DESIGN-2026-12-03.md, "How stage 1a is tested"): the capital has just
 // reached size 2, so a Settler can be built, the Harvest Mother is the patron, and the best unclaimed river site nearby is
 // marked by a Scout standing on it.
 public static World GodsScenario(int seed=4410){
  var w=World.New(seed,"Harvest Test",0,1,1,0,1,2,3,hex:true,natives:false,rations:true);w.lifeways=true;w.gods=true;
  var cap=w.Found(w.units.First(u=>u.owner==0&&u.type==0));cap.pop=2;cap.food=0;
  w.nations[0].pantheon=0;w.nations[0].faith=20;var g=w.GodOf(0);g.lastTechs=w.nations[0].tech.Count(a=>a);g.lastTechTurn=w.turn;
  var site=w.tiles.Where(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!IsImpassable(t.terrain)&&t.owner<0&&w.Distance(t.x,t.y,cap.x,cap.y)>=4&&w.Distance(t.x,t.y,cap.x,cap.y)<=7).OrderByDescending(t=>w.NearRiver(t)?1:0)/* by a river where the land has one near (14 Dec 2026: the new geography may not) */.ThenBy(t=>w.Distance(t.x,t.y,cap.x,cap.y)).ThenBy(t=>t.y*w.Width+t.x).FirstOrDefault();
  if(site!=null){var scout=w.units.FirstOrDefault(u=>u.owner==0&&u.type==3);if(scout!=null){scout.x=site.x;scout.y=site.y;}else w.Add(0,3,site.x,site.y);}
  for(int o=1;o<w.civCount;o++)if(w.nations[o].pantheon<0)w.nations[o].pantheon=o%ReligionCatalog.PantheonNames.Length;
  w.Reveal();return w;}
}
}
