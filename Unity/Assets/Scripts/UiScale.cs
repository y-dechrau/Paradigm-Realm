using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Interface size (owner brief, 6 Dec 2026). The playing screen (the map, the HUD, and the prompts, tutorial and menus drawn over
// it) can be made smaller, from 100% down to 75% in steps of 5, which leaves more room for the map. It is kept on this computer
// (PlayerPrefs "RealmUiScale"), not in a save, and changes at once.
// Why not larger than 100%, and why not the full-page screens: the whole interface is laid out on a canvas 800 units tall that
// is already stretched to fill the display, and the full-page screens (research, city, diplomacy, the book) and the tallest
// prompts use all 800. Anything above 100% would push them off the screen, so the range is 75 to 100, and full-page screens
// always fill the display. A small display is never taken below about 0.95 screen pixels to the unit, whatever is asked.
public partial class RealmGame {
 static float? uiScale;static float uiScaleForced=-1;
 static float UiScale{
  get{if(uiScaleForced>0)return uiScaleForced;if(!uiScale.HasValue){float v=1f;try{v=PlayerPrefs.GetFloat("RealmUiScale",1f);}catch{}uiScale=Mathf.Clamp(Mathf.Round(v*20f)/20f,.75f,1f);
    // Development runs photograph the interface at full size unless told otherwise (-uiScale 0.75).
    if(devRun){uiScale=1f;var a=Environment.GetCommandLineArgs();int i=Array.IndexOf(a,"-uiScale");float f;if(i>=0&&i+1<a.Length&&float.TryParse(a[i+1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out f))uiScale=Mathf.Clamp(f,.75f,1f);}}
   return uiScale.Value;}
  set{float v=Mathf.Clamp(Mathf.Round(value*20f)/20f,.75f,1f);if(uiScale.HasValue&&Mathf.Approximately(uiScale.Value,v))return;uiScale=v;if(!devRun){try{PlayerPrefs.SetFloat("RealmUiScale",v);}catch{}}}}
 static float EffectiveUiScale(){return Mathf.Clamp(Mathf.Max(UiScale,760f/Mathf.Max(1,Screen.height)),.75f,1f);}
 // The playing screen is on show (the map, with or without the pause menu over it): the only place the size applies.
 bool PlayViewNow(){return world!=null&&galleryGround==null&&!spriteCompare&&!artGallery&&!nameSetup&&!loadScreen&&!mainMenu&&!researchScreen&&detailsScreen==""&&!cityScreen;}
 // The Settings lines. Buttons, not a slider: the panel itself changes size as the value does.
 void DrawUiScaleSetting(){
  int pct=Mathf.RoundToInt(UiScale*100),shown=Mathf.RoundToInt(EffectiveUiScale()*100);
  GUILayout.Label("Interface size on the map: "+pct+"%"+(shown!=pct?"  (this display shows "+shown+"%)":""),body);
  GUILayout.BeginHorizontal();
  GUI.enabled=pct>75;if(GUILayout.Button("Smaller",button,GUILayout.Width(110),GUILayout.Height(26)))UiScale=(pct-5)/100f;
  GUI.enabled=pct<100;if(GUILayout.Button("Larger",button,GUILayout.Width(110),GUILayout.Height(26)))UiScale=(pct+5)/100f;
  if(GUILayout.Button("Default (100%)",button,GUILayout.Width(150),GUILayout.Height(26)))UiScale=1f;
  GUI.enabled=true;GUILayout.EndHorizontal();
  GUILayout.Label("Smaller leaves more room for the map. Full-page screens always fill the display.",small);}
 // Development aid: "-hudShot <folder> -uiScaleOnly" photographs the playing screen at 100%, 85% and 75%, with a unit selected,
 // the end-turn list open and the tutorial panel shown, then the Settings panel, a prompt and a full-page screen at 75%.
 IEnumerator UiScaleShots(string folder){
  Directory.CreateDirectory(folder);guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"ui-scale-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  var home=world.cities.First(c=>c.owner==0);isoWidth=96;FocusTile(home.x,home.y);tutorialOn=false;tutorialStep=-1;
  var warrior=world.Add(0,2,home.x,home.y);warrior.moves=world.MaxMoves(warrior);world.research=-1;world.nations[0].research=-1;
  foreach(float s in new[]{1f,.85f,.75f}){
   uiScaleForced=s;string tag="ui-"+Mathf.RoundToInt(s*100);selected=warrior.id;cityId=-1;endTurnList=false;
   yield return Frames(20);yield return Shot(folder,tag+"-1-hud.bmp",5);
   Probe(tag+": the canvas is "+Mathf.RoundToInt(MapH)+" units tall",Mathf.Abs(MapH-800f/EffectiveUiScale())<1f);
   Probe(tag+": End Turn sits at the bottom edge",Mathf.Abs(EndTurnRect.yMax-(MapH-8))<1f&&Mathf.Abs(UnitCard.yMax-(MapH-8))<1f);
   endTurnList=true;endTurnListAt=0;yield return Frames(20);yield return Shot(folder,tag+"-2-list.bmp",5);endTurnList=false;}
  uiScaleForced=.75f;
  settingsScreen=true;pauseMenu=true;yield return Frames(20);yield return Shot(folder,"ui-75-3-settings.bmp",5);settingsScreen=false;pauseMenu=false;
  {var gate=world.HomeGates().FirstOrDefault();if(gate!=null){StartGateScene(gate);yield return new WaitForSecondsRealtime(5.5f);yield return Shot(folder,"ui-75-4-prompt.bmp",5);gateScene=null;gateScenePicture=null;}}
  researchScreen=true;inspectedTech=-1;yield return Frames(20);Probe("a full-page screen keeps the 800-unit canvas",Mathf.Abs(MapH-800)<.5f);yield return Shot(folder,"ui-75-5-research.bmp",5);researchScreen=false;
  uiScaleForced=-1;Application.Quit();
 }
}
}
