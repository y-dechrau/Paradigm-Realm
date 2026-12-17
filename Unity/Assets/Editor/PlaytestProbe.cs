using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
namespace ParadigmRealm {
// Owner request, 12 Dec 2026: play a hundred games and look for errors, glitches and things to improve. This plays whole games
// with no drawing, set up as New Game sets them up, with a simple bot in the player's seat: it founds cities where the settler
// adviser suggests, lets every city manage itself, sets workers to develop and scouts to explore, raises soldiers on the Forces
// rules, and answers edicts, the pantheon and the traditions questions. It does not use diplomacy, the city screen or gateways.
// Each game varies seed, map size, number of rivals and difficulty. It records every exception with where it happened, checks the
// world for impossible states as it goes, and writes figures at turn milestones for the player and the rivals.
// Unity -batchmode -executeMethod ParadigmRealm.PlaytestProbe.Run -probeOut <folder> [-probeGames 100] [-probeFrom 0] [-probeTurns 250]
// Files: games.csv (a row per game and milestone), errors.txt, progress.txt. This is not a person playing: say so in any report.
public static class PlaytestProbe {
 static string Arg(string[] a,string k,string d){int i=Array.IndexOf(a,k);return i>=0&&i+1<a.Length?a[i+1]:d;}
 static readonly int[] Sizes={0,1,1,2,1},Marks={25,50,100,150,200,250,300,400};
 static string outDir;static StringBuilder errors=new StringBuilder();static int errorCount;
 static void Problem(int game,World w,string kind,string what){errorCount++;string line="game "+game+" seed "+w.seed+" turn "+w.turn+" ["+kind+"] "+what;File.AppendAllText(Path.Combine(outDir,"errors.txt"),line+"\n");}
 // -probeProfile N: from turn N, time every piece of End Turn for six turns and write profile.txt (use with one game).
 static int profileFrom;static Dictionary<string,double> pieces=new Dictionary<string,double>();
 static void Timed(World w){
  if(World.decisionTimes==null)World.decisionTimes=new Dictionary<string,double>();var clock=new Stopwatch();var it=w.TurnSteps().GetEnumerator();
  while(true){clock.Restart();bool more=it.MoveNext();double ms=clock.Elapsed.TotalMilliseconds;int who=more?it.Current%10000:-1,part=more?it.Current/10000:0;
   string k=!more?"after the last step":who>=1&&who<w.civCount?(w.IsNativeNation(who)?"parallel people":"home rival "+who)+" part "+part:"shared step "+(who-w.civCount)+" part "+part;
   double had;pieces.TryGetValue(k,out had);pieces[k]=had+ms;if(!more)break;}
 }
 static void WriteProfile(World w){
  var sb=new StringBuilder("turn "+w.turn+", cities "+w.cities.Count+", units "+w.units.Count+", nations "+w.civCount+"\nPIECES (ms over the profiled turns)\n");
  foreach(var p in pieces.OrderByDescending(x=>x.Value).Take(25))sb.Append(p.Value.ToString("0").PadLeft(8)+"  "+p.Key+"\n");
  sb.Append("your units with a standing order: "+w.units.Count(u=>u.owner==0&&u.hasOrder)+"\nDECISIONS\n");if(World.decisionTimes!=null)foreach(var p in World.decisionTimes.OrderByDescending(x=>x.Value).Take(25))sb.Append(p.Value.ToString("0").PadLeft(8)+"  "+p.Key+"\n");
  for(int o=0;o<w.civCount;o++)if(!w.IsNativeNation(o))sb.Append("nation "+o+": cities "+w.cities.Count(c=>c.owner==o)+", units "+w.units.Count(u=>u.owner==o)+" ("+string.Join(", ",w.units.Where(u=>u.owner==o).GroupBy(u=>u.type).Select(x=>x.Count()+" "+World.UnitNames[x.Key]).ToArray())+"), at war with "+string.Join(",",Enumerable.Range(0,w.civCount).Where(b=>b!=o&&w.AtWar(o,b)).Select(b=>b.ToString()).ToArray())+"\n");
  foreach(var u in w.units.Where(x=>x.owner==0&&x.hasOrder)){var c=new Stopwatch();c.Start();int n1=w.Route(u,u.destinationX,u.destinationY).Count;double t1=c.Elapsed.TotalMilliseconds;c.Restart();int n2=w.Route(u,u.destinationX,u.destinationY,true).Count;double t2=c.Elapsed.TotalMilliseconds;
   var d=w.At(u.destinationX,u.destinationY);sb.Append("order: "+World.UnitNames[u.type]+" at "+u.x+","+u.y+" (terrain "+w.At(u.x,u.y).terrain+", owner "+w.At(u.x,u.y).owner+") to "+u.destinationX+","+u.destinationY+" (terrain "+d.terrain+", owner "+d.owner+", city "+w.cities.Any(k=>k.x==d.x&&k.y==d.y)+", units there "+w.units.Count(k=>k.x==d.x&&k.y==d.y)+") distance "+w.Distance(u.x,u.y,d.x,d.y)+" moves "+u.moves+" stack "+u.stack+": route "+n1+" steps in "+t1.ToString("0")+" ms, ignoring units "+n2+" in "+t2.ToString("0")+" ms\n");}
  File.WriteAllText(Path.Combine(outDir,"profile.txt"),sb.ToString());
 }
 public static void Run(){
  var args=Environment.GetCommandLineArgs();profileFrom=int.Parse(Arg(args,"-probeProfile","0"));outDir=Arg(args,"-probeOut","playtest");Directory.CreateDirectory(outDir);
  int games=int.Parse(Arg(args,"-probeGames","100")),from=int.Parse(Arg(args,"-probeFrom","0")),turns=int.Parse(Arg(args,"-probeTurns","250"));
  string csv=Path.Combine(outDir,"games.csv");
  if(from==0||!File.Exists(csv))File.WriteAllText(csv,"game,seed,size,civs,level,peoples,turn,result,p_cities,p_citizens,p_techs,p_gold,p_net,p_era,p_soldiers,p_units,p_idle,p_disorder,p_timber,p_stone,p_rank,r_alive,r_cities,r_citizens,r_techs,r_gold,r_net,r_era,r_soldiers,r_debt_turns,r_hungry_turns,r_disorder_turns,r_min_cities,r_max_cities,wars_rr,wars_pr,animals,dens,camps,raiders,gates_open,colonies,natives_alive,turn_ms_avg,turn_ms_max,p_first_city,p_second_city,p_cities_lost,p_settlers_waiting\n");
  for(int g=from;g<games;g++){
   try{Play(g,turns,csv);}catch(Exception e){File.AppendAllText(Path.Combine(outDir,"errors.txt"),"game "+g+" [setup] "+e+"\n");errorCount++;}
   File.WriteAllText(Path.Combine(outDir,"progress.txt"),(g+1)+" of "+games+" games, "+errorCount+" problems, "+DateTime.Now.ToString("HH:mm:ss"));
   GC.Collect();}
  File.WriteAllText(Path.Combine(outDir,"done.txt"),"done "+errorCount+" problems");
  EditorApplication.Exit(0);
 }
 static void Play(int g,int turns,string csv){
  int seed=9000+g*37,size=Sizes[g%Sizes.Length],civs=Math.Min(World.MaxCivsBySize[size],3+g%4),level=g%8,peoples=g%10==9?10:3;
  var w=World.New(seed,"Probe",0,1,1,0,size,2,civs,hex:true,peoplesPerWorld:peoples,level:level,wild:true,rations:true,animalShare:World.AnimalShares[2+g%2]);
  w.barbarians=true;w.nationalForces=true;w.dormantWorlds=true;w.lifeways=true;w.EnableStatecraft();w.EnableGarrisons();w.EnableMaterials();w.EnableDimensions();
  var target=new Dictionary<int,int>();var seenProblems=new HashSet<string>();var clock=new Stopwatch();
  double msSum=0,msMax=0;int msN=0,firstCity=-1,secondCity=-1,lost=0,lastCities=0,pDisorder=0,rDebt=0,rHungry=0,rDisorder=0,warsRR=0,warsPR=0,settlerWait=0;
  var wasWar=new HashSet<int>();string head=g+","+seed+","+World.MapSizeNames[size]+","+civs+","+level+","+peoples+",";
  for(int t=1;t<=turns&&w.result==""&&(profileFrom<=0||w.turn<profileFrom+6);t++){
   try{Bot(w,target,ref settlerWait);}catch(Exception e){Once(seenProblems,g,w,"exception in bot",Short(e));}
   clock.Restart();
   try{if(profileFrom>0&&w.turn>=profileFrom)Timed(w);else w.EndTurn();}catch(Exception e){Problem(g,w,"EXCEPTION in End Turn",Short(e));Row(csv,head,w,"crashed",pDisorder,rDebt,rHungry,rDisorder,warsRR,warsPR,msSum/Math.Max(1,msN),msMax,firstCity,secondCity,lost,settlerWait);return;}
   double ms=clock.Elapsed.TotalMilliseconds;msSum+=ms;msN++;if(ms>msMax)msMax=ms;if(ms>4000)Once(seenProblems,g,w,"slow turn",((int)ms)+" ms");
   int mine=w.cities.Count(c=>c.owner==0);if(mine>0&&firstCity<0)firstCity=w.turn;if(mine>1&&secondCity<0)secondCity=w.turn;if(mine<lastCities)lost+=lastCities-mine;lastCities=mine;
   foreach(var c in w.cities){if(c.owner==0){if(w.Disorder(c))pDisorder++;}else if(!w.IsNativeNation(c.owner)&&w.Disorder(c))rDisorder++;}
   for(int o=1;o<w.civCount;o++){if(w.IsNativeNation(o)||!w.Survives(o))continue;if(w.nations[o].gold<0)rDebt++;if(w.nations[o].rationShort>0)rHungry++;}
   for(int a=0;a<w.civCount;a++){if(w.IsNativeNation(a))continue;for(int b=a+1;b<w.civCount;b++){if(w.IsNativeNation(b))continue;int key=a*1000+b;bool war=w.AtWar(a,b);if(war&&wasWar.Add(key)){if(a==0)warsPR++;else warsRR++;}if(!war)wasWar.Remove(key);}}
   if(w.turn%10==0)Sanity(g,w,seenProblems);
   if(Array.IndexOf(Marks,w.turn)>=0)Row(csv,head,w,"",pDisorder,rDebt,rHungry,rDisorder,warsRR,warsPR,msSum/Math.Max(1,msN),msMax,firstCity,secondCity,lost,settlerWait);
  }
  if(profileFrom>0)WriteProfile(w);
  try{if(!w.Valid())Problem(g,w,"invalid world",w.WhyInvalid());}catch(Exception e){Problem(g,w,"EXCEPTION in Valid",Short(e));}
  Row(csv,head,w,w.result==""?"running":w.result.Replace(',',';'),pDisorder,rDebt,rHungry,rDisorder,warsRR,warsPR,msSum/Math.Max(1,msN),msMax,firstCity,secondCity,lost,settlerWait);
 }
 static string Short(Exception e){var lines=e.ToString().Split('\n').Select(x=>x.Trim()).Where(x=>x.Length>0).Take(5).ToArray();return string.Join(" | ",lines);}
 static void Once(HashSet<string> seen,int g,World w,string kind,string what){if(seen.Add(kind+what))Problem(g,w,kind,what);}
 internal static void Bot(World w,Dictionary<int,int> target,ref int settlerWait){
  w.researchPrompts.Clear();w.buildPrompts.Clear();w.buildNotices.Clear();w.rivalCalls.Clear();w.newContacts.Clear();
  if(w.research<0||!w.AvailableTech(0).Contains(w.research)){var open=w.AvailableTech(0);if(open.Count>0)w.SelectResearch(open[(w.turn/7)%open.Count]);}
  int era=w.PendingEdict(0);if(era>=0)w.ChooseEdict(0,era,(w.seed+era)%3);
  var me=w.nations[0];if(me.pantheon<0&&me.faith>=World.PantheonCost)for(int p=0;p<ReligionCatalog.PantheonNames.Length;p++)if(w.ChoosePantheon(0,(p+w.seed)%ReligionCatalog.PantheonNames.Length))break;
  if(w.wayChoices!=null)foreach(var e in w.wayChoices.Where(x=>x.owner==0).ToList())for(int k=0;k<3;k++)if(w.WayOptionProblem(e,k)==""&&w.WayResolve(e,k))break;
  foreach(var c in w.cities)if(c.owner==0)c.autoManage=true;
  var cities=w.cities.Where(c=>c.owner==0).ToList();
  foreach(var u in w.units.Where(x=>x.owner==0).ToList()){
   if(!w.units.Contains(u))continue;
   if(u.type==0){
    if(cities.Count==0){w.Found(u);cities=w.cities.Where(c=>c.owner==0).ToList();continue;}
    if(u.hasOrder)continue;int want;
    if(target.TryGetValue(u.id,out want)&&want==u.y*100000+u.x){if(w.Found(u)!=null){target.Remove(u.id);cities=w.cities.Where(c=>c.owner==0).ToList();continue;}target.Remove(u.id);}
    var sites=w.SettlementOptions(u,3);var best=sites.Where(s=>!s.threat).OrderByDescending(s=>s.score).FirstOrDefault()??sites.OrderByDescending(s=>s.score).FirstOrDefault();
    if(best==null){settlerWait++;continue;}
    if(best.x==u.x&&best.y==u.y){if(w.Found(u)!=null)cities=w.cities.Where(c=>c.owner==0).ToList();else settlerWait++;continue;}
    if(w.Order(u,best.x,best.y))target[u.id]=best.y*100000+best.x;else settlerWait++;
   }else if(u.type==1){if(!u.autoWork&&u.flee==0)w.SetAutoWork(u,true);}
   else if(World.Power[u.type]<=0||u.type==3){if(w.UnitIdle(u)&&World.CanExplore(u.type))w.AutoExplore(u);}
   else if(w.UnitIdle(u)){
    var here=cities.FirstOrDefault(c=>c.x==u.x&&c.y==u.y);
    if(here!=null&&w.units.Count(o=>o.owner==0&&o.x==u.x&&o.y==u.y&&World.Power[o.type]>0)<=2){u.fortified=true;continue;}
    var need=cities.OrderBy(c=>w.units.Count(o=>o.owner==0&&o.x==c.x&&o.y==c.y&&World.Power[o.type]>0)).ThenBy(c=>w.Distance(u.x,u.y,c.x,c.y)).FirstOrDefault();
    if(need==null||(need.x==u.x&&need.y==u.y)||!w.Order(u,need.x,need.y))u.fortified=true;
   }
  }
  if(cities.Count>0&&w.turn%4==0){
   int soldiers=w.units.Count(u=>u.owner==0&&World.Power[u.type]>0&&u.type!=3);bool war=false;for(int o=1;o<w.civCount;o++)if(w.AtWar(0,o))war=true;
   if(soldiers<cities.Count*(war?3:1)+1)foreach(int type in new[]{6,5,7,4,2})if(w.Raise(0,type,null)=="")break;
  }
 }
 // States the rules should never allow. Each kind is reported once a game.
 static void Sanity(int g,World w,HashSet<string> seen){
  var cityAt=new Dictionary<int,City>();
  foreach(var c in w.cities){
   int key=c.y*100000+c.x;if(cityAt.ContainsKey(key))Once(seen,g,w,"two cities on one tile","");else cityAt[key]=c;
   if(c.pop<1)Once(seen,g,w,"city with no citizens","owner "+c.owner);
   var t=w.At(c.x,c.y);if(t==null)Once(seen,g,w,"city off the map","");else if(PixelArt.IsWater(t.terrain))Once(seen,g,w,"city on water","terrain "+t.terrain);
   if(c.owner<0||c.owner>=w.civCount)Once(seen,g,w,"city with no owner","owner "+c.owner);
  }
  var soldierAt=new Dictionary<int,int>();
  foreach(var u in w.units){
   var t=w.At(u.x,u.y);if(t==null){Once(seen,g,w,"unit off the map","type "+u.type);continue;}
   if(u.owner<0||u.owner>=w.civCount){Once(seen,g,w,"unit with no owner","owner "+u.owner);continue;}
   if(u.hp<=0)Once(seen,g,w,"dead unit still on the map","type "+u.type);
   bool water=PixelArt.IsWater(t.terrain);bool naval=World.IsNaval(u.type);
   if(naval&&!water&&!cityAt.ContainsKey(u.y*100000+u.x)&&!t.road&&t.terrain!=7)Once(seen,g,w,"ship on dry land","type "+u.type+" terrain "+t.terrain);
   if(World.Power[u.type]>0){int key=u.y*100000+u.x,other;if(soldierAt.TryGetValue(key,out other)){if(other!=u.owner&&w.AtWar(other,u.owner))Once(seen,g,w,"enemy soldiers share a tile","");}else soldierAt[key]=u.owner;}
   City here;if(cityAt.TryGetValue(u.y*100000+u.x,out here)&&here.owner!=u.owner&&w.AtWar(here.owner,u.owner))Once(seen,g,w,"unit inside an enemy city","unit owner "+u.owner+" city owner "+here.owner);
  }
  for(int o=0;o<w.civCount;o++){
   var n=w.nations[o];if(n.timber<0||n.stone<0)Once(seen,g,w,"negative timber or stone","owner "+o+" timber "+n.timber+" stone "+n.stone);
   int gold=o==0?w.gold:n.gold;if(gold<-2000)Once(seen,g,w,"debt below -2000","owner "+o+(w.IsNativeNation(o)?" (parallel world)":"")+" gold "+gold);
   if(n.faith<0)Once(seen,g,w,"negative faith","owner "+o+" faith "+n.faith);
   if(!w.IsNativeNation(o)&&o>0&&w.Survives(o)&&w.turn>=60&&!w.cities.Any(c=>c.owner==o))Once(seen,g,w,"rival alive with no city after turn 60","owner "+o);
  }
  if(w.animals!=null){foreach(var a in w.animals){var t=w.At(a.x,a.y);if(t==null)Once(seen,g,w,"animal off the map","");else if(PixelArt.IsWater(t.terrain))Once(seen,g,w,"animal on water","kind "+a.kind+" terrain "+t.terrain);}
   if(w.animals.Count>w.AnimalLimit()*3+10)Once(seen,g,w,"animals far above their limit",w.animals.Count+" against "+w.AnimalLimit());}
 }
 static void Row(string csv,string head,World w,string result,int pDisorder,int rDebt,int rHungry,int rDisorder,int warsRR,int warsPR,double msAvg,double msMax,int firstCity,int secondCity,int lost,int settlerWait){
  var rivals=Enumerable.Range(1,w.civCount-1).Where(o=>!w.IsNativeNation(o)).ToList();var alive=rivals.Where(o=>w.Survives(o)).ToList();double n=Math.Max(1,alive.Count);
  Func<int,int> soldiers=o=>w.units.Count(u=>u.owner==o&&World.Power[u.type]>0&&u.type!=3);Func<int,int> cityCount=o=>w.cities.Count(c=>c.owner==o);
  int net=0;try{net=w.Budget(0)[2];}catch{}
  int rank=1+alive.Count(o=>w.Citizens(o)>w.Citizens(0));
  var sb=new StringBuilder(head);
  sb.Append(w.turn).Append(',').Append(result).Append(',').Append(cityCount(0)).Append(',').Append(w.Citizens(0)).Append(',').Append(w.tech.Count(x=>x)).Append(',').Append(w.gold).Append(',').Append(net).Append(',').Append(w.Era(0)).Append(',').Append(soldiers(0)).Append(',').Append(w.units.Count(u=>u.owner==0)).Append(',').Append(w.units.Count(u=>u.owner==0&&w.UnitIdle(u))).Append(',').Append(pDisorder).Append(',').Append(w.nations[0].timber).Append(',').Append(w.nations[0].stone).Append(',').Append(rank).Append(',');
  sb.Append(alive.Count).Append(',').Append((alive.Sum(cityCount)/n).ToString("0.0")).Append(',').Append((alive.Sum(o=>w.Citizens(o))/n).ToString("0.0")).Append(',').Append((alive.Sum(o=>w.nations[o].tech.Count(x=>x))/n).ToString("0.0")).Append(',').Append((alive.Sum(o=>w.nations[o].gold)/n).ToString("0")).Append(',');
  double rnet=0;foreach(int o in alive){try{rnet+=w.Budget(o)[2];}catch{}}
  sb.Append((rnet/n).ToString("0.0")).Append(',').Append((alive.Sum(o=>w.Era(o))/n).ToString("0.0")).Append(',').Append((alive.Sum(soldiers)/n).ToString("0.0")).Append(',').Append(rDebt).Append(',').Append(rHungry).Append(',').Append(rDisorder).Append(',').Append(alive.Count==0?0:alive.Min(cityCount)).Append(',').Append(alive.Count==0?0:alive.Max(cityCount)).Append(',');
  sb.Append(warsRR).Append(',').Append(warsPR).Append(',').Append(w.animals==null?0:w.animals.Count).Append(',').Append(w.dens==null?0:w.dens.Count).Append(',').Append(w.camps==null?0:w.camps.Count).Append(',').Append(w.raiders==null?0:w.raiders.Count).Append(',').Append(w.openedGates==null?0:w.openedGates.Count).Append(',').Append(w.colonies==null?0:w.colonies.Count).Append(',').Append(Enumerable.Range(1,w.civCount-1).Count(o=>w.IsNativeNation(o)&&w.Survives(o))).Append(',');
  sb.Append(msAvg.ToString("0")).Append(',').Append(msMax.ToString("0")).Append(',').Append(firstCity).Append(',').Append(secondCity).Append(',').Append(lost).Append(',').Append(settlerWait).Append('\n');
  File.AppendAllText(csv,sb.ToString());
 }
}
}
