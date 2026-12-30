using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// A leader's face through the ages (owner, 30 Dec 2026: "Each one of these peoples picture should change to match the current
// technological age"). Each First People has a picture for each of the six ages: Look/leader-160 for the Dawn Age, leader-160-e1 to
// -e5 after it (Portrait, VisualOverhaul.cs). A rival's changes wherever it is drawn. Your own leader was never seen after the game
// began, so it now stands at the head of the State of the Realm, and a card shows the new picture when your people reach an age.
public partial class RealmGame {
 int loreAge=-1;World agedWorld;int agedEra;bool ageCard;
 Texture2D OwnFace(int era){int p=world.nations[0].portrait;return p<0?null:Portrait(p,era);}
 // Asked once a frame: has the age moved on, and does the leader look different in it?
 void WatchAge(){
  if(world==null||mainMenu||nameSetup||turnRunning||Event.current.type!=EventType.Layout)return;int now=world.Era(0);
  if(agedWorld!=world){agedWorld=world;agedEra=now;ageCard=false;return;}
  if(now<=agedEra){agedEra=now;return;}var before=OwnFace(agedEra);var face=OwnFace(now);agedEra=now;ageCard=face!=null&&(face!=before||FirstPeoples.Is(world.nations[0].civ,world.nations[0].portrait)/* the card also speaks of the edict: a missing picture must not silence it */);}
 bool AgeCardShown(){return ageCard&&!tutorialGame&&world!=null&&agedWorld==world&&world.result==""&&!NoticeShown()&&!CallShown();}
 Rect AgeCardRect{get{return new Rect(432+MidShift,170,420,232);}}
 void DrawAgeCard(){
  WatchAge();if(!AgeCardShown())return;var r=AgeCardRect;GUI.Box(r,"");Fill(new Rect(r.x,r.y,r.width,2),GlowGold);
  var face=OwnFace(world.Era(0));var pic=new Rect(r.x+16,r.y+16,150,200);Fill(new Rect(pic.x-2,pic.y-2,pic.width+4,pic.height+4),CourtGold);if(face!=null)DrawPortrait(pic,face);
  float x=pic.xMax+16,w=r.xMax-14-x;var n=world.nations[0];GUI.Label(new Rect(x,r.y+14,w,20),"A NEW AGE",hudCaption);
  var head=new GUIStyle(heading){fontSize=22,wordWrap=true};head.normal.textColor=GlowGold;string age=TechnologyCatalog.EraNames[world.Era(0)];float h=head.CalcHeight(new GUIContent(age),w);GUI.Label(new Rect(x,r.y+36,w,h),age,head);
  string words=(string.IsNullOrEmpty(n.leader)?"Your leader leads ":n.leader+" leads ")+(n.civ>=0?"the ":"")+world.NationName(0)+" into it. Choose an edict on the Research screen.";
  var st=new GUIStyle(small){wordWrap=true,fontSize=14,clipping=TextClipping.Overflow};var tr=new Rect(x,r.y+42+h,w,r.height-42-h-52);while(st.fontSize>9&&st.CalcHeight(new GUIContent(words),w)>tr.height)st.fontSize--;GUI.Label(tr,words,st);
  if(FitButton(new Rect(r.xMax-94,r.yMax-42,80,28),"OK")){ageCard=false;GUIUtility.ExitGUI();}}
 // The six pictures under the big one on the History and lore page; a press shows that age in full.
 void DrawAgeStrip(int civ,float x,float y,float width){
  int p=CivilisationCatalog.Portraits[civ];const int n=6;float w=(width-(n-1)*6)/n,h=w*4/3;
  for(int e=0;e<n;e++){var r=new Rect(x+e*(w+6),y,w,h);var t=Portrait(p,e);bool on=Mathf.Max(0,loreAge)==e;Fill(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),on?GlowGold:new Color(.36f,.3f,.2f));if(t!=null)DrawPortrait(r,t);if(GUI.Button(r,"",GUIStyle.none))loreAge=e;}
  var s=new GUIStyle(small){alignment=TextAnchor.UpperCenter};GUI.Label(new Rect(x,y+h+4,width,22),TechnologyCatalog.EraNames[Mathf.Max(0,loreAge)],s);}
}
}
