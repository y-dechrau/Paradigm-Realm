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
 static string Ways(World w){return string.Join(" ",w.tiles.Where(t=>t.oldWay>0).Select(t=>(t.y*w.Width+t.x)+":"+t.oldWay).ToArray());}
 // The highways of the old world (OldRoads.cs).
 static void Roads(World w,int seed){
  var ways=w.tiles.Where(t=>t.oldWay>0).ToList();int land=w.tiles.Count(t=>t.realm==0&&!World.WetForChecks(t.terrain)&&!World.Barren(t.terrain));
  Check(ways.Count>=8&&ways.Count<=land/40+8,"there are highways, and few ("+ways.Count+" of "+land+" tiles)");Check(ways.All(t=>t.realm==0&&OldRoads.Ground(t.terrain)&&t.oldSite==0&&t.gateLink==0),"they lie on level open land of the home world");
  Check(ways.All(t=>t.oldWay==1||t.oldWay==2||t.oldWay==4),"and never cross");Check(ways.All(t=>t.resource==0),"no resource lies on one");
  int longest=0;foreach(var t in ways){int k=t.oldWay==1?0:t.oldWay==2?1:2,n=0;for(var a=t;a!=null&&a.oldWay==t.oldWay&&n<60;a=w.Step(a.x,a.y,World.HexDi[k],World.HexDj[k]))n++;longest=Math.Max(longest,n);
   var on=w.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);var back=w.Step(t.x,t.y,World.HexDi[k+3],World.HexDj[k+3]);Check(on!=null&&on.oldWay==t.oldWay||back!=null&&back.oldWay==t.oldWay,"no piece is a single tile");}
  Check(longest>=5,"one runs at least five tiles without a bend or a break ("+longest+")");Check(Ways(Menu(seed))==Ways(w),"the same world has the same highways");string was=Ways(w);w.LayOldRoads();Check(Ways(w)==was,"laying them twice changes nothing");
  Check(ways.All(t=>{int keep=t.oldWay;var v=string.Join(",",w.TileYield(t).Select(n=>n.ToString()).ToArray());t.oldWay=0;bool road=t.road;int high=t.highway;t.road=true;t.highway=1;var v2=string.Join(",",w.TileYield(t).Select(n=>n.ToString()).ToArray());t.oldWay=keep;t.road=road;t.highway=high;return v==v2;}),"a tile with one yields what it would with a highway (OldRoadRules.cs)");
  Check(w.OldRoadText(0)==OldRoads.Folk,"nobody knows at first who built them");}
 public static void Run(){
  foreach(int seed in new[]{901,902,903}){
   var w=Menu(seed);var sites=w.tiles.Where(t=>t.realm==0&&t.ruin).ToList();Check(sites.Count>=6&&sites.All(t=>OldWorld.Is(t.oldSite)&&!t.oldDepths),"every ruin of the home world is a work of the old world ("+sites.Count+")");
   Check(w.tiles.All(t=>t.realm==0||t.oldSite==0),"the other worlds have none");
   Check(sites.All(t=>t.resource==0&&t.terrain!=7&&t.gateLink==0&&!t.village),"none stands on a resource, a river, a village or a gateway");
   Check(sites.All(t=>t.oldSite==OldWorld.SandCity?t.terrain==3:t.oldSite==OldWorld.Pit?t.terrain==2||t.terrain==3:t.oldSite==OldWorld.Glass?t.terrain==3||t.terrain==10||t.terrain==20:t.oldSite==OldWorld.Sunken?t.terrain==4:t.oldSite==OldWorld.Garden||t.terrain!=3),"each stands on its own kind of land");
   Check(sites.Count(t=>t.oldSite==OldWorld.Garden)==1&&sites.Count(t=>t.oldSite==OldWorld.Sunken)>=1,"one garden to a world, and a drowned city");
   Check(sites.Where(t=>t.oldSite==OldWorld.Sunken).All(t=>w.TilesAround(t.x,t.y,1).Any(n=>!World.WetForChecks(n.terrain))),"the drowned city lies near land");
   {var sunk=sites.First(t=>t.oldSite==OldWorld.Sunken);var from=w.TilesAround(sunk.x,sunk.y,1).Where(n=>n!=sunk&&n.terrain==4).SelectMany(n=>w.TilesAround(n.x,n.y,1)).First(n=>n.terrain==4&&w.Distance(n.x,n.y,sunk.x,sunk.y)==2);var ship=w.Add(0,World.GalleyUnit,from.x,from.y);foreach(var n in w.TilesAround(sunk.x,sunk.y,6)){n.seen=true;n.rememberedTerrain=n.terrain;w.nations[0].known[n.y*w.Width+n.x]=true;}var way=w.Route(ship,sunk.x,sunk.y);Check(way!=null&&way.Count>0,"a ship can sail to the drowned city (from "+from.x+","+from.y+" to "+sunk.x+","+sunk.y+"; there "+w.Passable(ship,sunk,4)+", known "+w.KnownTerrain(sunk)+", others "+w.units.Count(u=>u!=ship&&w.Distance(u.x,u.y,sunk.x,sunk.y)<4)+", beasts "+(w.animals==null?0:w.animals.Count(b=>w.Distance(b.x,b.y,sunk.x,sunk.y)<3))+")");ship.type=World.BoatUnit;Check(w.Passable(ship,sunk,sunk.terrain),"and so can a first boat");w.units.Remove(ship);foreach(var n in w.TilesAround(sunk.x,sunk.y,6)){n.seen=false;w.nations[0].known[n.y*w.Width+n.x]=false;}w.Reveal();}
   Check(sites.Count<=Math.Max(2,w.Width*w.MainHeight/320),"the number of sites did not grow ("+sites.Count+")");
   Roads(w,seed);
   var counts=Enumerable.Range(1,6).Where(k=>k!=OldWorld.SandCity).Select(k=>sites.Count(t=>t.oldSite==k)).ToList();Check(counts.Max()-counts.Min()<=1,"no kind comes again before the others have ("+string.Join(",",counts.Select(c=>c.ToString()).ToArray())+")");
   Check(Sites(Menu(seed))==Sites(w)&&w.Valid(),"the same world has the same sites, and is valid");
   w.OnBeforeSerialize();var back=SaveCompaction.FromSave(JsonUtility.ToJson(w));Check(Sites(back)==Sites(w)&&Ways(back)==Ways(w)&&back.Valid(),"a save keeps them");
   // A save of 25 Dec 2026: version 50, the short list, no highways.
   {string json=JsonUtility.ToJson(w);int a=json.IndexOf("\"oldWorks\":["),b=json.IndexOf(']',a);var few=w.tiles.Select((t,i)=>new{t,i}).Where(p=>p.t.oldSite>0&&p.t.oldSite<7).ToList();
    json=json.Substring(0,a)+"\"oldWorks\":["+json.Substring(b);int c=json.IndexOf("\"oldSites\":[");json=json.Substring(0,c)+"\"oldSites\":["+string.Join(",",few.Select(p=>(p.i*16+p.t.oldSite*2).ToString()).ToArray())+json.Substring(json.IndexOf(']',c));c=json.IndexOf("\"oldWays\":[");json=json.Substring(0,c)+"\"oldWays\":["+json.Substring(json.IndexOf(']',c));
    var yes=SaveCompaction.FromSave(json);Check(few.Count>0&&few.All(p=>yes.tiles[p.i].oldSite==p.t.oldSite)&&yes.tiles.Count(t=>t.oldSite>0)==few.Count&&yes.tiles.All(t=>t.oldWay==0),"the list of an older save is read");
    foreach(var t in yes.tiles)if(t.ruin&&t.oldSite==0)t.ruin=false;yes.version=50;yes.UpgradeSave();Check(yes.version==World.SaveVersion&&yes.Valid()&&yes.tiles.Any(t=>t.oldWay>0)&&yes.tiles.Count(t=>t.oldSite>0)==few.Count,"it is given highways and keeps its sites"+yes.WhyInvalid());}
   // A save from before them: version 49, ruins only, one already searched and gone.
   var old=SaveCompaction.FromSave(JsonUtility.ToJson(w));foreach(var t in old.tiles){if(t.oldSite==OldWorld.Sunken)t.ruin=false;t.oldSite=t.oldWay=0;t.oldDepths=false;}var gone=old.tiles.First(t=>t.ruin&&t.realm==0);gone.ruin=false;old.version=49;old.UpgradeSave();
   Check(old.version==World.SaveVersion&&old.Valid()&&gone.oldSite==0&&old.tiles.Where(t=>t.realm==0&&t.ruin).All(t=>OldWorld.Is(t.oldSite)),"an older save's ruins become works of the old world"+old.WhyInvalid());
   string once=Sites(old);old.NameOldSites();Check(Sites(old)==once,"and naming them twice changes nothing");}
  var f=Menu(904,true);Check(f.FantasyLand&&f.tiles.All(t=>t.oldSite==0&&t.oldWay==0)&&f.tiles.Any(t=>t.realm==0&&t.ruin),"the fantasy world keeps its own relic sites");
  // Searched twice, and it still stands.
  for(int kind=1;kind<=OldWorld.Kinds;kind++){
   var w=Menu(910+kind);var home=w.Found(w.units.First(u=>u.owner==0&&u.type==0));bool sea=kind==OldWorld.Sunken;var t=w.tiles.First(a=>a.realm==0&&a.ruin&&a.owner<0&&(a.oldSite==OldWorld.Sunken)==sea);t.oldSite=kind;int tech=TechnologyCatalog.Index(OldWorld.DepthTech(kind));Check(tech>=0&&TechnologyCatalog.Active[tech],"the depths of "+OldWorld.Names[kind]+" wait for a technology in the game");
   w.SelectResearch(w.AvailableTech().First());w.nations[0].tech[tech]=false;w.tech=w.nations[0].tech;
   int told=w.log.Count;Func<string,bool> tells=s=>new[]{" city","cities","station","elevator","vault","power","space","excavation","glasslands","last garden","highway","old world","old-world","ruined"}.Any(x=>s.ToLower().Contains(x));
   Check(!tells(w.OldSiteText(t,true))&&!tells(w.OldSiteText(t,false))&&w.OldSiteText(t,false).StartsWith("The "+OldWorld.Folk[kind]),"a people that does not know what it is calls it by its look ("+w.OldSiteText(t,true)+")");
   {var wrong=w.Add(0,sea?3:World.BoatUnit,t.x,t.y);w.ExploreRuinForCheck(wrong);w.units.Remove(wrong);Check(t.ruin&&!t.oldDepths,sea?"nobody on foot searches it":"a ship does not search it");}
   var u=w.Add(0,sea?World.BoatUnit:3,t.x,t.y);w.ExploreRuinForCheck(u);Check(!w.log.Take(w.log.Count-told).Any(tells),"nor does the first search say what it was");Check(t.ruin&&t.oldDepths&&t.oldSite==kind&&w.Valid(),"the surface is searched, the depths stay closed");
   int gold=w.gold,sci=w.science;w.ExploreRuinForCheck(u);Check(t.oldDepths&&w.gold==gold&&w.science==sci,"a second visit without the technology finds nothing");
   w.nations[0].tech[tech]=true;w.tech=w.nations[0].tech;int keep=w.research,held=w.science;w.research=-1;w.nations[0].research=-1;w.ExploreRuinForCheck(u);Check(t.oldDepths,"with nothing being studied the depths keep their secret");w.research=w.nations[0].research=keep;
   w.ExploreRuinForCheck(u);Check(!t.ruin&&!t.oldDepths&&t.oldSite==kind&&w.science>held&&w.Valid(),"with it the depths are searched and the player's research grows ("+held+" to "+w.science+")");
   int after=w.science;w.EndTurn();Check(w.science>=after||w.research!=keep,"and the gain is not lost at the end of the turn");sci=w.science;w.ExploreRuinForCheck(u);Check(w.science==sci&&t.oldSite==kind,"it gives nothing more and still stands");
   if(sea){int trade=w.TileYield(t)[2];t.oldSite=0;Check(trade==w.TileYield(t)[2]+1,"the drowned city brings trade");t.oldSite=kind;continue;}
   // Nothing but a road.
   t.owner=0;var worker=w.Add(0,1,t.x,t.y);worker.moves=2;foreach(var id in new[]{"wheel","agriculture","mining","engineering","toolmaking"})w.nations[0].tech[TechnologyCatalog.Index(id)]=true;
   foreach(int job in new[]{2,3,4,5})Check(w.JobReason(worker,job)==World.OldSiteBlocks,"job "+job+" is refused on a site ("+w.JobReason(worker,job)+")");Check(w.JobReason(worker,World.CampJob)!="","and so is a camp");Check(w.JobReason(worker,1)==World.OldSiteBlocks,"nor is a road laid there ("+w.JobReason(worker,1)+")");
   var settler=w.Add(0,0,t.x,t.y);settler.moves=2;Check(w.FoundReason(settler).Contains("old world"),"no town is founded on one");
   w.units.RemoveAll(x=>x.owner==0);t.owner=-1;w.EndVisibilityCache();w.RebuildTerritory();w.Reveal();t.seen=true;Check(!w.Visible(t.x,t.y)&&w.KnownTile(t)!=t&&w.KnownTile(t).oldSite==kind,"a remembered tile keeps its site for those who look for land");var seen=new Tile();w.CopyKnown(t,seen);Check(seen.oldSite==kind&&!seen.ruin&&w.OldSiteText(t,false).StartsWith(OldWorld.Names[kind]),"remembered land shows what it is, not whether it was searched");}
  // A people that already knows enough searches both at once.
  {var w=Menu(930);w.Found(w.units.First(u=>u.owner==0&&u.type==0));var t=w.tiles.First(a=>a.realm==0&&a.ruin&&a.oldSite!=OldWorld.Sunken);w.SelectResearch(w.AvailableTech().First());w.nations[0].tech[TechnologyCatalog.Index(OldWorld.DepthTech(t.oldSite))]=true;w.tech=w.nations[0].tech;w.ExploreRuinForCheck(w.Add(0,3,t.x,t.y));Check(!t.ruin&&!t.oldDepths&&t.oldSite>0,"whoever already knows enough goes all the way down at once");}
  // Everything known: the depths give gold instead.
  {var w=Menu(932);var t=w.tiles.First(a=>a.realm==0&&a.ruin&&a.oldSite!=OldWorld.Sunken);for(int k=0;k<w.nations[0].tech.Length;k++)w.nations[0].tech[k]=true;w.tech=w.nations[0].tech;w.research=w.nations[0].research=-1;t.oldDepths=true;int gold=w.gold;w.ExploreRuinForCheck(w.Add(0,3,t.x,t.y));Check(!t.ruin&&w.gold==gold+60&&w.Valid(),"when nothing is left to learn the depths give gold");}
  // A sunstone found before its gateway is read says nothing of a gateway.
  {var w=World.New(306,"Keys",0,1,1,0,1,2,4,hex:true,rations:true);var sun=w.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0&&w.FarStyle(t)==4);if(sun!=null){var site=w.Step(sun.x,sun.y,1,0)??w.Step(sun.x,sun.y,-1,0);site.terrain=0;site.ruin=true;site.oldSite=1;site.oldDepths=false;int notes=w.log.Count;w.ExploreRuinForCheck(w.Add(0,3,site.x,site.y));Check(w.HasSunstone(0,sun)&&!w.log.Take(w.log.Count-notes).Any(l=>l.ToLower().Contains("gate")||l.ToLower().Contains("sunstone")),"a gateway not yet read is not given away");}}
  // What a site gives its tile, and the glasslands underfoot.
  {var w=Menu(933);var t=w.tiles.First(a=>a.realm==0&&a.terrain==3&&a.resource==0&&a.oldSite==0);Func<int,string> gives=k=>{t.oldSite=k;var v=w.TileYield(t);t.oldSite=0;return v[0]+","+v[1]+","+v[2];};
   string plain=gives(0);Check(plain==gives(1)&&gives(OldWorld.Garden)=="3,1,0"&&gives(OldWorld.Pit)=="1,3,0"&&gives(OldWorld.Glass)=="0,2,0","the garden feeds, the excavation and the glass yield metal ("+plain+")");
   var u=w.Add(0,1,t.x,t.y);int step=w.StepCost(u,t.x,t.y,t);t.oldSite=OldWorld.Glass;Check(w.StepCost(u,t.x,t.y,t)>step,"glass is slow to cross");}
  // Years from the first settling.
  {var w=Menu(931);foreach(var p in new[]{new[]{1,1},new[]{2,21},new[]{51,1001},new[]{151,2001},new[]{201,2251},new[]{301,2351}}){w.turn=p[0];Check(w.Calendar()=="Year "+p[1],"turn "+p[0]+" is Year "+p[1]+" ("+w.Calendar()+")");}}
 }
}
}
namespace ParadigmRealm {
public partial class RealmGame {
 // "-oldWorldCensus <folder>" (development): what new menu worlds of four sizes (and four kinds of map) hold of the old world, and how long laying it takes.
 System.Collections.IEnumerator OldWorldCensus(string folder){
  var log=new System.Text.StringBuilder("size seed land sites | "+string.Join(" ",OldWorld.Folk.Skip(1).Select(f=>f.Replace(' ','-')).ToArray())+" | highway tiles, pieces, longest | ms\n");
  for(int size=0;size<4;size++)for(int seed=1;seed<=4;seed++){
   var clock=System.Diagnostics.Stopwatch.StartNew();var w=World.New(seed*137+size,"Verdant Union",seed-1,1,1,0,size,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay);long ms=clock.ElapsedMilliseconds;int land=w.tiles.Count(t=>t.realm==0&&!World.WetForChecks(t.terrain)&&!World.Barren(t.terrain));
   int pieces=0,longest=0,ways=0;foreach(var t in w.tiles)if(t.oldWay>0){ways++;int k=t.oldWay==1?0:t.oldWay==2?1:2;var b=w.Step(t.x,t.y,World.HexDi[k+3],World.HexDj[k+3]);if(b!=null&&b.oldWay==t.oldWay)continue;pieces++;int n=0;for(var a=t;a!=null&&a.oldWay==t.oldWay&&n<99;a=w.Step(a.x,a.y,World.HexDi[k],World.HexDj[k]))n++;longest=Math.Max(longest,n);}
   log.AppendLine(size+" "+seed+" "+land+" "+w.tiles.Count(t=>t.realm==0&&t.oldSite>0)+" | "+string.Join(" ",Enumerable.Range(1,OldWorld.Kinds).Select(k=>w.tiles.Count(t=>t.oldSite==k).ToString()).ToArray())+" | "+ways+" "+pieces+" "+longest+" | "+ms);System.IO.File.WriteAllText(System.IO.Path.Combine(folder,"census.txt"),log.ToString());yield return null;}
  Application.Quit();
 }
}
}
