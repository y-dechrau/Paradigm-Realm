using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (6 Dec 2026): "-hudShot <folder> -landmarkOnly" plays the owner's four-step check for a gateway found as a
// landmark (GateLandmarks.cs), for each of the twelve designs: the discovery screen, the map plate, the tile card with a unit on
// the site and its order, and the Book of Legends. Then, for designs 1 and 4, it reads the seal and photographs the same surfaces
// once the place is explained. Sites are found as GateShot.cs finds them (a real fitting tile, or a shaped patch). PROBE lines say
// whether each surface names the landmark and keeps the world beyond unknown until explained.
public partial class RealmGame {
 IEnumerator LandmarkShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"landmark-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  selected=-1;cityId=-1;var home=world.cities.First(c=>c.owner==0);var gate=world.HomeGates().OrderBy(g=>{var s=world.SiteOf(world.GateTwin(g));return s!=null&&s.design==6&&s.sea>0?1:0;}).First();/* not a pair whose far end is an Iris in water: that end names the pair (20 Dec 2026) */
  Func<Tile,int,Tile> nb=(t,k)=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k]);
  Func<Tile,bool> free=t=>t.realm==0&&t.gateLink==0&&!t.village&&!t.ruin&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<5)&&!world.units.Any(u=>world.Distance(u.x,u.y,t.x,t.y)<5)&&Enumerable.Range(0,6).All(k=>{var n=nb(t,k);return n!=null&&n.realm==0&&n.gateLink==0;});
  // Every other home gate out of the picture, so the Book of Legends lists only the one being shown.
  foreach(var g0 in world.HomeGates())g0.seen=false;world.gatesFound.Clear();if(world.gateHints!=null)world.gateHints.Clear();if(world.gateStudies!=null)world.gateStudies.Clear();if(world.openedGates!=null)world.openedGates.Clear();
  for(int d=1;d<=GateDesigns.Count;d++){
   Tile site=null;int facing=-1;var facings=GateDesigns.Directional(d)?GateDesigns.Facings[d]:new[]{-1};
   foreach(var t in world.tiles.Where(free).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y))){foreach(int f in facings)if(world.DesignFits(d,t,f)){site=t;facing=f;break;}if(site!=null)break;}
   if(site==null){site=world.tiles.Where(free).Where(t=>world.Distance(t.x,t.y,home.x,home.y)>=6&&World.GateLand(t.terrain)).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).First();
    var tpl=GateTemplate[d];site.terrain=tpl[0];site.woods=0;site.farm=false;site.road=false;for(int k=0;k<6;k++){var n=nb(site,k);n.terrain=tpl[1];n.woods=0;n.farm=false;n.road=false;}
    facing=d==3?4:d==12?4:d==10?1:-1;if(d==3||d==12)nb(site,4).terrain=5;if(d==12)nb(site,5).terrain=5;if(d==6)nb(site,3).terrain=0;if(d==10)nb(site,1).terrain=7;world.ResetRiverLinks();}
   world.PlaceGateForChecks(gate,site,d,facing);gate=site;string tag="landmark-"+d.ToString("00");string name=GateDesigns.Names[d];
   world.gatesFound.Clear();if(world.gateStudies!=null)world.gateStudies.Clear();if(world.openedGates!=null)world.openedGates.Clear();
   foreach(var n in world.tiles)if(n.realm==0&&world.Distance(n.x,n.y,site.x,site.y)<=2)n.seen=true;world.Reveal();
   // 1. The discovery screen, opened as in play by the gate coming into view.
   yield return Frames(10);Probe(name+": first sight opens the discovery screen",gateScene==site);if(gateScene!=site){if(!world.gatesFound.Contains(site.y*world.Width+site.x))world.gatesFound.Add(site.y*world.Width+site.x);StartGateScene(site);}
   yield return new WaitForSecondsRealtime(5.5f);yield return Shot(folder,tag+"-1-discovery.bmp",0);
   Probe(name+": the screen is titled with the landmark ("+world.LandmarkTitle(0,site)+"; fits "+world.DesignFits(d,site,facing)+")",world.LandmarkTitle(0,site)=="The "+name);
   gateScene=null;gateScenePicture=null;
   Probe(name+": the world beyond stays unknown",!world.WorldKnownAtHome(world.GateTwin(site).realm));
   if(d!=1&&d!=4)continue;
   // 2. The map plate. 3. The tile card, with a warrior standing on the site and its order.
   FocusTile(site.x,site.y);isoWidth=96;selected=-1;yield return Frames(30);yield return Shot(folder,tag+"-2-map.bmp",10);
   var scout=world.Add(0,2,site.x,site.y);scout.moves=world.MaxMoves(scout);selected=scout.id;yield return Frames(20);yield return Shot(folder,tag+"-3-tile-card.bmp",10);
   // 4. The Book of Legends.
   detailsScreen="Atlas";legendsOpen=true;legendsWorld=0;legendsPeople=-1;yield return Frames(20);yield return Shot(folder,tag+"-4-legends.bmp",10);
   legendsOpen=false;detailsScreen="";
   // Then the seal is read: the place becomes a gateway and its world joins the book.
   var twin=world.GateTwin(site);world.gateStudies.Add(new GateStudy{owner=0,pair=Math.Min(site.y*world.Width+site.x,twin.y*world.Width+twin.x),known=true});world.turn++;
   Probe(name+": explained, it is titled as a gateway",world.LandmarkTitle(0,site)=="The "+name+" — Gateway");
   Probe(name+": explained, its world is known",world.WorldKnownAtHome(twin.realm));
   yield return Frames(20);yield return Shot(folder,tag+"-5-tile-card-read.bmp",10);
   detailsScreen="Atlas";legendsOpen=true;legendsWorld=0;yield return Frames(20);yield return Shot(folder,tag+"-6-legends-read.bmp",10);
   legendsOpen=false;detailsScreen="";selected=-1;world.units.Remove(scout);world.turn--;
  }
  Application.Quit();
 }
}
}
