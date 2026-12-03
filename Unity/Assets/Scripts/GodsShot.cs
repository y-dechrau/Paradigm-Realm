using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // Development aid: "-hudShot <folder> -godsOnly" loads the gods test position the way a player would (through LoadFile) and
 // photographs the Religion page with the patron Watchful, Displeased with a named grievance and an offering open, Pleased with a
 // boon under way, and Wrathful under blight; gods-shot-log.txt records what each picture should show.
 IEnumerator GodsShots(string folder){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;var log=new System.Text.StringBuilder();
  string scenario=Path.Combine(Application.temporaryCachePath,"gods-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.GodsScenario()));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  log.AppendLine("loaded: gods "+world.GodsOn(0)+", patron "+world.GodName(0));
  var cap=world.cities.First(c=>c.owner==0);var g=world.GodOf(0);
  detailsScreen="Religion";faithsView=false;religionDetail=false;
  yield return Frames(15);log.AppendLine("watchful: "+world.GodLine(0));yield return Shot(folder,"gods-watchful.bmp");
  for(int k=0;k<5;k++)world.GodCityStarved(cap);world.nations[0].faith=200;g.lastOffering=-99;for(int k=0;k<g.faithHistory.Length;k++)g.faithHistory[k]=4;
  yield return Frames(10);log.AppendLine("displeased: "+world.GodLine(0)+" | "+world.OfferingLabel(0)+" | reason '"+world.OfferingReason(0)+"'");yield return Shot(folder,"gods-displeased.bmp");
  world.nations[0].faith=5;yield return Frames(10);log.AppendLine("cannot afford: "+world.OfferingReason(0));yield return Shot(folder,"gods-displeased-poor.bmp");
  g.favour=45;g.grievance="";g.effect=1;g.effectTurns=7;yield return Frames(10);log.AppendLine("pleased: "+world.GodLine(0));yield return Shot(folder,"gods-pleased-boon.bmp");
  g.favour=-85;g.effect=-1;g.effectTurns=4;g.struck.Clear();g.struck.Add(cap.id);g.grievance="a farm near "+cap.name+" was pillaged";g.grievanceTurn=world.turn;world.nations[0].faith=500;
  yield return Frames(10);log.AppendLine("wrathful: "+world.GodLine(0)+" | "+world.OfferingLabel(0));yield return Shot(folder,"gods-wrathful.bmp");
  File.WriteAllText(Path.Combine(folder,"gods-shot-log.txt"),log.ToString());Application.Quit();}
}}
