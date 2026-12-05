using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (4 Dec 2026): "-hudShot <folder> -cityLandOnly" founds a town on jungle, forest, grassland, savanna and desert near
// the start and photographs each close up, to judge how a city sits in its land (owner report: a square plot left under a jungle town).
public partial class RealmGame {
 System.Collections.IEnumerator CityLandShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(10);
  var home=world.units.First(u=>u.owner==0);selected=-1;
  foreach(int land in new[]{11,1,0,16,3,13,19}){
   City made=null;
   foreach(var spot in world.tiles.Where(t=>t.realm==0&&t.terrain==land&&t.owner<0&&t.gateLink==0&&!t.village&&!world.units.Any(u=>u.x==t.x&&u.y==t.y)).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).Take(40)){
    var settler=world.Add(0,0,spot.x,spot.y);made=world.Found(settler);if(made!=null)break;world.units.Remove(settler);}
   if(made==null){Debug.Log("cityLand: no site on "+World.TerrainNames[land]);continue;}
   foreach(var n in world.tiles.Where(n=>n.realm==0&&world.Distance(n.x,n.y,made.x,made.y)<=3))n.seen=true;world.Reveal();
   cityId=-1;isoWidth=192;FocusTile(made.x,made.y);yield return Frames(30);gateScene=null;yield return Frames(10);
   // Where the town stands on screen, so the picture can be cropped round it.
   int at=isoCityRefs.IndexOf(made);if(at>=0)System.IO.File.AppendAllText(System.IO.Path.Combine(folder,"positions.txt"),World.TerrainNames[land].Replace(' ','-')+" "+Mathf.RoundToInt(isoCityPos[at].x)+" "+Mathf.RoundToInt(isoCityPos[at].y)+"\n");
   yield return Shot(folder,"city-"+World.TerrainNames[land].Replace(' ','-')+".bmp",20);}
  // The land at the normal zoom, to look for hard lines between tiles (owner report, 4 Dec 2026).
  foreach(var n in world.tiles)if(n.realm==0)n.seen=true;
  // Every gateway counted as found already, so no gateway story opens over the pictures; the mini-map is painted again.
  if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();
  foreach(var n in world.tiles)if(n.gateLink>0&&!world.gatesFound.Contains(n.y*world.Width+n.x))world.gatesFound.Add(n.y*world.Width+n.x);
  gateScene=null;miniBuilt=-99;
  cityId=-1;isoWidth=128;FocusTile(home.x,home.y);yield return Frames(40);gateScene=null;yield return Frames(10);yield return Shot(folder,"land-128.bmp",20);
  // The mini-map zoomed in at the world's western edge: on a round world it carries on round (owner request, 4 Dec 2026).
  FocusTile(1,home.y);miniZoom=4;miniU=.02f;yield return Frames(40);gateScene=null;yield return Frames(10);yield return Shot(folder,"minimap-edge.bmp",20);
  System.IO.File.AppendAllText(System.IO.Path.Combine(folder,"positions.txt"),"sphere "+(world.Sphere?1:0)+" mini "+Mathf.RoundToInt(MiniMap.x)+" "+Mathf.RoundToInt(MiniMap.y)+" "+Mathf.RoundToInt(MiniMap.width)+" "+Mathf.RoundToInt(MiniMap.height)+"\n");
  Application.Quit();
 }
 // Development aid (5 Dec 2026): "-hudShot <folder> -startMetalsOnly" photographs a fresh start (no technology researched) to show
 // that copper, iron and stone are on the map from the first turn, and lists where they lie.
 System.Collections.IEnumerator StartMetalShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  foreach(string seed in new[]{"421","77"}){
   seedText=seed;setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(10);
   var home=world.units.First(u=>u.owner==0);selected=-1;
   if(world.gatesFound==null)world.gatesFound=new System.Collections.Generic.List<int>();
   foreach(var n in world.tiles)if(n.gateLink>0&&!world.gatesFound.Contains(n.y*world.Width+n.x))world.gatesFound.Add(n.y*world.Width+n.x);
   var lines=new System.Collections.Generic.List<string>();
   foreach(var n in world.tiles)if(n.realm==0&&World.SeenFromStart(n.resource)&&world.Distance(n.x,n.y,home.x,home.y)<=6)lines.Add(World.ResourceNames[n.resource]+" at distance "+world.Distance(n.x,n.y,home.x,home.y)+" on "+World.TerrainNames[n.terrain]+(n.seen?" (seen)":" (not yet explored)"));
   System.IO.File.WriteAllLines(System.IO.Path.Combine(folder,"start-"+seed+".txt"),lines.ToArray());
   cityId=-1;isoWidth=128;FocusTile(home.x,home.y);gateScene=null;yield return Frames(40);gateScene=null;yield return Frames(10);yield return Shot(folder,"start-"+seed+".bmp",20);
   foreach(var n in world.tiles)if(n.realm==0&&world.Distance(n.x,n.y,home.x,home.y)<=6)n.seen=true;world.Reveal();gateScene=null;yield return Frames(30);gateScene=null;yield return Frames(10);yield return Shot(folder,"start-"+seed+"-revealed.bmp",20);}
  Application.Quit();
 }
}
}
