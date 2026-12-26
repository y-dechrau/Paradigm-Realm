using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (22 Dec 2026): "-hudShot <folder> -peakOnly" lays a small range in green country with one desert tile beside
// it, then turns the country round it to desert, and checks and photographs that the whole range has one rock each time.
public partial class RealmGame {
 IEnumerator PeakShots(string folder){
  System.IO.Directory.CreateDirectory(folder);
  seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;yield return Frames(20);
  world.Found(world.units.First(u=>u.owner==0&&u.type==0));world.RebuildTerritory();world.Reveal();
  while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();cityScreen=false;detailsScreen="";selected=-1;
  var town=world.cities.First(c=>c.owner==0);var area=new List<Tile>();for(int dy=-5;dy<=5;dy++)for(int dx=-5;dx<=5;dx++){var a=world.StepIn(town.x+8,town.y,dx,dy,5);if(a!=null&&a.realm==0&&!area.Contains(a))area.Add(a);}
  foreach(var a in area){a.terrain=0;a.woods=0;a.resource=0;a.seen=true;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;}
  var mid=world.At(town.x+8,town.y);var range=new List<Tile>{mid};foreach(int k in new[]{0,3,1}){var a=world.Step(mid.x,mid.y,World.HexDi[k],World.HexDj[k]);if(a!=null)range.Add(a);}foreach(var m in range)m.terrain=5;
  var ring=new List<Tile>();foreach(var m in range)for(int k=0;k<6;k++){var a=world.Step(m.x,m.y,World.HexDi[k],World.HexDj[k]);if(a!=null&&!range.Contains(a)&&!ring.Contains(a))ring.Add(a);}
  ring[0].terrain=3;world.Reveal();foreach(var a in area)a.seen=true;foreach(var a in area)a.rememberedTerrain=a.terrain;LookRangesForget();ClearIso();
  var styles=range.Select(m=>LookPeakStyle(m)).ToList();
  Probe("mountains: one desert tile beside a range in green country does not turn any peak red ("+string.Join(",",styles.Select(x=>""+x).ToArray())+")",styles.All(x=>x!=1));
  isoWidth=128;FocusTile(mid.x,mid.y);yield return Frames(30);yield return Shot(folder,"peaks-green.bmp",20);
  foreach(var a in ring)a.terrain=3;ring[1].terrain=0;foreach(var a in area)if(!range.Contains(a)&&!ring.Contains(a))a.terrain=3;foreach(var a in area)a.rememberedTerrain=a.terrain;LookRangesForget();ClearIso();
  styles=range.Select(m=>LookPeakStyle(m)).ToList();
  Probe("mountains: in desert country the whole range is red rock, one grass tile beside it or not ("+string.Join(",",styles.Select(x=>""+x).ToArray())+")",styles.All(x=>x==1));
  yield return Frames(30);yield return Shot(folder,"peaks-desert.bmp",20);
  // Half and half: still one rock for the range.
  for(int n=0;n<ring.Count;n++)ring[n].terrain=n%2==0?3:0;foreach(var a in area)a.rememberedTerrain=a.terrain;LookRangesForget();ClearIso();styles=range.Select(m=>LookPeakStyle(m)).ToList();
  Probe("mountains: with the land half dry and half green the range still has one rock ("+string.Join(",",styles.Select(x=>""+x).ToArray())+")",styles.Select(x=>x==1).Distinct().Count()==1);
  foreach(var a in ring)a.terrain=8;foreach(var a in area)a.rememberedTerrain=a.terrain;LookRangesForget();ClearIso();Probe("mountains: in cold country the range is snow-grey",range.All(m=>LookPeakStyle(m)==0));
  // A hill beside one desert tile stays a green hill.
  var hill=ring[2];foreach(var a in area)if(!range.Contains(a))a.terrain=0;hill.terrain=2;var beside=world.Step(hill.x,hill.y,World.HexDi[0],World.HexDj[0]);if(beside!=null&&!range.Contains(beside))beside.terrain=3;foreach(var a in area)a.rememberedTerrain=a.terrain;ClearIso();
  Probe("hills: one desert tile beside a hill in green country does not make it sandstone ("+LookHillKind(hill)+")",LookHillKind(hill)!="hilldry-");
  // A mountain standing alone among green hills, in sight of the town (owner, 23 Dec 2026): no snow, and no cut face round it.
  foreach(var a in area)a.terrain=0;var lone=world.At(town.x+2,town.y);var about=new List<Tile>();for(int k=0;k<6;k++){var a=world.Step(lone.x,lone.y,World.HexDi[k],World.HexDj[k]);if(a!=null&&!world.cities.Any(c=>c.x==a.x&&c.y==a.y)){a.terrain=k==4?0:2;a.woods=0;a.resource=0;a.farm=k==1||k==2;about.Add(a);}}
  lone.terrain=5;lone.resource=0;world.Reveal();foreach(var a in about)a.rememberedTerrain=a.terrain;lone.rememberedTerrain=5;LookRangesForget();ClearIso();ClearReliefs();
  string loneName;float lw,ldx,ldy;LookPeakPlan(lone,1,out loneName,out lw,out ldx,out ldy);
  Probe("mountains: a mountain alone in green country has no snow ("+loneName+")",loneName.StartsWith("mountpine-"));
  isoWidth=128;FocusTile(lone.x,lone.y);yield return Frames(60);yield return Shot(folder,"lone-green.bmp",20);
  // Towns on a river, small and large, follow its banks (prototype, 23 Dec 2026).
  {var rivers=world.tiles.Where(a=>a.realm==0&&a.terrain==7&&a.gateLink==0&&!world.cities.Any(c=>Mathf.Abs(c.x-a.x)<4&&Mathf.Abs(c.y-a.y)<4)).OrderBy(a=>Mathf.Abs(a.x-town.x)+Mathf.Abs(a.y-town.y)).ToList();int built=0;
   foreach(var spot in rivers){if(built>=2)break;if(world.cities.Any(c=>Mathf.Abs(c.x-spot.x)<5&&Mathf.Abs(c.y-spot.y)<5))continue;var settler=world.Add(0,0,spot.x,spot.y);var city=world.Found(settler);if(city==null){world.units.Remove(settler);continue;}
    city.pop=built==0?4:12;city.walls=built==1;world.RebuildTerritory();world.Reveal();cityScreen=false;var sites=RiverTownSites(spot);int w2,h2;var bank=PixelArt.RiverBanks(true,RiverMaskOf(spot),(spot.x*7+spot.y*3)%3,out w2,out h2);
    Probe("river town: every building stands on dry ground of its tile ("+sites.Count+" places)",sites.Count>=3&&sites.Skip(1).All(p=>bank[(int)(p.y*h2)*w2+(int)(p.x*w2)]>=3.4));
    foreach(int zoom in new[]{256,128}){isoWidth=zoom;FocusTile(spot.x,spot.y);yield return Frames(60);yield return Shot(folder,"river-town-"+built+"-"+zoom+".bmp",20);}built++;}}
  // Towns beside the sea have a pier at the real waterline (23 Dec 2026).
  {var shore=world.tiles.Where(a=>a.realm==0&&(a.terrain==0||a.terrain==3||a.terrain==16)&&a.gateLink==0&&Enumerable.Range(0,6).Any(k=>{var n=world.Step(a.x,a.y,World.HexDi[k],World.HexDj[k]);return n!=null&&n.terrain==4;})).OrderBy(a=>Mathf.Abs(a.x-town.x)+Mathf.Abs(a.y-town.y)).ToList();int made=0;
   foreach(var spot in shore){if(made>=3)break;if(world.cities.Any(c=>Mathf.Abs(c.x-spot.x)<4&&Mathf.Abs(c.y-spot.y)<4))continue;var settler=world.Add(0,0,spot.x,spot.y);var city=world.Found(settler);if(city==null){world.units.Remove(settler);continue;}city.pop=made==0?3:8;world.RebuildTerritory();world.Reveal();cityScreen=false;isoWidth=256;FocusTile(spot.x,spot.y);yield return Frames(90);
    Vector2 pa,ps;float pr;bool got=ShoreNear(world.At(spot.x,spot.y),out pa,out ps,out pr);Debug.Log("PROBE info: shore for town "+made+" found "+got+" at "+pa+" seaward "+ps+" room "+pr);
    if(got){var seas0=new SeaGround.Site{col=spot.x,row=spot.y,width=world.Sphere?world.Width:0,land=seas[spot.y*world.Width+spot.x].land,scale=1};Probe("shoreline: the place found is on the waterline, land behind it and water before it",!SeaGround.IsSea(seas0,pa.x-ps.x*2,pa.y-ps.y*2)&&SeaGround.IsSea(seas0,pa.x+ps.x*2,pa.y+ps.y*2));}
    yield return Shot(folder,"coast-town-"+made+".bmp",20);made++;}}
  Application.Quit();
 }
}
}
