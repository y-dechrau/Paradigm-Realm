using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (owner, 29 Dec 2026: "other civs declare war but then never attack"). "-warProbe <folder> [-soakTurns 200]
// [-soakGame n]" plays the soak games (SoakProbe.cs) and writes down every war: who declared it on whom, how far apart they are,
// the first turn a soldier of the declarer stood within three tiles of an enemy town, its first blow, the towns it took and
// when peace came. Nothing is drawn. Not a player, and not part of the usual checks.
public partial class RealmGame {
 sealed class WarLine{public int a,b,start,apart,near=-1,blow=-1,blows,taken,end=-1,closest=999;public string why="";}
 IEnumerator WarProbe(string folder,int turns,int only){
  yield return Frames(3);var log=new StringBuilder();string file=Path.Combine(folder,"wars.txt");int keep=masteryOverride;masteryOverride=3;
  for(int g=0;g<Soak.Games;g++){
   if(only>=0&&g!=only)continue;string name;var w=Soak.Begin(g,out name);w.warTrace=new StringBuilder();var target=new Dictionary<int,int>();int wait=0;var open=new Dictionary<int,WarLine>();var all=new List<WarLine>();double sum=0,worst=0;
   for(int t=0;t<turns&&w.result=="";t++){
    var owner=w.units.ToDictionary(u=>u.id,u=>u.owner);var towns=w.cities.ToDictionary(c=>c.id,c=>c.owner);
    Soak.Bot(w,target,ref wait);if(w.strikeLog!=null)w.strikeLog.Clear();
    var clock=System.Diagnostics.Stopwatch.StartNew();w.EndTurn();double ms=clock.Elapsed.TotalMilliseconds;sum+=ms;worst=Math.Max(worst,ms);
    foreach(var u in w.units)owner[u.id]=u.owner;
    foreach(var p in w.diplomacy){int key=p.a*1000+p.b;WarLine line;bool on=w.AtWar(p.a,p.b);
     if(on&&!open.TryGetValue(key,out line)){int a=p.lastDeclarer==p.b?p.b:p.a,b=a==p.a?p.b:p.a;var mine=w.cities.Where(c=>c.owner==a).ToList();var theirs=w.cities.Where(c=>c.owner==b).ToList();
      line=new WarLine{a=a,b=b,start=w.turn,apart=mine.Count==0||theirs.Count==0?-1:mine.Min(m=>theirs.Min(o=>w.Distance(m.x,m.y,o.x,o.y)))};open[key]=line;all.Add(line);}
     if(!on&&open.TryGetValue(key,out line)){line.end=w.turn;open.Remove(key);}}
    foreach(var line in open.Values){
     foreach(var u in w.units)if(u.owner==line.a&&World.Power[u.type]>0&&!World.IsNaval(u.type))foreach(var c in w.cities)if(c.owner==line.b){int d=w.Distance(u.x,u.y,c.x,c.y);if(d<line.closest)line.closest=d;if(d<=3&&line.near<0)line.near=w.turn;}
     foreach(var c in w.cities){int was;if(c.owner==line.a&&towns.TryGetValue(c.id,out was)&&was==line.b)line.taken++;}
     if(w.strikeLog!=null)foreach(var s in w.strikeLog){int o;if(owner.TryGetValue(s[0],out o)&&o==line.a){var at=w.At(s[1],s[2]);bool theirs=at!=null&&at.owner==line.b||w.units.Any(u=>u.owner==line.b&&u.x==s[1]&&u.y==s[2]);if(theirs){line.blows++;if(line.blow<0)line.blow=w.turn;}}}}
    if(t%5==4)yield return null;}
   log.AppendLine("GAME "+g+": "+name+", turn "+w.turn+", "+all.Count+" wars, result ["+w.result+"], End Turn "+(sum/Math.Max(1,w.turn)).ToString("0")+" ms, worst "+worst.ToString("0"));
   foreach(var l in all)log.AppendLine("  turn "+l.start+": "+w.NationName(l.a)+" ("+l.a+") on "+w.NationName(l.b)+" ("+l.b+"), "+l.apart+" tiles apart; at a town "+(l.near<0?"never (closest "+(l.closest==999?"-":""+l.closest)+")":"after "+(l.near-l.start))+"; first blow "+(l.blow<0?"never":"after "+(l.blow-l.start))+", "+l.blows+" blows, "+l.taken+" towns; "+(l.end<0?"still at war":"peace after "+(l.end-l.start)));
   if(w.warTrace!=null)File.WriteAllText(Path.Combine(folder,"trace"+g+".txt"),w.warTrace.ToString());
   File.WriteAllText(file,log.ToString());yield return null;}
  masteryOverride=keep;log.AppendLine("DONE");File.WriteAllText(file,log.ToString());Application.Quit();
 }
}
}
