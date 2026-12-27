using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (27 Dec 2026): "-startProbe <folder>" makes new worlds as the menu does and writes how far apart the home
// civilisations begin (starts.txt) and a small map of some of them (start-*.bmp: green land, blue water, white you, red rivals).
// "-startOld" leaves the spreading out, to compare. "-startSave <file>" measures a saved game instead of new worlds; the file is only read.
public partial class RealmGame {
 static string Argument(string name){var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,name);return i>=0&&i+1<a.Length?a[i+1]:null;}
 static List<Tile> HomeStarts(World w){return Enumerable.Range(0,w.civCount).Where(o=>!w.IsNativeNation(o)).Select(o=>{var c=w.cities.Where(k=>k.owner==o).OrderBy(k=>k.id).FirstOrDefault();if(c!=null)return w.At(c.x,c.y);var u=w.units.FirstOrDefault(k=>k.owner==o);return u==null?null:w.At(u.x,u.y);}).Where(t=>t!=null&&t.realm==0).ToList();}
 static int NearestStart(World w,List<Tile> all,int i){int d=int.MaxValue;for(int k=0;k<all.Count;k++)if(k!=i)d=Math.Min(d,w.Distance(all[i].x,all[i].y,all[k].x,all[k].y));return d;}
 static string MainShare(World w){var s=HomeStarts(w)[0];var land=w.LandTravel(s.x,s.y);int all=w.tiles.Count(t=>t.realm==0&&!World.Barren(t.terrain));return w.tiles.Count(t=>t.realm==0&&land[t.y*w.Width+t.x]>=0)*100/Math.Max(1,all)+"%";}
 static void StartMap(World w,List<Tile> starts,string file)
 {
  int W=w.Width,H=w.tiles.Count(t=>t.realm==0)/W,k=4,row=(W*k*3+3)/4*4;var px=new byte[row*H*k];
  for(int y=0;y<H*k;y++)for(int x=0;x<W*k;x++){int cy=y/k,cx=(x-(cy&1)*k/2+W*k)/k%W;var t=w.At(cx,cy);int c=World.WetForChecks(t.terrain)?0x2a4a86:World.Barren(t.terrain)?0xb8c0c8:t.terrain==3?0xd8bd78:0x5a9048;
   int hit=starts.FindIndex(s=>{int dx=Math.Abs(s.x-cx);dx=Math.Min(dx,W-dx);return dx<=1&&Math.Abs(s.y-cy)<=1;});if(hit==0)c=0xffffff;else if(hit>0)c=0xd83020;
   int p=(H*k-1-y)*row+x*3;px[p]=(byte)c;px[p+1]=(byte)(c>>8);px[p+2]=(byte)(c>>16);}
  using(var o=new BinaryWriter(File.Create(file))){o.Write((ushort)0x4D42);o.Write(54+px.Length);o.Write(0);o.Write(54);o.Write(40);o.Write(W*k);o.Write(H*k);o.Write((ushort)1);o.Write((ushort)24);o.Write(0);o.Write(px.Length);o.Write(2835);o.Write(2835);o.Write(0);o.Write(0);o.Write(px);}
 }
 IEnumerator StartProbe(string folder){
  yield return Frames(2);var log=new StringBuilder();string save=Argument("-startSave");
  Action<World,string,string> tell=(w,name,picture)=>{var all=HomeStarts(w);var near=all.Select((t,i)=>NearestStart(w,all,i)).ToList();var you=all.Skip(1).Select(t=>w.Distance(all[0].x,all[0].y,t.x,t.y)).OrderBy(d=>d);
   log.AppendLine(name+" | "+w.Width+"x"+w.tiles.Count(t=>t.realm==0)/w.Width+" | civs "+all.Count+" | nearest pair "+near.Min()+" | from you "+string.Join(" ",you.Select(d=>d.ToString()).ToArray())+" | main land "+MainShare(w)+" | gates "+w.tiles.Count(t=>t.realm==0&&t.gateLink>0)+" short "+w.gateShortfall+" | at "+string.Join(" ",all.Select(t=>t.x+","+t.y).ToArray()));if(picture!=null)StartMap(w,all,Path.Combine(folder,picture));File.WriteAllText(Path.Combine(folder,"starts.txt"),log.ToString());};
  if(save!=null){var w=SaveCompaction.FromSave(File.ReadAllText(save));w.UpgradeSave();tell(w,"save turn "+w.turn+" "+World.MapSizeNames[w.mapSizeIndex]+" "+World.LandTypeNames[w.mapType]+" shape "+w.mapShape+" seed "+w.seed,"start-save.bmp");Application.Quit();yield break;}
  var clock=System.Diagnostics.Stopwatch.StartNew();int worlds=0;
  foreach(var plan in new[]{new[]{3,1,4,5,3},new[]{3,0,4,5,1},new[]{1,1,4,2,2},new[]{2,1,6,2,2},new[]{3,1,12,2,2},new[]{4,1,4,1,2},new[]{6,1,16,1,1}})
   for(int type=0;type<plan[3];type++)for(int seed=1;seed<=plan[4];seed++){
    World w;long from=clock.ElapsedMilliseconds;World.variedStarts=true;World.spreadStarts=!Environment.GetCommandLineArgs().Contains("-startOld");try{w=World.New(seed*7717+type*31+plan[0],"Verdant Union",type,1,1,0,plan[0],plan[1],plan[2],0,hex:true,natives:true,rations:true,worlds:World.WorldsInPlay);}finally{World.variedStarts=false;World.spreadStarts=true;}worlds++;long took=clock.ElapsedMilliseconds-from;
    tell(w,World.MapSizeNames[plan[0]]+" "+(plan[1]==1?"round ":"flat ")+World.LandTypeNames[type]+" "+seed+" | "+took+" ms",plan[0]==3&&plan[2]==4&&seed<=2?"start-"+(plan[1]==1?"round-":"flat-")+type+"-"+seed+".bmp":null);yield return null;}
  log.AppendLine(worlds+" worlds in "+clock.ElapsedMilliseconds+" ms");File.WriteAllText(Path.Combine(folder,"starts.txt"),log.ToString());Application.Quit();
 }
}
}
