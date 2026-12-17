using System;
using UnityEngine;
namespace ParadigmRealm {
// While a turn runs (owner, 17 Dec 2026: "Cut the redrawing"). The map and the interface used to be drawn afresh between all the slices
// of a turn, some fifty times in a late one, a third of the wait. Now, once a turn has lasted a tenth of a second, one picture is taken of
// the screen and shown until the turn is over, with the progress bar alive on End Turn. A press, the wheel, a key or a pan brings the moving
// map back at once; when it has been left alone for a moment a new picture is taken. What moved in the meantime is played when the turn ends.
// Drawing only: the rules run the same steps in the same order. Off in development shots (TurnProbe switches it on).
public partial class RealmGame {
 const float StillAfter=.1f,StillRest=.4f;const long StillSliceMs=45;
 Texture2D still;bool stillReady,stillOn;float stillLiveUntil,turnBegan;internal bool stillInTests;internal int stillFrames,stillsTaken;
 void StillTurnBegan(){turnBegan=Time.realtimeSinceStartup;stillLiveUntil=0;stillReady=false;stillOn=false;}
 bool StillAllowed(){return (!devRun||stillInTests)&&!cityScreen&&!researchScreen&&detailsScreen==""&&!pauseMenu&&!mainMenu&&gateScene==null;}
 bool StillFits(){return still!=null&&still.width==Screen.width&&still.height==Screen.height;}
 // The moving map again, for as long as the player is doing something with it.
 void StillLive(){stillLiveUntil=Time.realtimeSinceStartup+StillRest;stillReady=false;}
 // Once a frame. The press that ended the turn may still be held, so only a new press counts, and then for as long as it lasts.
 void StillWatch(){if(!turnRunning)return;if(lastDrift!=Vector2.zero||Input.anyKeyDown||Input.mouseScrollDelta!=Vector2.zero||Input.anyKey&&Time.realtimeSinceStartup<stillLiveUntil)StillLive();}
 bool StillWanted(){float now=Time.realtimeSinceStartup;return !stillReady&&now-turnBegan>=StillAfter&&now>=stillLiveUntil&&StillAllowed();}
 // Called at the end of a frame drawn in full.
 void TakeStill()
 {
  if(!StillWanted())return;if(!StillFits()){if(still!=null)Destroy(still);still=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};}
  var active=RenderTexture.active;RenderTexture.active=null;still.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);still.Apply(false);RenderTexture.active=active;stillReady=true;stillsTaken++;
 }
 // True when the picture stands in for this pass. Chosen when Unity lays the screen out, so that its other passes agree. A press or the wheel
 // is seen by StillWatch earlier in the same frame, so it already finds the real screen and is never lost.
 bool DrawStill()
 {
  var kind=Event.current.type;if(kind==EventType.Layout)stillOn=turnRunning&&stillReady&&StillFits()&&StillAllowed();
  if(!turnRunning)stillOn=false;if(!stillOn)return false;if(kind!=EventType.Repaint)return true;
  var old=GUI.matrix;var ink=GUI.color;bool on=GUI.enabled;GUI.enabled=true;GUI.color=Color.white;GUI.matrix=Matrix4x4.identity;GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),still,ScaleMode.StretchToFill,false);GUI.matrix=wideMatrix;DrawTurnBar();GUI.matrix=old;GUI.color=ink;GUI.enabled=on;stillFrames++;
  // Steps are gathered as they come (the log has an end), but their playing waits: the clock is held.
  glideClock=Time.realtimeSinceStartup;UpdateGlides();return true;
 }
 void DrawTurnBar(){EraBar(new Rect(EndTurnRect.x+12,EndTurnRect.y+32,EndTurnRect.width-24,10),Mathf.Min(turnStep,world.civCount)/(float)Math.Max(1,world.civCount));}
}
}
