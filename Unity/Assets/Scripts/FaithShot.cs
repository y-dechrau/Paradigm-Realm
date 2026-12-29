using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid (29 Dec 2026): "-hudShot <folder> -faithOnly [-faithSave <save>]" photographs the Religion pages with the new faiths:
// choosing one early and late, the full details, the fantasy map's, a people's story, and (on a copy) an older save's own faiths.
public partial class RealmGame {
 IEnumerator FaithShots(string folder)
 {
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;var args=Environment.GetCommandLineArgs();int from=Array.IndexOf(args,"-faithSave");
  Action hush=()=>{mainMenu=false;viewRealm=0;selected=-1;cityId=-1;guide=false;tutorialOn=false;status="";};
  if(from>0)
  {
   string copy=Path.Combine(Application.temporaryCachePath,"faith-save-"+System.Diagnostics.Process.GetCurrentProcess().Id+".json");File.Copy(args[from+1],copy,true);var before=world;LoadFile(copy);if(world==before){Debug.Log("PROBE fail the save did not load: "+status);Application.Quit();yield break;}File.Delete(copy);activeSavePath=null;hush();yield return Frames(30);
   Debug.Log("PROBE older faiths in the save: "+string.Join(", ",world.olderFaiths.Select(world.FaithName).ToArray())+"; game valid: "+world.Valid());detailsScreen="Religion";yield return Frames(4);yield return Shot(folder,"faith-older-save.bmp",10);Application.Quit();yield break;
  }
  foreach(bool fantasy in new[]{false,true})
  {
   string tag=fantasy?"fantasy":"home";world=World.New(961,"Verdant Union",0,1,1,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay,fantasyRivals:fantasy);world.lifeways=true;ClearIso();hush();yield return Frames(10);
   var c=world.Found(world.units.First(u=>u.owner==0&&u.type==0));c.buildings.Add(36);var me=world.nations[0];Action<string> know=id=>{me.tech[TechnologyCatalog.Index(id)]=true;};foreach(var id in new[]{"writing","mysticism"})know(id);me.faith=400;world.ChoosePantheon(0,0);
   hush();detailsScreen="Religion";yield return Frames(4);yield return Shot(folder,"faith-"+tag+"-early.bmp",10);
   for(int k=0;k<me.tech.Length;k++)me.tech[k]=true;yield return Shot(folder,"faith-"+tag+"-all.bmp",10);
   religionDetail=true;faithsView=true;yield return Frames(4);faithTab=2;yield return Shot(folder,"faith-"+tag+"-beliefs.bmp",10);faithTabScroll=new Vector2(0,520);yield return Shot(folder,"faith-"+tag+"-beliefs-2.bmp",10);
   world.FoundReligion(0,fantasy?12:22);status="";faithTabScroll=Vector2.zero;yield return Shot(folder,"faith-"+tag+"-taught.bmp",10);faithTab=0;yield return Shot(folder,"faith-"+tag+"-overview.bmp",10);
   religionDetail=false;yield return Shot(folder,"faith-"+tag+"-founded.bmp",10);
   religionTab=1;yield return Shot(folder,"faith-"+tag+"-ways.bmp",10);religionDetail=true;faithsView=false;yield return Shot(folder,"faith-"+tag+"-vows.bmp",10);religionDetail=false;religionTab=0;
   foreach(int page in new[]{1,3,6}){religionDetail=faithsView=true;faithTab=page;yield return Shot(folder,"faith-"+tag+"-page"+page+".bmp",10);}religionDetail=faithsView=false;detailsScreen="";world.RaiseEventForChecks(new FaithEvent{kind=FaithCatalog.ProphetEvent,owner=0,religion=me.founded,city=c.id});yield return Shot(folder,"faith-"+tag+"-event.bmp",10);world.faithEvents.Clear();
  }
  mainMenu=false;nameSetup=true;setupPage=0;civGroupReal=false;foreach(int civ in new[]{3,FantasyKingdoms.First}){setupCiv=civ;civLoreOpen=true;civLoreScroll=Vector2.zero;yield return Frames(10);yield return Shot(folder,"faith-story-"+civ+".bmp",10);}civLoreOpen=false;
  Application.Quit();
 }
}
}
