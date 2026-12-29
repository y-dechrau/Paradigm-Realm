using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The goal card under the research card (RealmGoals.cs): the chapter, the next goal and Show, which moves the map there or opens the
// page where it is done. A click on the card opens the whole chapter. While a lesson is open (it stands to the right of x 384) the card is narrow and says only the next goal; a click on it is Show. The page that
// closes a chapter opens between turns, like the opening page.
public partial class RealmGame {
 bool goalOpen;float goalChecked;Rect goalShow;Vector2 goalButton;
 bool GoalsShown(){return world!=null&&world.goalsOn&&!tutorialGame&&world.result==""&&viewRealm==0&&(world.NextGoal()!=null||world.GoalsWaiting);}
 bool GoalPageOpen(){return world!=null&&world.goalsOn&&world.goalPage>0&&!tutorialGame&&!mainMenu&&!turnRunning&&!StoryOpen()&&world.result=="";}
 bool GoalSmall(){return TutorialShown()||tutorialOn&&tutorialStep>=0&&tutorialStep<2;}
 string GoalCount(RealmGoal g){int need=g.Need(world),have=Mathf.Min(need,g.Have(world));return world.GoalDone(g.Id)?"done":need>1?have+" of "+need:"";}
 string GoalWords(RealmGoal g){string n=GoalCount(g);return g.Text+(n==""?"":" ("+n+")");}
 GUIStyle GoalText(){return new GUIStyle(hudSmall){fontSize=13,wordWrap=true,clipping=TextClipping.Overflow,alignment=TextAnchor.UpperLeft};}
 float GoalLine(RealmGoal g,bool full){var s=GoalText();return s.CalcHeight(new GUIContent(full||world.GoalDone(g.Id)?g.Text:GoalWords(g)),196)+(full?new GUIStyle(s){fontSize=12}.CalcHeight(new GUIContent(g.How),256)+(GoalCount(g)==""?2:18):0);}
 Rect GoalCard(){float h;var g=world.NextGoal();if(GoalSmall())return new Rect(ResearchCard.x,ResearchCard.yMax+4,204,g==null?48:Mathf.Ceil(30+GoalText().CalcHeight(new GUIContent(GoalWords(g)),180)));if(g==null)h=48;else if(!goalOpen)h=28+GoalLine(g,false)+8;else{h=28;foreach(var a in world.GoalsNow())h+=GoalLine(a,!world.GoalDone(a.Id))+6;h+=4;}return new Rect(ResearchCard.x,ResearchCard.yMax+4,ResearchCard.width,Mathf.Max(44,Mathf.Ceil(h)));}
 void AddGoalRect(List<Rect> into){if(GoalsShown())into.Add(GoalCard());}
 void GoalClock(){if(world==null||!world.goalsOn||turnRunning||tutorialGame||mainMenu)return;if(Event.current.type!=EventType.Layout||Time.realtimeSinceStartup-goalChecked<.6f)return;goalChecked=Time.realtimeSinceStartup;world.CheckGoals();}
 void ShowGoal(RealmGoal g){
  var t=g.Where==null?null:g.Where(world);if(g.Screen!=""&&(t==null||g.Screen=="Research"||g.Screen=="Diplomacy")){if(g.Screen=="Diplomacy"&&MetRivals().Count==0){status="You have met nobody yet. Send a Scout beyond your borders.";return;}OpenRailScreen(g.Screen);return;}
  if(t==null){status=g.How;return;}
  FocusTile(t.x,t.y);var town=world.cities.Find(c=>c.owner==0&&c.x==t.x&&c.y==t.y);var mine=world.units.Find(u=>u.owner==0&&u.x==t.x&&u.y==t.y&&(g.Where(world)==t)&&u.type<=3);
  if(g.Screen=="Cities"&&town!=null){cityId=town.id;selected=-1;}else if(mine!=null&&town==null){selected=mine.id;cityId=-1;}status=g.How;}
 void DrawGoals(){
  GoalClock();if(!GoalsShown())return;var r=GoalCard();var g=world.NextGoal();
  if(g==null){if(GUI.Button(r,"")&&world.GoalsWaiting)world.goalPage=1;GUI.Label(new Rect(r.x+12,r.y+4,r.width-24,20),"WHAT ARE YOUR PEOPLE FOR?",hudCaption);GUI.Label(new Rect(r.x+12,r.y+24,r.width-24,20),"Choose their calling",hudSmall);return;}
  // Show lies on the card: it takes the click first.
  goalShow=new Rect(r.xMax-66,r.y+24,56,22);goalButton=GUI.matrix.MultiplyPoint3x4(goalShow.center);
  if(GoalSmall()){if(GUI.Button(r,"")){ShowGoal(g);return;}FitLabel(new Rect(r.x+12,r.y+4,r.width-24,18),"YOUR NEXT GOAL",hudCaption);GUI.Label(new Rect(r.x+12,r.y+24,180,80),GoalWords(g),GoalText());return;}
  float y=r.y+26;var shows=new List<KeyValuePair<Rect,RealmGoal>>();if(goalOpen)foreach(var a in world.GoalsNow()){bool d=world.GoalDone(a.Id);if(!d)shows.Add(new KeyValuePair<Rect,RealmGoal>(new Rect(r.xMax-66,y,56,22),a));y+=GoalLine(a,!d)+6;}else shows.Add(new KeyValuePair<Rect,RealmGoal>(goalShow,g));
  foreach(var s in shows)if(Event.current.type==EventType.MouseDown&&GUI.enabled&&s.Key.Contains(Event.current.mousePosition)){Event.current.Use();ShowGoal(s.Value);return;}
  bool click=GUI.Button(r,"");int done=world.GoalsNow().Count(a=>world.GoalDone(a.Id));
  FitLabel(new Rect(r.x+12,r.y+4,r.width-76,18),GoalBook.ChapterName(world.goalCalling,world.goalChapter).ToUpper(),hudCaption);
  var right=new GUIStyle(hudSmall){alignment=TextAnchor.UpperRight,wordWrap=false};GUI.Label(new Rect(r.xMax-74,r.y+5,64,18),done+" of 3 "+(goalOpen?"▴":"▾"),right);
  var text=GoalText();y=r.y+26;
  if(goalOpen){foreach(var a in world.GoalsNow()){bool d=world.GoalDone(a.Id);GoalRow(r,y,a,d,text);if(!d){var how=new GUIStyle(text){fontSize=12};how.normal.textColor=new Color(.72f,.75f,.8f);float top=text.CalcHeight(new GUIContent(a.Text),196);string n=GoalCount(a);GUI.Label(new Rect(r.x+32,y+top,256,60),a.How,how);if(n!=""){GUI.Label(new Rect(r.x+32,y+top+how.CalcHeight(new GUIContent(a.How),256),256,18),n,new GUIStyle(how){fontStyle=FontStyle.Bold});}}y+=GoalLine(a,!d)+6;}}
  else GoalRow(r,y,g,false,text);
  foreach(var s in shows){bool over=s.Key.Contains(Event.current.mousePosition)&&GUI.enabled;DrawButtonFace(s.Key,over);GUI.Label(s.Key,"Show",hudCentre);}
  if(click)goalOpen=!goalOpen;
 }
 // One goal: a gold square, or a tick once reached, and its words.
 void GoalRow(Rect r,float y,RealmGoal g,bool done,GUIStyle text){
  var box=new Rect(r.x+13,y+3,10,10);Fill(box,GlowGold);if(!done)Fill(new Rect(box.x+2,box.y+2,6,6),UiTrough);
  var s=new GUIStyle(text);if(done)s.normal.textColor=new Color(.62f,.66f,.7f);string n=goalOpen?"":GoalCount(g);
  GUI.Label(new Rect(r.x+32,y,196,80),g.Text+(n==""||done?"":" ("+n+")"),s);}
 void DrawGoalPage(){
  GUI.enabled=true;Fill(FullCanvas,new Color(0,0,0,.72f));int chapter=world.goalPage;bool ask=world.GoalsWaiting,last=chapter>=GoalBook.Last;string gift=!last&&!ask&&world.goalCalling>0?"\n"+World.CallingGift(world.goalCalling,world.CallingLevel)+" from now on.":"";
  var text=new GUIStyle(body){wordWrap=true,fontSize=17,clipping=TextClipping.Overflow};const float w=680;string story=GoalBook.End(world.goalCalling,chapter);float h=text.CalcHeight(new GUIContent(story),w-88);
  string next=last?"Your people have done what they set out to do. How the world ends is still open: the Victory page shows the ways.":ask?"":"Next: "+GoalBook.ChapterName(world.goalCalling,world.goalChapter)+gift;float nh=next==""?0:text.CalcHeight(new GUIContent(next),w-88)+14;
  float full=94+h+18+nh+(ask?3*98+16:66);var card=new Rect(640-w/2,Mathf.Max(20,400-full/2),w,full);DrawGuideFrame(card);
  var head=new GUIStyle(title){alignment=TextAnchor.MiddleCenter,fontSize=28,wordWrap=false,clipping=TextClipping.Overflow};head.normal.textColor=GlowGold;GUI.Label(new Rect(card.x+30,card.y+26,w-60,42),GoalBook.ChapterName(world.goalCalling,chapter),head);
  float y=card.y+84;GUI.Label(new Rect(card.x+44,y,w-88,h),story,text);y+=h+18;
  if(next!=""){var ns=new GUIStyle(text){alignment=TextAnchor.UpperCenter};ns.normal.textColor=GlowGold;GUI.Label(new Rect(card.x+44,y,w-88,nh),next,ns);y+=nh;}
  if(ask){for(int k=1;k<=3;k++){var b=new Rect(card.x+40,y,w-80,90);bool over=b.Contains(Event.current.mousePosition);GUI.Box(b,"");if(over){Fill(new Rect(b.x+4,b.y+4,b.width-8,b.height-8),new Color(1f,.85f,.45f,.12f));GlowBorder(b,GlowGold);}
    var name=new GUIStyle(heading){fontSize=20,alignment=TextAnchor.MiddleLeft,wordWrap=false,clipping=TextClipping.Overflow};name.normal.textColor=GlowGold;GUI.Label(new Rect(b.x+22,b.y,130,b.height),GoalBook.Callings[k],name);
    GUI.Label(new Rect(b.x+160,b.y+6,b.width-180,b.height-12),GoalBook.CallingWords[k]+"\n"+World.CallingGift(k,1)+", and more with every chapter.",new GUIStyle(text){fontSize=15,alignment=TextAnchor.MiddleLeft});
    if(k==1)goalButton=GUI.matrix.MultiplyPoint3x4(b.center);if(GUI.Button(b,"",GUIStyle.none)){world.ChooseCalling(k);goalOpen=true;GUIUtility.ExitGUI();}y+=98;}}
  else{var go=new Rect(card.center.x-110,card.yMax-58,220,38);goalButton=GUI.matrix.MultiplyPoint3x4(go.center);if(FitButton(go,last?"Close":"Go on")){world.CloseGoalPage();goalOpen=!last;GUIUtility.ExitGUI();}}
 }
}
}
