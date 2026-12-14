using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
namespace ParadigmRealm {
// Development aid (owner report, 14 Dec 2026: "hills dominate the vast majority of the map which isnt the case for the world in
// real life"; "rocky coastline can only exist where land meets an ocean"): makes new worlds of every land type and reports the share
// of each landform on the home world's land, the largest unbroken block of hills, and rocky coastline tiles that do not touch the sea.
// Unity -batchmode -executeMethod ParadigmRealm.TerrainCensus.Run -probeOut <file> [-probeSeeds 4]
public static class TerrainCensus {
 static string Arg(string[] a,string k,string d){int i=Array.IndexOf(a,k);return i>=0&&i+1<a.Length?a[i+1]:d;}
 public static void Run(){
  var args=Environment.GetCommandLineArgs();var sb=new StringBuilder();int seeds=int.Parse(Arg(args,"-probeSeeds","4"));
  try{
   double hillSum=0,peakSum=0,flatSum=0;int worlds=0,badRocky=0,rockyAll=0;
   foreach(int type in new[]{0,1,2,3,4})foreach(int size in new[]{1,3}){
    for(int k=0;k<seeds;k++){
     var w=World.New(9000+k*37+type*5+size,"Census",type,1,1,0,size,2,4,hex:true,natives:false,rations:true);
     int land=0,hills=0,peaks=0,volc=0,rocky=0,rockyBad=0,woodHill=0,biggest=0;var seen=new HashSet<int>();var counts=new int[21];
     foreach(var t in w.tiles){if(t.realm!=0)continue;int tt=t.terrain;if(tt<0||tt>20||tt==4||tt==12||tt==6||tt==14)continue;land++;counts[tt]++;if(tt==2){hills++;if(t.woods>0)woodHill++;}if(tt==5||tt==15)peaks++;if(tt==17)volc++;
      if(tt==18){rocky++;bool sea=false;for(int d=0;d<6;d++){var n=w.Step(t.x,t.y,World.HexDi[d],World.HexDj[d]);if(n!=null&&n.realm==0&&(n.terrain==4||n.terrain==12||n.terrain==14))sea=true;}if(!sea)rockyBad++;}}
     foreach(var t in w.tiles){if(t.realm!=0||t.terrain!=2)continue;int id=t.y*w.Width+t.x;if(seen.Contains(id))continue;int count=0;var q=new Queue<Tile>();q.Enqueue(t);seen.Add(id);
      while(q.Count>0){var c=q.Dequeue();count++;for(int d=0;d<6;d++){var n=w.Step(c.x,c.y,World.HexDi[d],World.HexDj[d]);if(n==null||n.realm!=0||n.terrain!=2)continue;int ni=n.y*w.Width+n.x;if(seen.Add(ni))q.Enqueue(n);}}
      if(count>biggest)biggest=count;}
     sb.AppendLine("type "+type+" size "+size+" seed "+k+": land "+land+" hills "+(100.0*hills/land).ToString("0.0")+"% (wooded "+woodHill+", largest block "+biggest+") mountains "+(100.0*peaks/land).ToString("0.0")+"% volcanic "+(100.0*volc/land).ToString("0.0")+"% rocky coast "+rocky+" not on ocean "+rockyBad+" | grass "+counts[0]+" forest "+counts[1]+" desert "+counts[3]+" river "+counts[7]+" tundra "+counts[8]+" bog "+counts[9]+" waste "+counts[10]+" jungle "+counts[11]+" arctic forest "+counts[13]+" savanna "+counts[16]+" mangrove "+counts[19]+" steppe "+counts[20]);
     hillSum+=100.0*hills/land;peakSum+=100.0*peaks/land;flatSum+=100.0*(land-hills-peaks-volc)/land;worlds++;badRocky+=rockyBad;rockyAll+=rocky;}}
   sb.AppendLine("MEAN hills "+(hillSum/worlds).ToString("0.0")+"% mountains "+(peakSum/worlds).ToString("0.0")+"% level land "+(flatSum/worlds).ToString("0.0")+"% over "+worlds+" worlds; rocky coast "+rockyAll+", not on ocean "+badRocky);
  }catch(Exception e){sb.AppendLine("FAILED: "+e);}
  File.WriteAllText(Arg(args,"-probeOut","terrain-census.txt"),sb.ToString());EditorApplication.Exit(0);
 }
}
}
