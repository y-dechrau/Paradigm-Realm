using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (20 Dec 2026): "-ruleChecks <folder>" runs some of the rule checks inside the built game, where Unity's own
// test runner is not at hand, and writes <folder>/rule-checks.txt: one line a set, PASS or the first failure. These are the
// same checks Unity runs; passing here is not a Unity playtest.
public partial class RealmGame {
 IEnumerator RuleChecksProbe(string folder){
  yield return Frames(3);var log=new StringBuilder();var one=Argument("-only");/* "-only tutorial": just the sets with that word in their name */
  Action<string,Action> run=(name,what)=>{if(one!=null&&name.IndexOf(one,StringComparison.OrdinalIgnoreCase)<0)return;var clock=System.Diagnostics.Stopwatch.StartNew();try{what();log.AppendLine("PASS "+name+" ("+clock.ElapsedMilliseconds+" ms)");}catch(Exception e){log.AppendLine("FAIL "+name+": "+e.Message+(e is NullReferenceException?" | "+e.StackTrace.Replace("\n"," ; "):""));}File.WriteAllText(Path.Combine(folder,"rule-checks.txt"),log.ToString());};
  run("trade lines",TradeWaysChecks.Run);yield return null;run("rivals overseas",RivalSeasChecks.Run);yield return null;run("told to explore with nothing left",ExploreEndChecks.Run);yield return null;run("how many soldiers a tile holds",StackRoomChecks.Run);yield return null;run("the way through a country",NegotiationChecks.Run);yield return null;run("a strip of land may be crossed",World.StripForChecks);yield return null;run("the race for a wonder",WonderRaceChecks.Run);yield return null;run("towns train side by side",TownTrainingChecks.Run);yield return null;run("highways",HighwayChecks.Run);yield return null;  run("the Earth",EarthChecks.Run);yield return null;run("goals and leaders, reviewed",DriveChecks.Reviewed);yield return null;run("the player's goals",DriveChecks.Goals);yield return null;run("leaders remember and demand",DriveChecks.Leaders);yield return null;run("forces",ForcesChecks.Run);yield return null;run("soldiers stage one",SoldierChecks.Run);yield return null;run("race soldiers",RaceSoldierChecks.Run);yield return null;run("soldier ties",SoldierTieChecks.Run);yield return null;run("late soldiers",LateSoldierChecks.Run);yield return null;run("kingdom units",KingdomUnitChecks.Run);yield return null;run("foreign arms",ForeignArmsChecks.Run);yield return null;run("diplomacy by technology",DiplomacyTechChecks.Run);yield return null;run("infernal depths",InfernalChecks.Run);yield return null;run("world achievements",MasteryChecks.Run);yield return null;run("fantasy creatures",FantasyCreatureChecks.Run);yield return null;run("the hushed land",HushedChecks.Run);yield return null;run("garrisons",GarrisonChecks.Run);yield return null;run("gateway sites",GateSiteChecks.Run);yield return null;run("statecraft",StatecraftChecks.Run);yield return null;run("hill relief",()=>HillReliefChecks.Run((ok,what)=>{if(!ok)throw new Exception(what);}));yield return null;run("narrow land on the mini-map",()=>MiniBridgeChecks.Run((ok,what)=>{if(!ok)throw new System.Exception(what);}));yield return null;run("farm fields",()=>FarmFieldsChecks.Run((ok,what)=>{if(!ok)throw new Exception(what);}));yield return null;run("orders of 20 Dec, night",NightChecks.Run);yield return null;run("caravans and town roads",RoadsChecks.Run);yield return null;run("the old world",OldWorldChecks.Run);yield return null;run("new faiths",NewFaithChecks.Run);yield return null;run("desert farms",DesertFarmChecks.Run);yield return null;run("ruins and landmarks on the mini-map",FoundPlaceChecks.Run);yield return null;run("ancient roads and ruins",OldRoadRuleChecks.Run);yield return null;run("fantasy research tree",()=>{string bad=FantasyTechChecks.Run();if(bad!="")throw new System.Exception(bad);});
  yield return null;run("the strip to another world",WorldStripChecks);yield return null;run("workers and animals inside borders",()=>WorkerArrivalChecks.Run((ok,what)=>{if(!ok)throw new System.Exception(what);}));
  yield return null;run("the sizes of figures on the map",FigureSizeChecks);
  yield return null;run("the playable tutorial",TutorialGameChecks);
  yield return null;run("the painted ground",()=>SandGroundChecks.Run((ok,what)=>{if(!ok)throw new System.Exception(what);}));
  yield return null;run("the black liquid of open gateways",()=>BlackLiquidChecks.Run((ok,what)=>{if(!ok)throw new System.Exception(what);}));
  Application.Quit();
 }
 // A press on the "In the home world" strip must reach its button, never the map beneath (owner report, 27 Dec 2026). The map takes
 // a press only where InMap says so. (Unity ignores made-up mouse events outside the live screen; real presses: "-hudShot -realmMenuOnly".)
 void WorldStripChecks(){
  Action<bool,string> check=(ok,what)=>{if(!ok)throw new Exception(what);};var keepWorld=world;int keepRealm=viewRealm,keepOther=lastOtherRealm;float keepGrow=tileCardGrow;
  try{world=World.New(421,mapSize:1,mapShape:1,hex:true,worlds:World.WorldsInPlay);viewRealm=0;lastOtherRealm=0;quickRealmAt=-99;selected=-1;cityId=-1;globeZoom=false;bannerLift=0;var home=world.units.First(u=>u.owner==0);FocusTile(home.x,home.y);
   Func<Vector2,bool> left=at=>{BuildHudRects();return !InMap(at);};
   var on=new Vector2(RealmBannerRect.xMax-90,RealmBannerRect.center.y);check(!left(on),"with no other world known there is no strip, and the map takes the press");
   int r=Enumerable.Range(1,World.RealmCount).First(k=>world.WorldMade(k));var gate=world.tiles.First(t=>t.realm==r&&t.gateLink>0);foreach(var t in world.tiles)if(t.realm==r&&world.Distance(t.x,t.y,gate.x,gate.y)<=3)t.seen=true;quickRealmAt=-99;
   check(QuickRealm()==r&&RealmBannerShown(),"once another world is known the strip shows at home");check(left(on),"at home a press on the strip is left for its button");check(!left(on+new Vector2(0,-60)),"a press on the map above it is still the map's");
   bannerLift=57;check(left(on+new Vector2(0,-57))&&!left(on),"the strip is kept from the map where it stands, also when the tile card has pushed it up");
   ShowRealm(r);check(viewRealm==r,"its button shows the other world");check(left(on+new Vector2(0,-57)),"there too a press on it is left for the way home");ShowRealm(0);check(viewRealm==0,"and that leads home");
  }finally{world=keepWorld;viewRealm=keepRealm;lastOtherRealm=keepOther;tileCardGrow=keepGrow;bannerLift=0;quickRealmAt=-99;BuildHudRects();}
 }
}
}
namespace ParadigmRealm {
// Development aid (22 Dec 2026): "-fullChecks <folder>" runs the whole of the engine checks that Unity's menu runs (Paradigm Realm >
// Run Engine Checks), inside the built game, for the days when the Unity editor cannot be opened. Every failing line of the content
// checks is listed (PR_CHECK_ALL), not only the first. Writes <folder>/full-checks.txt. Not a Unity test run.
public partial class RealmGame {
 IEnumerator FullChecksProbe(string folder){
  yield return Frames(3);var log=new StringBuilder();string file=Path.Combine(folder,"full-checks.txt");var part=Argument("-only");var only=part==null?null:part.Split(',');/* "-only foundation,diplomacy": some of the sets, so that two copies can share the work (27 Dec 2026) */
  Environment.SetEnvironmentVariable("PR_CHECK_ALL","1");var soft=new System.Collections.Generic.List<string>();
  Application.LogCallback hear=(text,stack,type)=>{if(text!=null&&text.StartsWith("SOFTFAIL"))soft.Add(text);};Application.logMessageReceived+=hear;
  Action<string,Action> run=(name,what)=>{if(only!=null&&Array.IndexOf(only,name)<0)return;var clock=System.Diagnostics.Stopwatch.StartNew();soft.Clear();try{what();log.AppendLine((soft.Count==0?"PASS ":"FAIL ")+name+" ("+clock.ElapsedMilliseconds+" ms)");}catch(Exception e){log.AppendLine("FAIL "+name+": "+e.Message+" | "+(e.StackTrace??"").Replace("\r","").Split('\n')[0].Trim());}foreach(var s in soft)log.AppendLine("   "+s);File.WriteAllText(file,log.ToString());};
  run("diplomacy",DiplomacyChecks.Run);yield return null;run("foundation",FoundationChecks.Run);yield return null;run("content",ContentChecks.Run);yield return null;run("empire",EmpireChecks.Run);yield return null;run("strategy",StrategyChecks.Run);yield return null;run("settlement",SettlementChecks.Run);yield return null;
  Application.logMessageReceived-=hear;log.AppendLine("DONE");File.WriteAllText(file,log.ToString());Application.Quit();
 }
}
}
namespace ParadigmRealm{
 public partial class RealmGame{
  // "-traceFlat <folder>": the engine check's flat test game, with one line a turn on each home rival (development trace).
  IEnumerator TraceFlat(string folder){yield return Frames(3);var log=new StringBuilder();
   for(int menu=0;menu<2;menu++){var w=World.New(120,"Hexes",0,1,1,0,1,0,4,hex:true);if(menu==1){w.barbarians=true;w.nationalForces=true;w.dormantWorlds=true;w.EnableStatecraft();w.EnableDiplomacyTech();w.EnableGarrisons();w.EnableMaterials();w.EnableDimensions();}
   for(int turn=0;turn<60;turn++){w.EndTurn();for(int o=1;o<w.civCount;o++)if(!w.IsNativeNation(o))log.AppendLine((menu==1?"menu ":"old ")+"t"+w.turn+" o"+o+" "+w.TraceRival(o));}}
   File.WriteAllText(Path.Combine(folder,"trace.txt"),log.ToString());Application.Quit();}
 }
}
