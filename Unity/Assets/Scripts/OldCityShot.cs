using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (1 Jan 2027): "-hudShot <folder> -ruinsOnly": every picture of a fallen city (OldCityLooks.cs) on its own land.
public partial class RealmGame {
 System.Collections.IEnumerator RuinShots(string folder){
  System.IO.Directory.CreateDirectory(folder);seedText="421";setupSize=1;mainMenu=false;nameSetup=false;guide=false;tutorialOn=false;tutorialStep=-1;StartGame();hasSession=true;guide=false;tutorialOn=false;tutorialStep=-1;openingStory=false;yield return Frames(20);
  foreach(var land in OldCityLooks.Lands)for(int k=1;k<=OldCityLooks.States;k++)Probe("ruined cities: "+OldCityLooks.Name(land,k)+" loads",LookArtOf(OldCityLooks.Name(land,k))!=null);
  // Three states and, where it suits, the first picture turn up for each land about as often.
  foreach(var land in OldCityLooks.Lands){var n=new int[4];for(int y=0;y<40;y++)for(int x=0;x<40;x++)n[OldCityLooks.State(land,x,y)]++;Probe("ruined cities: every state is seen on "+land+" ("+string.Join(", ",n.Select(v=>v.ToString()).ToArray())+")",n.Skip(1).All(v=>v>200));}
  world.units.RemoveAll(u=>u.owner!=0);if(world.animals!=null)world.animals.Clear();int mx=world.Width/2,my=world.MainHeight/2;var area=world.TilesAround(mx,my,9).Where(t=>t.realm==0).ToList();
  TileYieldsForShots(false);int[] terrains={0,2,3,8,10,16,1,11,4};
  for(int part=0;part<3;part++){
   foreach(var a in area){a.woods=0;a.resource=0;a.village=a.ruin=a.oldDepths=false;a.oldSite=0;a.oldWay=0;a.gateLink=0;a.farm=a.road=a.mine=a.fort=false;a.owner=-1;}
   for(int r=0;r<3;r++){int k=part*3+r;foreach(var a in area)if(a.y>=my-4+r*3&&a.y<=my-2+r*3)a.terrain=terrains[k];
    string land=OldCityLooks.Lands[k];int kind=land=="sea"?OldWorld.Sunken:land=="desert"?OldWorld.SandCity:OldWorld.City;int want=1;
    for(int s=1;s<=3;s++){int goal=-5+(s-1)*4;var a=area.Where(t=>t.y>=my-4+r*3&&t.y<=my-2+r*3&&t.oldSite==0&&OldCityLooks.State(land,t.x,t.y)==s).OrderBy(t=>System.Math.Abs(world.DeltaX(mx,t.x)-goal)*2+System.Math.Abs(t.y-(my-3+r*3))).FirstOrDefault();if(a==null)continue;a.oldSite=kind;a.ruin=true;want++;}
    Probe("ruined cities: all three stand on "+land,want>3);}
   world.units.Clear();foreach(var a in area)if((a.x+2*a.y)%7==0&&a.oldSite==0)world.Add(0,PixelArt.IsWater(a.terrain)?World.BoatUnit:3,a.x,a.y);world.Reveal();foreach(var a in area){a.seen=true;a.rememberedTerrain=a.terrain;a.rememberedOwner=-1;world.LearnForShots(a);}while(world.NextNewGate()!=null){}gateScene=null;gateScenePicture=null;world.newContacts.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();LookRangesForget();ClearIso();selected=-1;
   foreach(int z in new[]{128,64}){isoWidth=z;FocusTile(mx,my);yield return Frames(40);yield return Shot(folder,"ruins-"+(part+1)+"-"+z+".bmp",12);}}
  Application.Quit();}
}
public partial class World{internal void LearnForShots(Tile t){LearnTile(0,t);}}
}
