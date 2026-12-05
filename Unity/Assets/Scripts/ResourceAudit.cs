using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace ParadigmRealm {
// Measures resource placement over many seeds (owner brief, 5 Dec 2026), old and new generator on the same seeds:
// viable starts, cities reaching two copies, capitals plus a second city holding every early strategic type, contested
// deposits between neighbours, luxury variety, density and the generator's exceptions. Run by RealmTools.ResourceAudit.
public static class ResourceAudit {
 public sealed class Config{public string name;public int mapType,size,civs,seeds,first=1;}
 public sealed class Tally{
  public int maps,starts,viableFood,viableProd,viableBoth,sitesR2,sitesR3,mapsDupR2,mapsDupR3,earlyDupSitesR2,mapsEarlyDupR2,pairStartsAll,pairStartsAllAny,pairStartsSeveral;
  public int pairs,pairsContested,pairsContestedEarly,lux,luxCopies,luxMin=99,luxMax,maps0lux,noteMaps,notes;public double visible,eventual;
  public Dictionary<int,int> earlyCopies=new Dictionary<int,int>();public List<string> noteSamples=new List<string>();public double sec;
 }
 public static World Make(Config c,int seed,bool legacy){bool was=World.LegacyResources;World.LegacyResources=legacy;try{return World.New(seed,"Audit",c.mapType,1,1,0,c.size,1,c.civs,-2,hex:true,natives:false,rations:true);}finally{World.LegacyResources=was;}}
 static bool EarlyFood(int r){return World.GroupOf(r)==World.ResourceGroup.Food&&World.ResourceEra(r)==0;}
 static HashSet<int> Union(World w,params Tile[] centres){var s=new HashSet<int>();foreach(var c in centres)foreach(var t in w.Disk(c.x,c.y,ResourceTuning.Catchment))s.Add(t.y*w.Width+t.x);return s;}
 // Sites (passable home land) from which one city can reach two copies of one strategic or luxury type.
 public static List<Tile> DuplicateSites(World w,int reach,bool earlyOnly){
  var list=new List<Tile>();var deposits=w.tiles.Where(t=>t.realm==0&&t.resource>0&&World.Guarded(t.resource)&&(!earlyOnly||World.GroupOf(t.resource)==World.ResourceGroup.EarlyStrategic)).ToList();
  var byType=deposits.GroupBy(t=>t.resource).Where(g=>g.Count()>1).ToList();if(byType.Count==0)return list;
  foreach(var s in w.tiles){if(s.realm!=0||PixelArt.IsWater(s.terrain)||World.Barren(s.terrain)||World.IsImpassable(s.terrain))continue;
   foreach(var g in byType){int n=0;foreach(var d in g)if(w.Distance(s.x,s.y,d.x,d.y)<=reach&&++n>=2)break;if(n>=2){list.Add(s);break;}}}
  return list;}
 public sealed class Contest{public Tile t;public int a,b,ta,tb;}
 public static List<Contest> Contested(World w,List<Tile> caps,List<int[]> travel,int[] pair){
  var list=new List<Contest>();int a=pair[0],b=pair[1];
  foreach(var t in w.tiles){if(t.realm!=0||t.resource<=0)continue;var g=World.GroupOf(t.resource);if(g!=World.ResourceGroup.EarlyStrategic&&g!=World.ResourceGroup.Luxury)continue;int i=t.y*w.Width+t.x;
   if(w.Distance(caps[a].x,caps[a].y,t.x,t.y)<=ResourceTuning.Catchment||w.Distance(caps[b].x,caps[b].y,t.x,t.y)<=ResourceTuning.Catchment)continue;
   int ta=World.TravelTurns(travel[a][i]),tb=World.TravelTurns(travel[b][i]);if(PixelArt.IsWater(t.terrain)){int best=-1,bb=-1;foreach(var n in w.Disk(t.x,t.y,1)){int j=n.y*w.Width+n.x;if(travel[a][j]>=0&&(best<0||travel[a][j]<best))best=travel[a][j];if(travel[b][j]>=0&&(bb<0||travel[b][j]<bb))bb=travel[b][j];}ta=World.TravelTurns(best);tb=World.TravelTurns(bb);}
   if(ta<0||tb<0||Math.Max(ta,tb)>ResourceTuning.FrontierMaxTurns||Math.Abs(ta-tb)>ResourceTuning.FrontierMaxGap)continue;list.Add(new Contest{t=t,a=a,b=b,ta=ta,tb=tb});}
  return list;}
 public static void Measure(World w,Tally s){
  s.maps++;var caps=w.StartTiles();var travel=caps.Select(c=>w.LandTravel(c.x,c.y)).ToList();
  foreach(var c in caps){s.starts++;var near=w.Disk(c.x,c.y,ResourceTuning.Catchment).Where(t=>t!=c).ToList();
   bool food=near.Any(t=>t.resource>0&&EarlyFood(t.resource)),prod=near.Any(t=>w.TileYield(t)[1]>=2||t.resource>0&&World.GroupOf(t.resource)==World.ResourceGroup.Basic);
   if(food)s.viableFood++;if(prod)s.viableProd++;if(food&&prod)s.viableBoth++;
   var seconds=w.SecondSites(c.x,c.y,true);
   if(seconds.Count>0){var u=Union(w,c,seconds[0]);var held=w.tiles.Where(t=>t.realm==0&&t.resource>0&&u.Contains(t.y*w.Width+t.x)).Select(t=>t.resource).ToList();
    if(ResourceTuning.EarlyStrategic.All(held.Contains))s.pairStartsAll++;if(ResourceTuning.EarlyStrategic.Any(r=>held.Count(h=>h==r)>=2))s.pairStartsSeveral++;}
   if(seconds.Any(sc=>{var u=Union(w,c,sc);var held=w.tiles.Where(t=>t.realm==0&&t.resource>0&&u.Contains(t.y*w.Width+t.x)).Select(t=>t.resource).ToList();return ResourceTuning.EarlyStrategic.All(held.Contains);}))s.pairStartsAllAny++;}
  var d2=DuplicateSites(w,2,false);var d3=DuplicateSites(w,3,false);var e2=DuplicateSites(w,2,true);
  s.sitesR2+=d2.Count;s.sitesR3+=d3.Count;if(d2.Count>0)s.mapsDupR2++;if(d3.Count>0)s.mapsDupR3++;s.earlyDupSitesR2+=e2.Count;if(e2.Count>0)s.mapsEarlyDupR2++;
  foreach(var p in w.NeighbourPairs(caps,travel)){s.pairs++;var con=Contested(w,caps,travel,p);if(con.Count>0)s.pairsContested++;if(con.Any(x=>World.GroupOf(x.t.resource)==World.ResourceGroup.EarlyStrategic))s.pairsContestedEarly++;}
  var lux=w.tiles.Where(t=>t.realm==0&&t.resource>0&&World.GroupOf(t.resource)==World.ResourceGroup.Luxury).GroupBy(t=>t.resource).ToList();
  s.lux+=lux.Count;s.luxCopies+=lux.Sum(g=>g.Count());foreach(var g in lux){s.luxMin=Math.Min(s.luxMin,g.Count());s.luxMax=Math.Max(s.luxMax,g.Count());}if(lux.Count==0)s.maps0lux++;
  foreach(int r in ResourceTuning.EarlyStrategic){int n;s.earlyCopies.TryGetValue(r,out n);s.earlyCopies[r]=n+w.tiles.Count(t=>t.realm==0&&t.resource==r);}
  int area=w.tiles.Count(t=>t.realm==0&&(!PixelArt.IsWater(t.terrain)&&!World.Barren(t.terrain)&&!World.IsImpassable(t.terrain)&&t.gateLink<=0||PixelArt.IsWater(t.terrain)&&Beside(w,t)));
  var res=w.tiles.Where(t=>t.realm==0&&t.resource>0).ToList();s.eventual+=res.Count/(double)Math.Max(1,area);s.visible+=res.Count(t=>w.ResourceSeen(0,t.resource))/(double)Math.Max(1,area);
  if(w.resourceNotes!=null&&w.resourceNotes.Count>0){s.noteMaps++;s.notes+=w.resourceNotes.Count;foreach(var n in w.resourceNotes)if(s.noteSamples.Count<400)s.noteSamples.Add("seed "+w.seed+": "+n);}
 }
 static bool Beside(World w,Tile t){foreach(var n in w.Disk(t.x,t.y,1))if(n!=t&&!PixelArt.IsWater(n.terrain))return true;return false;}
 static string Pct(int a,int b){return b==0?"-":(100.0*a/b).ToString("0")+"%";}
 public static string Report(Config c,Tally s,string label){
  var sb=new StringBuilder();double m=Math.Max(1,s.maps);
  sb.AppendLine("  "+label+" ("+s.maps+" maps, "+s.starts+" starts, "+(s.sec/m).ToString("0.00")+" s a map)");
  sb.AppendLine("    viable start (early food and production in the capital's land): "+Pct(s.viableBoth,s.starts)+" (food "+Pct(s.viableFood,s.starts)+", production "+Pct(s.viableProd,s.starts)+")");
  sb.AppendLine("    maps where one city site reaches two copies of a strategic or luxury type: reach 2 "+Pct(s.mapsDupR2,s.maps)+" ("+(s.sitesR2/m).ToString("0.0")+" sites a map), reach 3 "+Pct(s.mapsDupR3,s.maps)+" ("+(s.sitesR3/m).ToString("0.0")+" sites a map)");
  sb.AppendLine("    of which copper, iron or horses, reach 2: "+Pct(s.mapsEarlyDupR2,s.maps)+" of maps ("+(s.earlyDupSitesR2/m).ToString("0.0")+" sites a map)");
  sb.AppendLine("    capital + best second city hold copper, iron and horses: "+Pct(s.pairStartsAll,s.starts)+" (with any of the 3 likely second sites "+Pct(s.pairStartsAllAny,s.starts)+"); two copies of one of them: "+Pct(s.pairStartsSeveral,s.starts));
  sb.AppendLine("    neighbour pairs with a contested deposit (both within "+ResourceTuning.FrontierMaxTurns+" Settler turns, gap <= "+ResourceTuning.FrontierMaxGap+"): "+Pct(s.pairsContested,s.pairs)+" of "+s.pairs+" (copper, iron or horses: "+Pct(s.pairsContestedEarly,s.pairs)+")");
  sb.AppendLine("    luxury types a map: "+(s.lux/m).ToString("0.0")+", copies a type: "+(s.luxCopies/(double)Math.Max(1,s.lux)).ToString("0.0")+" (min "+(s.luxMin==99?0:s.luxMin)+", max "+s.luxMax+")");
  sb.AppendLine("    copies a map: "+string.Join(", ",s.earlyCopies.Select(kv=>World.ResourceNames[kv.Key]+" "+(kv.Value/m).ToString("0.0")).ToArray()));
  sb.AppendLine("    density of eligible land and workable coast: "+(100*s.visible/m).ToString("0.0")+"% visible at turn 1, "+(100*s.eventual/m).ToString("0.0")+"% in all");
  sb.AppendLine("    maps with a placement exception: "+Pct(s.noteMaps,s.maps)+" ("+s.notes+" notes)");
  return sb.ToString();}
 // Overlay data for one map: tiles, capitals, likely second sites, duplicate-reach sites and contested deposits, with the decision.
 public static string Overlay(World w){
  var sb=new StringBuilder();var caps=w.StartTiles();var travel=caps.Select(c=>w.LandTravel(c.x,c.y)).ToList();
  sb.AppendLine("SIZE "+w.Width+" "+w.MainHeight);
  foreach(var t in w.tiles)if(t.realm==0)sb.AppendLine("T "+t.x+" "+t.y+" "+t.terrain+" "+t.resource+" "+(int)World.GroupOf(t.resource));
  for(int i=0;i<caps.Count;i++){var c=caps[i];sb.AppendLine("C "+i+" "+c.x+" "+c.y);foreach(var s in w.SecondSites(c.x,c.y,true))sb.AppendLine("S "+i+" "+s.x+" "+s.y);}
  foreach(var s in DuplicateSites(w,2,false))sb.AppendLine("D "+s.x+" "+s.y);
  var contested=new List<Contest>();foreach(var p in w.NeighbourPairs(caps,travel))contested.AddRange(Contested(w,caps,travel,p));
  foreach(var x in contested)sb.AppendLine("F "+x.t.x+" "+x.t.y+" "+x.a+" "+x.b+" "+x.ta+" "+x.tb);
  foreach(var n in w.resourceNotes??new List<string>())sb.AppendLine("N "+n);
  for(int i=0;i<caps.Count;i++){var c=caps[i];var secs=w.SecondSites(c.x,c.y,true);
   Func<IEnumerable<Tile>,string> names=ts=>{var l=ts.Where(t=>t.resource>0&&World.Guarded(t.resource)).Select(t=>World.ResourceNames[t.resource]).Distinct().ToList();return l.Count==0?"nothing guarded":string.Join(", ",l.ToArray());};
   var own=w.Disk(c.x,c.y,ResourceTuning.Catchment);var second=secs.SelectMany(s=>w.Disk(s.x,s.y,ResourceTuning.Catchment)).Where(t=>w.Distance(c.x,c.y,t.x,t.y)>ResourceTuning.Catchment);
   var home=new HashSet<int>(own.Concat(second).Where(t=>t.resource>0).Select(t=>t.resource));
   var race=contested.Where(x=>x.a==i||x.b==i).Select(x=>World.ResourceNames[x.t.resource]+" ("+(x.a==i?x.ta:x.tb)+" turns, rival "+(x.a==i?x.tb:x.ta)+")").Distinct().ToList();
   var buy=new List<string>();foreach(int r in ResourceTuning.EarlyStrategic.Concat(w.tiles.Where(t=>t.realm==0&&t.resource>0&&World.GroupOf(t.resource)==World.ResourceGroup.Luxury).Select(t=>t.resource).Distinct()))if(!home.Contains(r)){for(int j=0;j<caps.Count;j++){if(j==i)continue;var rc=caps[j];if(w.Disk(rc.x,rc.y,ResourceTuning.SecondSiteMax+ResourceTuning.Catchment).Any(t=>t.resource==r)){buy.Add(World.ResourceNames[r]+" from civ "+j);break;}}}
   sb.AppendLine("P "+i+" | own land: "+names(own)+" | beside a second city: "+names(second)+" | worth racing for: "+(race.Count==0?"none within reach":string.Join("; ",race.ToArray()))+" | might buy: "+(buy.Count==0?"nothing":string.Join("; ",buy.ToArray())));}
  return sb.ToString();}
}
}
