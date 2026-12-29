using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // "-hudShot <folder> -driveOnly": the goal card, a chapter's page, the calling, a leader's demand and the Court (29 Dec 2026).
 IEnumerator DriveShots(string folder){
  Directory.CreateDirectory(folder);setupCiv=160;setupSize=1;setupShape=1;setupCivs=4;setupMap=0;mainMenu=false;nameSetup=false;
  {bool dev=devRun;try{devRun=false;StartGame();}finally{devRun=dev;}}openingStory=false;guide=false;yield return Frames(20);
  Probe("goals: a new game has them ("+tutorialStep+")",world.goalsOn&&GoalsShown());Probe("goals: beside the lesson the card is narrow",!TutorialShown()||GoalCard().xMax<=384);yield return Shot(folder,"goal-lesson.bmp",20);
  tutorialOn=false;tutorialStep=-1;yield return Frames(6);yield return Shot(folder,"goal-card.bmp",20);
  float bx=goalButton.x,by=goalButton.y;selected=-1;yield return Send(Mouse(EventType.MouseDown,bx,by));yield return Send(Mouse(EventType.MouseUp,bx,by));yield return Frames(4);Probe("goals: Show selects the Settler",Selected()!=null&&Selected().type==0);
  goalOpen=true;yield return Frames(4);yield return Shot(folder,"goal-open.bmp",10);
  var town=world.Found(world.units.First(u=>u.owner==0&&u.type==0));town.pop=3;world.goalSearched=1;world.CheckGoals();yield return Frames(6);Probe("goals: the chapter's page opens and nothing else can be pressed",GoalPageOpen()&&PromptOpen());yield return Shot(folder,"goal-calling.bmp",20);
  bx=goalButton.x;by=goalButton.y;yield return Send(Mouse(EventType.MouseDown,bx,by));yield return Send(Mouse(EventType.MouseUp,bx,by));yield return Frames(4);Probe("goals: a calling is chosen with one press",world.goalCalling==1&&!GoalPageOpen());yield return Shot(folder,"goal-rebuild.bmp",20);
  foreach(int c in new[]{1,2,3}){world.goalCalling=c;world.goalChapter=c==3?6:3;world.goalPage=c==3?5:2;yield return Frames(4);yield return Shot(folder,"goal-page-"+c+".bmp",10);}world.goalPage=0;
  for(int c=1;c<=3;c++)for(int ch=2;ch<=5;ch++){world.goalCalling=c;world.goalChapter=ch;yield return Frames(1);var r=GoalCard();Probe("goals: chapter "+c+"."+ch+" fits above the unit card ("+r.height+")",r.yMax<UnitCard.y&&r.xMax<=480);if(ch==3||c==3&&ch==5)yield return Shot(folder,"goal-list-"+c+"-"+ch+".bmp",4);}
  goalOpen=false;world.goalCalling=1;world.goalChapter=2;
  // The leaders.
  world.turn=60;for(int o=1;o<4;o++)world.met[o]=true;world.Remember(1,0,MemoryKinds.TookTown,"Ashford");world.Remember(1,0,MemoryKinds.Gift,"");world.Remember(2,0,MemoryKinds.DeclaredWar,"");world.gold=300;world.nations[0].gold=300;
  var d=world.MakeDemand(1);if(d!=null&&world.NextRivalCall()==null)world.DemandCalls();Probe("leaders: a demand stands",d!=null);yield return Frames(10);Probe("leaders: it is put to the player",CallShown());yield return Shot(folder,"leader-demand.bmp",20);
  if(d!=null)world.AnswerDemand(d.id,false);
  for(int o=1;o<4;o++){diplomacyPartner=o;diplomacyDirect=true;detailsScreen="Diplomacy";yield return Frames(6);yield return Shot(folder,"court-"+o+".bmp",10);courtScroll.y=9999;yield return Frames(4);yield return Shot(folder,"court-low-"+o+".bmp",10);courtScroll.y=0;detailsScreen="";}
  Application.Quit();
 }
}
}
