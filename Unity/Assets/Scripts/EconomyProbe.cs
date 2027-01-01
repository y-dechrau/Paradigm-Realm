using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development only: "-ecoProbe <folder> [-ecoSave <save>] [-soakTurns N] [-soakGame g] [-soakShift s]". Plays the soak's menu-style games with
// the bot in the player's seat and writes, every twentieth turn, each people's towns, size, gold, income by kind, trade, roads and learning
// as one line to eco.txt, so that two versions of the rules can be compared game by game. With a save: the player's budget as it stands.
public partial class RealmGame {
 IEnumerator EconomyProbe(string folder,int turns,int only,string save){
  Directory.CreateDirectory(folder);var file=Path.Combine(folder,"eco"+(only>=0?only.ToString():"")+"-"+Soak.Shift+".txt");var log=new StringBuilder();yield return Frames(3);
  if(save!=null){LoadFile(save);activeSavePath=null;log.AppendLine("save turn "+world.turn);world.EconomyLine(log,0,-1);int laid=world.HighwaysToEveryTown(0);log.AppendLine("with "+laid+" tiles of highway to every joined town, "+world.HighwayUpkeep(0)+" gold a turn, "+world.cities.Count(c=>c.owner==0&&world.OnHighway(c))+" towns on it");world.EconomyLine(log,0,-1);File.WriteAllText(file,log.ToString());Application.Quit();yield break;}
  if(Environment.GetCommandLineArgs().Contains("-ecoWar")){/* the game of the empire checks, on other seeds: rivals kept from the seat of the player */for(int s=0;s<6;s++){var g=World.New(142+s+Soak.Shift*100,"War",0,1,1,0,0,2,4,hex:true,natives:false);g.Found(g.units.First(u=>u.owner==0&&u.type==0));for(int t=0;t<170&&g.result=="";t++){for(int o=1;o<g.civCount;o++)g.Relation(0,o).pacts|=1<<Pacts.NonAggression;g.EndTurn();if(g.turn%20==0||t==169)for(int o=1;o<g.civCount;o++)g.EconomyLine(log,o,s);}File.WriteAllText(file,log.ToString());yield return null;}Application.Quit();yield break;}
  int keep=masteryOverride;masteryOverride=3;
  for(int g=0;g<Soak.Games;g++){if(only>=0&&g!=only)continue;string name;var w=Soak.Begin(g,out name);var target=new Dictionary<int,int>();int wait=0;
   {var wa=Environment.GetCommandLineArgs();int wi=Array.IndexOf(wa,"-oldWits");if(wi>=0&&wi+1<wa.Length)int.TryParse(wa[wi+1],out w.witsTest);}
   w.foundedForChecks=new int[w.civCount];for(int t=0;t<turns&&w.result=="";t++){
    try{if(w.turn==30)Soak.OpenTheDepths(w,(a,b)=>{});Soak.Bot(w,target,ref wait);w.EndTurn();}catch(Exception e){log.AppendLine("EXCEPTION "+e);break;}
    if(w.turn%20==0)for(int o=0;o<w.civCount;o++)if(!w.IsNativeNation(o))w.EconomyLine(log,o,g);
    if(t%5==4)yield return null;}
   File.WriteAllText(file,log.ToString());}
  masteryOverride=keep;log.AppendLine("DONE");File.WriteAllText(file,log.ToString());Application.Quit();}
}
public partial class World {
 internal int HighwaysToEveryTown(int owner){int n=0;Know(owner,HighwayRules.Tech);foreach(var c in cities.Where(c=>c.owner==owner).OrderBy(c=>Distance(c.x,c.y,CapitalCity(owner).x,CapitalCity(owner).y)).ToList()){var way=HighwayCourse(c);if(way==null)continue;foreach(var t in way)if(!HighwayLaid(t)){t.highway=owner+1;n++;}networks=null;}ResetRoadCount();ResetLinks();return n;}
 void Know(int o,string id){nations[o].tech[TechnologyCatalog.Index(id)]=true;if(o==0)tech=nations[0].tech;}
 internal void EconomyLine(StringBuilder log,int o,int game){
  var own=cities.Where(c=>c.owner==o).ToList();if(own.Count==0)return;var b=BudgetDetail(o);int roads=tiles.Count(t=>t.owner==o&&t.road);
  log.AppendLine("ECO game "+game+" turn "+turn+" people "+o+" towns "+own.Count+" overseas "+SeaTownsHeld(o)+" founded "+(foundedForChecks==null?0:foundedForChecks[o])+" size "+own.Sum(c=>c.pop)+" gold "+nations[o].gold+" income "+b.Income+" net "+b.Net+" roadcost "+b.roads+" army "+b.army+" trade "+own.Sum(c=>Trade(c))+" cut "+own.Count(c=>Isolated(c))+" roads "+roads+" techs "+nations[o].tech.Count(k=>k)+" farms "+tiles.Count(t=>t.owner==o&&(t.farm||t.mine))+" soldiers "+units.Count(u=>u.owner==o&&Power[u.type]>0)+" science "+own.Sum(c=>Yield(c)[2])+" warriors "+units.Count(u=>u.owner==o&&u.type==2)+" copper "+(HasResource(o,CopperResource)?1:0)+" iron "+(HasResource(o,IronResource)?1:0)+" horses "+(HasResource(o,ForcesRules.HorseResource)?1:0)+" loose "+TilesOwnedBy(o).Count(t=>t.resource>0&&Improved(t,t.resource)&&ResourceKnown(o,t.resource)&&!Network(o).Contains(t.y*Width+t.x)));}
}
}
