using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (20 Dec 2026): "-ruleChecks <folder>" runs some of the rule checks inside the built game, where Unity's own
// test runner is not at hand, and writes <folder>/rule-checks.txt: one line a set, PASS or the first failure. These are the
// same checks Unity runs; passing here is not a Unity playtest.
public partial class RealmGame {
 IEnumerator RuleChecksProbe(string folder){
  yield return Frames(3);var log=new StringBuilder();
  Action<string,Action> run=(name,what)=>{var clock=System.Diagnostics.Stopwatch.StartNew();try{what();log.AppendLine("PASS "+name+" ("+clock.ElapsedMilliseconds+" ms)");}catch(Exception e){log.AppendLine("FAIL "+name+": "+e.Message);}File.WriteAllText(Path.Combine(folder,"rule-checks.txt"),log.ToString());};
  run("forces",ForcesChecks.Run);yield return null;run("soldiers stage one",SoldierChecks.Run);yield return null;run("race soldiers",RaceSoldierChecks.Run);yield return null;run("soldier ties",SoldierTieChecks.Run);yield return null;run("late soldiers",LateSoldierChecks.Run);yield return null;run("foreign arms",ForeignArmsChecks.Run);yield return null;run("diplomacy by technology",DiplomacyTechChecks.Run);yield return null;run("infernal depths",InfernalChecks.Run);yield return null;run("world achievements",MasteryChecks.Run);yield return null;run("fantasy creatures",FantasyCreatureChecks.Run);yield return null;run("garrisons",GarrisonChecks.Run);yield return null;run("gateway sites",GateSiteChecks.Run);yield return null;run("statecraft",StatecraftChecks.Run);yield return null;run("hill relief",()=>HillReliefChecks.Run((ok,what)=>{if(!ok)throw new Exception(what);}));yield return null;run("farm fields",()=>FarmFieldsChecks.Run((ok,what)=>{if(!ok)throw new Exception(what);}));yield return null;run("orders of 20 Dec, night",NightChecks.Run);yield return null;run("caravans and town roads",RoadsChecks.Run);yield return null;run("fantasy research tree",()=>{string bad=FantasyTechChecks.Run();if(bad!="")throw new System.Exception(bad);});
  Application.Quit();
 }
}
}
namespace ParadigmRealm {
// Development aid (22 Dec 2026): "-fullChecks <folder>" runs the whole of the engine checks that Unity's menu runs (Paradigm Realm >
// Run Engine Checks), inside the built game, for the days when the Unity editor cannot be opened. Every failing line of the content
// checks is listed (PR_CHECK_ALL), not only the first. Writes <folder>/full-checks.txt. Not a Unity test run.
public partial class RealmGame {
 IEnumerator FullChecksProbe(string folder){
  yield return Frames(3);var log=new StringBuilder();string file=Path.Combine(folder,"full-checks.txt");
  Environment.SetEnvironmentVariable("PR_CHECK_ALL","1");var soft=new System.Collections.Generic.List<string>();
  Application.LogCallback hear=(text,stack,type)=>{if(text!=null&&text.StartsWith("SOFTFAIL"))soft.Add(text);};Application.logMessageReceived+=hear;
  Action<string,Action> run=(name,what)=>{var clock=System.Diagnostics.Stopwatch.StartNew();soft.Clear();try{what();log.AppendLine((soft.Count==0?"PASS ":"FAIL ")+name+" ("+clock.ElapsedMilliseconds+" ms)");}catch(Exception e){log.AppendLine("FAIL "+name+": "+e.Message+" | "+(e.StackTrace??"").Replace("\r","").Split('\n')[0].Trim());}foreach(var s in soft)log.AppendLine("   "+s);File.WriteAllText(file,log.ToString());};
  run("diplomacy",DiplomacyChecks.Run);yield return null;run("foundation",FoundationChecks.Run);yield return null;run("content",ContentChecks.Run);yield return null;run("empire",EmpireChecks.Run);yield return null;run("strategy",StrategyChecks.Run);yield return null;run("settlement",SettlementChecks.Run);yield return null;
  Application.logMessageReceived-=hear;log.AppendLine("DONE");File.WriteAllText(file,log.ToString());Application.Quit();
 }
}
}
