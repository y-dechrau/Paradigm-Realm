using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// What is still waiting when the player ends the turn (owner brief, 6 Dec 2026). The End Turn button carries a count; pressing it
// (or Enter: the same path, RequestEndTurn) with something waiting opens a short list above the button instead of ending the turn.
// Each line goes to the thing it names: the research screen, the unit, the leader. "End turn anyway", or Enter again,
// ends the turn. Everything on the list is a reminder: nothing here holds the turn up. A choice of faith that is ready
// (SimpleFaith.cs) stands here too, for there are only four in a game. A line can be put aside for
// this turn with its x, and each kind of reminder can be switched off in Settings (kept on this computer, not in the save).
// A city that is making nothing is never listed and never holds up the turn (owner order, 29 Dec 2026).
// Units that are asleep, fortified, exploring, working or on a route are never listed: only World.UnitIdle ones with movement left.
public partial class RealmGame {
 sealed class TurnItem{public string key,text;public int kind,id;}// kind: 0 research, 1 unit, 3 leader, 4 faith (2 was a city making nothing)
 static readonly string[] RemindLabels={"no research chosen","units awaiting orders",null,"leaders awaiting an answer","a faith or teaching ready to choose"};
 static readonly bool?[] remind=new bool?[5];
 static bool Remind(int k){if(!remind[k].HasValue){try{remind[k]=PlayerPrefs.GetInt("RealmRemind"+k,1)!=0;}catch{remind[k]=true;}}return remind[k].Value;}
 static void SetRemind(int k,bool on){if(remind[k].HasValue&&remind[k].Value==on)return;remind[k]=on;try{PlayerPrefs.SetInt("RealmRemind"+k,on?1:0);}catch{}}
 bool endTurnList;float endTurnListAt,turnBusyAt=-10;const int TurnListRows=8;
 readonly HashSet<string> turnDismissed=new HashSet<string>();int turnDismissedTurn=-1;World turnDismissedWorld;
 List<TurnItem> turnItems;int turnItemsFrame=-1;
 // Worked out a few times a second at most; a click on the list works it out afresh at once.
 List<TurnItem> OutstandingActions(bool fresh=false){
  if(!fresh&&turnItems!=null&&Time.frameCount>=turnItemsFrame&&Time.frameCount-turnItemsFrame<6)return turnItems;
  turnItemsFrame=Time.frameCount;var list=new List<TurnItem>();turnItems=list;if(world==null||world.result!="")return list;
  if(turnDismissedWorld!=world||turnDismissedTurn!=world.turn){turnDismissed.Clear();turnDismissedWorld=world;turnDismissedTurn=world.turn;}
  Action<TurnItem> add=i=>{if(!turnDismissed.Contains(i.key))list.Add(i);};
  if(Remind(0)&&world.research<0&&world.AvailableTech(0).Count>0)add(new TurnItem{key="r",kind=0,text="Choose research: no technology is being studied"});
  if(Remind(4)&&world.FaithReady(0))add(new TurnItem{key="f",kind=4,text=world.OwnFaith(0)<0?"Your people are ready to choose a faith":"A new teaching is ready to choose"});
  if(Remind(3)){
   var asked=new HashSet<int>();
   if(world.offers!=null)foreach(var o in world.offers)if(o.to==0&&o.status==0&&o.from>0&&o.from<world.civCount&&asked.Add(o.from))add(new TurnItem{key="o"+o.id,kind=3,id=o.from,text=world.NationName(o.from)+": a proposal awaits your answer"});
   if(world.rivalCalls!=null)foreach(var c in world.rivalCalls)if(c.from>0&&c.from<world.civCount&&asked.Add(c.from))add(new TurnItem{key="l"+c.from,kind=3,id=c.from,text=world.NationName(c.from)+": their leader wishes to speak"});}
  if(Remind(1))foreach(var u in IdleUnits())add(new TurnItem{key="u"+u.id,kind=1,id=u.id,text=world.UnitName(u)+" awaiting orders: "+u.moves+" movement left"});
  return list;}
 // The one way a turn is ended by the player: the End Turn button and the Enter key both come here.
 void RequestEndTurn(){
  if(turnRunning||world==null||world.result!="")return;if(editorOn){status="Close the world editor (Ctrl+W) to end the turn.";return;}float now=Time.realtimeSinceStartup;
  // A held or doubled press does not end the next turn as well, nor confirm a list that has only just opened.
  if(now-turnBusyAt<.4f)return;
  if(!endTurnList){if(TutAllows("list")&&OutstandingActions(true).Count>0){endTurnList=true;endTurnListAt=now;return;}}
  else if(now-endTurnListAt<.35f)return;
  endTurnList=false;EndTurn();}
 bool EndTurnListShown(){return endTurnList&&world!=null&&world.result==""&&!turnRunning&&OutstandingActions().Count>0;}
 Rect EndTurnListRect{get{int n=OutstandingActions().Count,rows=Math.Min(TurnListRows,n);float h=52+rows*28+(n>rows?18:0)+42;return new Rect(EndTurnRect.xMax-348,EndTurnRect.y-6-h,348,h);}}
 // The count on the End Turn button, where "N idle" used to be.
 void DrawEndTurnCount(){
  int n=OutstandingActions().Count;if(n==0)return;var cap=new Rect(EndTurnRect.x+8,EndTurnRect.yMax-21,66,16);
  Fill(cap,new Color(.42f,.08f,.04f,.92f));var st=new GUIStyle(keyCapStyle){alignment=TextAnchor.MiddleCenter,clipping=TextClipping.Overflow,fontStyle=FontStyle.Bold};st.normal.textColor=new Color(1f,.92f,.7f);GUI.Label(cap,n+" waiting",st);}
 void GoToTurnItem(TurnItem i){
  endTurnList=false;turnItemsFrame=-1;
  if(i.kind==0){researchScreen=true;detailsScreen="";ResetMapGesture();GUI.FocusControl(null);GUIUtility.ExitGUI();}
  if(i.kind==4){detailsScreen="Religion";researchScreen=false;detailsScroll=Vector2.zero;ResetMapGesture();GUIUtility.ExitGUI();}
  if(i.kind==1){var u=world.units.Find(a=>a.id==i.id&&a.owner==0);if(u!=null){selected=u.id;cityId=-1;idleWatched=u.id;idleLast=new Vector2Int(u.x,u.y);viewRealm=world.RealmOf(u.x,u.y);Center();status=world.UnitName(u)+" is waiting for orders.";}GUIUtility.ExitGUI();}
  if(i.kind==3){diplomacyPartner=i.id;diplomacyChooser=false;diplomacyDiscuss=false;detailsScreen="Diplomacy";researchScreen=false;detailsScroll=Vector2.zero;ResetMapGesture();GUIUtility.ExitGUI();}}
 void DrawEndTurnList(){
  if(turnRunning){turnBusyAt=Time.realtimeSinceStartup;endTurnList=false;return;}
  if(endTurnList&&world!=null&&OutstandingActions().Count==0){endTurnList=false;status="Nothing is waiting now. End the turn when you are ready.";}
  if(!EndTurnListShown())return;
  var ev=Event.current;if(ev.type==EventType.KeyDown&&ev.keyCode==KeyCode.Escape){endTurnList=false;ev.Use();return;}
  var list=OutstandingActions();var r=EndTurnListRect;GUI.Box(r,"");Fill(new Rect(r.x,r.y,r.width,2),UiAccent);
  GUI.Label(new Rect(r.x+12,r.y+6,r.width-24,22),"Before the turn ends",hudCaption);
  GUI.Label(new Rect(r.x+12,r.y+28,r.width-24,18),"Reminders only. Click one to go to it, or x to leave it this turn.",new GUIStyle(hudSmall){fontSize=11,wordWrap=false,clipping=TextClipping.Overflow});
  int rows=Math.Min(TurnListRows,list.Count);float y=r.y+50;
  for(int k=0;k<rows;k++){var it=list[k];
   if(FitButton(new Rect(r.x+10,y,r.width-20-30,25),it.text))GoToTurnItem(it);
   if(GUI.Button(new Rect(r.xMax-10-26,y,26,25),new GUIContent("x","Leave this until next turn"),button)){turnDismissed.Add(it.key);turnItemsFrame=-1;GUIUtility.ExitGUI();}
   y+=28;}
  if(list.Count>rows){GUI.Label(new Rect(r.x+12,y,r.width-24,16),"and "+(list.Count-rows)+" more",new GUIStyle(hudSmall){fontSize=11,wordWrap=false});y+=18;}
  float bw=(r.width-26)/2;
  if(FitButton(new Rect(r.x+10,r.yMax-36,bw,28),"End turn anyway (Enter)")){endTurnList=false;EndTurn();GUIUtility.ExitGUI();}
  if(FitButton(new Rect(r.x+16+bw,r.yMax-36,bw,28),"Back to the map (Esc)")){endTurnList=false;GUIUtility.ExitGUI();}
 }
 // The Settings lines for the reminders.
 void DrawRemindSettings(){
  GUILayout.Label("Remind me before the turn ends of:",body);
  for(int k=0;k<RemindLabels.Length;k++)if(RemindLabels[k]!=null)SetRemind(k,GUILayout.Toggle(Remind(k),RemindLabels[k]));}
 // For checks and screenshots.
 internal List<string> OutstandingTexts(){return OutstandingActions(true).Select(i=>i.text).ToList();}
}
}
