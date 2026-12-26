using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The works of the old world, the count of years and the save that carries them (OldWorld.cs; owner order, 25 Dec 2026).
// Run with -ruleChecks and from the content checks.
public static class OldWorldChecks {
 static void Check(bool ok,string what){if(!ok)throw new Exception("Old world: "+what);}
 static string Sites(World w){return string.Join(" ",w.tiles.Where(t=>t.oldSite>0||t.ruin).Select(t=>(t.y*w.Width+t.x)+":"+t.oldSite+(t.ruin?"r":"")+(t.oldDepths?"d":"")).ToArray());}
 static World Menu(int seed,bool fantasy=false){return World.New(seed,"Verdant Union",0,1,1,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay,fantasyRivals:fantasy);}
 public static void Run(){
  foreach(int seed in new[]{901,902,903}){
   var w=Menu(seed);var sites=w.tiles.Where(t=>t.realm==0&&t.ruin).ToList();Check(sites.Count>=6&&sites.All(t=>OldWorld.Is(t.oldSite)&&!t.oldDepths),"every ruin of the home world is a work of the old world ("+sites.Count+")");
   Check(w.tiles.All(t=>t.realm==0||t.oldSite==0),"the other worlds have none");
   Check(sites.All(t=>t.resource==0&&t.terrain!=7&&t.gateLink==0&&!t.village),"none stands on a resource, a river, a village or a gateway");
   Check(sites.All(t=>(t.terrain==3)==(t.oldSite==OldWorld.SandCity)),"the buried city lies in the desert, and only it");
   var counts=Enumerable.Range(1,6).Where(k=>k!=OldWorld.SandCity).Select(k=>sites.Count(t=>t.oldSite==k)).ToList();Check(counts.Max()-counts.Min()<=1,"no kind comes again before the others have ("+string.Join(",",counts.Select(c=>c.ToString()).ToArray())+")");
   Check(Sites(Menu(seed))==Sites(w)&&w.Valid(),"the same world has the same sites, and is valid");
   w.OnBeforeSerialize();var back=SaveCompaction.FromSave(JsonUtility.ToJson(w));Check(Sites(back)==Sites(w)&&back.Valid(),"a save keeps them");
   // A save from before them: version 49, ruins only, one already searched and gone.
   var old=SaveCompaction.FromSave(JsonUtility.ToJson(w));foreach(var t in old.tiles){t.oldSite=0;t.oldDepths=false;}var gone=old.tiles.First(t=>t.ruin&&t.realm==0);gone.ruin=false;old.version=49;old.UpgradeSave();
   Check(old.version==World.SaveVersion&&old.Valid()&&gone.oldSite==0&&old.tiles.Where(t=>t.realm==0&&t.ruin).All(t=>OldWorld.Is(t.oldSite)),"an older save's ruins become works of the old world"+old.WhyInvalid());
   string once=Sites(old);old.NameOldSites();Check(Sites(old)==once,"and naming them twice changes nothing");}
  var f=Menu(904,true);Check(f.FantasyLand&&f.tiles.All(t=>t.oldSite==0)&&f.tiles.Any(t=>t.realm==0&&t.ruin),"the fantasy world keeps its own relic sites");
  // Searched twice, and it still stands.
  for(int kind=1;kind<=OldWorld.Kinds;kind++){
   var w=Menu(910+kind);var home=w.Found(w.units.First(u=>u.owner==0&&u.type==0));var t=w.tiles.First(a=>a.realm==0&&a.ruin&&a.owner<0);t.oldSite=kind;int tech=TechnologyCatalog.Index(OldWorld.DepthTech(kind));Check(tech>=0&&TechnologyCatalog.Active[tech],"the depths of "+OldWorld.Names[kind]+" wait for a technology in the game");
   w.SelectResearch(w.AvailableTech().First());w.nations[0].tech[tech]=false;w.tech=w.nations[0].tech;
   int told=w.log.Count;Func<string,bool> tells=s=>new[]{" city","cities","station","elevator","vault","power","space","old world","old-world","ruined"}.Any(x=>s.ToLower().Contains(x));
   Check(!tells(w.OldSiteText(t,true))&&!tells(w.OldSiteText(t,false))&&w.OldSiteText(t,false)=="The "+OldWorld.Folk[kind]&&!tells(w.SiteName(t.y*w.Width+t.x)),"a people that does not know what it is calls it by its look ("+w.OldSiteText(t,true)+")");
   var u=w.Add(0,3,t.x,t.y);w.ExploreRuinForCheck(u);Check(!w.log.Take(w.log.Count-told).Any(tells),"nor does the first search say what it was");Check(t.ruin&&t.oldDepths&&t.oldSite==kind&&w.Valid(),"the surface is searched, the depths stay closed");
   int gold=w.gold,sci=w.science;w.ExploreRuinForCheck(u);Check(t.oldDepths&&w.gold==gold&&w.science==sci,"a second visit without the technology finds nothing");
   w.nations[0].tech[tech]=true;w.tech=w.nations[0].tech;int keep=w.research,held=w.science;w.research=-1;w.nations[0].research=-1;w.ExploreRuinForCheck(u);Check(t.oldDepths,"with nothing being studied the depths keep their secret");w.research=w.nations[0].research=keep;
   w.ExploreRuinForCheck(u);Check(!t.ruin&&!t.oldDepths&&t.oldSite==kind&&w.science>held&&w.Valid(),"with it the depths are searched and the player's research grows ("+held+" to "+w.science+")");
   int after=w.science;w.EndTurn();Check(w.science>=after||w.research!=keep,"and the gain is not lost at the end of the turn");sci=w.science;w.ExploreRuinForCheck(u);Check(w.science==sci&&t.oldSite==kind,"it gives nothing more and still stands");
   // Nothing but a road.
   t.owner=0;var worker=w.Add(0,1,t.x,t.y);worker.moves=2;foreach(var id in new[]{"wheel","agriculture","mining","engineering","toolmaking"})w.nations[0].tech[TechnologyCatalog.Index(id)]=true;
   foreach(int job in new[]{2,3,4,5})Check(w.JobReason(worker,job)==World.OldSiteBlocks,"job "+job+" is refused on a site ("+w.JobReason(worker,job)+")");Check(w.JobReason(worker,World.CampJob)!="","and so is a camp");Check(w.JobReason(worker,1)==""||t.road,"a road is not ("+w.JobReason(worker,1)+")");
   var settler=w.Add(0,0,t.x,t.y);settler.moves=2;Check(w.FoundReason(settler).Contains("old world"),"no town is founded on one");
   w.units.RemoveAll(x=>x.owner==0);t.owner=-1;w.EndVisibilityCache();w.RebuildTerritory();w.Reveal();t.seen=true;Check(!w.Visible(t.x,t.y)&&w.KnownTile(t)!=t&&w.KnownTile(t).oldSite==kind,"a remembered tile keeps its site for those who look for land");var seen=new Tile();w.CopyKnown(t,seen);Check(seen.oldSite==kind&&!seen.ruin&&w.OldSiteText(t,false)==OldWorld.Names[kind],"remembered land shows what it is, not whether it was searched");}
  // A people that already knows enough searches both at once.
  {var w=Menu(930);w.Found(w.units.First(u=>u.owner==0&&u.type==0));var t=w.tiles.First(a=>a.realm==0&&a.ruin);w.SelectResearch(w.AvailableTech().First());w.nations[0].tech[TechnologyCatalog.Index(OldWorld.DepthTech(t.oldSite))]=true;w.tech=w.nations[0].tech;w.ExploreRuinForCheck(w.Add(0,3,t.x,t.y));Check(!t.ruin&&!t.oldDepths&&t.oldSite>0,"whoever already knows enough goes all the way down at once");}
  // Everything known: the depths give gold instead.
  {var w=Menu(932);var t=w.tiles.First(a=>a.realm==0&&a.ruin);for(int k=0;k<w.nations[0].tech.Length;k++)w.nations[0].tech[k]=true;w.tech=w.nations[0].tech;w.research=w.nations[0].research=-1;t.oldDepths=true;int gold=w.gold;w.ExploreRuinForCheck(w.Add(0,3,t.x,t.y));Check(!t.ruin&&w.gold==gold+60&&w.Valid(),"when nothing is left to learn the depths give gold");}
  // A sunstone found before its gateway is read says nothing of a gateway.
  {var w=World.New(306,"Keys",0,1,1,0,1,2,4,hex:true,rations:true);var sun=w.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0&&w.FarStyle(t)==4);if(sun!=null){var site=w.Step(sun.x,sun.y,1,0)??w.Step(sun.x,sun.y,-1,0);site.terrain=0;site.ruin=true;site.oldSite=1;site.oldDepths=false;int notes=w.log.Count;w.ExploreRuinForCheck(w.Add(0,3,site.x,site.y));Check(w.HasSunstone(0,sun)&&!w.log.Take(w.log.Count-notes).Any(l=>l.ToLower().Contains("gate")||l.ToLower().Contains("sunstone")),"a gateway not yet read is not given away");}}
  // Years from the first settling.
  {var w=Menu(931);foreach(var p in new[]{new[]{1,1},new[]{2,21},new[]{51,1001},new[]{151,2001},new[]{201,2251},new[]{301,2351}}){w.turn=p[0];Check(w.Calendar()=="Year "+p[1],"turn "+p[0]+" is Year "+p[1]+" ("+w.Calendar()+")");}}
 }
}
}
