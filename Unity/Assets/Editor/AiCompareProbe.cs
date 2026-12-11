using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
namespace ParadigmRealm {
// A reusable headless comparison of rival behaviour (owner brief, 6 Dec 2026). It plays the same seeded games twice, once as built
// and once with a feature switched on, with no drawing and a passive player kept at peace, and writes what each rival did side
// by side: where it settled, what it holds, what it traded and agreed, its wars, growth and learning. The feature under test is
// strategic ambitions (World.ambitionsOn); to compare something else, change Switch below.
// Unity -batchmode -executeMethod ParadigmRealm.AiCompareProbe.Run -probeOut <file.md> [-probeTurns 150] [-probeSeeds 6100,6137,6174,6211]
// The four prototype kingdoms are given the rival seats in a different order on each seed, so no kingdom always has the same land.
public static class AiCompareProbe {
 static bool garrisonSwitch;// -probeSwitch garrison: compare the garrison rules instead of ambitions
 static void Switch(World w,bool on){if(garrisonSwitch){w.garrisonRules=on;}else w.ambitionsOn=on;}
 static readonly int[] Kingdoms={0,7,1,11};// Azure Crown, Frostpeak Realm, Oasis Sultanate, Steppe Horde
 static string Arg(string[] a,string k,string d){int i=Array.IndexOf(a,k);return i>=0&&i+1<a.Length?a[i+1]:d;}
 sealed class Tally{public int cities,coastal,water,citizens,techs,gold,minedRes,seaRes,mounts,tradeRes,high,open,warTurns,wars,pacts,routes,soldiers,disorder,bare,firstCityTurn=-1,thirdCityTurn=-1;public bool alive;public List<string> sites=new List<string>();}
 static readonly string[] Cols={"cities","by the coast","by fresh water","hills/mountains beside (avg)","open ground beside (avg)","mined resources held","sea resources held","mounts held","trade-rich resources held","citizens","technologies","gold","soldiers","pacts held","trade routes","wars begun","turns at war","third city by turn","city-turns in disorder","city-turns size 6+ with no soldier near"};
 static double[] Row(Tally t){double c=Math.Max(1,t.cities);return new double[]{t.cities,t.coastal,t.water,t.high/c,t.open/c,t.minedRes,t.seaRes,t.mounts,t.tradeRes,t.citizens,t.techs,t.gold,t.soldiers,t.pacts,t.routes,t.wars,t.warTurns,t.thirdCityTurn<0?double.NaN:t.thirdCityTurn,t.disorder,t.bare};}
 static Dictionary<int,Tally> Play(int seed,int turns,bool on,int rotate,StringBuilder log){
  var w=World.New(seed,"Probe",0,1,1,0,2,2,5,hex:true,natives:false,level:DifficultyTable.Steward,wild:true,rations:true,animalShare:100);
  w.nationalForces=true;w.EnableMaterials();w.lifeways=true;w.barbarians=true;w.EnableStatecraft();Switch(w,on);
  for(int o=1;o<w.civCount&&o<=Kingdoms.Length;o++){int civ=Kingdoms[(o-1+rotate)%Kingdoms.Length];var n=w.nations[o];n.civ=civ;n.name=CivilisationCatalog.Names[civ];n.leader=CivilisationCatalog.Leaders[civ];n.portrait=CivilisationCatalog.Portraits[civ];n.traits=(int[])CivilisationCatalog.Traits[civ].Clone();}
  var founder=w.units.FirstOrDefault(u=>u.owner==0&&u.type==0);if(founder!=null)w.Found(founder);
  var tally=new Dictionary<int,Tally>();for(int o=1;o<w.civCount;o++)tally[w.nations[o].civ]=new Tally();
  var seen=new HashSet<int>();var wasWar=new HashSet<int>();
  for(int t=1;t<=turns&&w.result=="";t++){
   for(int o=1;o<w.civCount;o++)w.Relation(0,o).peaceUntil=w.turn+10;
   if(w.research<0||!w.AvailableTech(0).Contains(w.research))w.SelectResearch(w.AvailableTech(0).DefaultIfEmpty(0).First());
   w.researchPrompts.Clear();w.buildPrompts.Clear();w.buildNotices.Clear();w.rivalCalls.Clear();w.newContacts.Clear();w.EndTurn();
   foreach(var c in w.cities){if(c.owner<=0||c.owner>=w.civCount||!seen.Add(c.id))continue;Tally ty;if(!tally.TryGetValue(w.nations[c.owner].civ,out ty))continue;
    int n=w.cities.Count(k=>k.owner==c.owner);if(ty.firstCityTurn<0)ty.firstCityTurn=w.turn;if(n>=3&&ty.thirdCityTurn<0)ty.thirdCityTurn=w.turn;
    bool coast=false,fresh=false;int high=0,open=0;
    for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){if(dx==0&&dy==0)continue;var q=w.StepIn(c.x,c.y,dx,dy,1);if(q==null)continue;if(q.terrain==4||q.terrain==12)coast=true;if(q.terrain==6||q.terrain==7)fresh=true;if(q.terrain==2||q.terrain==5)high++;else if(!PixelArt.IsWater(q.terrain)&&!World.RoughTerrain(q.terrain)&&!World.IsImpassable(q.terrain))open++;}
    if(coast)ty.coastal++;if(fresh)ty.water++;ty.high+=high;ty.open+=open;
    ty.sites.Add("turn "+w.turn+" "+c.name+" on "+World.TerrainNames[w.At(c.x,c.y).terrain]+(coast?", coast":"")+(fresh?", fresh water":"")+", high "+high+", open "+open);}
   foreach(var c in w.cities){if(c.owner<=0||c.owner>=w.civCount)continue;Tally ty;if(!tally.TryGetValue(w.nations[c.owner].civ,out ty))continue;if(w.Disorder(c))ty.disorder++;if(c.pop>=GarrisonRules.FearSize&&!w.Guarded(c))ty.bare++;}
   for(int a=1;a<w.civCount;a++)for(int b=a+1;b<w.civCount;b++){int key=a*100+b;bool war=w.AtWar(a,b);if(war){foreach(int o in new[]{a,b}){Tally ty;if(tally.TryGetValue(w.nations[o].civ,out ty)){ty.warTurns++;if(!wasWar.Contains(key))ty.wars++;}}wasWar.Add(key);}else wasWar.Remove(key);}
  }
  for(int o=1;o<w.civCount;o++){Tally ty;if(!tally.TryGetValue(w.nations[o].civ,out ty))continue;ty.alive=w.Survives(o);ty.cities=w.cities.Count(c=>c.owner==o);ty.citizens=w.Citizens(o);ty.techs=w.nations[o].tech.Count(x=>x);ty.gold=w.nations[o].gold;
   ty.soldiers=w.units.Count(u=>u.owner==o&&World.Power[u.type]>0);ty.routes=w.tradeRoutes.Count(r=>r.originOwner==o);
   foreach(var p in w.diplomacy)if(p.a==o||p.b==o)for(int k=0;k<Pacts.Count;k++)if((p.pacts&(1<<k))!=0)ty.pacts++;
   foreach(var t in w.tiles){if(t.owner!=o||t.resource<=0)continue;int r=t.resource;if(ResourceRegistry.Mined[r])ty.minedRes++;if(ResourceRegistry.Sea[r])ty.seaRes++;if(r==4||r==19)ty.mounts++;if(ResourceRegistry.TradeYield[r]>=2)ty.tradeRes++;}
   log.AppendLine("seed "+seed+(on?" ON  ":" off ")+CivilisationCatalog.Names[w.nations[o].civ]+" (seat "+o+"): "+string.Join("; ",ty.sites.ToArray()));}
  return tally;}
 public static void Run(){
  var args=Environment.GetCommandLineArgs();string outPath=Arg(args,"-probeOut","ai-compare.md");garrisonSwitch=Arg(args,"-probeSwitch","")=="garrison";int turns=int.Parse(Arg(args,"-probeTurns","150"));
  var seeds=Arg(args,"-probeSeeds","6100,6137,6174,6211").Split(',').Select(int.Parse).ToArray();
  var sb=new StringBuilder();var log=new StringBuilder();var sum=new Dictionary<string,double[]>();var count=new Dictionary<string,int[]>();int games=0;
  try{
   for(int s=0;s<seeds.Length;s++)foreach(bool on in new[]{false,true}){
    var tally=Play(seeds[s],turns,on,s,log);games++;
    foreach(var kv in tally){string key=kv.Key+(on?"|on":"|off");var row=Row(kv.Value);double[] acc;int[] n;if(!sum.TryGetValue(key,out acc)){acc=new double[row.Length];sum[key]=acc;n=new int[row.Length];count[key]=n;}else n=count[key];
     for(int k=0;k<row.Length;k++)if(!double.IsNaN(row[k])){acc[k]+=row[k];n[k]++;}}}
   sb.AppendLine("# Rival behaviour, as built against the feature switched on");sb.AppendLine();
   sb.AppendLine(seeds.Length+" seeded games of "+turns+" turns, each played twice (seeds "+string.Join(", ",seeds.Select(x=>x.ToString()).ToArray())+"). Averages per game. The player is passive and kept at peace.");sb.AppendLine();
   foreach(int civ in Kingdoms){
    var amb=Ambitions.Of(civ);sb.AppendLine("## "+CivilisationCatalog.Names[civ]+(amb!=null?": "+amb.name:""));sb.AppendLine();sb.AppendLine("| Measure | As built | Switched on | Change |");sb.AppendLine("|---|---:|---:|---:|");
    double[] off,onv;if(!sum.TryGetValue(civ+"|off",out off)||!sum.TryGetValue(civ+"|on",out onv)){sb.AppendLine("| (no data) | | | |");sb.AppendLine();continue;}
    for(int k=0;k<Cols.Length;k++){int n0=count[civ+"|off"][k],n1=count[civ+"|on"][k];if(n0==0||n1==0){sb.AppendLine("| "+Cols[k]+" | "+(n0==0?"never":(off[k]/n0).ToString("0.0"))+" | "+(n1==0?"never":(onv[k]/n1).ToString("0.0"))+" | |");continue;}double a=off[k]/n0,b=onv[k]/n1;sb.AppendLine("| "+Cols[k]+" | "+a.ToString("0.0")+" | "+b.ToString("0.0")+" | "+(b-a).ToString("+0.0;-0.0;0")+" |");}
    sb.AppendLine();}
   sb.AppendLine("## Every city founded");sb.AppendLine();sb.AppendLine("```");sb.Append(log);sb.AppendLine("```");
  }catch(Exception e){sb.AppendLine("FAILED after "+games+" games: "+e);}
  Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPath)));File.WriteAllText(outPath,sb.ToString(),new UTF8Encoding(false));EditorApplication.Exit(0);
 }
}
}
