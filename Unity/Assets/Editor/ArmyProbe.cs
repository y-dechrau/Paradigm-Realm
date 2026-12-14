using System;using System.Linq;using System.Text;using UnityEngine;
namespace ParadigmRealm{
// Why are rival armies what they are? (14 Dec 2026.) -executeMethod ParadigmRealm.ArmyProbe.Run -probeOut <file>
public static class ArmyProbe{
 public static void Run(){
  var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-probeOut");string path=i>=0?args[i+1]:"army-probe.txt";var sb=new StringBuilder();
  var g=World.New(142,"War",0,1,1,0,0,2,4,hex:true,natives:false);g.Found(g.units.First(u=>u.owner==0&&u.type==0));
  int land=g.tiles.Count(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)),hills=g.tiles.Count(t=>t.realm==0&&t.terrain==2);
  sb.AppendLine("land "+land+" hills "+hills+" copper tiles "+g.tiles.Count(t=>t.resource==World.CopperResource)+" iron "+g.tiles.Count(t=>t.resource==3)+" map shape "+g.mapShape);
  for(int t=0;t<170&&g.result=="";t++){for(int o=1;o<g.civCount;o++)g.Relation(0,o).pacts|=1<<Pacts.NonAggression;g.EndTurn();
   if(g.turn%34==0||t==169)for(int o=1;o<g.civCount;o++){
    var mine=g.tiles.Where(x=>x.owner==o).ToList();
    sb.AppendLine("turn "+g.turn+" "+g.NationName(o)+": towns "+g.cities.Count(c=>c.owner==o)+" techs "+g.nations[o].tech.Count(a=>a)+" era "+g.Era(o)+" gold "+g.nations[o].gold+" land "+mine.Count+" hills "+mine.Count(x=>x.terrain==2)+" copper "+mine.Count(x=>x.resource==World.CopperResource)+" (mined "+mine.Count(x=>x.resource==World.CopperResource&&x.mine)+", road "+mine.Count(x=>x.resource==World.CopperResource&&x.mine&&x.road)+") has copper "+g.HasResource(o,World.CopperResource)+" mines "+mine.Count(x=>x.mine)+" roads "+mine.Count(x=>x.road)+" workers "+g.units.Count(u=>u.owner==o&&u.type==1)+" | army "+string.Join(", ",g.units.Where(u=>u.owner==o&&World.Power[u.type]>0).GroupBy(u=>u.type).Select(k=>World.UnitNames[k.Key]+" "+k.Count()).ToArray())
     +" | can raise "+string.Join(", ",Enumerable.Range(0,World.UnitNames.Length).Where(k=>World.Power[k]>0).Select(k=>World.UnitNames[k]+":"+(World.UnitTech[k]<0||g.nations[o].tech[World.UnitTech[k]]?"tech":"no tech")).ToArray()));}}
  sb.AppendLine("ended turn "+g.turn+" result ["+g.result+"] player towns "+g.cities.Count(c=>c.owner==0)+" final armies: "+string.Join(", ",g.units.Where(u=>u.owner!=0&&World.Power[u.type]>0).GroupBy(u=>u.type).Select(k=>World.UnitNames[k.Key]+" "+k.Count()).ToArray()));
  System.IO.File.WriteAllText(path,sb.ToString());}
}}
