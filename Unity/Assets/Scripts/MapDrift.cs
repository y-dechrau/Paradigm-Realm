using System;
using UnityEngine;
namespace ParadigmRealm {
// Moving the map by the keyboard and by the screen's edge (owner request, 12 Dec 2026): "using the arrow keys should enable the user
// to navigate around the map, if the user moves the cursor close to the edge of the screen the map moves in that direction".
//  - The arrow keys move the map, smoothly for as long as they are held. They no longer step the chosen unit: units are sent by
//    right-click, and a stray arrow press used to walk a unit off by accident. W, A, S and D still move the map as before.
//  - Holding the pointer against an edge of the game's window moves the map that way after a short pause (so reaching for the top
//    bar, the left menu or End Turn does not jerk it), in both directions at a corner. It needs the window to have the keyboard,
//    the pointer inside it and no mouse button held, and it is off in automated runs. Settings can switch it off.
//  - With the whole globe on show the arrow keys spin it.
// It runs once a frame from Update, under the same conditions as the map's other input: never over a full screen, a menu or a
// prompt that waits for an answer, and never while a name is being typed.
public partial class RealmGame {
 public const float DriftSpeed=820f;      // canvas units a second (the canvas is 800 tall)
 public const int EdgeBand=6;             // screen pixels from the window's edge
 public const float EdgeDwell=.18f;       // seconds the pointer must rest on the edge first
 static bool? edgeScroll;
 bool EdgeScroll{get{if(!edgeScroll.HasValue){try{edgeScroll=PlayerPrefs.GetInt("RealmEdgeScroll",1)!=0;}catch{edgeScroll=true;}}return edgeScroll.Value;}set{if(edgeScroll.HasValue&&edgeScroll.Value==value)return;edgeScroll=value;try{PlayerPrefs.SetInt("RealmEdgeScroll",value?1:0);}catch{}}}
 // Set while the interface is drawn: a text field has the keyboard, so the arrows belong to it.
 bool keysToText;float edgeSince=-1;
 // For checks: what the last frame's drift was (canvas units), and a pointer place to use instead of the real one.
 internal Vector2 lastDrift;internal Vector2? driftPointer;internal Vector2? driftKeys;
 bool MapTakesDrift(){
  if(world==null||mainMenu||nameSetup||loadScreen||pauseMenu||guide||confirmNew||pendingUnit!=-1||cityScreen||researchScreen||detailsScreen!=""||artGallery||spriteCompare||galleryGround!=null)return false;
  return !PromptOpen()&&!keysToText;}
 // Which way the pointer pushes: -1, 0 or 1 on each axis (x east, y south), from a place in screen pixels counted from the top left.
 public static Vector2 EdgePush(Vector2 at,float width,float height,int band){
  if(at.x<0||at.y<0||at.x>=width||at.y>=height)return Vector2.zero;
  return new Vector2(at.x<band?-1:at.x>=width-band?1:0,at.y<band?-1:at.y>=height-band?1:0);}
 void MapDrift(){
  lastDrift=Vector2.zero;if(!MapTakesDrift()){edgeSince=-1;return;}
  Vector2 push=Vector2.zero;
  if(driftKeys.HasValue)push=driftKeys.Value;
  else if(Application.isFocused&&!Input.GetKey(KeyCode.LeftControl)&&!Input.GetKey(KeyCode.RightControl)&&!Input.GetKey(KeyCode.LeftAlt)&&!Input.GetKey(KeyCode.RightAlt)&&!Input.GetKey(KeyCode.LeftCommand)&&!Input.GetKey(KeyCode.RightCommand)){
   if(Input.GetKey(KeyCode.LeftArrow))push.x-=1;if(Input.GetKey(KeyCode.RightArrow))push.x+=1;if(Input.GetKey(KeyCode.UpArrow))push.y-=1;if(Input.GetKey(KeyCode.DownArrow))push.y+=1;}
  // The screen's edge. A test gives its own pointer; otherwise the real one, and only in real play.
  Vector2 edge=Vector2.zero;
  if(driftPointer.HasValue)edge=EdgePush(driftPointer.Value,Screen.width,Screen.height,EdgeBand);
  else if(EdgeScroll&&!devRun&&Application.isFocused&&!Input.GetMouseButton(0)&&!Input.GetMouseButton(1)&&!Input.GetMouseButton(2)){var m=Input.mousePosition;edge=EdgePush(new Vector2(m.x,Screen.height-1-m.y),Screen.width,Screen.height,EdgeBand);}
  if(edge==Vector2.zero)edgeSince=-1;
  else{if(edgeSince<0)edgeSince=Time.unscaledTime;if(driftPointer.HasValue||Time.unscaledTime-edgeSince>=EdgeDwell)push+=edge;}
  push.x=Mathf.Clamp(push.x,-1,1);push.y=Mathf.Clamp(push.y,-1,1);if(push==Vector2.zero)return;if(push.x!=0&&push.y!=0)push*=.7071f;   // a diagonal is no faster than a straight push
  float dt=Mathf.Min(Time.unscaledDeltaTime,.05f);
  if(globeZoom){globeLon+=push.x*1.6f*dt;globeLat=Mathf.Clamp(globeLat-push.y*1.2f*dt,-1.2f,1.2f);lastDrift=push;return;}
  var move=push*DriftSpeed*dt;lastDrift=move;
  if(diamondView){IsoPan(move.x,move.y);ClampCamera();}else{mapScroll+=move;ClampMapScroll();}
 }
}
}
