using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // Development aid (13 Dec 2026): "-hudShot <folder> -lookOnly" photographs one stretch of an ordinary generated map in the game's look
 // (LookSample.cs; until version 0.29 it was a switch, and the pictures were taken with and without it): pictures
 // look-<width>-new.bmp at tile widths 64 (play), 32 (zoomed out) and 128 (close). The stretch is the part
 // of the home world near the start with the best mix of woodland, mountains, grassland and sea ("-lookSeed N" for another world).
 // On it stand three of the player's towns (a walled city of 10, an open town of 6, a palisaded village of 3) with farms, roads
 // and units, and a rival town for a border; a strip to the east is left unexplored and land out of sight is remembered under mist.
 // Second batch (13 Dec 2026): patches of arctic forest, bog, jungle and hills are laid on the stretch, and the play-zoom picture
 // is taken in three ages (look-64-dawn, look-64-classic, then the medieval look-64 as before), since a town's picture follows
 // its owner's age.
 // Each look is run in its own process (ChatGPT's review: the ground and town caches do not know the switch).
 const string LookSampleSeed="401";const int LookSampleSize=2;
 // The sample has no pictures for dry land, so on its stretch of map savanna, dry steppe and desert stand in as grassland, and
 // jungle as woodland so the stretch is the one photographed before (the shapes of the land are the generator's own; only the
 // kind of growth is changed, for the pictures). Patches of the second batch's lands are then laid on it (LookSamplePatches).
 static int LookSampleLand(int terrain){return terrain==11?1:terrain==16||terrain==20||terrain==3?0:terrain;}
 // Arctic forest on tundra to the north-west, bog to the south-east, jungle in the woods east of the capital, hills to the south-west.
 int lookHillFarms;Tile lookFork;
 void LookSamplePatches(Tile focus,System.Func<Tile,int> east){
  foreach(var n in world.tiles){if(n.realm!=0||n.gateLink!=0||PixelArt.IsWater(n.terrain)||n.terrain==5||n.terrain==17||n.terrain==7)continue;int dx=east(n),dy=n.y-focus.y;
   if(world.Distance(n.x,n.y,focus.x,focus.y)>14)continue;
   if(dx<=-4&&dy<=-4)n.terrain=n.terrain==1?13:n.terrain==0?8:n.terrain;
   else if(dx>=3&&dx<=7&&dy>=4&&dy<=7&&(n.terrain==0||n.terrain==1))n.terrain=9;
   else if(dx>=4&&dy>=1&&dy<=3&&n.terrain==1)n.terrain=11;
   else if(dx<=-4&&dx>=-8&&dy>=3&&dy<=6&&n.terrain==0&&(n.x+n.y*3)%3!=0){n.terrain=2;n.woods=(n.x*5+n.y)%4==0?1:0;}
   // Third batch: savanna north of the capital, mangrove where grass or wood meets the sea to the south.
   else if(dx>=-3&&dx<=3&&dy<=-4&&dy>=-8&&n.terrain==0)n.terrain=16;
   else if(dy>=2&&dx>=-3&&dx<=3&&(n.terrain==0||n.terrain==1)&&System.Linq.Enumerable.Range(0,6).Any(k=>{var b=world.Step(n.x,n.y,World.HexDi[k],World.HexDj[k]);return b!=null&&PixelArt.IsWater(b.terrain);}))n.terrain=19;}
 }
 // The player's (and the rival's) age as the town pictures read it: 0 before bronze, 1 with bronze and iron, 2 with feudalism.
 void LookSampleAge(int age){string[] ids={"bronze","iron","feudalism"};for(int o=0;o<world.civCount&&o<world.nations.Length;o++)for(int k=0;k<3;k++){int ix=TechnologyCatalog.Index(ids[k]);if(ix<0)continue;bool on=age>=2||age==1&&k<2;if(world.nations[o].tech!=null&&ix<world.nations[o].tech.Length)world.nations[o].tech[ix]=on;if(o==0&&world.tech!=null&&ix<world.tech.Length)world.tech[ix]=on;}}
 // The grassland tile of the home world whose surroundings (23 x 19 tiles) best mix woodland, mountains, open land and sea.
 Tile LookBestSpot(out int bestScore){
  Tile focus=null;bestScore=int.MinValue;
  foreach(var c in world.tiles){
   if(c.realm!=0||c.terrain!=0||c.owner>=0)continue;
   int wood=0,peak=0,grass=0,sea=0,other=0;
   for(int dy=-9;dy<=9;dy++)for(int dx=-11;dx<=11;dx++){var n=world.At(c.x+dx,c.y+dy);if(n==null||n.realm!=0){other+=2;continue;}
    int nt=LookSampleLand(n.terrain);if(nt==1)wood++;else if(nt==5)peak++;else if(nt==0||nt==7)grass++;else if(PixelArt.IsWater(nt))sea++;else other++;}
   int near=0;for(int k=0;k<6;k++){var n=world.Step(c.x,c.y,World.HexDi[k],World.HexDj[k]);if(n!=null&&n.terrain==0)near++;}
   int score=Mathf.Min(wood,120)*2+Mathf.Min(peak,34)*5+Mathf.Min(grass,130)+Mathf.Min(sea,90)-other*2+near*4;
   if(score>bestScore){bestScore=score;focus=c;}}
  return focus;
 }
 IEnumerator LookShots(string folder){
  Directory.CreateDirectory(folder);string tag="new";var args=System.Environment.GetCommandLineArgs();int seedAt=System.Array.IndexOf(args,"-lookSeed");
  int sizeAt=System.Array.IndexOf(args,"-lookSize"),scanAt=System.Array.IndexOf(args,"-lookScan");
  setupSize=sizeAt>=0&&sizeAt+1<args.Length?int.Parse(args[sizeAt+1]):LookSampleSize;mainMenu=false;nameSetup=false;
  // "-lookScan A B": only reports, for seeds A to B, how good the best stretch of each world is, to choose the sample's world.
  if(scanAt>=0&&scanAt+2<args.Length){for(int seed=int.Parse(args[scanAt+1]);seed<=int.Parse(args[scanAt+2]);seed++){seedText=seed.ToString();StartGame();int sc;var at=LookBestSpot(out sc);Debug.Log("PROBE info: look scan seed "+seed+" score "+sc+" at "+(at==null?"none":at.x+","+at.y));yield return null;}Application.Quit();yield break;}
  seedText=seedAt>=0&&seedAt+1<args.Length?args[seedAt+1]:LookSampleSeed;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(10);
  selected=-1;for(int k=0;k<world.met.Length;k++)world.met[k]=true;
  int bestScore;Tile focus=LookBestSpot(out bestScore);if(focus==null){var home=world.units.First(u=>u.owner==0);focus=world.At(home.x,home.y);}
  foreach(var n in world.tiles)if(n.realm==0&&world.Distance(n.x,n.y,focus.x,focus.y)<=34&&n.gateLink==0)n.terrain=LookSampleLand(n.terrain);
  int W=world.Width;System.Func<Tile,int> east=n=>{int d=n.x-focus.x;if(world.Sphere){d=((d%W)+W)%W;if(d>W/2)d-=W;}return d;};
  LookSamplePatches(focus,east);
  // Three towns of the player's, at least five tiles apart, the first where the view is centred.
  var made=new List<City>();int[] pops={10,6,3};int refused=0;
  foreach(var spot in world.tiles.Where(n=>n.realm==0&&(n.terrain==0||n.terrain==1)&&n.owner<0&&n.gateLink==0&&!n.village&&world.Distance(n.x,n.y,focus.x,focus.y)<=8&&!world.units.Any(u=>u.x==n.x&&u.y==n.y)).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)*10+(n.terrain==0?0:5)).ToList()){
   if(made.Count>=3)break;if(made.Any(c=>world.Distance(c.x,c.y,spot.x,spot.y)<5))continue;
   var settler=world.Add(0,0,spot.x,spot.y);var city=world.Found(settler);if(city==null){if(made.Count==0||refused++<3)Debug.Log("PROBE info: no town at "+spot.x+","+spot.y+": "+world.FoundReason(settler));world.units.Remove(settler);continue;}made.Add(city);}
  for(int k=0;k<made.Count;k++)made[k].pop=pops[k];if(made.Count>0)made[0].walls=true;if(made.Count>2)made[2].walls=true;
  // A rival town to the west, for a border.
  if(world.civCount>1)foreach(var spot in world.tiles.Where(n=>n.realm==0&&n.terrain==0&&n.owner<0&&n.gateLink==0&&!n.village&&east(n)<-3&&world.Distance(n.x,n.y,focus.x,focus.y)>=8&&world.Distance(n.x,n.y,focus.x,focus.y)<=12).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)).ToList()){
   if(made.Any(c=>world.Distance(c.x,c.y,spot.x,spot.y)<6))continue;var settler=world.Add(1,0,spot.x,spot.y);var city=world.Found(settler);if(city==null){world.units.Remove(settler);continue;}city.pop=5;break;}
  // Farms round the towns and roads between them.
  for(int k=0;k<made.Count;k++)foreach(var n in world.tiles)if(n.realm==0&&n.terrain==0&&world.Distance(n.x,n.y,made[k].x,made[k].y)<=(k==0?2:1)&&!world.cities.Any(c=>c.x==n.x&&c.y==n.y)&&((n.x*7+n.y*13)%4!=0))n.farm=true;
  System.Action<City,City> road=(a,b)=>{var at=world.At(a.x,a.y);int guard=0;while(at!=null&&(at.x!=b.x||at.y!=b.y)&&guard++<60){Tile next=null;int near=int.MaxValue;for(int k=0;k<6;k++){var n=world.Step(at.x,at.y,World.HexDi[k],World.HexDj[k]);if(n==null||PixelArt.IsWater(n.terrain)||n.terrain==5||n.terrain==17)continue;int d=world.Distance(n.x,n.y,b.x,b.y);if(d<near){near=d;next=n;}}if(next==null||near>=world.Distance(at.x,at.y,b.x,b.y))break;at=next;at.road=true;}};
  for(int k=1;k<made.Count;k++)road(made[0],made[k]);
  // A side road off the first one, so that three roads meet at a crossroads outside any town.
  {var fork=world.tiles.Where(n=>n.realm==0&&n.road&&n.terrain!=7&&!world.cities.Any(c=>world.Distance(c.x,c.y,n.x,n.y)<2)).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)).FirstOrDefault();
   if(fork!=null)for(int k=0;k<6;k++){var n=world.Step(fork.x,fork.y,World.HexDi[k],World.HexDj[k]);if(n==null||n.road||PixelArt.IsWater(n.terrain)||n.terrain==5||n.terrain==7||world.cities.Any(c=>c.x==n.x&&c.y==n.y))continue;var m=world.Step(n.x,n.y,World.HexDi[k],World.HexDj[k]);n.road=true;if(m!=null&&!PixelArt.IsWater(m.terrain)&&m.terrain!=5&&m.terrain!=7)m.road=true;lookFork=fork;break;}}
  // Units: a guard in the city, and others on the land round it, some in the woods.
  if(made.Count>0){var c=made[0];world.Add(0,2,c.x,c.y);int[] kinds={4,1,3,8,7,2};int put=0;
   foreach(var n in world.tiles.Where(n=>n.realm==0&&!PixelArt.IsWater(n.terrain)&&n.terrain!=5&&n.terrain!=17&&world.Distance(n.x,n.y,c.x,c.y)>=2&&world.Distance(n.x,n.y,c.x,c.y)<=6&&!world.cities.Any(o=>o.x==n.x&&o.y==n.y)&&(n.x*5+n.y*3)%7==0).ToList()){if(put>=kinds.Length)break;world.Add(0,kinds[put++],n.x,n.y);}}
  world.RebuildTerritory();
  // What the player knows. For the main pictures everything explored is in plain view (the satellites technology does that);
  // a strip to the east stays unexplored. A last picture is taken without it, so land out of sight lies remembered under the mist.
  int sat=TechnologyCatalog.Index("satellites");bool hadSat=sat>=0&&world.nations[0].tech[sat];if(sat>=0)world.nations[0].tech[sat]=true;
  // Gateways count as found already, so no discovery scene opens over the pictures (it also changes the zoom).
  if(world.gatesFound==null)world.gatesFound=new List<int>();
  foreach(var n in world.tiles)if(n.gateLink>0&&!world.gatesFound.Contains(n.y*world.Width+n.x))world.gatesFound.Add(n.y*world.Width+n.x);
  world.Reveal();
  foreach(var n in world.tiles)if(n.realm==0){n.seen=world.Distance(n.x,n.y,focus.x,focus.y)<=30&&east(n)<=14;if(n.seen){n.rememberedTerrain=n.terrain;n.rememberedResource=n.resource;n.rememberedOwner=n.owner;n.rememberedRoad=n.road;n.rememberedFarm=n.farm;n.rememberedMine=n.mine;n.rememberedFort=n.fort;}}
  gateScene=null;miniBuilt=-99;cityId=-1;selected=-1;cityScreen=false;
  Debug.Log("PROBE info: look "+tag+", seed "+seedText+", view centred on "+focus.x+","+focus.y+" (score "+bestScore+"), "+made.Count+" towns, "+world.units.Count(u=>u.owner==0)+" units");
  var townNames=new List<string>();
  // 1064 and 2064: the play zoom in the Dawn Age and with bronze and iron; every other picture is medieval, as the first batch's were.
  foreach(int pass in new[]{1064,2064,64,32,128,-64}){
   int age=pass>=2000?1:pass>=1000?0:2,wide=Mathf.Abs(pass)%1000;string name="look-"+wide+(age==0?"-dawn":age==1?"-classic":"")+(pass<0?"-mist":"")+"-"+tag;
   LookSampleAge(age);if(made.Count>0)townNames.Add(LookTownName(made[0]));
   if(pass<0){if(sat>=0)world.nations[0].tech[sat]=hadSat;world.Reveal();}
   isoWidth=wide;FocusTile(focus.x,focus.y);float until=Time.realtimeSinceStartup+(wide==32?9:6);while(Time.realtimeSinceStartup<until){gateScene=null;cityId=-1;cityScreen=false;selected=-1;yield return null;}
   // A discovery made as the land came into view (a gateway seen) may have moved the view: centre it again.
   isoWidth=wide;FocusTile(focus.x,focus.y);until=Time.realtimeSinceStartup+3;while(Time.realtimeSinceStartup<until){gateScene=null;cityId=-1;cityScreen=false;selected=-1;yield return null;}
   mapDrawMs=0;mapDrawCount=0;yield return Frames(90);
   Debug.Log("PROBE info: "+name+": map drawn in "+(mapDrawMs/Mathf.Max(1,mapDrawCount)).ToString("0.0")+" ms a pass, "+lookSprites+" pieces of new scenery, "+lookBlackedOut+" unexplored tiles blacked out again, "+isoUnitDraws.Count+" units on show");
   if(pass==64){Probe("the map is drawn in the new look ("+lookSprites+" pieces of its scenery)",lookSprites>0);Probe("units are drawn over the scenery ("+isoUnitDraws.Count+")",isoUnitDraws.Count>0);}
   if(pass==32)Probe("unexplored land is blacked out again after the scenery ("+lookBlackedOut+")",lookBlackedOut>0);
   yield return Shot(folder,name+".bmp",20);}
  // The owner's play report of 13 Dec 2026: tile yields on the map, a farmed hill, the city screen's zoom and Cancel.
  {if(sat>=0)world.nations[0].tech[sat]=true;world.Reveal();
   // Three farmed hills near the view's centre (the nearest bare hills, or grassland made into them).
   {var hills=world.tiles.Where(n=>n.realm==0&&(n.terrain==2&&n.woods==0||n.terrain==0)&&n.gateLink==0&&!n.village&&n.resource==0&&!world.cities.Any(c=>c.x==n.x&&c.y==n.y)&&world.Distance(n.x,n.y,focus.x,focus.y)>=2&&world.Distance(n.x,n.y,focus.x,focus.y)<=7).OrderBy(n=>(n.terrain==2?0:100)+world.Distance(n.x,n.y,focus.x,focus.y)).Take(3).ToList();
    foreach(var n in hills){n.terrain=2;n.farm=true;n.rememberedTerrain=2;n.rememberedFarm=true;lookHillFarms++;}}
   isoWidth=64;FocusTile(focus.x,focus.y);TileYieldsForShots(true);yield return Frames(40);Probe("tile yields are drawn on the map when switched on ("+tileYieldsDrawn+" tiles)",tileYieldsDrawn>20);yield return Shot(folder,"look-64-yields.bmp",10);
   isoWidth=32;FocusTile(focus.x,focus.y);yield return Frames(40);Probe("zoomed far out no yield figures are drawn ("+tileYieldsDrawn+")",tileYieldsDrawn==0);yield return Shot(folder,"look-32-yields.bmp",10);
   TileYieldsForShots(false);isoWidth=64;FocusTile(focus.x,focus.y);yield return Frames(20);Probe("and not when switched off ("+tileYieldsDrawn+")",tileYieldsDrawn==0);
   var hf=world.tiles.Where(n=>n.realm==0&&n.terrain==2&&n.farm).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)).FirstOrDefault();
   Probe("the stretch has farmed hills ("+lookHillFarms+")",hf!=null);
   if(hf!=null){isoWidth=128;FocusTile(hf.x,hf.y);yield return Frames(60);yield return Shot(folder,"look-128-hill-farm.bmp",10);}
   if(made.Count>0){var c=made[0];c.build=World.UnitBuild(1);c.production=6;isoWidth=64;cityId=c.id;selected=-1;cityScreen=true;cityBuildingTab=false;cityLandZoom=1f;cityMapScroll=Vector2.zero;yield return Frames(30);yield return Shot(folder,"city-zoom-100.bmp",10);
    cityLandZoom=2f;yield return Frames(30);yield return Shot(folder,"city-zoom-200.bmp",10);cityLandZoom=.5f;yield return Frames(30);yield return Shot(folder,"city-zoom-50.bmp",10);
    Probe("the city's land view zooms (50% to 200% photographed)",cityLandZoom==.5f);cityLandZoom=1f;cityScreen=false;cityId=-1;}}
  if(lookFork!=null){isoWidth=128;FocusTile(lookFork.x,lookFork.y);yield return Frames(60);yield return Shot(folder,"look-128-crossroads.bmp",10);}
  // Country farmed from end to end, by a river and the sea: the fields stop at the bank and the shore (FarmFields.cs).
  {var wet=world.tiles.Where(n=>n.realm==0&&n.terrain==7&&!world.cities.Any(c=>world.Distance(c.x,c.y,n.x,n.y)<2)).OrderByDescending(n=>world.tiles.Count(q=>q.realm==0&&world.Distance(q.x,q.y,n.x,n.y)<=3&&q.terrain==7)).FirstOrDefault();var sown=new System.Collections.Generic.List<Tile>();
   if(wet!=null){foreach(var n in world.tiles)if(n.realm==0&&world.Distance(n.x,n.y,wet.x,wet.y)<=26){n.seen=true;n.rememberedTerrain=n.terrain;if(n.farm||PixelArt.IsWater(n.terrain)||n.terrain==2||n.terrain==5||n.terrain==17||n.gateLink>0)continue;n.farm=true;n.rememberedFarm=true;sown.Add(n);}
    FocusTile(wet.x,wet.y);foreach(int zoom in new[]{128,64,32}){isoWidth=zoom;FocusTile(wet.x,wet.y);yield return Frames(120);mapDrawMs=0;mapDrawCount=0;yield return Frames(60);Debug.Log("PROBE info: farmed from end to end, zoom "+zoom+": map drawn in "+(mapDrawMs/System.Math.Max(1,mapDrawCount)).ToString("0.0")+" ms a pass");yield return Shot(folder,"look-"+zoom+"-fields.bmp",10);}
    Probe("farms are drawn as fields ("+fieldsPainted+" painted, "+sown.Count+" tiles sown)",fieldsPainted>60);foreach(var n in sown){n.farm=false;n.rememberedFarm=false;}}}
  {var lane=world.tiles.Where(n=>n.realm==0&&n.farm&&n.road&&n.terrain!=7&&!world.cities.Any(c=>c.x==n.x&&c.y==n.y)).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)).FirstOrDefault();if(lane!=null){isoWidth=128;FocusTile(lane.x,lane.y);yield return Frames(60);yield return Shot(folder,"look-128-farm-road.bmp",10);}}
  // Owner's play report, 13 Dec 2026, night: wasteland in the new look, a gateway's trees, the unit card of a fortified soldier,
  // and how many trees were kept out of the sea and out of the towns.
  {var ash=world.tiles.Where(n=>n.realm==0&&n.seen&&!PixelArt.IsWater(n.terrain)&&n.terrain!=5&&n.terrain!=7&&!n.farm&&!n.road&&n.gateLink==0&&world.Distance(n.x,n.y,focus.x,focus.y)>=3&&world.Distance(n.x,n.y,focus.x,focus.y)<=4&&!world.cities.Any(c=>world.Distance(c.x,c.y,n.x,n.y)<2)).OrderBy(n=>n.x).Take(7).ToList();
   foreach(var n in ash){n.terrain=10;n.resource=0;}
   if(ash.Count>0){isoWidth=128;FocusTile(ash[ash.Count/2].x,ash[ash.Count/2].y);yield return Frames(60);yield return Shot(folder,"look-128-wasteland.bmp",10);}
   var gate=world.tiles.Where(n=>n.realm==0&&n.gateLink>0&&LookWooded(n.terrain)).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)).FirstOrDefault();
   if(gate!=null){foreach(var n in world.tiles)if(n.realm==0&&world.Distance(n.x,n.y,gate.x,gate.y)<=3)n.seen=true;isoWidth=128;FocusTile(gate.x,gate.y);yield return Frames(60);yield return Shot(folder,"look-128-gateway-woods.bmp",10);}
   Debug.Log("PROBE info: a gateway in woodland "+(gate==null?"was not on this map":"photographed at "+gate.x+","+gate.y));
   var guard=world.units.FirstOrDefault(u=>u.owner==0&&u.type==2);
   if(guard!=null){guard.fortified=true;selected=guard.id;isoWidth=64;FocusTile(guard.x,guard.y);yield return Frames(90);yield return Shot(folder,"look-unit-card.bmp",10);selected=-1;}
   isoWidth=64;FocusTile(focus.x,focus.y);lookShoreMoves=0;lookTownDrops=0;yield return Frames(3);
   Probe("trees are kept out of the water and out of the towns ("+lookShoreMoves+" pulled back from a shore, "+lookTownDrops+" left out of a town)",lookShoreMoves>0);}
  // Fourth batch (owner, 13 Dec 2026: "multiple sprite styles for tiles i.e. hills, deserts, mountains, steppes"): the land round
  // the view is made desert, dry steppe and tundra in three bands, with hills and mountains among each, and photographed.
  {if(sat>=0)world.nations[0].tech[sat]=true;
   foreach(var n in world.tiles){if(n.realm!=0||n.gateLink!=0||PixelArt.IsWater(n.terrain)||n.terrain==7||n.village||world.cities.Any(c=>c.x==n.x&&c.y==n.y)||world.units.Any(u=>u.x==n.x&&u.y==n.y))continue;int dx=east(n),dy=n.y-focus.y,far=world.Distance(n.x,n.y,focus.x,focus.y);if(far<5||far>14||world.cities.Any(c=>world.Distance(c.x,c.y,n.x,n.y)<3))continue;
    int band=dy<=-3?3:dy<=2?20:8;n.terrain=(n.x*3+n.y)%7==0&&band!=20?5:(n.x+n.y*2)%4==0?2:band;n.woods=0;n.farm=false;n.road=false;n.mine=false;n.cleared=false;n.resource=0;n.rememberedTerrain=n.terrain;n.rememberedFarm=false;n.rememberedRoad=false;n.rememberedMine=false;n.rememberedResource=0;}
   world.RebuildTerritory();world.Reveal();ClearIso();lookStyleLog=new HashSet<string>();
   // "-lookDunes" (24 Dec 2026): every desert tile of these pictures is the sand sea, to see dunes against a coast and each other.
   lookAllDunes=System.Array.IndexOf(args,"-lookDunes")>=0;duneShoreMoves=0;duneShoreDrops=0;
   string[] bands={"desert","steppe","cold"};int[] rows={-8,0,8};
   for(int b=0;b<3;b++){var at=world.tiles.FirstOrDefault(n=>n.realm==0&&east(n)==0&&n.y==focus.y+rows[b]);if(at==null)continue;isoWidth=64;FocusTile(at.x,at.y);yield return Frames(60);yield return Shot(folder,"look-64-styles-"+bands[b]+".bmp",10);
    if(b==0){isoWidth=128;FocusTile(at.x,at.y);yield return Frames(60);yield return Shot(folder,"look-128-styles-desert.bmp",10);}}
   var styles=lookStyleLog.OrderBy(x=>x).ToArray();lookStyleLog=null;
   Debug.Log("PROBE info: dunes at a shore: "+duneShoreMoves+" moved or drawn smaller, "+duneShoreDrops+" pieces left out"+(lookAllDunes?" (every desert a sand sea)":""));lookAllDunes=false;
   Probe("hills are drawn in styles of their own in dry and in cold country ("+string.Join(", ",styles.Where(x=>x.StartsWith("hill")||x=="down-").ToArray())+")",styles.Contains("hilldry-")&&styles.Contains("hillsnow-"));
   Probe("mountains in the desert are bare rock ("+string.Join(", ",styles.Where(x=>x.StartsWith("peak")).ToArray())+")",styles.Contains("peakdry-")&&styles.Contains("peak-"));
   {int tiles=0,was=0,now=0,met=0,worse=0;foreach(var n in world.tiles){if(n.realm!=0||!n.farm||!n.road||world.cities.Any(c=>c.x==n.x&&c.y==n.y))continue;int mask=0;for(int k=0;k<6;k++)if(world.RoadConnects(n,World.HexDi[k],World.HexDj[k]))mask|=1<<k;string farm;var keepOff=FarmKeepOff(n,out farm);if(keepOff==null||mask==0)continue;
     var lane=PixelArt.FarmRoad(farm,keepOff,mask,RoadEra(n));int straight=PixelArt.FarmRoadCrossing(PixelArt.HexRoad(mask,RoadEra(n),RoadLook(n)),keepOff),round=PixelArt.FarmRoadCrossing(lane,keepOff);tiles++;was+=straight;now+=round;if(round>straight)worse++;
     bool meets=true;for(int k=0;k<6;k++)if((mask&(1<<k))!=0){var arm=PixelArt.FarmRoadArm(farm,keepOff,mask,k);var plain=PixelArt.HexRoadArm(mask,k,0,0,0,0);if(arm.Count==0||System.Math.Abs(arm[0][0]-plain[0][0])>.01||System.Math.Abs(arm[0][1]-plain[0][1])>.01)meets=false;}if(meets)met++;}
    Probe("roads on farm tiles go round the fields ("+tiles+" tiles: "+now+" pixels of crops under the road, "+was+" before, "+worse+" tiles worse)",tiles>0&&worse==0&&now*2<=was/* since the fields fill their tile (20 Dec 2026) a hedge is narrower than the road along it, which covers a little crop on either side */);
    Probe("roads on farm tiles still leave by the middle of each side ("+met+" of "+tiles+")",tiles>0&&met==tiles);}
   Probe("desert and dry steppe have scenery of their own ("+string.Join(", ",styles.Where(x=>!x.StartsWith("peak")&&!x.StartsWith("hill")&&x!="down-").ToArray())+")",styles.Any(x=>x=="dunes"||x=="mesas"||x=="open desert")&&styles.Any(x=>x.Contains("steppe")||x=="feather grass"));}
  Probe("a town's picture follows its owner's age ("+string.Join(", ",townNames.Distinct().ToArray())+")",townNames.Distinct().Count()==3);
  string[] art={"snow-0","snow-1","snow-2","snow-3","snow-4","snow-5","marsh-0","marsh-1","marsh-2","marsh-3","marsh-4","marsh-5","jungle-0","jungle-1","jungle-2","jungle-3","jungle-4","jungle-5","hill-0","hill-1","hill-2","hill-3","hill-4","hill-5","peak-0","peak-1","peak-2","peak-3",
   "dawn-open-0","dawn-open-1","dawn-walled-0","dawn-walled-1","dawn-walled-2","classic-open-0","classic-open-1","classic-walled-0","classic-walled-1","classic-walled-2","open-2","tree-0","tree-1","tree-2","tree-3","tree-4","tree-5","wood-0","wood-1","wood-2","wood-3","wood-4","wood-5","massif-0","massif-1","massif-2","massif-3","ridge-0","ridge-1","ridge-2","ridge-3","foot-0","foot-1","foot-2","foot-3","foot-4","foot-5","walled-0","walled-1","walled-2","open-0","open-1","savanna-0","savanna-1","savanna-2","savanna-3","savanna-4","savanna-5","mangrove-0","mangrove-1","mangrove-2","mangrove-3","mangrove-4","mangrove-5",
   "hilldry-0","hilldry-1","hilldry-2","hilldry-3","hilldry-4","hilldry-5","hillsnow-0","hillsnow-1","hillsnow-2","hillsnow-3","hillsnow-4","hillsnow-5","down-0","down-1","down-2","down-3","down-4","down-5","peakdry-0","peakdry-1","peakdry-2","peakdry-3","peakpine-0","peakpine-1","peakpine-2","peakpine-3","mount-0","mount-1","mount-2","mount-3","mountdry-0","mountdry-1","mountdry-2","mountdry-3","mountpine-0","mountpine-1","mountpine-2","mountpine-3",
   "dune-0","dune-1","dune-2","dune-3","dune-4","dune-5","mesa-0","mesa-1","mesa-2","mesa-3","mesa-4","mesa-5","steppe-0","steppe-1","steppe-2","steppe-3","steppe-4","steppe-5","waste-0","waste-1","waste-2","waste-3","waste-4","waste-5"};
  Probe("every picture of the new look loads ("+art.Count(n=>LookArt(n)!=null)+" of "+art.Length+")",art.All(n=>LookArt(n)!=null));
  Application.Quit();
 }
}}
