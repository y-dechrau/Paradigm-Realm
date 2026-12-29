using System;
using System.Collections.Generic;
using System.Linq;
namespace ParadigmRealm {
// Names the first rule of World.Valid() that a world breaks (12 Dec 2026: the hundred-game run ended twelve games in a state the
// save check rejects, and Valid() only answers yes or no). A development aid: keep it in step with Valid() when that changes.
public partial class World {
 public string WhyInvalid(){
  var tests=new List<KeyValuePair<string,Func<bool>>>();Action<string,Func<bool>> t=(n,f)=>tests.Add(new KeyValuePair<string,Func<bool>>(n,f));
  t("materials",()=>!MaterialsValid());t("forces",()=>!ForcesValid());t("empire",()=>!EmpireValid());t("diplomacy",()=>!DiplomacyValid());t("flags",()=>!FlagsValid());
  t("version",()=>version!=SaveVersion);t("old-world sites",()=>!OldSitesValid());t("older faiths",()=>!OlderFaithsValid());t("gate studies",()=>!GateStudiesValid());t("dimension data",()=>!DimensionDataValid());t("living-world lists",()=>characters==null||grudges==null||stories==null||artifacts==null);
  t("doctrines",()=>nations.Any(n=>n.doctrines==null||n.doctrines.Length!=DoctrineCatalog.Count||n.doctrine<-1||n.doctrine>=DoctrineCatalog.Count||n.devotion<0));
  t("priority rates",()=>nations.Any(n=>n.militaryRate<0||n.scienceRate<0||n.militaryRate+n.scienceRate>100));
  t("religion",()=>!ReligionValid());t("realms",()=>!RealmsValid());t("ports",()=>!PortValid());t("village owners",()=>tiles.Any(x=>x.villageOwner< -1||x.villageOwner>=civCount));
  t("civilisations",()=>!CivilisationsValid());t("edicts",()=>!EdictsValid());t("projects",()=>!ProjectsValid());
  t("player gold below zero ("+gold+")",()=>gold<0);t("player science below zero",()=>science<0);t("player research",()=>research< -1||research>=TechnologyCatalog.Count);
  for(int o=0;o<nations.Length;o++){int k=o;var n=nations[k];
   t("nation "+k+" gold below zero ("+n.gold+")",()=>n.gold<0);t("nation "+k+" progress below zero",()=>n.progress.Any(v=>v<0));t("nation "+k+" tax",()=>n.tax<0||n.tax>2);
   t("nation "+k+" science rate "+n.scienceRate,()=>n.scienceRate<0||n.scienceRate>MaxScienceRate||n.scienceRate%10!=0);t("nation "+k+" research",()=>n.research< -1||n.research>=TechnologyCatalog.Count);}
  foreach(var u in units){var a=u;
   t("unit "+UnitNames[Math.Max(0,Math.Min(UnitNames.Length-1,a.type))]+" of "+a.owner+": hp "+a.hp,()=>a.hp<1||a.hp>10);t("unit "+a.type+" of "+a.owner+": moves "+a.moves+" above "+MaxMoves(a),()=>a.moves<0||a.moves>MaxMoves(a));
   t("unit of "+a.owner+": job "+a.job+" turns "+a.jobTurns,()=>a.job<0||a.job>6||a.jobTurns<0);t("unit of "+a.owner+": worker group on type "+a.type,()=>a.workerGroup<0||(a.workerGroup>0&&a.type!=1));
   t("unit of "+a.owner+": promotion "+a.promotion+" victories "+a.victories,()=>a.promotion<0||a.promotion>2||a.victories<0);t("unit of "+a.owner+": order to nowhere",()=>a.hasOrder&&At(a.destinationX,a.destinationY)==null);t("unit id",()=>a.id<1||a.id>=nextId);}
  foreach(var city in cities){var c=city;string who="city "+c.name+" of "+c.owner+": ";
   t(who+"size "+c.pop,()=>c.pop<1||c.pop>MaxCitySize);t(who+"queues too long "+c.queue.Count+"/"+c.buildingQueue.Count,()=>c.queue.Count>8||c.buildingQueue.Count>8);t(who+"food "+c.food+" production "+c.production,()=>c.food<0||c.production<0);
   t(who+"unit line "+c.build,()=>(c.build!=-1&&BuildUnit(c.build)<0)||c.queue.Any(b=>BuildUnit(b)<0));t(who+"building production "+c.buildingProduction,()=>c.buildingProduction<0);
   t(who+"building project "+c.buildingProject+" not a building or already built",()=>c.buildingProject!=-1&&(!BuildingIds.Contains(c.buildingProject)||HasBuilding(c,c.buildingProject)));
   t(who+"building queue holds a built, unknown or current building",()=>c.buildingQueue.Any(b=>!BuildingIds.Contains(b)||HasBuilding(c,b)||b==c.buildingProject));t(who+"building queue repeats",()=>c.buildingQueue.Distinct().Count()!=c.buildingQueue.Count);
   t(who+"locked tiles",()=>c.locked==null||c.locked.Any(k=>k<0||k>=tiles.Length)||c.locked.Distinct().Count()!=c.locked.Count);t(who+"buildings repeat",()=>c.buildings.Distinct().Count()!=c.buildings.Count);}
  t("ids repeat",()=>{var ids=units.Select(u=>u.id).Concat(cities.Select(c=>c.id)).ToList();return ids.Distinct().Count()!=ids.Count;});
  var found=new List<string>();foreach(var kv in tests){bool bad;try{bad=kv.Value();}catch(Exception e){bad=true;found.Add(kv.Key+" threw "+e.GetType().Name);continue;}if(bad)found.Add(kv.Key);if(found.Count>=6)break;}
  return found.Count==0?"no named rule (one not listed here)":string.Join("; ",found.ToArray());
 }
}
}
