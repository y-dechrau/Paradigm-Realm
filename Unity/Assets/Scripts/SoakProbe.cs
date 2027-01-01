using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (owner, 22 Dec 2026: "do another check for any glitches or errors please be even more methodical").
// "-soak <folder> [-soakTurns 150] [-soakGame n]" plays games set up exactly as New Game sets them up, in the built game with
// nothing drawn, with a simple bot in the player's seat (the hundred-game probe's bot: it founds towns, lets them manage
// themselves, sets workers to develop and scouts to explore). Five games between them cover a kingdom, an orc people and a demon
// people as the player, with kingdoms and with elves, orcs and dwarves as rivals; every one has the Infernal Depths. At turn 30
// every gateway is opened and a small party of the player's is set down in the Depths, so the far world is played too.
// After every turn it looks for states the rules should never allow, with the two new worlds' own rules among them; every tenth
// turn it also saves, loads and checks the save. It writes <folder>/soak.txt. Not a Unity test run, and not a player.
public partial class RealmGame {
 IEnumerator SoakProbe(string folder,int turns,int only){
  yield return Frames(3);var log=new StringBuilder();string file=Path.Combine(folder,"soak.txt");
  int keepOverride=masteryOverride;masteryOverride=3;
  for(int g=0;g<Soak.Games;g++){
   if(only>=0&&g!=only)continue;
   World w=null;var seen=new HashSet<string>();Action<string,string> once=(what,detail)=>{if(seen.Add(what)){log.AppendLine("  PROBLEM game "+g+" turn "+(w==null?0:w.turn)+": "+what+(detail==""?"":" ["+detail+"]"));File.WriteAllText(file,log.ToString());}};
   string name="?";
   try{w=Soak.Begin(g,out name);}catch(Exception e){log.AppendLine("GAME "+g+" could not begin: "+e);File.WriteAllText(file,log.ToString());continue;}
   log.AppendLine("GAME "+g+": "+name+", seed "+w.seed+", "+w.civCount+" peoples, fantasy world "+w.FantasyLand+", Depths "+w.WorldMade(Infernal.Realm));File.WriteAllText(file,log.ToString());
   var target=new Dictionary<int,int>();int wait=0,logRead=0;double worst=0,sum=0;bool crashed=false;var inside=new Dictionary<int,int>();var choices=new Dictionary<int,int>();int earnedAt=-1;
   for(int t=0;t<turns&&w.result=="";t++){
    try{
     if(w.turn==30)Soak.OpenTheDepths(w,once);
     w.SeaTallyForChecks();Soak.Bot(w,target,ref wait);
     var clock=System.Diagnostics.Stopwatch.StartNew();w.EndTurn();double ms=clock.Elapsed.TotalMilliseconds;sum+=ms;if(ms>worst)worst=ms;
     for(int o=0;o<w.civCount;o++)if(w.FaithChoices(o)!=(choices.ContainsKey(o)?choices[o]:0)){choices[o]=w.FaithChoices(o);if(!w.IsNativeNation(o))log.AppendLine("  faith: turn "+w.turn+" people "+o+" choice "+choices[o]+" "+w.FaithName(w.OwnFaith(o))+(w.nations[o].joinedFaith>0?" (joined)":"")+", "+w.cities.Count(c=>c.owner==o)+" cities, +"+w.FaithPerTurn(o));}
     Soak.Look(w,once,inside);Soak.Words(w,once,ref logRead);
     if(w.masteries!=0&&earnedAt<0){earnedAt=w.turn;log.AppendLine("  note: achievement bits "+w.masteries+" earned at turn "+w.turn);}
     if(w.turn%10==0)Soak.SaveAndLoad(w,once);
    }catch(Exception e){once("EXCEPTION",e.ToString().Replace("\r","").Split('\n').Take(7).Aggregate((a,b)=>a+" | "+b.Trim()));crashed=true;break;}
    if(t%5==4)yield return null;
   }
   for(int r=0;r<ReligionCatalog.Count;r++)if(w.ReligionTaken(r))log.AppendLine("  faith: "+w.FaithName(r)+" of people "+w.FounderOf(r)+": "+w.WorldShare(r)/10+"% of the world, "+w.Followers(r)+" cities");
   if(!crashed){var time=System.Diagnostics.Stopwatch.StartNew();for(int k=0;k<5;k++)w.UpdateReligion();log.AppendLine("  faith takes "+(time.Elapsed.TotalMilliseconds/5).ToString("0.0")+" ms a turn with "+w.cities.Count+" cities");}
   log.AppendLine("  ended at turn "+w.turn+(crashed?" (stopped by an exception)":"")+(w.result!=""?" with result: "+w.result:"")+"; "+seen.Count+" kinds of problem; End Turn "+(sum/Math.Max(1,w.turn)).ToString("0")+" ms on average, "+worst.ToString("0")+" ms at worst; "+Soak.Census(w));
   File.WriteAllText(file,log.ToString());yield return null;
  }
  masteryOverride=keepOverride;log.AppendLine("DONE");File.WriteAllText(file,log.ToString());Application.Quit();
 }
}
static class Soak {
 public const int Games=5;public static int Shift;
 // Set up as RealmGame.StartGame sets a menu game up.
 public static World Begin(int g,out string name){
  int kingdom=CivilisationCatalog.Offered(false).First(),orc=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Orcs)[0];var demons=CivilisationCatalog.FantasyPeoples(SpeciesPeoples.Demons);
  int civ=g==0||g==1?kingdom:g==2?orc:demons[g==3?0:demons.Count-1];bool fantasy=g==1||g==2||g==4;int size=(g==4?2:1)+(Shift%3==2?1:0);if(Shift%3==1&&g<2)size=0;
  name=CivilisationCatalog.Names[civ]+(fantasy?" against elves, orcs and dwarves":" against the kingdoms");
  World.variedStarts=true;World w;
  try{w=World.New(9100+g*37+Shift*1013,CivilisationCatalog.Names[civ],1,1,1,0,size,1,5,civ,"",7,6,8,false,hex:true,peoplesPerWorld:4,level:3,wild:true,rations:true,animalShare:World.AnimalShares[2],climate:0,worlds:World.WorldsInPlay,fantasyRivals:fantasy,hushed:Environment.GetCommandLineArgs().Contains("-soakHushed")?Hushed.Always:Hushed.Never);if(Environment.GetCommandLineArgs().Contains("-soakTaught"))for(int o=0;o<w.civCount;o++)if(!w.IsNativeNation(o))foreach(string id in new[]{Hushed.Tech,"sailing","astronomy","navigation"})if(TechnologyCatalog.Index(id)>=0)w.LearnForChecks(o,id);/* late knowledge from the start, to see who settles the Hushed Land */}
  finally{World.variedStarts=false;}
  w.seaDiary=new List<string>();RivalSeaRules.Old=Environment.GetCommandLineArgs().Contains("-oldSeas");
  w.religiousVictory=World.FaithStandard;w.barbarians=true;w.nationalForces=true;w.dormantWorlds=true;w.EnableStatecraft();w.EnableDiplomacyTech();w.EnableGarrisons();w.EnableMaterials();w.EnableDimensions();
  return w;
 }
 // Every gateway opened, and a Settler, a Worker and two Warriors of the player's set down beside the far end.
 public static void OpenTheDepths(World w,Action<string,string> once){
  var gates=w.tiles.Where(t=>t.gateLink>0&&t.realm==0).ToList();if(gates.Count==0){once("no gateway in the home world","");return;}
  foreach(var gate in gates){w.OpenGateForCheck(gate);var far=w.GateTwin(gate);if(far==null){once("a gateway with no far end","");continue;}if(far.realm!=Infernal.Realm)once("a gateway leads to a world that is not the Depths","realm "+far.realm);}
  var end=w.GateTwin(gates[0]);if(end==null)return;int put=0;int soldier=w.Fielded(0,2);if(soldier<0)soldier=2;int[] party={0,soldier,soldier,1};
  for(int ring=1;ring<=6&&put<party.Length;ring++)for(int dy=-ring;dy<=ring&&put<party.Length;dy++)for(int dx=-ring;dx<=ring&&put<party.Length;dx++){
   var n=w.At(end.x+dx,end.y+dy);if(n==null||n.realm!=end.realm||n.gateLink>0||PixelArt.IsWater(n.terrain)||World.IsImpassable(n.terrain)||n.terrain==Infernal.Magma||n.owner>0||w.WildHolds(n)||w.units.Any(u=>u.x==n.x&&u.y==n.y)||w.cities.Any(c=>c.x==n.x&&c.y==n.y))continue;
   w.Add(0,party[put++],n.x,n.y);}
  if(put<party.Length)once("no room beside the far gateway for a party of four","placed "+put);
 }
 // The hundred-game probe's bot (Editor/PlaytestProbe.cs), which the built game cannot reach.
 public static void Bot(World w,Dictionary<int,int> target,ref int settlerWait){
  w.researchPrompts.Clear();w.buildPrompts.Clear();w.buildNotices.Clear();w.rivalCalls.Clear();w.newContacts.Clear();
  if(w.research<0||!w.AvailableTech(0).Contains(w.research)){var open=w.AvailableTech(0);if(open.Count>0)w.SelectResearch(open[(w.turn/7)%open.Count]);}
  int era=w.PendingEdict(0);if(era>=0)w.ChooseEdict(0,era,(w.seed+era)%3);
  if(w.FaithReady(0)){if(w.OwnFaith(0)>=0)w.Teach(0,(w.seed+w.FaithChoices(0))%3);else{var pick=w.SuggestedFaiths(0);if(pick.Count>0)w.FoundReligion(0,pick[w.seed%pick.Count]);else for(int r=0;r<ReligionCatalog.Count;r++)if(w.JoinFaith(0,r))break;}}
  if((w.turn+w.seed)%40==0)w.SetKeepOwn(0,!w.nations[0].keepOwn);
  foreach(var c in w.cities)if(c.owner==0)c.autoManage=true;
  var cities=w.cities.Where(c=>c.owner==0).ToList();
  foreach(var u in w.units.Where(x=>x.owner==0).ToList()){
   if(!w.units.Contains(u))continue;
   if(u.type==0){
    if(cities.Count==0){w.Found(u);cities=w.cities.Where(c=>c.owner==0).ToList();continue;}
    if(u.hasOrder)continue;int want;
    if(target.TryGetValue(u.id,out want)&&want==u.y*100000+u.x){if(w.Found(u)!=null){target.Remove(u.id);cities=w.cities.Where(c=>c.owner==0).ToList();continue;}target.Remove(u.id);}
    var sites=w.SettlementOptions(u,3);var best=sites.Where(s=>!s.threat).OrderByDescending(s=>s.score).FirstOrDefault()??sites.OrderByDescending(s=>s.score).FirstOrDefault();
    if(best==null){settlerWait++;if(w.At(u.x,u.y).realm!=0&&settlerWait%3==0)w.Found(u);continue;}
    if(best.x==u.x&&best.y==u.y){if(w.Found(u)!=null)cities=w.cities.Where(c=>c.owner==0).ToList();else settlerWait++;continue;}
    if(w.Order(u,best.x,best.y))target[u.id]=best.y*100000+best.x;else settlerWait++;
   }else if(u.type==1){if(!u.autoWork&&u.flee==0)w.SetAutoWork(u,true);}
   else if(World.Power[u.type]<=0||u.type==3){if(w.UnitIdle(u)&&World.CanExplore(u.type))w.AutoExplore(u);}
   else if(w.UnitIdle(u)){
    var here=cities.FirstOrDefault(c=>c.x==u.x&&c.y==u.y);
    if(here!=null&&w.units.Count(o=>o.owner==0&&o.x==u.x&&o.y==u.y&&World.Power[o.type]>0)<=2){u.fortified=true;continue;}
    // One soldier in three walks the wild, so that creatures, dens and raiders are met and fought.
    if(u.id%3==0&&World.CanExplore(u.type)){w.AutoExplore(u);continue;}
    var need=cities.Where(c=>w.At(c.x,c.y).realm==w.At(u.x,u.y).realm).OrderBy(c=>w.units.Count(o=>o.owner==0&&o.x==c.x&&o.y==c.y&&World.Power[o.type]>0)).ThenBy(c=>w.Distance(u.x,u.y,c.x,c.y)).FirstOrDefault();
    if(need==null||(need.x==u.x&&need.y==u.y)||!w.Order(u,need.x,need.y))u.fortified=true;
   }
  }
  if(cities.Count>0&&w.turn%4==0){
   int soldiers=w.units.Count(u=>u.owner==0&&World.Power[u.type]>0&&u.type!=3);bool war=false;for(int o=1;o<w.civCount;o++)if(w.AtWar(0,o))war=true;
   if(soldiers<cities.Count*(war?3:1)+1)foreach(int type in new[]{6,5,7,4,2})if(w.Raise(0,type,null)=="")break;
  }
 }
 // States the rules should never allow.
 public static void Look(World w,Action<string,string> once,Dictionary<int,int> inside){
  if(!w.Valid())once("the save rules refuse this world",w.WhyInvalid());
  var cityAt=new Dictionary<int,City>();
  foreach(var c in w.cities){
   int key=c.y*100000+c.x;if(cityAt.ContainsKey(key))once("two cities on one tile","");else cityAt[key]=c;
   var t=w.At(c.x,c.y);if(t==null)once("city off the map","");else{if(PixelArt.IsWater(t.terrain))once("city on water","terrain "+t.terrain);if(!w.WorldMade(t.realm))once("city in a world this game does not have","realm "+t.realm);if(t.realm==Infernal.Realm&&t.terrain==Infernal.Magma)once("town standing on magma",c.name+" of "+c.owner);}
   if(c.owner<0||c.owner>=w.civCount)once("city with no owner","owner "+c.owner);
  }
  var soldierAt=new Dictionary<int,int>();var unitAt=new HashSet<int>();
  foreach(var u in w.units){
   var t=w.At(u.x,u.y);if(t==null){once("unit off the map","type "+u.type);continue;}
   if(u.owner<0||u.owner>=w.civCount){once("unit with no owner","owner "+u.owner);continue;}
   if(u.type<0||u.type>=World.UnitNames.Length){once("unit of no known type","type "+u.type);continue;}
   if(u.hp<=0)once("dead unit still on the map","type "+u.type);
   if(!w.WorldMade(t.realm))once("unit in a world this game does not have","realm "+t.realm+" owner "+u.owner);
   bool water=PixelArt.IsWater(t.terrain);bool naval=World.IsNaval(u.type);unitAt.Add(u.y*100000+u.x);
   if(naval&&!water&&!cityAt.ContainsKey(u.y*100000+u.x)&&!t.road&&t.terrain!=7)once("ship on dry land","type "+u.type+" terrain "+t.terrain);
   if(World.Power[u.type]>0){int key=u.y*100000+u.x,other;if(soldierAt.TryGetValue(key,out other)){if(other!=u.owner&&w.AtWar(other,u.owner))once("enemy soldiers share a tile","");}else soldierAt[key]=u.owner;}
   City here;if(cityAt.TryGetValue(u.y*100000+u.x,out here)&&here.owner!=u.owner&&w.AtWar(here.owner,u.owner))once("unit inside an enemy city","unit owner "+u.owner+" city owner "+here.owner);
   if(w.Barred(u.owner,u.type)&&!w.IsNativeNation(u.owner))once("a people holds a soldier barred to it",World.UnitNames[u.type]+" of "+u.owner+" ("+w.NationName(u.owner)+")");
  }
  for(int o=0;o<w.civCount;o++){
   var n=w.nations[o];if(n.timber<0||n.stone<0)once("negative timber or stone","owner "+o);
   int gold=o==0?w.gold:n.gold;if(gold<-2000)once("debt below -2000","owner "+o+" gold "+gold);
   if(n.faith<0)once("negative faith","owner "+o);
   if(w.IsNativeNation(o)){int home=w.HomeRealm(o);if(home!=Infernal.Realm)once("a native people of a world other than the Depths","owner "+o+" realm "+home);}
   else if(o>0&&w.Survives(o)&&w.turn>=60&&!w.cities.Any(c=>c.owner==o))once("rival alive with no city after turn 60","owner "+o+", units "+w.units.Count(u=>u.owner==o)+", colonies "+(w.colonies==null?0:w.colonies.Count(c=>c.owner==o)));
   else if(o>0&&w.turn==80&&w.cities.Count(c=>c.owner==o)<2)once("a home rival with one town at turn 80","owner "+o+" gold "+n.gold+" size "+w.cities.Where(c=>c.owner==o).Select(c=>c.pop).DefaultIfEmpty(0).Max());
  }
  // Two peoples must never be the same catalogue civilisation.
  {var civs=new Dictionary<int,int>();for(int o=0;o<w.civCount;o++){int c=w.nations[o].civ;if(c<0||c>=CivilisationCatalog.Count)continue;int first;if(civs.TryGetValue(c,out first))once("one civilisation dealt to two peoples",CivilisationCatalog.Names[c]+": "+first+" and "+o);else civs[c]=o;}}
  // Wild creatures: each in its own world, none on water, none stronger than a Warrior, none staying inside borders.
  if(w.animals!=null){
   int home=0,depths=0;var beastAt=new HashSet<int>();
   foreach(var a in w.animals){
    if(a.kind<0||a.kind>=AnimalCatalog.Names.Length){once("animal of no known kind","kind "+a.kind);continue;}
    var t=w.At(a.x,a.y);if(t==null){once("animal off the map","");continue;}
    if(PixelArt.IsWater(t.terrain))once("animal on water",AnimalCatalog.Names[a.kind]+" terrain "+t.terrain);
    if(Fauna.Of(a.kind)!=w.FaunaAt(t))once("a creature in the wrong world",AnimalCatalog.Names[a.kind]+" in realm "+t.realm+(w.FantasyLand?" (fantasy home world)":""));
    if(AnimalCatalog.Attack[a.kind]>2||AnimalCatalog.Defence[a.kind]>2)once("a creature stronger than a Warrior",AnimalCatalog.Names[a.kind]);
    if(a.hp<1||a.hp>10)once("a creature with impossible health",AnimalCatalog.Names[a.kind]+" hp "+a.hp);
    if(!beastAt.Add(a.y*100000+a.x))once("two creatures on one tile",AnimalCatalog.Names[a.kind]);
    if(unitAt.Contains(a.y*100000+a.x))once("a creature and a unit on one tile",AnimalCatalog.Names[a.kind]);
    if(cityAt.ContainsKey(a.y*100000+a.x))once("a creature inside a town",AnimalCatalog.Names[a.kind]);
    if(t.owner>=0){int n;inside.TryGetValue(a.id,out n);inside[a.id]=n+1;if(n+1>=3)once("a creature inside borders for three turns running",AnimalCatalog.Names[a.kind]+" on land of "+t.owner);}else inside.Remove(a.id);
    if(t.realm==Infernal.Realm){depths++;if(t.gateLink>0)once("a creature standing on a gateway",AnimalCatalog.Names[a.kind]);}else home++;
   }
   if(home>w.AnimalLimit()*3+10)once("home creatures far above their limit",home+" against "+w.AnimalLimit());
   if(depths>w.InfernalAnimalLimit()+2)once("Depths creatures above their limit",depths+" against "+w.InfernalAnimalLimit());
  }
  if(w.dens!=null)foreach(var d in w.dens){var t=w.At(d.x,d.y);if(t==null){once("den off the map","");continue;}
   if(!AnimalCatalog.Carnivore[d.kind]||Fauna.Of(d.kind)!=w.FaunaAt(t))once("a den of the wrong creature",AnimalCatalog.Names[d.kind]+" in realm "+t.realm+(w.FantasyLand?" (fantasy home world)":""));
   if(t.owner>=0)once("a den inside borders","land of "+t.owner);if(cityAt.ContainsKey(d.y*100000+d.x))once("a den under a town","");}
  if(w.raiders!=null)foreach(var r in w.raiders){var t=w.At(r.x,r.y);if(t==null)once("raider off the map","");else{if(t.realm!=0)once("raiders in another world","realm "+t.realm);if(unitAt.Contains(r.y*100000+r.x))once("a raider and a unit on one tile","");}}
  // Land: nothing of one world's making in another.
  if(w.turn%10==0)foreach(var t in w.tiles){
   if(t.terrain<0||t.terrain>=World.TerrainNames.Length){once("land of no known kind","terrain "+t.terrain);break;}
   if(t.realm==Infernal.Realm&&w.WorldMade(Infernal.Realm)&&(t.terrain==0||t.terrain==11||t.terrain==3||t.terrain==16))once("home-world land numbers in the Depths","terrain "+t.terrain+" at "+t.x+","+t.y+(t.owner>=0?" on land of "+t.owner:""));
   if(t.owner>=w.civCount)once("land owned by nobody known","owner "+t.owner);
   if(t.gateLink>0){var far=w.GateTwin(t);if(far==null||far.gateLink<=0||w.GateTwin(far)!=t)once("a gateway whose far end does not lead back","");}
  }
  // The achievements' own reckoning must always answer, and agree with what the game has recorded.
  for(int which=0;which<2;which++){var m=w.MasteryOf(which);m.Line();if(m.Met&&(w.masteries&(1<<which))==0&&w.result==""&&!w.PlayedOn)once("an achievement's conditions are met but it was not recorded","achievement "+which);
   if(m.open&&(m.capitalsNeeded<1||m.townsNeeded<1))once("an achievement that asks for nothing","achievement "+which);}
 }
 // Words the player is shown: none empty or broken, none from the wrong world.
 public static void Words(World w,Action<string,string> once,ref int read){
  if(read>w.log.Count)read=0;
  string[] never={"Concord","Divus","{0}","{1}","null","NaN","Megatherium","  "};
  for(int i=read;i<w.log.Count;i++){string s=w.log[i];if(string.IsNullOrEmpty(s)||s.Trim().Length<3){once("an empty note","");continue;}
   foreach(var bad in never)if(s.Contains(bad))once("a note with '"+bad+"' in it",s);
   if(w.FantasyLand){
    for(int k=0;k<Fauna.FirstFantasy;k++)if(k<AnimalCatalog.Names.Length&&Fauna.Of(k)==Fauna.Home&&Has(s,AnimalCatalog.Names[k]))once("a note names a home-world animal in the fantasy world",s);
    foreach(var land in new[]{"Grassland","Savanna","Jungle","Dry steppe","Arctic tundra","Volcanic terrain","Rocky coastline","Mangrove","Desolate wasteland"})if(Has(s,land))once("a note uses Earth's name for land in the fantasy world",s);}
   if(s.Contains("volcano")||s.Contains("Volcano"))if(w.FantasyLand)once("a note says volcano in the fantasy world",s);
  }
  read=w.log.Count;
  if(w.turn%10!=0)return;
  float[] bars;var lines=w.VictoryText(out bars);if(lines==null||lines.Length<2||lines.Any(string.IsNullOrEmpty))once("the Victory page has an empty line","");
  foreach(var u in w.units)if(u.owner==0&&string.IsNullOrEmpty(w.UnitName(u)))once("a unit with no name","type "+u.type);
  if(w.animals!=null)foreach(var a in w.animals)if(a.kind>=0&&a.kind<AnimalCatalog.Names.Length&&string.IsNullOrEmpty(w.AnimalLabel(a)))once("a creature with no label","");
  if(w.dens!=null)foreach(var d in w.dens)if(string.IsNullOrEmpty(DenRules.Den(d.kind))||string.IsNullOrEmpty(DenRules.Beasts(d.kind)))once("a den with no name","");
  foreach(var t in w.tiles){string land=w.LandName(t.terrain,t.x,t.y);if(string.IsNullOrEmpty(land)){once("land with no name","terrain "+t.terrain+" realm "+t.realm);break;}
   if(t.realm==Infernal.Realm&&w.WorldMade(Infernal.Realm)&&Array.IndexOf(World.TerrainNames,land)>=0&&land!="Ocean"&&land!="Lake"&&land!="River"){once("Earth's name for land in the Depths",land+" (terrain "+t.terrain+")");break;}
   if(t.realm==0&&w.FantasyLand&&Array.IndexOf(World.TerrainNames,land)>=0){once("Earth's name for land in the fantasy world",land+" (terrain "+t.terrain+")");break;}}
  for(int id=0;id<TechnologyCatalog.Count;id++)if(string.IsNullOrEmpty(TechnologyCatalog.Names[id])){once("a technology with no name","number "+id);break;}
 }
 static bool Has(string s,string word){return s.IndexOf(word,StringComparison.OrdinalIgnoreCase)>=0;}
 // A save must load, pass the rules, and hold what the game held.
 public static void SaveAndLoad(World w,Action<string,string> once){
  string json=JsonUtility.ToJson(w,false);var back=SaveCompaction.FromSave(json);if(back==null){once("the save does not load","");return;}
  back.UpgradeSave();if(!back.Valid()){once("the save rules refuse the game's own save",back.WhyInvalid());return;}
  back.dormantWorlds=true;back.EnableStatecraft();back.EnableDiplomacyTech();back.EnableGarrisons();back.ForgetRumouredGates();back.PartRaiders();back.RetireMegatheriums();
  int beasts=back.animals==null?0:back.animals.Count,dens=back.dens==null?0:back.dens.Count;string kinds=back.animals==null?"":string.Join(",",back.animals.Select(a=>a.kind.ToString()).ToArray());
  back.SettleFauna();back.RetireConcord();back.RebalanceOpinion();back.EnableMaterials();
  if(back.units.Count!=w.units.Count||back.cities.Count!=w.cities.Count||back.turn!=w.turn||back.gold!=w.gold)once("a loaded save differs from the game","units "+back.units.Count+"/"+w.units.Count+" cities "+back.cities.Count+"/"+w.cities.Count);
  if((back.animals==null?0:back.animals.Count)!=beasts||(back.dens==null?0:back.dens.Count)!=dens||(back.animals==null?"":string.Join(",",back.animals.Select(a=>a.kind.ToString()).ToArray()))!=kinds)once("loading changes the creatures of a game that needed no change","");
  if(back.masteries!=w.masteries)once("achievements are not kept by a save","");if(back.FantasyLand!=w.FantasyLand)once("a loaded save is a different kind of world","");
  for(int i=0;i<w.tiles.Length;i++)if(back.tiles[i].blight!=w.tiles[i].blight){once("the Hushed Land changes on loading","tile "+i);break;}
  foreach(var c in w.cities)if(w.At(c.x,c.y).blight==Hushed.Dead||w.At(c.x,c.y).blight>0&&!w.HasTech(c.owner,Hushed.Tech))once("a town on ground that kills",c.name);
  if(w.animals!=null)foreach(var a in w.animals)if(Hushed.Creature(a.kind)!=(w.At(a.x,a.y).blight>0))once("an animal where it does not belong",AnimalCatalog.Names[a.kind]);
  foreach(var u in w.units)if(u.hp<=0)once("a unit with no health",World.UnitNames[u.type]);
  for(int o=0;o<w.civCount;o++)if(back.IsNativeNation(o)!=w.IsNativeNation(o)||back.RaceOf(o)!=w.RaceOf(o)){once("a people changes world or race on loading","owner "+o);break;}
 }
 public static string Census(World w){
  int home=w.animals==null?0:w.animals.Count(a=>!World.AwayCreature(a.kind)),deep=w.InfernalAnimalCount();
  int mineDeep=w.cities.Count(c=>c.owner==0&&w.At(c.x,c.y).realm==Infernal.Realm),rivalsDeep=w.units.Count(u=>u.owner>0&&!w.IsNativeNation(u.owner)&&w.At(u.x,u.y).realm==Infernal.Realm);
  int lore=0;if(w.adaptations!=null)foreach(var a in w.adaptations)if(a.family==4)lore+=a.known.Count;
  return "colonies "+(w.colonies==null?0:w.colonies.Count(c=>c.owner==0))+" yours of "+(w.colonies==null?0:w.colonies.Count)+"; towns "+w.cities.Count(c=>c.owner==0)+" (yours, "+mineDeep+" in the Depths) of "+w.cities.Count+"; creatures "+home+" at home, "+deep+" in the Depths; dens "+(w.dens==null?0:w.dens.Count)+"; home rivals' units in the Depths "+rivalsDeep+"; Infernal discoveries known "+lore+"; achievements "+w.masteries+"; seas: "+w.SeaStandingForChecks()+(w.seaDiary==null?"":"\n  SEA "+w.SeaTallyText()+"\n  SEA "+string.Join("\n  SEA ",w.seaDiary))+(w.HasHushedLand?"; Hushed Land "+w.BlightLand()+" tiles, creatures "+w.HushedAnimalCount()+", towns "+w.cities.Count(c=>w.At(c.x,c.y).blight>0)+", units "+w.units.Count(u=>w.At(u.x,u.y).blight>0)+" (rivals' "+w.units.Count(u=>u.owner>0&&w.At(u.x,u.y).blight>0)+"), works searched "+w.tiles.Count(t=>t.blight>0&&t.oldSite>0&&!t.ruin)+" of "+w.tiles.Count(t=>t.blight>0&&t.oldSite>0)+", peoples with the protection "+Enumerable.Range(0,w.civCount).Count(o=>w.HasTech(o,Hushed.Tech))+", "+w.HushSettlersForChecks():"");
 }
}
}
namespace ParadigmRealm{
 // One line on why a rival is or is not expanding (development trace, 22 Dec 2026).
 public partial class World{
  public string TraceRival(int o){var cs=cities.Where(c=>c.owner==o).ToList();var c=cs.FirstOrDefault();if(c==null)return "no town";var y=Yield(c);var b=Budget(o);
   return "towns "+cs.Count+" size "+c.pop+" food "+y[0]+" shields "+y[1]+" build "+c.build+"/"+c.production+" bldg "+c.buildingProject+"/"+c.buildingProduction+" gold "+nations[o].gold+" net "+b[2]+" settlers "+units.Count(u=>u.owner==o&&u.type==0)+" units "+string.Join(",",units.Where(u=>u.owner==o).GroupBy(u=>u.type).Select(g=>g.Key+"x"+g.Count()).ToArray())+" target "+RivalTargetCities(o)+" settlerReason '"+BuildReason(c,0)+"' stop "+StatecraftStopsSettling(o)+" want "+ShouldTrainSettler(c)+" waitGold "+c.waitingGold;}
 }
}
