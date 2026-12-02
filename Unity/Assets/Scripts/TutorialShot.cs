using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // Development aid (2 Dec 2026): "-hudShot <folder> -tutorialOnly" photographs the welcome card, every lesson's panel and the
 // lesson book in a new game, and checks (PROBE lines) that action lessons finish when the action is done, that a lesson whose
 // moment comes is brought forward, and that no panel grows past the map.
 IEnumerator TutorialShots(string folder){
  Directory.CreateDirectory(folder);
  // The run saves tutorial progress as play does; the owner's own settings on this computer are put back at the end.
  int keepOn=PlayerPrefs.GetInt("RealmTutorialOn",1),keepStep=PlayerPrefs.GetInt("RealmTutorialStep",-1);string keepDone=PlayerPrefs.GetString("RealmTutorialLessons","");
  seedText="421";mainMenu=false;nameSetup=false;guide=false;tutorialOn=true;StartGame();hasSession=true;guide=false;
  yield return Frames(15);Probe("a new game opens on the welcome card",tutorialStep==0);yield return Shot(folder,"tutorial-00-welcome.bmp");
  tutorialStep=1;lessonsDone.Clear();BeginLesson(0);yield return Frames(10);
  float tallest=0;
  for(int i=0;i<LessonCount;i++){tutorialLesson=i;BeginLesson(i);yield return Frames(8);tallest=Mathf.Max(tallest,tutorialPanelH);yield return Shot(folder,"tutorial-"+(i+1).ToString("00")+"-"+LessonId(i)+".bmp");}
  Probe("every lesson panel fits above the bottom of the map (tallest "+tallest+")",tallest<=320);
  // Action lessons finish by themselves.
  lessonsDone.Clear();BeginLesson(0);yield return Frames(5);isoWidth+=16;yield return Frames(8);Probe("zooming finishes Look around",tutorialLesson==LessonIndex("select"));isoWidth-=16;
  FinishLesson();yield return Frames(5);Probe("then Found your first city",tutorialLesson==LessonIndex("found"));
  var settler=world.units.First(u=>u.owner==0&&u.type==0);world.Found(settler);yield return Frames(8);Probe("founding a city finishes it",tutorialLesson==LessonIndex("city"));
  cityId=world.cities.First(c=>c.owner==0).id;cityScreen=true;yield return Frames(4);cityScreen=false;yield return Frames(6);Probe("opening the city finishes Inside a city",tutorialLesson==LessonIndex("build"));
  // A lesson whose moment has come is brought forward.
  int keep=world.gold;world.gold=-5;FinishLesson();yield return Frames(5);Probe("an empty treasury brings the Gold lesson forward",tutorialLesson==LessonIndex("gold"));yield return Shot(folder,"tutorial-brought-forward-gold.bmp");world.gold=keep;
  FinishLesson();yield return Frames(5);Probe("and the lessons carry on in order after it",tutorialLesson==LessonIndex("research")||tutorialLesson==LessonIndex("build"));
  // The book, and a lesson read from it with the tutorial off.
  lessonBook=true;yield return Frames(8);yield return Shot(folder,"tutorial-book.bmp");
  lessonBook=false;tutorialOn=false;tutorialStep=-1;tutorialReading=LessonIndex("combat");yield return Frames(8);Probe("a lesson can be read from the book with the tutorial off",TutorialShown());yield return Shot(folder,"tutorial-reading-combat.bmp");tutorialReading=-1;
  PlayerPrefs.SetInt("RealmTutorialOn",keepOn);PlayerPrefs.SetInt("RealmTutorialStep",keepStep);PlayerPrefs.SetString("RealmTutorialLessons",keepDone);PlayerPrefs.Save();
  Application.Quit();
 }
}}
