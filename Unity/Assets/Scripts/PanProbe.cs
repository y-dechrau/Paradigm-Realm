using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Where a frame's time goes, for the test below; nothing is measured in play.
public static class Lap {
 public static bool On;public static readonly string[] Names={"rest of the map","units and glides","ground","roads and borders","ground life","scenery, chosen","scenery, drawn","upper parts and folk","ambient","mist and plates","interface","pictures taken up","tiles looked at","old ground painted","totals","mini-map","borders","old bridges","fields"};
 public static readonly double[] Ms=new double[Names.Length];static long from;static int at=-1;
 // The time since the last mark belongs to the piece named then.
 public static bool Weigh;public static readonly double[] Kb=new double[Names.Length];static long had;/* memory taken, only in the last pass: asking costs time itself */
 public static readonly double[] Longest=new double[Names.Length];
 public static void To(int piece){if(!On)return;long now=Stopwatch.GetTimestamp();if(at>=0){double ms=(now-from)*1000.0/Stopwatch.Frequency;Ms[at]+=ms;Longest[at]=Math.Max(Longest[at],ms);}if(Weigh){long held=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();if(at>=0&&held>had)Kb[at]+=(held-had)/1024.0;had=held;}from=now;at=piece;}
 public static void End(){To(-1);}
 public static int Now{get{return at;}}
}
// Development aid (owner, 30 Dec 2026: "when navigating through the main map there is still too much lag"): "-panProbe <save> <folder>"
// moves the map as the arrow keys do, over land seen for the first time and again over the same land, at four zooms, and writes how long
// the frames took and which part of the drawing took it to <folder>/pan.txt.
public partial class RealmGame {
 IEnumerator PanProbe(string save,string folder){
  var lines=new List<string>();yield return Frames(5);tutorialOn=false;tutorialStep=-1;LoadFile(save);activeSavePath=null;autoSaveFolder=folder;if(world==null){Application.Quit();yield break;}
  mainMenu=false;nameSetup=false;QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;Quiet();var home=world.CapitalCity(0);lines.Add("screen "+Screen.width+"x"+Screen.height+", interface "+EffectiveUiScale());
  var clock=new Stopwatch();
  foreach(int zoom in new[]{128,64,32}){isoWidth=zoom;FocusTile(home.x,home.y);camI-=8;yield return Frames(150);Quiet();
   foreach(string pass in new[]{"standing","first time","again","weighed"}){Lap.Weigh=pass=="weighed";Array.Clear(Lap.Kb,0,Lap.Kb.Length);if(pass=="again"||pass=="weighed"){FocusTile(home.x,home.y);camI-=8;yield return Frames(20);}
    var took=new List<double>();var parts=new List<double[]>();int gc=GC.CollectionCount(0);double seconds=pass=="standing"||pass=="weighed"?1.5:3;var all=Stopwatch.StartNew();Array.Clear(Lap.Ms,0,Lap.Ms.Length);Lap.On=true;float back=Time.realtimeSinceStartup;
    clock.Restart();while(all.Elapsed.TotalSeconds<seconds){driftKeys=pass=="standing"?(Vector2?)null:new Vector2(all.Elapsed.TotalSeconds<seconds/2?1:0,all.Elapsed.TotalSeconds<seconds/2?0:1);yield return null;took.Add(clock.Elapsed.TotalMilliseconds);clock.Restart();parts.Add((double[])Lap.Ms.Clone());Array.Clear(Lap.Ms,0,Lap.Ms.Length);}
    Lap.On=false;driftKeys=null;var order=took.OrderBy(x=>x).ToList();var slow=Enumerable.Range(0,took.Count).OrderByDescending(k=>took[k]).Take(Math.Max(1,took.Count/20)).ToList();
    Func<IEnumerable<int>,string> split=ks=>string.Join(", ",Enumerable.Range(0,Lap.Names.Length).Select(p=>new{p,ms=ks.Average(k=>parts[k][p])}).OrderByDescending(x=>x.ms).Where(x=>x.ms>.15).Select(x=>Lap.Names[x.p]+" "+x.ms.ToString("0.0")).ToArray());
    lines.Add("zoom "+zoom+", "+pass+": "+(took.Count/seconds).ToString("0")+" frames a second; middle "+order[order.Count/2].ToString("0.0")+" ms, slowest twentieth "+slow.Average(k=>took[k]).ToString("0.0")+" ms, longest "+order.Last().ToString("0")+" ms, over 33 ms: "+took.Count(x=>x>33)+"; collections "+(GC.CollectionCount(0)-gc)+"; tiles "+isoCells.Count);
    lines.Add("     every frame: "+split(Enumerable.Range(0,took.Count)));lines.Add("     slow frames: "+split(slow));lines.Add("     longest at one go: "+string.Join(", ",Enumerable.Range(0,Lap.Names.Length).Where(p=>Lap.Longest[p]>2).OrderByDescending(p=>Lap.Longest[p]).Select(p=>Lap.Names[p]+" "+Lap.Longest[p].ToString("0.0")).ToArray()));Array.Clear(Lap.Longest,0,Lap.Longest.Length);if(Lap.Weigh)lines.Add("     memory taken, KB a frame: "+string.Join(", ",Enumerable.Range(0,Lap.Names.Length).Where(p=>Lap.Kb[p]>took.Count).OrderByDescending(p=>Lap.Kb[p]).Select(p=>Lap.Names[p]+" "+(Lap.Kb[p]/took.Count).ToString("0")).ToArray()));File.WriteAllLines(Path.Combine(folder,"pan.txt"),lines.ToArray());}}
  Application.Quit();}
}
}
