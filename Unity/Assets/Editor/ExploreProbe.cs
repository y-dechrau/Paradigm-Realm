using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
namespace ParadigmRealm {
// Development aid (owner report, 6 Dec 2026: "a warrior became stuck while automatically exploring"): plays new hex games headless,
// with several of your units set to explore, and reports every explorer that stands still for 3 turns or more while still
// exploring, with what blocks it. Unity -batchmode -executeMethod ParadigmRealm.ExploreProbe.Run -probeOut <file>
// [-probeTurns 120] [-probeSeeds 4242,811,2207,4413,1234]
public static class ExploreProbe {
 static string Arg(string[] a,string k,string d){int i=Array.IndexOf(a,k);return i>=0&&i+1<a.Length?a[i+1]:d;}
 public static void Run(){
  var args=Environment.GetCommandLineArgs();var sb=new StringBuilder();int turns=int.Parse(Arg(args,"-probeTurns","120"));
  foreach(var seedText in Arg(args,"-probeSeeds","4242,811,2207,4413,1234").Split(',')){
   int seed=int.Parse(seedText);
   try{
    var w=World.New(seed,"Explore",1,1,1,0,1,2,4,hex:true,natives:false,rations:true,wild:true);w.EnableMaterials();w.EnableStatecraft();w.nationalForces=true;w.lifeways=true;
    var start=w.units.First(u=>u.owner==0);
    var mine=new List<Unit>();foreach(int type in new[]{2,2,2,3,7}){var u=w.Add(0,type,start.x,start.y);mine.Add(u);}
    foreach(var u in mine)w.AutoExplore(u);
    var last=new Dictionary<int,int>();var still=new Dictionary<int,int>();var reported=new HashSet<int>();int stuckCases=0,finished=0,longest=0;var notes=new List<string>();
    for(int t=1;t<=turns&&w.result=="";t++){
     w.EndTurn();
     foreach(var u in mine.Where(x=>w.units.Contains(x)).ToList()){
      int cell=u.y*w.Width+u.x;int was;bool same=last.TryGetValue(u.id,out was)&&was==cell;last[u.id]=cell;
      if(!u.exploring){if(!reported.Contains(-u.id)){reported.Add(-u.id);finished++;sb.AppendLine("seed "+seed+" turn "+w.turn+": "+World.UnitNames[u.type]+" #"+u.id+" stopped exploring (hp "+u.hp+"): "+(w.log.FirstOrDefault(l=>l.Contains("explor")&&l.Contains(World.UnitNames[u.type]))??"no note"));}continue;}
      int s;still.TryGetValue(u.id,out s);s=same?s+1:0;still[u.id]=s;if(s>longest)longest=s;
      if(s>=3&&reported.Add(u.id)){
       stuckCases++;int claim=w.ExploreClaim(u);var here=w.At(u.x,u.y);
       var target=claim>=0?w.tiles[claim]:null;var path=target!=null?w.Route(u,target.x,target.y):new List<Tile>();
       string first=path.Count>0?w.MoveProblem(u,path[0].x,path[0].y):"no route";
       var on=path.Count>0?w.units.Where(a=>a.x==path[0].x&&a.y==path[0].y&&a!=u).Select(a=>World.UnitNames[a.type]+" of "+a.owner).ToList():new List<string>();
       sb.AppendLine("seed "+seed+" turn "+w.turn+": STUCK "+World.UnitNames[u.type]+" #"+u.id+" at "+u.x+","+u.y+" ("+World.TerrainNames[here.terrain]+") for "+s+" turns; moves "+u.moves+"/"+w.MaxMoves(u)+", hp "+u.hp+", recover "+u.recover+", card: "+w.ExploreActivity(u)+", unfed "+u.unfed+", stack "+u.stack+
        "; claim "+(target==null?"none":target.x+","+target.y+" "+World.TerrainNames[target.terrain])+"; route "+path.Count+" steps; first step "+(path.Count>0?path[0].x+","+path[0].y+" "+World.TerrainNames[path[0].terrain]+" cost "+w.StepCost(u,u.x,u.y,path[0]):"-")+"; problem: "+first+(on.Count>0?"; on it: "+string.Join(", ",on):""));}
     }
    }
    sb.AppendLine("seed "+seed+": "+turns+" turns, "+stuckCases+" explorers still 3+ turns, longest wait "+longest+" turns, "+finished+" stopped.");
   }catch(Exception e){sb.AppendLine("seed "+seed+" FAILED: "+e);}
  }
  File.WriteAllText(Arg(args,"-probeOut","explore.txt"),sb.ToString());EditorApplication.Exit(0);
 }
}
}
