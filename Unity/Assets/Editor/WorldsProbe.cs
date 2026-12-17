using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
namespace ParadigmRealm {
// Owner request, 17 Dec 2026 (step 1 of Design/WORLDS-ONE-AT-A-TIME-2026-12-16.md): how long is a late turn with every gateway
// open? Plays one game with no drawing and the simple bot of PlaytestProbe in the player's seat, on the owner's own set-up (Large
// globe, 4 home civilisations, 10 peoples a world), then plays it again from -probeSplit with every gateway open, and times both
// by whose the time is, world by world. Saves of both are left in the folder, for -turnProbe to time in the real build.
// Unity -batchmode -executeMethod ParadigmRealm.WorldsProbe.Run -probeOut <folder> [-probeTurns 200] [-probeSplit 100] [-probeSave <save>]
public static class WorldsProbe {
 static string Arg(string[] a,string k,string d){int i=Array.IndexOf(a,k);return i>=0&&i+1<a.Length?a[i+1]:d;}
 static string folder;static StringBuilder log=new StringBuilder();
 static void Say(string s){log.AppendLine(s);File.WriteAllText(Path.Combine(folder,"worlds.txt"),log.ToString());}
 static World Load(string json){var w=SaveCompaction.FromSave(json);w.UpgradeSave();w.dormantWorlds=true;w.EnableMaterials();return w;}
 static void OpenAll(World w,bool meet=true){foreach(var t in w.tiles.Where(x=>x.realm==0&&x.gateLink>0).ToList())w.OpenGate(t,"Probe:");w.gatesLocked=false;if(meet)for(int o=1;o<w.civCount;o++)if(w.IsNativeNation(o))w.met[o]=true;}
 sealed class Tally{public double all,home,shared,slowest;public double[] realm=new double[World.RealmCount+1];public int turns;public Dictionary<string,double> parts=new Dictionary<string,double>();}
 // The shared steps' names, as RealmProbe gives them.
 static readonly string[] Shared={"","territory","your economy","religion","influence","diplomacy","victory checks","gateways and projects","animals and barbarians","sickness","sight","rival diplomacy"};
 static void Turn(World w,Tally y){
  var it=w.TurnSteps().GetEnumerator();var c=new Stopwatch();double turn=0;
  while(true){c.Restart();bool more=it.MoveNext();double ms=c.Elapsed.TotalMilliseconds;turn+=ms;int who=more?it.Current%10000:-1;
   if(who>=1&&who<w.civCount){if(w.IsNativeNation(who))y.realm[CivilisationCatalog.NativeRealm(w.nations[who].civ)]+=ms;else y.home+=ms;}else{y.shared+=ms;int s=who<0?-1:who-w.civCount;string k=s>0&&s<Shared.Length?Shared[s]:"other "+s;double had;y.parts.TryGetValue(k,out had);y.parts[k]=had+ms;}if(!more)break;}
  y.all+=turn;y.slowest=Math.Max(y.slowest,turn);y.turns++;
 }
 static void Line(string name,World w,Tally y){
  double n=Math.Max(1,y.turns),peoples=y.realm.Sum();
  Say(name+" | turn "+w.turn+" | average "+(y.all/n).ToString("0")+" ms, slowest "+y.slowest.ToString("0")+" | home rivals "+(y.home/n).ToString("0")+", shared "+(y.shared/n).ToString("0")+", other worlds "+(peoples/n).ToString("0")+" ["+string.Join(" ",Enumerable.Range(1,World.RealmCount).Select(r=>r+(w.RealmAwake(r)?"":"z")+":"+(y.realm[r]/n).ToString("0")).ToArray())+"] | one core each at best "+((y.home+y.shared+y.realm.Max())/n).ToString("0")+" ms");
  Say("     cities home "+w.cities.Count(c=>!w.IsNativeNation(c.owner))+" / other "+w.cities.Count(c=>w.IsNativeNation(c.owner))+"; units home "+w.units.Count(u=>!w.IsNativeNation(u.owner))+" / other "+w.units.Count(u=>w.IsNativeNation(u.owner))+"; gates open "+(w.openedGates==null?0:w.openedGates.Count)+(w.gatesLocked?"":" (all)")+"; your cities "+w.cities.Count(c=>c.owner==0)+"; memory "+(GC.GetTotalMemory(true)/1048576)+" MB");
  Say("     shared work "+string.Join(", ",y.parts.OrderByDescending(p=>p.Value).Take(7).Select(p=>p.Key+" "+(p.Value/n).ToString("0")).ToArray()));
  if(World.decisionTimes!=null){Say("     decisions "+string.Join(", ",World.decisionTimes.OrderByDescending(p=>p.Value).Take(7).Select(p=>p.Key+" "+(p.Value/n).ToString("0")).ToArray()));World.decisionTimes.Clear();}
 }
 static void Play(string name,World w,int until,int window){
  var target=new Dictionary<int,int>();int wait=0;var y=new Tally();World.decisionTimes=new Dictionary<string,double>();
  while(w.turn<until&&w.result==""){PlaytestProbe.Bot(w,target,ref wait);Turn(w,y);Jobs(w);if(y.turns==window){Line(name,w,y);y=new Tally();}}
  if(y.turns>0)Line(name,w,y);if(w.result!="")Say(name+" ended: "+w.result);
 }
 static void Fate(string name,World w){foreach(bool native in new[]{false,true}){var who=Enumerable.Range(1,w.civCount-1).Where(o=>w.IsNativeNation(o)==native).ToArray();var alive=who.Where(o=>w.cities.Any(c=>c.owner==o)).ToArray();var set=new HashSet<int>(who);var towns=w.cities.Where(c=>set.Contains(c.owner)).ToList();
  Say("     "+name+" turn "+w.turn+(native?" distant peoples: ":" home rivals: ")+"alive "+alive.Length+"; quiet "+who.Count(o=>w.Quiet(o))+"; at war "+alive.Count(o=>Enumerable.Range(0,w.civCount).Any(k=>w.AtWar(o,k)))+"; cities "+towns.Count+", size "+towns.Sum(c=>c.pop)+"; workers "+w.units.Count(u=>set.Contains(u.owner)&&u.type==1)+", soldiers "+who.Sum(o=>w.SoldierCount(o))+"; farms and mines "+w.tiles.Count(t=>set.Contains(t.owner)&&(t.farm||t.mine))+", roads "+w.tiles.Count(t=>set.Contains(t.owner)&&t.road)+"; technologies "+(alive.Length==0?0:alive.Average(o=>w.nations[o].tech.Count(x=>x))).ToString("0.0")+"; gold "+who.Sum(o=>w.nations[o].gold)+"; met by you "+who.Count(o=>w.met[o]));JobsLine(w,native,who);}}
 // What the workers do, summed over the turns since the last line: how many worker-turns go on each thing, and what work is begun.
 static readonly Dictionary<string,int>[] doing={new Dictionary<string,int>(),new Dictionary<string,int>()};static readonly Dictionary<int,int> lastJob=new Dictionary<int,int>();
 static void Add(Dictionary<string,int> d,string k){int n;d.TryGetValue(k,out n);d[k]=n+1;}
 static void Jobs(World w){foreach(var u in w.units)if(u.type==1&&u.owner>0){var d=doing[w.IsNativeNation(u.owner)?1:0];int was;lastJob.TryGetValue(u.id,out was);if(u.job!=was&&u.job>0)Add(d,"BEGUN "+World.JobNames[u.job]);lastJob[u.id]=u.job;
  Add(d,u.unfed?"unfed":u.flee!=0?"fleeing":u.job>0?"working: "+World.JobNames[u.job]:u.hasOrder?"walking":u.autoJob>0&&u.x==u.destinationX&&u.y==u.destinationY&&!(u.autoJob==1&&w.At(u.x,u.y).road)&&!(u.autoJob==2&&w.At(u.x,u.y).farm)&&!(u.autoJob==3&&w.At(u.x,u.y).mine)?"standing where it was sent, work not begun":"idle, nothing chosen");}}
 static void JobsLine(World w,bool native,int[] who){var d=doing[native?1:0];int all=Math.Max(1,d.Where(p=>!p.Key.StartsWith("BEGUN")).Sum(p=>p.Value));if(d.Count>0)Say("       workers: "+string.Join("; ",d.OrderByDescending(p=>p.Value).Select(p=>p.Key+" "+p.Value+(p.Key.StartsWith("BEGUN")?"":" ("+(100*p.Value/all)+"%)")).ToArray()));d.Clear();
  string[] need={"agriculture","mining","toolmaking","wheel"};int farm=0,mine=0,clear=0,worked=0,bare=0;foreach(var o in who){if(!w.cities.Any(c=>c.owner==o))continue;var used=new HashSet<Tile>(w.cities.Where(c=>c.owner==o).SelectMany(w.Worked));worked+=used.Count;foreach(var t in w.tiles){if(t.owner!=o)continue;var p=new Unit{owner=o,type=1,x=t.x,y=t.y,moves=1};bool f=w.JobReason(p,2)=="",m=w.JobReason(p,3)=="",c=w.JobReason(p,5)=="";if(f)farm++;if(m)mine++;if(c)clear++;if(used.Contains(t)&&(f||m||c))bare++;}}
  Say("       land still open to a farm "+farm+", a mine "+mine+", clearing "+clear+"; tiles worked by citizens "+worked+", of which could be improved now "+bare+"; peoples with "+string.Join(", ",need.Select(n=>n+" "+who.Count(o=>w.HasTech(o,n))).ToArray()));}
 public static void Run(){
  var a=Environment.GetCommandLineArgs();folder=Arg(a,"-probeOut","worlds-probe");Directory.CreateDirectory(folder);int turns=int.Parse(Arg(a,"-probeTurns","200")),split=int.Parse(Arg(a,"-probeSplit","100"));string save=Arg(a,"-probeSave","");
  try{
   // -probeLate <save>: ten turns of one late save in six states (-probeState N: from the Nth on), each loaded afresh, so only the state differs.
   // -probeSame <save>: the whole saved state's fingerprint after every turn, as it is and with every gateway open (nobody met, then
   // everyone met). Run it before and after a change meant to alter speed only: the fingerprints must not differ.
   string same=Arg(a,"-probeSame","");if(same!=""){string json=File.ReadAllText(same);int count=int.Parse(Arg(a,"-probeTurns","12"));for(int k=0;k<3;k++){var v=Load(json);if(k>0)OpenAll(v,k==2);var target=new Dictionary<int,int>();int wait=0;var sum=new Tally();
     for(int n=0;n<count;n++){PlaytestProbe.Bot(v,target,ref wait);Turn(v,sum);using(var sha=System.Security.Cryptography.SHA256.Create())Say("state "+k+" turn "+v.turn+" "+BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(JsonUtility.ToJson(v)))).Replace("-","").Substring(0,24));}
     Say("time "+k+": "+(sum.all/sum.turns).ToString("0")+" ms a turn");}
    Say("DONE");EditorApplication.Exit(0);return;}
   // -probeGame <save>: opens every gateway and plays on for -probeTurns, saying every 20 turns how long turns take and how the peoples do.
   if(Arg(a,"-probeNoQuiet","")=="1")World.QuietOn=false;if(Arg(a,"-probeWait","")=="1")World.BeginOnArrival=false;
   // -probeFresh N: N new games (one people a world, four civilisations, two map sizes), each played twice for -probeTurns: workers waiting as they did, then beginning on arrival.
   int fresh=int.Parse(Arg(a,"-probeFresh","0"));if(fresh>0){for(int k=0;k<fresh;k++)foreach(bool begin in new[]{false,true}){World.BeginOnArrival=begin;var v=World.New(7100+k*37,"Probe",0,1,1,0,1+k%2,2,4,hex:true,peoplesPerWorld:1,level:DifficultyTable.Steward,wild:true,rations:true,animalShare:World.AnimalShares[3]);v.dormantWorlds=true;v.EnableMaterials();foreach(var d in doing)d.Clear();lastJob.Clear();
     string name="game "+(k+1)+(begin?" BEGIN":" wait");var target=new Dictionary<int,int>();int wait=0;while(v.turn<turns&&v.result==""){PlaytestProbe.Bot(v,target,ref wait);Turn(v,new Tally());Jobs(v);if(v.turn%50==0||v.turn>=turns||v.result!="")Fate(name+" (yours "+v.cities.Count(c=>c.owner==0)+" cities, at war with you "+Enumerable.Range(1,v.civCount-1).Count(o=>v.AtWar(0,o))+(v.result!=""?", ended: "+v.result:"")+")",v);}}
    Say("DONE");EditorApplication.Exit(0);return;}string game=Arg(a,"-probeGame","");if(game!=""){var v=Load(File.ReadAllText(game));if(Arg(a,"-probeShut","")!="1")OpenAll(v,Arg(a,"-probeMeet","1")=="1");int until=v.turn+int.Parse(Arg(a,"-probeTurns","100"));Fate("start",v);while(v.turn<until&&v.result==""){int to=Math.Min(until,v.turn+20);Play("open",v,to,20);Fate("open",v);}Say("DONE");EditorApplication.Exit(0);return;}
   string late=Arg(a,"-probeLate","");if(late!=""){string json=File.ReadAllText(late);
    for(int k=int.Parse(Arg(a,"-probeState","0"));k<6;k++){var v=Load(json);string[] names={"gates as they are","gates as they are, but no world asleep","every gate open, nobody met","every gate as it is, every people met","every gate open, every people met","six gates open, the seventh sealed, every people met"};if(k==1)v.dormantWorlds=false;if(k==2||k==4)OpenAll(v,k==4);if(k==5)foreach(var g in v.tiles.Where(x=>x.realm==0&&x.gateLink>0).ToList())if(v.openedGates==null||v.openedGates.Count<6)v.OpenGate(g,"Probe:");if(k==3||k==5)for(int o=1;o<v.civCount;o++)if(v.IsNativeNation(o))v.met[o]=true;Play(names[k],v,v.turn+10,10);}
    Say("DONE");EditorApplication.Exit(0);return;}
   if(save!=""){
    string own=File.ReadAllText(save);var shut=Load(own);int from=shut.turn;Say("OWNER'S SAVE turn "+from+", "+shut.tiles.Length+" tiles, "+shut.civCount+" nations");
    Play("own save, as it is",shut,from+10,10);var open=Load(own);OpenAll(open);File.WriteAllText(Path.Combine(folder,"own-open.json"),JsonUtility.ToJson(open));Play("own save, all open",open,from+10,10);}
   var w=World.New(4242,"Probe",0,1,1,0,3,1,4,hex:true,peoplesPerWorld:10,level:DifficultyTable.Steward,wild:true,rations:true,animalShare:World.AnimalShares[3]);
   w.barbarians=true;w.nationalForces=true;w.dormantWorlds=true;w.lifeways=true;w.EnableStatecraft();w.EnableGarrisons();w.EnableMaterials();w.EnableDimensions();
   Say("NEW GAME "+w.tiles.Length+" tiles, "+w.civCount+" nations");
   Play("shut",w,split,20);string at=JsonUtility.ToJson(w);
   Play("shut",w,turns,20);string end=JsonUtility.ToJson(w);File.WriteAllText(Path.Combine(folder,"late-shut.json"),end);
   {var now=Load(end);OpenAll(now);File.WriteAllText(Path.Combine(folder,"late-just-opened.json"),JsonUtility.ToJson(now));Play("opened only now",now,turns+10,10);}
   {var b=Load(at);OpenAll(b);Play("all open since "+split,b,turns,20);File.WriteAllText(Path.Combine(folder,"late-open.json"),JsonUtility.ToJson(b));}
   Say("DONE");
  }catch(Exception e){Say("FAILED: "+e);}
  EditorApplication.Exit(0);
 }
}
}
