using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Owner requests, 8 Nov 2026: a city says why citizens are unhappy and what can be done (MoodReport), and a city can be left to
// manage itself (City.autoManage, AutoManageCities): it sets its own focus, keeps order with entertainers, picks buildings, and
// trains a unit only when the unit's upkeep and rations leave gold and food at zero or above.
public partial class World {
 // Each line is a reason with its effect on the number of content citizens the city can hold (ContentSlots).
 public List<KeyValuePair<string,int>> MoodReasons(City c){
  var n=nations[c.owner];var list=new List<KeyValuePair<string,int>>();
  Action<string,int> add=(text,v)=>{if(v!=0)list.Add(new KeyValuePair<string,int>(text,v));};
  add("Every city holds this many content citizens",BaseContent);
  add("Empire's food: "+(n.foodState>0?"well fed":"hungry"),n.foodState>0?1:n.foodState<0?-1:0);
  add("Not joined to your capital by road, river or sea",modernRules&&CutOff(c)?-1:0);
  add("The ruler and the city's memories",LivingContent(c));
  add("Edicts",EdictContent(c.owner));add("The realm is changing how it is governed",StatecraftContent(c.owner));add("Technologies",MinorContent(c.owner));add("Faith",ReligionContent(c));add("Traditions",WayContent(c));add("Your civilisation",CivContent(c));
  add("Priests nearby",PriestContent(c));add("The age (golden or dark)",AgeContent(c));add("Spiritual trait",HasTrait(c.owner,TraitSpiritual)?1:0);
  add("Entertainers (2 each)",c.entertainers*2);add("Luxury spending",n.luxury*2);add("Government",n.government==1?1:0);
  add("Temple",HasBuilding(c,36)?2:0);add("Cathedral",HasBuilding(c,CathedralBuilding)?3:0);add("Colosseum",HasBuilding(c,42)?3:0);add("Gardens",HasBuilding(c,33)?2:0);
  add("A wonder of yours",OwnWonder(c.owner,61)?2:0);add("Revolution under way",n.revolution>0?-2:0);
  add("Soldiers fighting abroad under this government",n.government==3&&units.Any(u=>u.owner==c.owner&&Power[u.type]>0&&At(u.x,u.y).owner>=0&&At(u.x,u.y).owner!=c.owner&&AtWar(c.owner,At(u.x,u.y).owner))?-2:0);
  add("War exhaustion",-WarUnhappiness(c.owner));add(n.tax==0?"Low taxes (60% science)":n.tax==2?"High taxes (30% science or less)":"Taxes",1-n.tax);
  add("Longevity",HasTech(c.owner,"longevity")?2:0);add("A luxury resource",HasResource(c.owner,5)?2:0);add("Resources this city uses",ResourceContent(c));
  add("Occupied after capture",c.occupation>0?-3:0);add("Soldiers hold the captured city",OccupationRelief(c));add("No soldiers guard a city this large",FearContent(c));add("Its people serve in the army ("+HomeServing(c)+" service; it bears "+ConscriptionBorne(c)+")",ConscriptionContent(c));add("Kept quiet by the garrison ("+Math.Min(GarrisonSoldiers(c),MartialLimit(c.owner))+" of "+MartialLimit(c.owner)+" soldiers count)",MartialContent(c));add("Unpaid upkeep (treasury empty)",n.arrears>0?-1:0);
  return list;
 }
 // Plain advice: only what the player can actually do now (a building appears once its technology is known).
 public List<string> MoodRemedies(City c){
  var n=nations[c.owner];var tips=new List<string>();int unhappy=UnhappyCitizens(c);
  if(unhappy==0){tips.Add("Nobody is unhappy. Each extra citizen beyond "+ContentSlots(c)+" content places will be unhappy.");return tips;}
  if(Workers(c)>0)tips.Add("Turn a working citizen into an entertainer (Worker → Entertainer): each adds 2 content places.");
  if(!HasBuilding(c,36)&&KnowsBuildingTech(c.owner,36))tips.Add("Build a Temple (+2).");
  if(!HasBuilding(c,42)&&KnowsBuildingTech(c.owner,42))tips.Add("Build a Colosseum (+3).");
  if(!HasBuilding(c,33)&&KnowsBuildingTech(c.owner,33))tips.Add("Build Gardens (+2).");
  if(n.tax>0)tips.Add("Lower taxes: a science rate of 60% adds a content place in every city.");
  if(n.luxury<2&&n.gold>20)tips.Add("Spend on luxuries (Economy) for +2 per level.");
  if(garrisonRules&&FearContent(c)<0)tips.Add("Bring a soldier into the city or within "+GarrisonRules.GuardReach+" tiles: a city this large is uneasy without one ("+(-FearContent(c))+").");
  if(garrisonRules&&MartialLimit(c.owner)>GarrisonSoldiers(c)&&MartialContent(c)<(c.pop+1)/2)tips.Add("Station soldiers in the city: under "+Governments[n.government].ToLower()+" each of the first "+MartialLimit(c.owner)+" keeps one citizen content.");
  if(garrisonRules&&MartialLimit(c.owner)==0)tips.Add("Under "+Governments[n.government].ToLower()+" a garrison does not keep citizens quiet.");
  if(WarUnhappiness(c.owner)>0)tips.Add("Make peace: the war costs "+WarUnhappiness(c.owner)+" content places.");
  if(n.arrears>0)tips.Add("Pay your upkeep: an empty treasury costs a content place.");
  if(modernRules&&CutOff(c))tips.Add(HasTech(c.owner,"sailing")?"Join the city to your capital by road; a river through your land or the sea between coastal towns also joins it.":"Join the city to your capital by road. With "+TechnologyCatalog.Called("sailing")+", rivers and the sea join towns too.");
  if(!HasResource(c.owner,5))tips.Add("Connect a luxury resource by road (+2).");
  if(modernRules){var rr=CityResources(c);if(rr.idle.Any(t=>KindOf(t.resource)==ResourceLuxuryKind)||rr.inUse.Any(t=>KindOf(t.resource)==ResourceLuxuryKind&&!ResourceDeveloped(c,t)))tips.Add("Work and develop the luxury resource in this city's land (+1).");if(rr.variety<3&&rr.idle.Count>0)tips.Add("Work more kinds of resource: three kinds add 1 content place.");}
  tips.Add("Or let it shrink to a size it can keep happy: stop growth by working fewer food tiles.");
  return tips;
 }
 public string MoodSummary(City c){int u=UnhappyCitizens(c);return Workers(c)+" working citizens, "+ContentSlots(c)+" content places: "+(u>0?u+" unhappy.":"all content.");}

 // ---------- auto-manage ----------
 public void SetAutoManage(City c,bool on){if(c==null)return;c.autoManage=on;if(on&&c.owner==0)AutoManageCity(c);}
 void AutoManageCities(){foreach(var c in cities.Where(a=>a.owner==0&&a.autoManage).ToList())AutoManageCity(c);}
 // Would training this unit keep the key totals at zero or above? Gold per turn after its support, the city's food after its
 // ration, the city's size for a Settler, and the empire's food rations.
 public bool UnitAffordable(City c,int type){
  int support=Power[type]>0||IsNaval(type)?SupportCost(type):1;if(Budget(c.owner)[2]-support<0)return false;
  int ration=foodRations?UnitRation(type):0;if(Yield(c)[0]-c.ration-ration<0)return false;
  if(type==0&&(c.pop<2||Yield(c)[0]-c.ration-ration-2<0))return false;
  if(nations[c.owner].rationShort>0)return false;
  return true;
 }
 // The focus an automatically run town takes (the player's auto-managed towns and every rival's): food when it starves, Commerce
 // when the treasury is losing gold, else shields at its size limit or growth. Owner report, 20 Dec 2026 ("why does the gold per
 // turn fluctuate between -1 and +87 in one turn?"): every town turned to Commerce in the same turn that the budget went under
 // nought, the budget then stood far above it, and next turn every town turned back; the figure swung each turn for ever. Now
 // each town is asked in turn against the budget as it stands that moment, so only as many go to Commerce as are needed, and a
 // town on Commerce leaves it only if the budget would still hold CommerceMargin without it.
 public const int CommerceMargin=3;
 public int ManagedFocus(City c,int balance){
  if(Yield(c)[0]<=0||nations[c.owner].rationShort>0)return 1;int plain=c.pop>=GrowthLimit(c)?2:0;
  if(c.focus==4){int keep=c.focus;c.focus=plain;int without=BudgetDetail(c.owner).Net;c.focus=keep;return without<CommerceMargin?4:plain;}
  return balance<0&&BudgetDetail(c.owner).Net<0?4:plain;
 }
 public void AutoManageCity(City c){
  var n=nations[c.owner];int balance=Budget(c.owner)[2];
  c.focus=ManagedFocus(c,balance);
  // Order first: entertainers until the city is out of disorder, without starving it.
  NormaliseSpecialists(c);
  while(Happiness(c)<0&&Workers(c)>0){c.entertainers++;if(Yield(c)[0]<0&&c.entertainers>0){c.entertainers--;break;}}
  if(Happiness(c)>0&&c.entertainers>0){while(c.entertainers>0){c.entertainers--;if(Happiness(c)<0){c.entertainers++;break;}}}
  // Buildings: the rivals' choice, skipping any whose upkeep would put the treasury into the red.
  if(c.buildingProject<0){int b=PreferredBuilding(c);if(b>=0&&BuildingIds.Contains(b)&&(BuildingUpkeep(b)==0||balance-BuildingUpkeep(b)>=0))ChooseProject(c,b,false);}
  // Units: a Worker while there are fewer than cities, a Settler when a good site waits, otherwise one defender for an empty city.
  // It chooses only for an empty line, and takes back only a unit it chose itself that can no longer be afforded: what the player
  // put in training stays (owner report, 19 Dec 2026: a Settler chosen in a size-1 town was gone the next turn).
  if(c.build<0||(c.autoPick==c.build+1&&BuildUnit(c.build)>=0&&!UnitAffordable(c,BuildUnit(c.build))&&c.production==0)){
   int want=-1;var choices=Choices(c).Where(b=>BuildUnit(b)>=0&&BuildReason(c,b)=="").ToList();
   int own=cities.Count(a=>a.owner==c.owner),workers=units.Count(u=>u.owner==c.owner&&u.type==1);
   if(workers<own&&choices.Contains(UnitBuild(1)))want=UnitBuild(1);
   else if(ShouldTrainSettler(c)&&choices.Contains(UnitBuild(0)))want=UnitBuild(0);
   else if(!units.Any(u=>u.owner==c.owner&&CanGuardCity(u.type)&&u.x==c.x&&u.y==c.y)){
    var guards=choices.Where(b=>Power[BuildUnit(b)]>0&&!IsNaval(BuildUnit(b))&&BuildUnit(b)!=3)/* a Scout walks off to explore, so it never guards (27 Nov 2026: one city after another trained them) */.OrderByDescending(b=>Defence[BuildUnit(b)]).ThenBy(b=>UnitCosts[BuildUnit(b)]).ToList();if(guards.Count>0)want=guards[0];}
   if(want>=0&&!UnitAffordable(c,BuildUnit(want)))want=-1;
   c.build=want;c.autoPick=want+1;
  }
 }
}
}
namespace ParadigmRealm {
public partial class World {
 // Gold a building costs on top of its shields (owner request, 9 Nov 2026): a quarter of its shield cost, paid on completion.
 // Projects (Transcendence) and the faith buildings bought with faith cost no gold.
 public int BuildingGold(int b){if(b<0||BuildUnit(b)>=0||IsProject(b)||IsGateProject(b)||IsFaithBuilding(b))return 0;return Math.Max(5,Cost(b)/4);}
}
}
