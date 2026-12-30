using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Development aid: "-hudShot <folder> -faithOnly [-faithSave <save>]" photographs the Religion page (FaithPage.cs) at every stage, at home
// and on the fantasy map, presses its buttons for real, and (on a copy) opens an older save's page.
public partial class RealmGame {
 IEnumerator FaithPress(float x,float y){var p=centredMatrix.MultiplyPoint3x4(new Vector3(x,y,0));yield return ClickAt(p.x,p.y);yield return Frames(6);}
 IEnumerator FaithShots(string folder)
 {
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;var args=Environment.GetCommandLineArgs();int from=Array.IndexOf(args,"-faithSave");
  Action hush=()=>{mainMenu=false;viewRealm=0;selected=-1;cityId=-1;cityScreen=false;guide=false;tutorialOn=false;status="";if(world.researchPrompts!=null)world.researchPrompts.Clear();if(world.buildPrompts!=null)world.buildPrompts.Clear();if(world.buildNotices!=null)world.buildNotices.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();if(world.newContacts!=null)world.newContacts.Clear();gateScene=null;};
  if(from>0)
  {
   string copy=Path.Combine(Application.temporaryCachePath,"faith-save-"+System.Diagnostics.Process.GetCurrentProcess().Id+".json");File.Copy(args[from+1],copy,true);var before=world;LoadFile(copy);if(world==before){Debug.Log("PROBE fail the save did not load: "+status);Application.Quit();yield break;}File.Delete(copy);activeSavePath=null;hush();yield return Frames(30);
   Debug.Log("PROBE "+(world.Valid()?"pass":"FAIL")+": the older save is valid; turn "+world.turn+"; older faiths: "+string.Join(", ",world.olderFaiths.Select(world.FaithName).ToArray())+"; "+string.Join("; ",Enumerable.Range(0,world.civCount).Where(o=>world.OwnFaith(o)>=0).Select(o=>o+" "+world.FaithName(world.OwnFaith(o))+" "+world.FaithChoices(o)+" choice(s), "+world.nations[o].faith+" faith").ToArray()));
   detailsScreen="Religion";yield return Frames(4);yield return Shot(folder,"faith-older-save.bmp",10);
   for(int k=0;k<5&&world.result=="";k++){int t=world.turn;world.EndTurn();Debug.Log("PROBE "+(world.turn==t+1&&world.Valid()?"pass":"FAIL")+": turn "+world.turn+" "+world.WhyInvalid());}
   Debug.Log("PROBEINFO later: "+string.Join("; ",Enumerable.Range(0,world.civCount).Where(o=>world.OwnFaith(o)>=0).Select(o=>o+" "+world.FaithName(world.OwnFaith(o))+" "+world.FaithChoices(o)).ToArray()));
   hush();detailsScreen="Religion";yield return Frames(4);yield return Shot(folder,"faith-older-save-later.bmp",10);Application.Quit();yield break;
  }
  foreach(bool fantasy in new[]{false,true})
  {
   string tag=fantasy?"fantasy":"home";world=World.New(961,"Verdant Union",0,1,1,0,2,1,5,0,hex:true,natives:false,rations:true,worlds:World.WorldsInPlay,fantasyRivals:fantasy);ClearIso();hush();yield return Frames(10);
   var c=world.Found(world.units.First(u=>u.owner==0&&u.type==0));c.buildings.Add(World.ShrineBuilding);var me=world.nations[0];hush();me.faith=23;faithShowAll=false;faithPickKey=-1;
   detailsScreen="Religion";yield return Frames(4);yield return Shot(folder,"faith-"+tag+"-1-start.bmp",10);
   me.tech[TechnologyCatalog.Index("mysticism")]=true;me.faith=world.FaithCost(0);faithPickKey=-1;yield return Shot(folder,"faith-"+tag+"-2-choose.bmp",10);
   faithShowAll=true;yield return Shot(folder,"faith-"+tag+"-3-all.bmp",10);faithListScroll=new Vector2(0,9999);yield return Shot(folder,"faith-"+tag+"-3-all-end.bmp",10);faithShowAll=false;faithListScroll=Vector2.zero;yield return Frames(4);
   // The first card's button, pressed for real.
   yield return FaithPress(150,474);Debug.Log("PROBE "+(world.OwnFaith(0)>=0&&world.FaithChoices(0)==1?"pass":"FAIL")+": pressing Found this faith founds it ("+world.FaithName(world.OwnFaith(0))+")");if(world.OwnFaith(0)<0)world.FoundReligion(0,world.SuggestedFaiths(0)[0]);
   yield return Shot(folder,"faith-"+tag+"-4-founded.bmp",10);
   // Rivals with faiths of their own, more towns, and the third choice ready.
   for(int o=1;o<world.civCount;o++){var s=world.units.FirstOrDefault(u=>u.owner==o&&u.type==0);if(s!=null)world.Found(s);world.nations[o].tech[TechnologyCatalog.Index("mysticism")]=true;world.nations[o].faith=world.FaithCost(o);if(o<4)world.met[o]=true;}
   var names=new[]{"Bluewater","Farhaven","Long Meadow Crossing","Stonebridge","Hollowell","Greywater","Eastmarch"};int made=0;foreach(var t in world.tiles.Where(t=>t.realm==0&&!PixelArt.IsWater(t.terrain)&&!World.IsImpassable(t.terrain)&&world.Distance(t.x,t.y,c.x,c.y)<=14).OrderBy(t=>world.Distance(t.x,t.y,c.x,c.y)).ToList()){if(made>=names.Length)break;if(world.cities.Any(a=>world.Distance(a.x,a.y,t.x,t.y)<4))continue;var n=new City{id=world.nextId++,owner=0,x=t.x,y=t.y,name=names[made++],pop=3};if(made%2==0)n.buildings.Add(World.ShrineBuilding);if(made==2)n.buildings.Add(36);world.cities.Add(n);}
   world.RebuildTerritory();world.Reveal();for(int k=0;k<14;k++)world.UpdateReligion();me.faith=Mathf.Max(me.faith,world.FaithCost(0));world.Teach(0,0);{int r=world.OwnFaith(1);if(r>=0){var last=world.cities.Last(a=>a.owner==0);World.Grow(last);last.faithPressure[r]=400;world.UpdateMajorityForChecks(last);}}
   hush();me.faith=world.FaithCost(0);world.turn++;yield return Shot(folder,"faith-"+tag+"-5-third.bmp",10);
   yield return FaithPress(660,474);Debug.Log("PROBE "+(world.Teaching(0,1)==2?"pass":"FAIL")+": pressing Teach this on the third card teaches it");
   yield return FaithPress(1030,589);bool kept=world.KeepsToOwn(0);yield return Shot(folder,"faith-"+tag+"-6-kept.bmp",10);yield return FaithPress(1030,497);Debug.Log("PROBE "+(kept&&!world.KeepsToOwn(0)?"pass":"FAIL")+": the switch goes over and back");
   while(world.FaithChoices(0)<Teachings.Choices){me.faith=world.FaithCost(0);if(!world.Teach(0,0))break;}world.UpdateReligion();yield return Shot(folder,"faith-"+tag+"-7-all-made.bmp",10);
   yield return FaithPress(1130,772);Debug.Log("PROBE "+(detailsScreen==""?"pass":"FAIL")+": Return to Map closes the page");yield return Shot(folder,"faith-"+tag+"-8-map.bmp",10);
   // The other way in: a neighbour's faith that already lives here.
   if(!fantasy){me.founded=-1;me.faithChoices=me.teachA=me.teachB=me.teachC=0;me.keepOwn=false;world.faithRecords.RemoveAll(f=>f.founder==0);int r=world.OwnFaith(1);foreach(var a in world.cities.Where(a=>a.owner==0)){World.Grow(a);for(int k=0;k<a.faithPressure.Length;k++)a.faithPressure[k]=k==r?150:0;world.UpdateMajorityForChecks(a);}me.faith=world.FaithCost(0);faithPickKey=-1;world.turn++;hush();detailsScreen="Religion";yield return Shot(folder,"faith-home-9-join.bmp",10);}
   detailsScreen="";
  }
  mainMenu=false;nameSetup=true;setupPage=0;civGroupReal=false;foreach(int civ in new[]{3,FantasyKingdoms.First}){setupCiv=civ;civLoreOpen=true;civLoreScroll=Vector2.zero;yield return Frames(10);yield return Shot(folder,"faith-story-"+civ+".bmp",10);}civLoreOpen=false;
  Application.Quit();
 }
}
}
