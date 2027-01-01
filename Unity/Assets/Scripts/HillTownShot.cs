using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // Development aid (owner's orders, 14 Dec 2026): "-hudShot <folder> -hillOnly" photographs towns built on hills in the three
 // ages (hill-64-dawn, hill-64-classic, hill-64, hill-128, hill-32, hill-64-mist), wooded hills beside them (forest, jungle and,
 // on a patch of tundra, snow), and the smaller, fainter tile yields (yields-64, yields-128). Six towns of the player's stand on
 // hills (open and walled, of 3, 6 and 10 people) and one on level grass beside them for comparison. "-lookSeed N" for another world.
 IEnumerator HillTownShots(string folder){
  Directory.CreateDirectory(folder);var args=System.Environment.GetCommandLineArgs();int seedAt=System.Array.IndexOf(args,"-lookSeed");
  setupSize=LookSampleSize;mainMenu=false;nameSetup=false;
  seedText=seedAt>=0&&seedAt+1<args.Length?args[seedAt+1]:LookSampleSeed;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(10);
  selected=-1;for(int k=0;k<world.met.Length;k++)world.met[k]=true;
  yield return HillRangeShots(folder);
  int bestScore;Tile focus=LookBestSpot(out bestScore);if(focus==null){var home=world.units.First(u=>u.owner==0);focus=world.At(home.x,home.y);}
  int W=world.Width;System.Func<Tile,int> east=n=>{int d=n.x-focus.x;if(world.Sphere){d=((d%W)+W)%W;if(d>W/2)d-=W;}return d;};
  System.Func<Tile,bool> open=n=>n.realm==0&&n.gateLink==0&&!n.village&&!PixelArt.IsWater(n.terrain)&&n.terrain!=5&&n.terrain!=17&&n.terrain!=7;
  // Seven towns round the centre of the view: the first six on hills, the seventh on grass.
  var made=new List<City>();int[] pops={10,6,3,10,6,3,6};bool[] walled={true,false,false,false,true,true,false};
  foreach(var spot in world.tiles.Where(n=>open(n)&&n.owner<0&&world.Distance(n.x,n.y,focus.x,focus.y)<=9&&Mathf.Abs(n.y-focus.y)<=5&&!world.units.Any(u=>u.x==n.x&&u.y==n.y)).OrderBy(n=>world.Distance(n.x,n.y,focus.x,focus.y)).ToList()){
   if(made.Count>=7)break;if(made.Any(c=>world.Distance(c.x,c.y,spot.x,spot.y)<4))continue;
   int was=spot.terrain;spot.terrain=made.Count<6?2:0;spot.woods=0;spot.resource=0;
   var settler=world.Add(0,0,spot.x,spot.y);var city=world.Found(settler);if(city==null){Debug.Log("PROBE info: no town at "+spot.x+","+spot.y+": "+world.FoundReason(settler));world.units.Remove(settler);spot.terrain=was;continue;}
   city.pop=pops[made.Count];city.walls=walled[made.Count];made.Add(city);}
  // Hills round the towns, most of them wooded: forest to the west of the view, jungle to the east, and a cold patch to the north.
  foreach(var n in world.tiles){if(!open(n)||world.cities.Any(c=>c.x==n.x&&c.y==n.y))continue;int far=world.Distance(n.x,n.y,focus.x,focus.y);if(far>11)continue;int dx=east(n),dy=n.y-focus.y;
   n.farm=false;n.mine=false;n.cleared=false;n.resource=0;
   if(dy<=-5){n.terrain=(n.x+n.y*2)%3==0?2:(n.x*3+n.y)%4==0?13:8;n.woods=n.terrain==2?1:0;}
   else if((n.x*5+n.y*3)%3==0&&!world.cities.Any(c=>world.Distance(c.x,c.y,n.x,n.y)<1)){n.terrain=2;n.woods=(n.x+n.y)%5==0?0:dx>2?2:1;}
   else n.terrain=dx>2?((n.x+n.y)%2==0?11:0):((n.x*7+n.y)%4==0?1:0);}
  world.RebuildTerritory();
  int sat=TechnologyCatalog.Index("satellites");bool hadSat=sat>=0&&world.nations[0].tech[sat];if(sat>=0)world.nations[0].tech[sat]=true;
  if(world.gatesFound==null)world.gatesFound=new List<int>();
  foreach(var n in world.tiles)if(n.gateLink>0&&!world.gatesFound.Contains(n.y*world.Width+n.x))world.gatesFound.Add(n.y*world.Width+n.x);
  world.Reveal();
  foreach(var n in world.tiles)if(n.realm==0){n.seen=world.Distance(n.x,n.y,focus.x,focus.y)<=30;if(n.seen){n.rememberedTerrain=n.terrain;n.rememberedResource=n.resource;n.rememberedOwner=n.owner;n.rememberedRoad=n.road;n.rememberedFarm=n.farm;n.rememberedMine=n.mine;n.rememberedFort=n.fort;}}
  gateScene=null;miniBuilt=-99;cityId=-1;selected=-1;cityScreen=false;ClearIso();lookStyleLog=new HashSet<string>();
  Debug.Log("PROBE info: hill towns, seed "+seedText+", view centred on "+focus.x+","+focus.y+", "+made.Count+" towns, "+made.Count(c=>world.At(c.x,c.y).terrain==2)+" on hills");
  var names=new List<string>();
  // The families' own painted houses on hills: desert, north, felt and reed, east (1 Jan 2027).
  {int was=world.nations[0].civ;LookSampleAge(2);foreach(int civ in new[]{13,7,11,10}){world.nations[0].civ=civ;lookAgeTest=civ==11?"industrial-":"";ClearIso();isoWidth=128;FocusTile(focus.x,focus.y);yield return Frames(70);yield return Shot(folder,"hill-family-"+civ+".bmp",15);Probe("hill towns: people "+civ+" builds its own houses there ("+BuildHead(0)+", "+reliefHouses.Count+" in the last)",BuildHead(0).StartsWith(TownDress.Heads[TownForm(0)]+"build-")&&reliefHouses.Count>0);}world.nations[0].civ=was;lookAgeTest=null;}
  foreach(int pass in new[]{1064,2064,3064,4064,3128,4128,64,128,32}){
   int age=pass>=4000?4:pass>=3000?3:pass>=2000?1:pass>=1000?0:2,wide=pass%1000;string name="hill-"+wide+(age==0?"-dawn":age==1?"-classic":age==3?"-industrial":age==4?"-modern":"");lookLateTest=age==3?1:age==4?2:0;
   LookSampleAge(Mathf.Min(age,2));foreach(var c in made){if(LookHillTown(c))names.Add(LookHillTownName(c));else names.Add(LookTownName(c));}ClearIso();
   isoWidth=wide;FocusTile(focus.x,focus.y);float until=Time.realtimeSinceStartup+5;while(Time.realtimeSinceStartup<until){gateScene=null;cityId=-1;cityScreen=false;selected=-1;yield return null;}
   isoWidth=wide;FocusTile(focus.x,focus.y);yield return Frames(90);yield return Shot(folder,name+".bmp",20);}
  lookLateTest=-1;Probe("towns from the Industrial and Modern Ages have pictures of their own, on hills and on level ground ("+names.Count(x=>x.Contains("industrial-"))+" industrial, "+names.Count(x=>x.Contains("modern-"))+" modern)",names.Any(x=>x.StartsWith("hilltown-industrial-"))&&names.Any(x=>x.StartsWith("hilltown-modern-"))&&names.Any(x=>x.StartsWith("industrial-"))&&names.Any(x=>x.StartsWith("modern-")));Probe("towns on hills are drawn as hill towns ("+made.Count(c=>LookHillTown(c))+" of "+made.Count(c=>world.At(c.x,c.y).terrain==2)+")",made.Count>0&&made.Where(c=>world.At(c.x,c.y).terrain==2).All(c=>LookHillTown(c))&&made.Any(c=>LookHillTown(c)));
  Probe("a town on level ground keeps its own picture",made.Where(c=>world.At(c.x,c.y).terrain!=2).All(c=>!LookHillTown(c)));
  Probe("hill towns follow the owner's age and the town's size and walls ("+names.Distinct().Count()+" pictures used)",names.Distinct().Count()>=9);
  var styles=lookStyleLog.OrderBy(x=>x).ToArray();lookStyleLog=null;
  Probe("wooded hills are drawn with their trees on them ("+string.Join(", ",styles.Where(x=>x.Contains("wood")||x.Contains("jungle")).ToArray())+")",styles.Any(x=>x=="hillwood-"||x=="downwood-")&&styles.Contains("hilljungle-"));
  // The yields, smaller and fainter.
  TileYieldsForShots(true);isoWidth=64;FocusTile(focus.x,focus.y);yield return Frames(40);Probe("tile yields are drawn ("+tileYieldsDrawn+" tiles)",tileYieldsDrawn>20);yield return Shot(folder,"yields-64.bmp",10);
  isoWidth=128;FocusTile(focus.x,focus.y);yield return Frames(40);yield return Shot(folder,"yields-128.bmp",10);
  isoWidth=48;FocusTile(focus.x,focus.y);yield return Frames(40);yield return Shot(folder,"yields-48.bmp",10);TileYieldsForShots(false);
  // Out of sight: the towns are remembered under the mist and their hills still stand.
  if(sat>=0)world.nations[0].tech[sat]=hadSat;foreach(var u in world.units.Where(u=>u.owner==0).ToList())world.units.Remove(u);world.Reveal();
  isoWidth=64;FocusTile(focus.x,focus.y);yield return Frames(90);yield return Shot(folder,"hill-64-mist.bmp",20);
  var all=new List<string>();foreach(string age in new[]{"dawn","classic","medieval","industrial","modern"})for(int k=0;k<8;k++)all.Add("build-"+age+"-"+k);
  Probe("every building for a town on a hill loads ("+all.Count(n=>LookArt(n)!=null)+" of "+all.Count+")",all.All(n=>LookArt(n)!=null));
  Probe("towns are drawn pixel for pixel ("+sharpDrawn+" drawn sharp, "+sharpSoft+" while a copy was being made, "+sharpArt.Count+" copies)",sharpDrawn>1000&&sharpSoft*50<sharpDrawn);
  Probe("hills are painted as land ("+reliefPainted+" pictures) and towns on them as buildings ("+reliefTownDrawn+" drawn)",reliefPainted>50&&reliefTownDrawn>100);
  Application.Quit();
 }
 // Ranges as the world made them, untouched (range-dry, range-green, range-cold at two zooms), and one hill photographed before a
 // town is founded on it, just after, and grown large with a wall: the hill must be the same hill in all three (owner, 17 Dec 2026).
 IEnumerator HillRangeShots(string folder){
  int sat=TechnologyCatalog.Index("satellites");bool had=sat>=0&&world.nations[0].tech[sat];if(sat>=0)world.nations[0].tech[sat]=true;
  foreach(var n in world.tiles)if(n.realm==0){n.seen=true;n.rememberedTerrain=n.terrain;}world.Reveal();foreach(var n in world.tiles)if(n.realm==0)n.seen=true;miniBuilt=-99;ClearIso();
  System.Func<Tile,int> hills=n=>{int sum=0;for(int a=0;a<6;a++){var m=world.Step(n.x,n.y,World.HexDi[a],World.HexDj[a]);if(m==null)continue;if(m.terrain==2)sum+=2;for(int b=0;b<6;b++){var q=world.Step(m.x,m.y,World.HexDi[b],World.HexDj[b]);if(q!=null&&q.terrain==2)sum++;}}return sum;};
  string[] kinds={"hilldry-","hill-","down-","hillsnow-"},names={"dry","green","downs","cold"};Tile green=null;
  yield return HillHold(9);// the opening fade
  for(int k=0;k<4;k++){
   var spot=world.tiles.Where(n=>n.realm==0&&n.terrain==2&&n.y>6&&n.y<world.MainHeight-7&&LookHillKind(n)==kinds[k]).OrderByDescending(n=>hills(n)).FirstOrDefault();if(spot==null){Debug.Log("PROBE info: no "+names[k]+" range in this world");continue;}if(k==1)green=spot;
   foreach(int wide in new[]{64,128}){isoWidth=wide;FocusTile(spot.x,spot.y);yield return HillHold(3);isoWidth=wide;FocusTile(spot.x,spot.y);yield return Frames(20);yield return Shot(folder,"range-"+wide+"-"+names[k]+".bmp",10);}}
  if(green!=null){
   isoWidth=128;FocusTile(green.x,green.y);yield return HillHold(2);yield return Shot(folder,"found-1-before.bmp",10);var was=ReliefOf(green,green);long land=was.land;float stand=was.stand;
   var settler=world.Add(0,0,green.x,green.y);foreach(var u in world.units.Where(u=>u!=settler&&u.x==green.x&&u.y==green.y).ToList())world.units.Remove(u);var city=world.Found(settler);
   if(city!=null){LookSampleAge(2);miniBuilt=-99;world.Reveal();isoWidth=128;FocusTile(green.x,green.y);yield return HillHold(3);FocusTile(green.x,green.y);isoWidth=128;yield return Frames(20);yield return Shot(folder,"found-2-after.bmp",10);
    city.pop=11;city.walls=true;yield return HillHold(3);FocusTile(green.x,green.y);isoWidth=128;yield return Frames(20);yield return Shot(folder,"found-3-grown.bmp",10);
    var now=ReliefOf(green,green);Probe("the hill is the same land before a town, after it and when it has grown",now.land==land&&Mathf.Approximately(now.stand,stand));world.cities.Remove(city);world.RebuildTerritory();}
   else Debug.Log("PROBE info: no town could be founded on the range: "+world.FoundReason(settler));}
  if(sat>=0)world.nations[0].tech[sat]=had;
 }
 IEnumerator HillHold(float seconds){float until=Time.realtimeSinceStartup+seconds;while(Time.realtimeSinceStartup<until){gateScene=null;cityId=-1;cityScreen=false;selected=-1;yield return null;}}
}}