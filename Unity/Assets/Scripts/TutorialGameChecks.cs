using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The checks of the playable tutorial (28 Dec 2026). "-ruleChecks" plays every chapter through by each step's own work: no step may be
// done before it is asked for, each must be done by what it asks, and the land must stay fit to save and load. "-hudShot <folder>
// -tutorialGameOnly" plays it with real presses at the gold rings and photographs every step.
public partial class RealmGame {
 void TutorialGameChecks(){
  Action<bool,string> check=(ok,what)=>{if(!ok)throw new Exception(what);};var keep=world;int mask=TutFinished;bool session=hasSession,menu=mainMenu,yields=TileYieldsOn,dev=devRun;
  try{devRun=true;/* nothing of this is written to the player's own settings */
   check(TutChapters.Length==World.TutorialChapters,"there are as many chapters as lands made for them");
   for(int n=1;n<=TutChapters.Length;n++){
    TutStart(n);check(tutorialGame&&tutKept!=null&&tutKept.world==keep,"chapter "+n+" keeps the paused game aside");check(world.Valid(),"the land of chapter "+n+" is sound");check(world.animals.Count==0,"no wild animal waits in chapter "+n);check(world.PendingEdict(0)<0,"chapter "+n+" does not begin with an edict to choose");
    var steps=TutChapters[n-1].steps;check(steps.Select(s=>s.id).Distinct().Count()==steps.Length,"the steps of chapter "+n+" have names of their own");
    for(int i=0;i<steps.Length;i++){
     var s=steps[i];string at="chapter "+n+", "+s.id+": ";check(tutStep==i&&TutNow==s&&!tutOver,at+"comes in its turn");check(!string.IsNullOrEmpty(s.text),at+"has words");
     foreach(var bad in new[]{"gateway","portal","Divus","Concord"})check(((s.text??"")+(s.todo??"")).IndexOf(bad,StringComparison.OrdinalIgnoreCase)<0,at+"does not speak of "+bad);
     TutTick();check(tutLost=="",at+"its unit is there");
     if(s.done==null){TutBegin(i+1);continue;}
     check(!string.IsNullOrEmpty(s.todo),at+"says what to do");check(!s.done(this),at+"is not done before it is asked for");s.act(this);check(s.done(this),at+"is done by its own work");check(world.Valid(),at+"the land is still sound");TutBegin(i+1);}
    check(tutOver&&TutChapterDone(n),"chapter "+n+" ends and is remembered");
    // The land survives a save, should the player keep it at the end.
    var copy=JsonUtility.FromJson<World>(JsonUtility.ToJson(world));copy.UpgradeSave();check(copy.Valid(),"the land of chapter "+n+" can be saved and loaded");}
   // ChatGPT's review, 28 Dec 2026: what could mix the two worlds, or leave a player stuck.
   Func<string,int> at0=id=>Array.FindIndex(TutChapters[tutChapter-1].steps,s=>s.id==id);
   TutStart(1);world.units.RemoveAll(u=>u.owner==0);world.result="Defeat";TutTick();check(tutorialGame&&world.result==""&&tutChapter==1&&tutStep==0&&world.units.Any(u=>u.owner==0)&&tutKept.world==keep,"a people lost in a lesson begins the chapter again, and the paused game stays aside");
   TutStart(1);TutBegin(at0("journey"));{var u=TutUnit("warrior");u.moves=0;world.Order(u,tutAt.wood.x,tutAt.wood.y);check(u.hasOrder&&!TutNow.done(this),"a journey to another place does not count");}
   TutStart(2);TutUnit("settler").moves=0;TutBegin(at0("found"));TutDoIt();check(tutDoneAt>=0&&foundStage>0,"a Settler that has used its moves can still be helped");TutBegin(at0("name"));TutUnit("settler").moves=0;TutDoIt();check(tutDoneAt>=0&&TutHome()!=null,"and founds the town");
   TutStart(2);world.units.Remove(TutUnit("settler"));TutBegin(at0("name"));TutDoIt();check(tutDoneAt<0&&tutFailed,"help that did not work is never called done");
   TutStart(3);TutWalk("worker",tutAt.field);TutRest("worker");world.StartJob(TutUnit("worker"),2);TutBegin(at0("wait"));check(TutNow.rings(this)=="hud:end"&&TutNow.mend(this)=="","a working Worker only needs the turns");world.CancelActivity(TutUnit("worker"));TutSelect("worker");check(TutNow.rings(this)=="hud:end"&&TutNow.mend(this).Contains("End the turn"),"one stopped after its work began must wait for the next turn");TutRest("worker");check(TutNow.rings(this)=="act:Farm"&&TutNow.mend(this)!="","a stopped Worker is pointed out");TutDoIt();check(tutDoneAt>=0&&tutAt.field.farm,"and set to work again");
   forcesConfirm="Disband?";forcesConfirmDo=()=>{throw new Exception("asked in another world");};councilConfirm="War?";TutLeave(false);check(forcesConfirm==null&&forcesConfirmDo==null&&councilConfirm==null&&world==keep,"no question from the tutorial follows the player out");
   TutStart(1);TutDrop();check(!tutorialGame&&tutKept==null&&!tutorialPage,"a game started or loaded takes nothing over");world=keep;mainMenu=menu;hasSession=session;TutStart(9);
   check(!SaveTo(Path.Combine(Application.temporaryCachePath,"tutorial-never.json"))&&!File.Exists(Path.Combine(Application.temporaryCachePath,"tutorial-never.json")),"the tutorial is never saved");
   TutLeave(true);check(world==keep&&!tutorialGame&&mainMenu&&tutorialPage,"leaving puts the paused game back and shows the chapters");
   TutStart(9);TutKeep();check(!tutorialGame&&hasSession&&!mainMenu&&world.Valid(),"the land can be kept as a game of its own");for(int k=0;k<12;k++)world.EndTurn();check(world.Valid()&&world.result=="","and plays on for a dozen turns");
  }finally{tutorialGame=false;tutKept=null;TutScreensClear();world=keep;tutFinishedMask=mask;hasSession=session;mainMenu=menu;tileYieldsPref=yields;devRun=dev;}
 }
 // ---------- played with real presses ----------
 IEnumerator TutPress(Vector2 p,int button=0,int clicks=1){if(clicks==2){probeDouble=true;for(int k=1;k<=2;k++){PostMouse(Mouse(EventType.MouseDown,p.x,p.y,button,k));yield return null;PostMouse(Mouse(EventType.MouseUp,p.x,p.y,button,k));yield return null;}probeDouble=false;yield return Frames(4);yield break;}
  for(int k=1;k<=clicks;k++){yield return Send(Mouse(EventType.MouseDown,p.x,p.y,button,k));yield return Send(Mouse(EventType.MouseUp,p.x,p.y,button,k));}}
 IEnumerator TutKey(KeyCode key){probeEvent=new Event{type=EventType.KeyDown,keyCode=key};yield return Frames(4);}
 Vector2 TutOnDisplay(Tile t){float sx,sy;IsoScreen(t.x,t.y,out sx,out sy);var p=wideMatrix.MultiplyPoint3x4(new Vector3(sx+MapX,sy+MapY,0));return new Vector2(p.x,p.y);}
 IEnumerator TutorialGameShots(string folder){
  tutFinishedMask=0;var part=Argument("-chapters");var only=part==null?null:part.Split(',').Select(int.Parse).ToArray();
  mainMenu=true;yield return Frames(20);yield return Shot(folder,"tut-menu.bmp");{var p=SetupMatrix().MultiplyPoint3x4(new Vector3(1364,310,0));yield return TutPress(new Vector2(p.x,p.y));}yield return Frames(6);Probe("Tutorial on the menu opens the chapters",tutorialPage);yield return Shot(folder,"tut-page.bmp");
  var before=world;{var p=SetupMatrix().MultiplyPoint3x4(new Vector3(475,858,0));yield return TutPress(new Vector2(p.x,p.y));}yield return Frames(6);Probe("the large button starts chapter one",tutorialGame&&tutChapter==1&&!mainMenu);
  for(int n=1;n<=TutChapters.Length;n++){if(only!=null&&!only.Contains(n))continue;if(tutChapter!=n||tutStep!=0)TutStart(n);yield return Frames(10);
   while(!tutOver){int i=tutStep;var s=TutNow;string name=n+"-"+(i+1).ToString("00")+"-"+s.id;tutDoneAt=-1;yield return Frames(6);yield return Shot(folder,"tut-"+name+".bmp",40);
    if(s.done==null){var b=tutNextButton;yield return TutPress(b.center);yield return Frames(4);Probe(name+": Next leads on",tutOver||tutStep==i+1);if(!tutOver&&tutStep==i)TutBegin(i+1);continue;}
    bool ok=false;for(int k=0;k<26&&!ok;k++){
     if(turnRunning){yield return Frames(4);k--;continue;}
     var t=TutTarget();string key=t==null?"":tutWanted.First(w=>TutTile(w)!=null);
     if(s.id=="pan"){for(int q=0;q<4;q++)yield return TutKey(KeyCode.D);}
     else if(s.id=="zoom"){probeEvent=new Event{type=EventType.ScrollWheel,mousePosition=new Vector2(Screen.width/2,Screen.height/2),delta=new Vector2(0,3)};yield return Frames(4);}
     else if(s.id=="yields")yield return TutKey(KeyCode.Y);
     else if(s.id=="cancel")yield return TutKey(KeyCode.X);
     else if(s.id=="mini"){var m=wideMatrix.MultiplyPoint3x4(new Vector3(MiniInner.x+30,MiniInner.y+30,0));yield return TutPress(new Vector2(m.x,m.y));}
     else if(s.id=="leave"&&n==8||s.id=="out")yield return TutKey(KeyCode.Escape);
     else if(s.id=="return"){var c=centredMatrix.MultiplyPoint3x4(new Vector3(640,290,0));yield return TutPress(new Vector2(c.x,c.y));}
     else if(s.id=="next"){var c=centredMatrix.MultiplyPoint3x4(new Vector3(640,GuideFirstRow,0));yield return TutPress(new Vector2(c.x,c.y));}
     else if(s.id=="god"){var c=centredMatrix.MultiplyPoint3x4(new Vector3(640,GuideFirstRow,0));yield return TutPress(new Vector2(c.x,c.y));}
     else if(foundStage>0){yield return Shot(folder,"tut-"+name+"-ask"+foundStage+".bmp",20);if(tutMarksSeen.Count>0)yield return TutPress(tutMarksSeen[0].center);}
     else if(t!=null){
      if(!TutInSight(t)){Debug.Log("PROBE note: "+name+" needs Show me for "+key);TutShow();yield return Frames(4);}
      Probe(name+": the ringed place is in sight ("+key+")",TutInSight(t));var at=TutOnDisplay(t);
      if(key=="city:home")yield return TutPress(at,0,2);else if(key.StartsWith("unit:")||key=="tile:band")yield return TutPress(at);else yield return TutPress(at,1);yield return Frames(4);
      if(t==TutTarget()&&!key.StartsWith("unit:")&&key!="tile:band"&&key!="city:home"&&!s.done(this)&&Selected()!=null&&(Selected().moves<=0||Selected().hasOrder)){RequestEndTurn();yield return Frames(6);}}
     else if(tutMarksSeen.Count>0){yield return TutPress(tutMarksSeen[0].center);yield return Frames(4);if(k==1)yield return Shot(folder,"tut-"+name+"-after.bmp",20);}
     else yield return Frames(6);
     yield return Frames(3);ok=tutDoneAt>=0||tutStep!=i;if(!ok)try{ok=!turnRunning&&s.done(this);}catch(Exception){}}
    if(!ok)yield return Shot(folder,"tut-"+name+"-STUCK.bmp",20);Probe(name+": done by pressing where the ring is",ok);if(!ok)TutDoIt();
    for(int k=0;k<240&&tutStep==i&&!tutOver;k++)yield return null;if(tutStep==i&&!tutOver){Probe(name+": moves on",false);TutBegin(i+1);}}
   yield return Shot(folder,"tut-"+n+"-over.bmp",30);Probe("chapter "+n+" is remembered as finished",TutChapterDone(n));}
  pauseMenu=true;yield return Shot(folder,"tut-pause.bmp",30);pauseMenu=false;tutAskKeep=true;yield return Shot(folder,"tut-ask-keep.bmp",30);tutAskKeep=false;TutLeave(true);yield return Frames(5);Probe("leaving puts the first world back",world==before);yield return Shot(folder,"tut-page-after.bmp",30);Application.Quit();
 }
}
}
