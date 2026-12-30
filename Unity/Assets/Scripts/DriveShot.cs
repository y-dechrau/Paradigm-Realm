using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // "-hudShot <folder> -driveOnly": the goal card, a chapter's page, the calling, a leader's demand and the Court (29 Dec 2026).
 IEnumerator DriveShots(string folder){
  Directory.CreateDirectory(folder);setupCiv=160;setupSize=1;setupShape=1;setupCivs=4;setupMap=0;mainMenu=false;nameSetup=false;
  {bool dev=devRun;try{devRun=false;StartGame();}finally{devRun=dev;}}openingStory=false;guide=false;yield return Frames(20);
  // "-driveOnly -throneOnly": every First People on their own seat in the Court, age by age (30 Dec 2026).
  if(System.Environment.GetCommandLineArgs().Contains("-throneOnly")){tutorialOn=false;tutorialStep=-1;world.met[1]=true;var n1=world.nations[1];
   foreach(int f in FirstPeoples.All().ToList())for(int e=0;e<4;e++){var t=ThronePainting(f,e);Probe("thrones: "+CivilisationCatalog.Leaders[f]+" in age "+e,t!=null&&t.width==CourtPaintings.Throne[0]&&t.height==CourtPaintings.Throne[1]);}
   for(int age=0;age<5;age++){if(age>0){for(int k=0;k<TechnologyCatalog.Count;k++)if(TechnologyCatalog.Eras[k]<age)n1.tech[k]=true;}
    Probe("thrones: the neighbour is in age "+age+" ("+world.Era(1)+")",world.Era(1)==age);
    foreach(int f in FirstPeoples.All().ToList()){if(age==4&&f>FirstPeoples.First)break;n1.civ=f==FirstPeoples.First+5?-1:f;n1.portrait=f;n1.leader=CivilisationCatalog.Leaders[f];diplomacyPartner=1;diplomacyDirect=true;detailsScreen="Diplomacy";Probe("thrones: age "+age+", "+f+" is "+(age<4?"seated":"shown by the portrait"),DrawCourtPaintingFound(n1,age)==(age<4));yield return Frames(4);yield return Shot(folder,"throne-"+f+"-"+age+".bmp",4);}}
   Application.Quit();yield break;}
  Probe("goals: a new game has them ("+tutorialStep+")",world.goalsOn&&GoalsShown());Probe("goals: beside the lesson the card is narrow",!TutorialShown()||GoalCard().xMax<=384);yield return Shot(folder,"goal-lesson.bmp",20);
  tutorialOn=false;tutorialStep=-1;yield return Frames(6);yield return Shot(folder,"goal-card.bmp",20);
  float bx=goalButton.x,by=goalButton.y;selected=-1;yield return Send(Mouse(EventType.MouseDown,bx,by));yield return Send(Mouse(EventType.MouseUp,bx,by));yield return Frames(4);Probe("goals: Show selects the Settler",Selected()!=null&&Selected().type==0);
  goalOpen=true;yield return Frames(4);yield return Shot(folder,"goal-open.bmp",10);
  var town=world.Found(world.units.First(u=>u.owner==0&&u.type==0));town.pop=3;world.goalSearched=1;world.CheckGoals();yield return Frames(6);Probe("goals: the chapter's page opens and nothing else can be pressed",GoalPageOpen()&&PromptOpen());yield return Shot(folder,"goal-calling.bmp",20);
  bx=goalButton.x;by=goalButton.y;yield return Send(Mouse(EventType.MouseDown,bx,by));yield return Send(Mouse(EventType.MouseUp,bx,by));yield return Frames(4);Probe("goals: a calling is chosen with one press",world.goalCalling==1&&!GoalPageOpen());yield return Shot(folder,"goal-rebuild.bmp",20);
  foreach(int c in new[]{1,2,3}){world.goalCalling=c;world.goalChapter=c==3?6:3;world.goalPage=c==3?5:2;yield return Frames(4);yield return Shot(folder,"goal-page-"+c+".bmp",10);}world.goalPage=0;
  for(int c=1;c<=3;c++)for(int ch=2;ch<=5;ch++){world.goalCalling=c;world.goalChapter=ch;yield return Frames(1);var r=GoalCard();Probe("goals: chapter "+c+"."+ch+" fits above the unit card ("+r.height+")",r.yMax<UnitCard.y&&r.xMax<=480);if(ch==3||c==3&&ch==5)yield return Shot(folder,"goal-list-"+c+"-"+ch+".bmp",4);}
  goalOpen=false;world.goalCalling=1;world.goalChapter=2;
  // The ages (30 Dec 2026): every First People has six different pictures, and the player's own is seen to change.
  foreach(int f in FirstPeoples.All().ToList()){var seen=Enumerable.Range(0,6).Select(e=>Portrait(f,e)).ToList();Probe("ages: "+CivilisationCatalog.Leaders[f]+" has a picture for each age",seen.All(t=>t!=null&&t.width*4==t.height*3)&&seen.Distinct().Count()==6);}
  world.buildNotices.Clear();for(int age=1;age<6;age++){for(int k=0;k<TechnologyCatalog.Count;k++)if(TechnologyCatalog.Eras[k]<age)foreach(var nn in world.nations)nn.tech[k]=true;world.tech=world.nations[0].tech;world.buildNotices.Clear();yield return Frames(6);
   Probe("ages: the card shows the "+TechnologyCatalog.EraNames[age]+" ("+world.Era(0)+")",world.Era(0)==age&&AgeCardShown());yield return Shot(folder,"age-card-"+age+".bmp",10);
   if(age%2==1){detailsScreen="Civics";realmTab=0;yield return Frames(6);yield return Shot(folder,"age-state-"+age+".bmp",10);world.met[1]=true;diplomacyPartner=1;diplomacyDirect=true;detailsScreen="Diplomacy";yield return Frames(6);yield return Shot(folder,"age-court-"+age+".bmp",10);detailsScreen="";}
   {var ok=AgeCardRect;var at=wideMatrix.MultiplyPoint3x4(new Vector3(ok.xMax-54,ok.yMax-28,0));yield return ClickAt(at.x,at.y);}yield return Frames(4);Probe("ages: OK closes the card",!AgeCardShown());}
  // The leaders.
  world.turn=60;for(int o=1;o<4;o++)world.met[o]=true;world.Remember(1,0,MemoryKinds.TookTown,"Ashford");world.Remember(1,0,MemoryKinds.Gift,"");world.Remember(2,0,MemoryKinds.DeclaredWar,"");world.gold=300;world.nations[0].gold=300;
  var d=world.MakeDemand(1);if(d!=null&&world.NextRivalCall()==null)world.DemandCalls();Probe("leaders: a demand stands",d!=null);yield return Frames(10);Probe("leaders: it is put to the player",CallShown());yield return Shot(folder,"leader-demand.bmp",20);
  if(d!=null)world.AnswerDemand(d.id,false);
  for(int o=1;o<4;o++){diplomacyPartner=o;diplomacyDirect=true;detailsScreen="Diplomacy";yield return Frames(6);yield return Shot(folder,"court-"+o+".bmp",10);courtScroll.y=9999;yield return Frames(4);yield return Shot(folder,"court-low-"+o+".bmp",10);courtScroll.y=0;detailsScreen="";}
  Application.Quit();
 }
}
}
