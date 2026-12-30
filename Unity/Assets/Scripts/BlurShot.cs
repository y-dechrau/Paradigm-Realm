using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (29 Dec 2026): "-hudShot <folder> -blurOnly -blurSave <save>" photographs, on a copy of a save, the player's own land
// tiles that carry a resource, a farm or a mine, one of each kind of ground.
public partial class RealmGame {
 IEnumerator BlurShots(string folder)
 {
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;var args=Environment.GetCommandLineArgs();int from=Array.IndexOf(args,"-blurSave");if(from<0){Application.Quit();yield break;}
  string copy=Path.Combine(Application.temporaryCachePath,"blur-save-"+System.Diagnostics.Process.GetCurrentProcess().Id+".json");File.Copy(args[from+1],copy,true);LoadFile(copy);File.Delete(copy);activeSavePath=null;mainMenu=false;viewRealm=0;selected=-1;cityId=-1;yield return Frames(20);
  var list=world.tiles.Where(t=>t.realm==0&&t.seen&&!PixelArt.IsWater(t.terrain)&&(t.owner==0||world.cities.Any(c=>c.owner==0&&world.Distance(c.x,c.y,t.x,t.y)<=4))).ToList();
  foreach(var t in list.Where(t=>t.resource>0||t.farm||t.mine))Debug.Log("PROBE tile "+t.x+","+t.y+" "+World.TerrainNames[t.terrain]+" woods "+t.woods+" "+(t.resource>0?World.ResourceNames[t.resource]:"-")+(t.farm?" farm":"")+(t.mine?" mine":"")+(t.road?" road":"")+" owner "+t.owner+(world.units.Any(u=>u.x==t.x&&u.y==t.y)?" unit":"")+(Enumerable.Range(0,6).Select(k=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])).Any(n=>n!=null&&n.terrain==4)?" coast":""));
  // "-blurTrade": the mini-map's trade routes on the save as it is, whole and zoomed in, with the time they take; nothing is changed.
  if(args.Contains("-blurTrade"))
  {
   var home=world.CapitalCity(0);if(home==null){Debug.Log("PROBE FAIL: this save has no capital");Application.Quit();yield break;}FocusTile(home.x,home.y);int keep=MiniLayer;MiniLayer=3;miniBuilt=-99;yield return Frames(30);Quiet();
   world.TraceJoins(s=>Debug.Log("PROBEJOIN "+s));var watch=System.Diagnostics.Stopwatch.StartNew();tradeLines=TradeLinesNow();double found=watch.Elapsed.TotalMilliseconds;var trial=new Color32[miniTexture.width*miniTexture.height];watch.Restart();float bw,bh;MiniBase(out bw,out bh);PaintTradeLines(miniSheet.ground,tradeLines,trial,miniTexture.width,miniTexture.height,miniTexture.width/(float)world.Width,miniTexture.height/(float)ViewRows,0,0,miniTexture.width/bw);
   Debug.Log("PROBEINFO trade lines "+tradeLines.Count(l=>l.joined)+" joined, "+tradeLines.Count(l=>!l.joined)+" other; found in "+found.ToString("0.0")+" ms, painted in "+watch.Elapsed.TotalMilliseconds.ToString("0.0")+" ms on "+miniTexture.width+"x"+miniTexture.height);
   miniKeyAlways=true;yield return Shot(folder,"trade-whole.bmp",10);miniKeyAlways=false;
   foreach(float z in new[]{2.5f,5f,10f}){miniZoom=Mathf.Min(z,MiniZoomMost());var p=MiniPoint(new Rect(0,0,1,1),home.x,home.y);miniU=p.x;miniV=p.y;miniTouched=-9;yield return Frames(120);Quiet();yield return Shot(folder,"trade-zoom-"+z+".bmp",10);}
   if(miniDetail!=null){var big=new Color32[900*600];float sx=miniDetailScale,sy=miniDetailScale*MiniRowShare();watch.Restart();PaintTradeLines(miniSheet.ground,tradeLines,big,900,600,sx,sy,miniDetailAt.x,miniDetailAt.y,1.6f);Debug.Log("PROBEINFO trade lines at the largest close-up painted in "+watch.Elapsed.TotalMilliseconds.ToString("0.0")+" ms");}
   MiniLayer=keep;Application.Quit();yield break;
  }
  // "-blurHighway": highways laid to every joined town of the save, in each age, at three zooms; the order, its questions and the mini-map.
  if(args.Contains("-blurHighway"))
  {
   int laid=world.HighwaysToEveryTown(0);foreach(var t in world.tiles)t.rememberedHighway=world.HighwayHere(t);ClearIso();Debug.Log("PROBEINFO "+laid+" tiles of highway laid");Func<Tile,int> arms=t=>Enumerable.Range(0,6).Count(k=>world.RoadConnects(t,World.HexDi[k],World.HexDj[k])),high=t=>Enumerable.Range(0,6).Count(k=>world.HighwayHere(world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])));
   var way=world.tiles.Where(t=>world.HighwayHere(t)&&!world.cities.Any(c=>c.x==t.x&&c.y==t.y)).ToList();if(way.Count==0){Debug.Log("PROBE FAIL: no highway");Application.Quit();yield break;}
   var mid=way.OrderByDescending(t=>(arms(t)>=3&&high(t)>=2?20:0)-world.cities.Where(c=>c.owner==0).Min(c=>world.Distance(c.x,c.y,t.x,t.y))).First();Quiet();
   foreach(int era in new[]{1,2,3,4,5}){roadEraProbe=era;ClearIso();isoWidth=128;FocusTile(mid.x,mid.y);yield return Frames(era==1?90:40);Quiet();yield return Shot(folder,"way-"+era+".bmp",10);}
   roadEraProbe=-1;ClearIso();foreach(int z in new[]{64,32}){isoWidth=z;FocusTile(mid.x,mid.y);yield return Frames(60);yield return Shot(folder,"far-"+z+".bmp",10);}
   var wet=way.FirstOrDefault(t=>t.terrain==7);if(wet!=null){isoWidth=128;FocusTile(wet.x,wet.y);yield return Frames(60);yield return Shot(folder,"bridge.bmp",10);}
   var hill=way.FirstOrDefault(t=>t.terrain==2);if(hill!=null){isoWidth=128;FocusTile(hill.x,hill.y);yield return Frames(120);yield return Shot(folder,"hill.bmp",10);}
   // One tile of highway alone in a plain road.
   {var had=way.Select(t=>t.highway).ToList();foreach(var t in way)if(t!=mid){t.highway=0;t.rememberedHighway=false;}ClearIso();isoWidth=128;FocusTile(mid.x,mid.y);yield return Frames(60);yield return Shot(folder,"lone.bmp",10);for(int i=0;i<way.Count;i++){way[i].highway=had[i];way[i].rememberedHighway=true;}ClearIso();}
   // The order.
   isoWidth=96;var hand=world.Add(0,1,mid.x,mid.y);hand.moves=4;selected=hand.id;FocusTile(mid.x,mid.y);yield return Frames(30);yield return Shot(folder,"worker.bmp",10);
   moreActions=true;yield return Frames(10);yield return Shot(folder,"more.bmp",10);moreActions=false;highwayAsk=mid.y*world.Width+mid.x;yield return Frames(10);Debug.Log("PROBE "+(PromptOpen()?"pass":"FAIL")+": the question stops the map");yield return Shot(folder,"ask.bmp",10);
   highwayAsk=-1;var stretch=world.HighwayStretch(0,mid);world.GiveUpHighway(0,stretch);HighwayKey(hand);Debug.Log("PROBE "+(roadMode&&roadHigh?"pass":"FAIL")+": H plots a highway");yield return Frames(20);yield return Shot(folder,"plot.bmp",10);HighwayKey(hand);Debug.Log("PROBE "+(roadMode&&!roadHigh?"pass":"FAIL")+": H again changes to a road");yield return Frames(10);yield return Shot(folder,"plot-road.bmp",10);roadMode=false;world.HighwaysToEveryTown(0);foreach(var t in world.tiles)t.rememberedHighway=world.HighwayHere(t);selected=-1;
   int layer=MiniLayer;MiniLayer=3;miniBuilt=-99;miniKeyAlways=true;var home=world.CapitalCity(0);yield return Frames(30);yield return Shot(folder,"mini-whole.bmp",10);miniKeyAlways=false;foreach(float z in new[]{2.5f,5f}){miniZoom=z;var p=MiniPoint(new Rect(0,0,1,1),home.x,home.y);miniU=p.x;miniV=p.y;miniTouched=-9;yield return Frames(120);yield return Shot(folder,"mini-"+z+".bmp",10);}
   MiniLayer=layer;var linked=world.cities.FirstOrDefault(c=>c.owner==0&&world.OnHighway(c));if(linked!=null){try{OpenCity(linked);}catch(ExitGUIException){}yield return Frames(40);yield return Shot(folder,"town.bmp",10);cityScreen=false;}
   Application.Quit();yield break;
  }
  if(args.Contains("-blurLands"))
  {
   // One place of each land that was left on the old soft ground, where it meets the most kinds of other land; and a clump of it.
   if(world.animals!=null)world.animals.Clear();world.units.RemoveAll(u=>u.owner!=0||world.Distance(u.x,u.y,139,99)>6);if(args.Contains("-blurFantasy"))world.fantasyRivals=true;world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;world.Reveal();foreach(var t in world.tiles)if(t.seen)t.rememberedTerrain=t.terrain;ClearIso();
   foreach(int land in new[]{1,2,5,11,13,17,19})
   {
    Func<Tile,int> same=t=>Enumerable.Range(0,6).Select(k=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])).Count(n=>n!=null&&n.terrain==land),dry=t=>Enumerable.Range(0,6).Select(k=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])).Where(n=>n!=null&&!PixelArt.IsWater(n.terrain)&&n.terrain!=land).Select(n=>n.terrain).Distinct().Count();
    var of=world.tiles.Where(t=>t.realm==0&&t.terrain==land&&t.y>8&&t.y<world.Height-8).ToList();Debug.Log("PROBE land "+land+" "+World.TerrainNames[land]+": "+of.Count+" tiles");if(of.Count==0)continue;
    var edge=of.OrderByDescending(dry).ThenBy(t=>t.y*1000+t.x).First();var clump=of.OrderByDescending(same).ThenBy(t=>t.y*1000+t.x).First();int z=0;
    foreach(var t in new[]{edge,clump}){z++;world.Reveal();foreach(var a in world.tiles)if(a.seen){a.rememberedTerrain=a.terrain;}isoWidth=128;FocusTile(t.x,t.y);yield return Frames(70);Quiet();yield return Shot(folder,"land-"+land+(z==1?"-edge":"-clump")+".bmp",10);}
   }
   Application.Quit();yield break;
  }
  // "-blurDesert": farms on the widest desert of the home world, one beside a road, one with a deposit of dates; in the copy only.
  if(args.Contains("-blurDesert"))
  {
   if(world.animals!=null)world.animals.Clear();if(world.raiders!=null)world.raiders.Clear();for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;
   Func<Tile,List<Tile>> round=t=>Enumerable.Range(0,6).Select(k=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])).Where(n=>n!=null).ToList();var sand=world.tiles.Where(t=>t.realm==0&&World.Desert(t)&&t.y>8&&t.y<world.Height-8&&t.oldSite==0).ToList();
   var picks=new[]{sand.Where(t=>LookMood(t,47.1f,13.3f)<.42f).OrderByDescending(t=>round(t).Count(World.Desert)).First(),sand.OrderByDescending(t=>LookMood(t,47.1f,13.3f)).ThenByDescending(t=>round(t).Count(World.Desert)).First(),sand.OrderByDescending(t=>round(t).Count(n=>PixelArt.IsWater(n.terrain))*10+round(t).Count(World.Desert)).First()};int dates=ResourceRegistry.All.ToList().FindIndex(r=>r.name=="Dates")+1;
   foreach(var t in picks){int n=0;foreach(var f in new[]{t}.Concat(round(t).Where(World.Desert).Take(3))){f.farm=f.rememberedFarm=true;f.mine=false;f.resource=n==1?dates:0;if(n==2)f.road=f.rememberedRoad=true;n++;}}world.Reveal();foreach(var a in world.tiles)if(a.seen)a.rememberedTerrain=a.terrain;ClearFields();ClearIso();
   int z=0;foreach(var t in picks){z++;foreach(int w in new[]{128,64}){isoWidth=w;FocusTile(t.x,t.y);yield return Frames(100);Quiet();yield return Shot(folder,"desert-"+z+"-"+w+".bmp",10);}}
   Application.Quit();yield break;
  }
  // "-blurMine": mines on every kind of land that takes one, half of them on a deposit, round the capital and out on the map; in the copy only.
  if(args.Contains("-blurMine"))
  {
   if(world.animals!=null)world.animals.Clear();if(world.raiders!=null)world.raiders.Clear();for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;
   var land=world.tiles.Where(t=>t.realm==0&&t.gateLink==0&&t.oldSite==0&&!t.village&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&!world.cities.Any(c=>c.x==t.x&&c.y==t.y)&&!world.units.Any(u=>u.x==t.x&&u.y==t.y)).ToList();
   int ironKind=ResourceRegistry.All.ToList().FindIndex(r=>r.name=="Iron")+1;var seen=new List<Tile>();var home=world.CapitalCity(0);
   foreach(int kind in new[]{0,2,3,7,8,16,20,10}){var at=land.Where(t=>t.terrain==kind&&t.y>8&&t.y<world.Height-8).OrderBy(t=>world.Distance(t.x,t.y,home.x,home.y)).FirstOrDefault();if(at!=null)seen.Add(at);}
   foreach(var t in land.Where(t=>seen.Any(q=>world.Distance(q.x,q.y,t.x,t.y)<=2)||world.Distance(home.x,home.y,t.x,t.y)<=2))if((LookHash(t.x,t.y,7)&1)==0||seen.Contains(t)){t.mine=t.rememberedMine=true;t.farm=t.rememberedFarm=false;t.woods=0;t.resource=t.rememberedResource=(LookHash(t.x,t.y,9)&1)==0?ironKind:0;}
   world.Reveal();foreach(var a in world.tiles)if(a.seen)a.rememberedTerrain=a.terrain;ClearFields();ClearIso();
   foreach(int w in new[]{128,64}){isoWidth=w;FocusTile(home.x,home.y);yield return Frames(100);Quiet();yield return Shot(folder,"mine-home-"+w+".bmp",10);}
   foreach(var t in seen){isoWidth=128;FocusTile(t.x,t.y);yield return Frames(60);Quiet();yield return Shot(folder,"mine-"+t.terrain+".bmp",10);}
   // The mini-map's ruins and landmarks, with its key and its list.
   miniKeyAlways=true;MiniLayer=PlacesLayer;miniBuilt=-99;yield return Frames(20);Quiet();yield return Shot(folder,"places-key.bmp",10);miniLayerOpen=true;yield return Frames(5);yield return Shot(folder,"places-list.bmp",10);
   Application.Quit();yield break;
  }
  // "-blurWays": roads that run into an ancient highway from its sides and its end, and the question asked before a farm is built on one; in the copy only.
  if(args.Contains("-blurWays"))
  {
   if(world.animals!=null)world.animals.Clear();if(world.raiders!=null)world.raiders.Clear();for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;
   Func<Tile,int,Tile> go=(t,k)=>t==null?null:world.Step(t.x,t.y,World.HexDi[k%6],World.HexDj[k%6]);Func<Tile,bool> dry=t=>t!=null&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&t.oldSite==0&&t.gateLink==0&&!world.OldRoadHere(t);
   Func<Tile,int> axisOf=t=>(t.oldWay&1)!=0?0:(t.oldWay&2)!=0?1:2;var way=world.tiles.Where(t=>world.OldRoadHere(t)&&t.y>10&&t.y<world.Height-10).ToList();var picks=new List<Tile>();
   for(int ax=0;ax<3;ax++){var pick=way.Where(t=>axisOf(t)==ax&&world.OldRoadHere(go(t,ax))&&world.OldRoadHere(go(t,ax+3))).OrderByDescending(t=>new[]{1,2,4,5}.Count(k=>dry(go(t,ax+k))&&dry(go(go(t,ax+k),ax+k)))).FirstOrDefault();if(pick!=null)picks.Add(pick);}
   foreach(var t in picks){int ax=axisOf(t);foreach(int k in new[]{1,4}){var r=t;for(int n=0;n<3;n++){r=go(r,ax+k);if(!dry(r))break;r.road=r.rememberedRoad=true;}}var end=t;for(int n=0;n<20&&world.OldRoadHere(go(end,ax));n++)end=go(end,ax);var e2=end;for(int n=0;n<2;n++){e2=go(e2,ax);if(!dry(e2))break;e2.road=e2.rememberedRoad=true;}}
   world.Reveal();foreach(var a in world.tiles)if(a.seen)a.rememberedTerrain=a.terrain;ClearFields();ClearIso();int z=0;foreach(var land in new[]{3,0,8,10,16,20}){var t=way.Where(q=>q.terrain==land&&!picks.Contains(q)).OrderByDescending(q=>Enumerable.Range(0,6).Count(k=>world.OldRoadHere(go(q,k)))*10+Enumerable.Range(0,6).Count(k=>go(q,k)!=null&&go(q,k).terrain==land)).FirstOrDefault();if(t!=null)picks.Add(t);}FocusTile(picks[0].x,picks[0].y);yield return Frames(60);foreach(var t in picks){isoWidth=128;FocusTile(t.x,t.y);yield return Frames(90);Debug.Log("PROBEINFO highway picture "+z+" terrain "+t.terrain+" axis "+axisOf(t));Quiet();yield return Shot(folder,"way-"+(z++)+".bmp",10);}
   var at=picks[0];at.owner=0;var hand=world.Add(0,1,at.x,at.y);hand.moves=4;Quiet();selected=hand.id;Debug.Log("PROBE "+(OldRoadAsks(hand,2)?"pass":"FAIL")+": a farm on a highway is asked about first");yield return Frames(6);yield return Shot(folder,"way-ask.bmp",10);oldRoadUnit=-1;
   Application.Quit();yield break;
  }
  // "-blurBridge": highways that end at the water, and what is left of their bridges, each way round; first how many a new world has.
  if(args.Contains("-blurBridge"))
  {
   for(int n=0;n<6;n++){var w=World.New(900+n*37,"Verdant Union",0,1,2,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay);foreach(var t in w.tiles)t.seen=t.realm==0;foreach(var t in w.tiles)t.rememberedTerrain=t.terrain;int one=0,two=0,ways2=w.tiles.Count(t=>t.oldWay!=0);foreach(var t in w.tiles){int b=w.OldBridgeWays(t,t);if(b==0)continue;if((b&(b-1))!=0)two++;else one++;}Debug.Log("PROBEINFO world "+n+": "+ways2+" tiles of highway, "+one+" broken bridges, "+two+" across");}
   if(world.animals!=null)world.animals.Clear();world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;var picks=new List<Tile>();
   foreach(var t in world.tiles.Where(t=>t.realm==0&&world.OldBridgeWays(t,t)!=0).Take(3))picks.Add(t);int own=picks.Count;
   Func<Tile,int,Tile> go=(t,k)=>t==null?null:world.Step(t.x,t.y,World.HexDi[k%6],World.HexDj[k%6]);Func<Tile,bool> bed=t=>t!=null&&t.realm==0&&OldRoads.Ground(t.terrain)&&t.oldSite==0&&t.gateLink==0&&!t.farm&&t.owner<0;
   for(int k=0;k<6;k++){var w=world.tiles.Where(t=>t.realm==0&&t.y>12&&t.y<world.Height-12&&(PixelArt.IsWater(t.terrain)||t.terrain==7&&k<3)&&!t.road&&t.gateLink==0&&world.OldBridgeWays(t,t)==0&&bed(go(t,k+3))&&bed(go(go(t,k+3),k+3))&&(k>=3?PixelArt.IsWater(go(t,k)==null?0:go(t,k).terrain):bed(go(t,k))&&bed(go(go(t,k),k)))&&!picks.Any(p=>world.Distance(p.x,p.y,t.x,t.y)<5)).OrderBy(t=>(t.x*31+t.y*17)%97).FirstOrDefault();if(w==null)continue;
    foreach(int e in k<3?new[]{k,k+3}:new[]{k+3}){var a=w;for(int n=0;n<4;n++){a=go(a,e);if(!bed(a))break;a.oldWay=1<<(k%3);a.woods=0;}}picks.Add(w);}
   world.Reveal();foreach(var a in world.tiles)if(a.seen)a.rememberedTerrain=a.terrain;ClearFields();ClearIso();ClearOldRoads();int z=0;FocusTile(picks[0].x,picks[0].y);yield return Frames(60);
   foreach(var t in picks){isoWidth=128;FocusTile(t.x,t.y);yield return Frames(80);Quiet();Debug.Log("PROBEINFO bridge picture "+z+" ways "+world.OldBridgeWays(t,t)+" terrain "+t.terrain+(z<own?" of the save itself":""));yield return Shot(folder,"bridge-"+(z++)+".bmp",10);}
   Application.Quit();yield break;
  }
  // "-blurRoads": a net of roads round one place on every kind of ground, over a river and up a hill, in every age, at the zooms the map is played at; in the copy only.
  if(args.Contains("-blurRoads"))
  {
   if(world.animals!=null)world.animals.Clear();if(world.raiders!=null)world.raiders.Clear();world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;var picks=new List<Tile>();
   Func<Tile,IEnumerable<Tile>> ring=t=>Enumerable.Range(0,6).Select(k=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])).Where(n=>n!=null);
   foreach(int land in new[]{0,3,20,16,8,2,7}){var spot=world.tiles.Where(t=>t.realm==0&&t.terrain==land&&t.oldSite==0&&t.oldWay==0&&t.gateLink==0&&t.y>12&&t.y<world.Height-12&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<3)&&!picks.Any(p=>world.Distance(p.x,p.y,t.x,t.y)<7)).OrderByDescending(t=>ring(t).Count(n=>n.terrain==land||land==7&&n.terrain==0||land==2&&n.terrain==0)*2+(t.y>=40?1:0)).FirstOrDefault();if(spot==null)continue;picks.Add(spot);
    foreach(var f in new[]{spot}.Concat(ring(spot)))foreach(var g in new[]{f}.Concat(f==spot?new Tile[0]:new[]{world.Step(f.x,f.y,World.HexDi[(f.x+f.y)%6],World.HexDj[(f.x+f.y)%6])})){if(g==null||PixelArt.IsWater(g.terrain)||World.IsImpassable(g.terrain)||g.oldSite!=0||g.oldWay!=0||g.gateLink!=0)continue;if((LookHash(g.x,g.y,5)&3)==0&&g!=spot)continue;g.road=g.rememberedRoad=true;g.woods=0;g.resource=0;g.farm=g.rememberedFarm=land==0&&g==ring(spot).First();}}
   world.Reveal();foreach(var a in world.tiles)if(a.seen)a.rememberedTerrain=a.terrain;ClearFields();ClearIso();FocusTile(picks[0].x,picks[0].y);yield return Frames(60);
   for(int n=0;n<picks.Count;n++)foreach(int zoom in n==0?new[]{48,64,90,128,200}:new[]{90,128}){roadEraProbe=n==5?2:n%6;ClearIso();isoWidth=zoom;FocusTile(picks[n].x,picks[n].y);yield return Frames(60);Quiet();yield return Shot(folder,"road-"+n+"-"+zoom+".bmp",10);}
   isoWidth=128;FocusTile(picks[0].x,picks[0].y);for(int age=1;age<6;age++){roadEraProbe=age;yield return Frames(40);Quiet();yield return Shot(folder,"age-"+age+".bmp",10);}
   // Finished bridges once Bridge Building is known, and the roads about the capital, on the map and in the city's own screen.
   for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;var home=world.cities.First(c=>c.owner==0);foreach(var f in ring(world.At(home.x,home.y)).Concat(ring(world.At(home.x,home.y)).SelectMany(ring)))if(f.terrain!=1&&!PixelArt.IsWater(f.terrain)&&!World.IsImpassable(f.terrain)&&f.oldSite==0){f.road=f.rememberedRoad=true;f.oldWay=0;}ClearIso();ClearFields();
   var over=picks.FirstOrDefault(p=>p.terrain==7);if(over!=null)foreach(int age in new[]{0,1,4,5}){roadEraProbe=age;FocusTile(over.x,over.y);yield return Frames(60);Quiet();yield return Shot(folder,"bridge-"+age+".bmp",10);}
   roadEraProbe=1;FocusTile(home.x,home.y);yield return Frames(60);Quiet();yield return Shot(folder,"home.bmp",10);try{OpenCity(home);}catch(ExitGUIException){}yield return Frames(80);yield return Shot(folder,"city.bmp",10);cityScreen=false;roadEraProbe=-1;
   Debug.Log("PROBEINFO roads "+string.Join(" ",picks.Select(p=>World.TerrainNames[p.terrain]).ToArray()));Application.Quit();yield break;
  }
  // "-blurFarm": farmland of seven tiles on every kind of ground, one with a road through it, at the zooms the map is played at; in the copy only.
  if(args.Contains("-blurFarm"))
  {
   if(world.animals!=null)world.animals.Clear();if(world.raiders!=null)world.raiders.Clear();world.seeAll=true;foreach(var t in world.tiles)if(t.realm==0)t.seen=true;var picks=new List<Tile>();
   Func<Tile,IEnumerable<Tile>> ring=t=>Enumerable.Range(0,6).Select(k=>world.Step(t.x,t.y,World.HexDi[k],World.HexDj[k])).Where(n=>n!=null);
   foreach(int land in new[]{0,3,20,16,8,2,7}){var spot=world.tiles.Where(t=>t.realm==0&&t.terrain==land&&t.oldSite==0&&t.gateLink==0&&t.y>12&&t.y<world.Height-12&&!world.cities.Any(c=>world.Distance(c.x,c.y,t.x,t.y)<3)&&!picks.Any(p=>world.Distance(p.x,p.y,t.x,t.y)<7)).OrderByDescending(t=>ring(t).Count(n=>n.terrain==land||land==7&&n.terrain==0||land==2&&n.terrain==0)*2+(t.y>=40?1:0)).FirstOrDefault();if(spot==null)continue;picks.Add(spot);
    int q=0;foreach(var f in new[]{spot}.Concat(ring(spot))){if(PixelArt.IsWater(f.terrain)||World.IsImpassable(f.terrain)||f.terrain==1||f.oldSite!=0||f.gateLink!=0)continue;f.farm=f.rememberedFarm=true;f.mine=false;f.resource=0;f.woods=0;f.oldWay=0;f.road=f.rememberedRoad=land==0&&(q==0||q==1||q==4);q++;}}
   world.Reveal();foreach(var a in world.tiles)if(a.seen)a.rememberedTerrain=a.terrain;ClearFields();ClearIso();FocusTile(picks[0].x,picks[0].y);yield return Frames(60);
   for(int n=0;n<picks.Count;n++)foreach(int zoom in n==0?new[]{48,64,90,128,200}:new[]{90,128}){isoWidth=zoom;FocusTile(picks[n].x,picks[n].y);yield return Frames(70);Quiet();yield return Shot(folder,"farm-"+n+"-"+zoom+".bmp",10);}
   Debug.Log("PROBEINFO farms "+string.Join(" ",picks.Select(p=>World.TerrainNames[p.terrain]).ToArray()));Application.Quit();yield break;
  }
  // "-blurOre": two river tiles and the two tallest hills of the player's land are given a farm and a deposit, in the copy only.
  if(args.Contains("-blurOre"))
  {
   var clock=System.Diagnostics.Stopwatch.StartNew();for(int k=0;k<50;k++)OrePatch(null,k%6,1,k,Vector2.zero);Debug.Log("PROBEINFO an ore patch takes "+(clock.Elapsed.TotalMilliseconds/50).ToString("0.00")+" ms");
   var land=world.tiles.Where(t=>t.realm==0&&t.seen&&t.owner==0&&!world.cities.Any(c=>c.x==t.x&&c.y==t.y)).ToList();
   var picks=world.tiles.Where(t=>t.realm==0&&t.seen&&t.terrain==7&&t.gateLink==0&&world.Visible(t.x,t.y)).Take(3).Concat(land.Where(t=>t.terrain==2).OrderByDescending(t=>ReliefStand(t,t)).Take(3)).ToList();int clay=ResourceRegistry.All.ToList().FindIndex(r=>r.name=="Clay")+1,copper=ResourceRegistry.All.ToList().FindIndex(r=>r.name=="Copper")+1;
   for(int k=0;k<world.nations[0].tech.Length;k++)world.nations[0].tech[k]=true;foreach(var t in picks){t.resource=t.terrain==7?clay:copper;t.farm=true;t.rememberedFarm=true;t.road=false;}ClearFields();ClearIso();
   foreach(var t in picks){Debug.Log("PROBEINFO ore at "+t.x+","+t.y+" terrain "+t.terrain+" stands "+ReliefStand(t,t)+" seen "+world.ResourceSeen(0,t.resource));isoWidth=128;FocusTile(t.x,t.y);yield return Frames(120);Quiet();yield return Shot(folder,"ore-"+t.terrain+"-"+t.x+"-"+t.y+".bmp",20);}
   Application.Quit();yield break;
  }
  int only=Array.IndexOf(args,"-blurAt");if(only>0){foreach(var p in args[only+1].Split(';')){var q=p.Split(',').Select(int.Parse).ToArray();foreach(int z in args.Contains("-blurZooms")?new[]{128,96,64,48,32}:new[]{128}){isoWidth=z;FocusTile(q[0],q[1]);yield return Frames(70);Quiet();yield return Shot(folder,"at-"+q[0]+"-"+q[1]+(z==128?"":"-"+z)+".bmp",20);}}Application.Quit();yield break;}
  foreach(var g in list.Where(t=>t.resource>0||t.farm||t.mine).GroupBy(t=>t.terrain+"-"+(t.farm?1:0)+(t.mine?1:0)).Take(14)){var t=g.First();isoWidth=128;FocusTile(t.x,t.y);yield return Frames(60);Quiet();yield return Shot(folder,"kind-"+g.Key+".bmp",20);}
  Application.Quit();
 }
}
}
