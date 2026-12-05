using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using ParadigmRealm;
// Resource placement audit (owner brief, 5 Dec 2026):
// Unity -batchmode -executeMethod ResourceAuditTool.Run -auditOut <folder> [-auditScale 1]
// Generates worlds with the old and the new placement from the same seeds and writes report.txt, notes.txt and overlay data.
public static class ResourceAuditTool {
 static string Arg(string[] a,string k,string d){int i=Array.IndexOf(a,k);return i>=0&&i+1<a.Length?a[i+1]:d;}
 public static void Run(){
  var args=Environment.GetCommandLineArgs();string folder=Arg(args,"-auditOut","resource-audit");double scale=double.Parse(Arg(args,"-auditScale","1"),System.Globalization.CultureInfo.InvariantCulture);Directory.CreateDirectory(folder);
  var configs=new[]{
   new ResourceAudit.Config{name="Standard: round world, Small, 3 civilisations, continents",mapType=0,size=1,civs=3,seeds=(int)(100*scale)},
   new ResourceAudit.Config{name="Islands: round world, Small, 3 civilisations, archipelago",mapType=2,size=1,civs=3,seeds=(int)(40*scale)},
   new ResourceAudit.Config{name="Low land: round world, Small, 3 civilisations, small continents",mapType=3,size=1,civs=3,seeds=(int)(40*scale)},
   new ResourceAudit.Config{name="More players: round world, Medium, 6 civilisations, continents",mapType=0,size=2,civs=6,seeds=(int)(25*scale)}};
  var report=new StringBuilder();var notes=new StringBuilder();
  try{
   foreach(var c in configs){
    var oldT=new ResourceAudit.Tally();var newT=new ResourceAudit.Tally();var perSeed=new List<int[]>();
    for(int s=c.first;s<c.first+c.seeds;s++){
     var t0=DateTime.Now;var o=ResourceAudit.Make(c,s,true);oldT.sec+=(DateTime.Now-t0).TotalSeconds;ResourceAudit.Measure(o,oldT);
     t0=DateTime.Now;var n=ResourceAudit.Make(c,s,false);newT.sec+=(DateTime.Now-t0).TotalSeconds;int before=newT.pairsContested,pairs=newT.pairs;ResourceAudit.Measure(n,newT);
     perSeed.Add(new[]{s,newT.pairsContested-before,newT.pairs-pairs,n.resourceNotes.Count});}
    report.AppendLine(c.name+" ("+c.seeds+" seeds, "+ResourceAudit.Make(c,c.first,false).Width+" x "+ResourceAudit.Make(c,c.first,false).MainHeight+" hexes)");
    report.AppendLine(ResourceAudit.Report(c,oldT,"OLD placement"));report.AppendLine(ResourceAudit.Report(c,newT,"NEW placement"));
    notes.AppendLine("== "+c.name);foreach(var line in newT.noteSamples)notes.AppendLine(line);
    if(c==configs[0]){
     // Two representative seeds (every neighbour pair contested, no exceptions) and the most awkward one.
     var good=perSeed.Where(p=>p[1]==p[2]&&p[3]==0).Select(p=>p[0]).Take(2).ToList();var awkward=perSeed.OrderByDescending(p=>p[3]*10+(p[2]-p[1])).ThenBy(p=>p[0]).First()[0];
     foreach(int s in good.Concat(new[]{awkward}).Distinct()){File.WriteAllText(Path.Combine(folder,"overlay-"+s+"-new.txt"),ResourceAudit.Overlay(ResourceAudit.Make(c,s,false)));File.WriteAllText(Path.Combine(folder,"overlay-"+s+"-old.txt"),ResourceAudit.Overlay(ResourceAudit.Make(c,s,true)));}
     report.AppendLine("Overlay seeds: representative "+string.Join(", ",good.Select(x=>x.ToString()).ToArray())+"; awkward "+awkward);report.AppendLine();}
    File.WriteAllText(Path.Combine(folder,"report.txt"),report.ToString());File.WriteAllText(Path.Combine(folder,"notes.txt"),notes.ToString());}
   UnityEngine.Debug.Log("RESOURCE AUDIT DONE");
  }catch(Exception e){UnityEngine.Debug.Log("RESOURCE AUDIT FAIL "+e);File.WriteAllText(Path.Combine(folder,"report.txt"),report+"\nFAILED: "+e);}
  EditorApplication.Exit(0);}
}
