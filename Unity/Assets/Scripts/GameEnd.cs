using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The end of a game, said plainly (owner report, 12 Dec 2026: "turn stuck, the End Turn has changed to transparent and user cannot
// interact with it"). The owner's game had been won on turn 87 by Concord (a victory since removed, see Victory.cs), but nothing on
// screen said so: the only sign was the status line, which the next hover overwrote, and an End Turn button that had faded.
//  - When a game is decided, a panel on the map says Victory or Defeat and how, with the turn.
//  - Keep playing: the outcome is written down (World.outcome, saved) and the game goes on for as long as the player likes. From
//    then on no victory, the player's or a rival's, ends it; only the fall of the player's civilisation does. A game that ended
//    because the player's civilisation fell cannot be played on.
//  - Look at the map hides the panel; the End Turn button then reads GAME DECIDED and brings the panel back.
// Older saves load with no outcome (the field is empty), so a save made at a finished game opens on this panel.
public partial class World {
 public string outcome="";public int outcomeTurn;
 public bool PlayedOn{get{return !string.IsNullOrEmpty(outcome);}}
 public bool PlayerFallen(){return !units.Any(u=>u.owner==0)&&!cities.Any(c=>c.owner==0);}
 public static bool IsWin(string text){return !string.IsNullOrEmpty(text)&&text.Contains("victory!");}
 public string PlayOnReason(){if(result=="")return "The game has not ended.";if(PlayerFallen())return "Your civilisation has fallen: there is nothing left to rule.";return "";}
 public bool PlayOn(){
  if(PlayOnReason()!="")return false;outcome=result;outcomeTurn=turn;result="";
  Note("The game was decided on turn "+turn+" ("+outcome+") and you chose to play on. No victory ends it now.");return true;}
}
public partial class RealmGame {
 bool gameEndHidden;World gameEndWorld;
 bool GameEnded(){return world!=null&&world.result!="";}
 bool GameEndOpen(){
  if(!GameEnded()){gameEndHidden=false;return false;}
  if(gameEndWorld!=world){gameEndWorld=world;gameEndHidden=false;}
  return !gameEndHidden&&!turnRunning&&!guide&&!confirmNew;}
 static readonly Color EndLoss=new Color(.8f,.3f,.24f);
 void DrawGameEnd(){
  GUI.enabled=true;Fill(FullCanvas,new Color(0,0,0,.55f));bool won=World.IsWin(world.result);string why=world.PlayOnReason();
  var box=new Rect(330,220,620,348);GUI.Box(box,"");Fill(new Rect(box.x+3,box.y+3,box.width-6,3),won?GlowGold:EndLoss);
  var head=new GUIStyle(title){alignment=TextAnchor.MiddleCenter,fontSize=34};head.normal.textColor=won?GlowGold:EndLoss;
  GUI.Label(new Rect(box.x+24,box.y+20,box.width-48,48),won?"Victory":"Defeat",head);
  GUI.Label(new Rect(box.x+36,box.y+76,box.width-72,62),world.result,new GUIStyle(body){wordWrap=true,alignment=TextAnchor.MiddleCenter,fontSize=17});
  GUI.Label(new Rect(box.x+36,box.y+140,box.width-72,22),"Decided on turn "+world.turn+".",new GUIStyle(small){alignment=TextAnchor.MiddleCenter});
  GUI.Label(new Rect(box.x+36,box.y+170,box.width-72,62),why==""?"You may keep playing this world for as long as you like. If you do, no victory ends the game from then on, yours or a rival's; only the fall of your civilisation.":why,new GUIStyle(small){wordWrap=true,alignment=TextAnchor.MiddleCenter});
  float bw=(box.width-72-18)/2,bx=box.x+36,by=box.y+244;
  bool was=GUI.enabled;GUI.enabled=why=="";
  if(FitButton(new Rect(bx,by,bw,36),"Keep playing")){if(world.PlayOn()){gameEndHidden=false;turnItemsFrame=-1;status="You play on. Turn "+world.turn+".";}GUI.enabled=was;GUIUtility.ExitGUI();}
  GUI.enabled=was;
  if(FitButton(new Rect(bx+bw+18,by,bw,36),"How it was decided")){gameEndHidden=true;legendsOpen=false;detailsScreen="Victory";detailsScroll=Vector2.zero;researchScreen=false;cityScreen=false;ResetMapGesture();GUIUtility.ExitGUI();}
  if(FitButton(new Rect(bx,by+44,bw,36),"Look at the map")){gameEndHidden=true;status="The game is decided. GAME DECIDED, where End Turn was, brings the choices back.";GUIUtility.ExitGUI();}
  if(FitButton(new Rect(bx+bw+18,by+44,bw,36),"Main menu")){gameEndHidden=false;if(tutorialGame)TutLeave(false);mainMenu=true;GUI.FocusControl(null);GUIUtility.ExitGUI();}
 }
 // Where End Turn is, once the game is decided: the way back to the choices.
 void DrawGameEndButton(){
  bool was=GUI.enabled;GUI.enabled=!turnRunning&&!guide&&!confirmNew;
  if(GUI.Button(EndTurnRect,"GAME DECIDED",endTurnStyle)){gameEndHidden=false;GUIUtility.ExitGUI();}
  GUI.enabled=was;}
}
}
