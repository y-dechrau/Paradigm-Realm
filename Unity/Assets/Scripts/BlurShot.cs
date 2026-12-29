using System;
using System.Collections;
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
