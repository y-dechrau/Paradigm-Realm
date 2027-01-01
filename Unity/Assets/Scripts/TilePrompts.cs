using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Owner requests (31 Oct 2026): founding a city asks "Are you sure you want to settle here?", then for the city's name; and a
// click on your city's tile while your units stand on it asks whether you mean the city or one of the units.
public partial class RealmGame {
 int foundStage,foundUnit=-1;string foundName="",foundProblem="";
 bool tilePicker;int pickerX,pickerY;Vector2 pickerAt;
 bool PromptOpen(){return GameEndOpen()||StoryOpen()||GoalPageOpen()||MasteryPanelOpen()||gateScene!=null||gatePanel!=null||CampPanelOpen()||SitePanelOpen()||ValleyTalkOpen()||ComposeOpen()||DebtAdviserOpen()||foundStage>0||oldRoadUnit!=-1||HighwayAsking()||tilePicker||GuidePromptOpen()||lessonBook||(!tutorialGame&&tutorialOn&&tutorialStep==0&&!tutorialMinimised&&world!=null&&world.result=="");}
 void Found(){
  var u=Selected();string reason=world.FoundReason(u);
  if(u==null||reason!=""){status=reason==""?"Select a Settler first.":reason;return;}
  foundUnit=u.id;foundStage=1;foundProblem="";ResetMapGesture();
 }
 void DrawFoundPrompt(){
  var u=world.units.Find(a=>a.id==foundUnit);if(u==null||world.FoundReason(u)!=""){foundStage=0;return;}
  GUI.enabled=true;Fill(FullCanvas,new Color(0,0,0,.45f));var box=new Rect(420,280,440,foundStage==1?(world.OldRoadHere(world.At(u.x,u.y))?250:190):220);GUI.Box(box,"");
  GUILayout.BeginArea(new Rect(box.x+24,box.y+18,box.width-48,box.height-30));
  if(foundStage==1){
   GUILayout.Label("Are you sure you want to settle here?",heading);
   var t=world.At(u.x,u.y);GUILayout.Label(world.LandName(t.terrain,t.x,t.y)+". The Settler becomes the new city.",body);
   if(world.OldRoadHere(t))GUILayout.Label(world.OldRoadTold(0)+" The town will stand beside it and the road stays.",new GUIStyle(body){wordWrap=true});
   // A promise to leave this land unsettled (ValleyTalks.cs): shown so you can knowingly keep or break it.
   {string promise=world.KeepPromiseWarning(0,u.x,u.y);if(promise!="")GUILayout.Label(promise,new GUIStyle(body){normal={textColor=new Color(1f,.55f,.4f)},wordWrap=true});}
   GUILayout.Space(10);
   GUILayout.BeginHorizontal();if(FoundButton("Yes, settle here",box)){foundStage=2;foundName=world.NewCityName(0);foundProblem="";GUI.FocusControl(null);}if(Button("No")){foundStage=0;status="Settling cancelled.";}GUILayout.EndHorizontal();
  }else{
   GUILayout.Label("Name your city",heading);
   GUI.SetNextControlName("cityfound");foundName=GUILayout.TextField(foundName,32);GUI.FocusControl("cityfound");
   GUILayout.Label(foundProblem,small);GUILayout.Space(6);
   var e=Event.current;bool enter=e.type==EventType.KeyDown&&(e.keyCode==KeyCode.Return||e.keyCode==KeyCode.KeypadEnter);
   GUILayout.BeginHorizontal();
   if(FoundButton("Found city",box)||enter){foundProblem=world.CityNameProblem(foundName);if(foundProblem==""){var c=world.Found(u,foundName);foundStage=0;if(c!=null){OpenCity(c);status=c.name+" founded.";}/* owner request 1 Dec 2026: a new city opens its screen */else if(!world.units.Contains(u)){selected=-1;var far=OwnColonyAt(u.x,u.y);OpenColony(far);status=(far!=null?far.name:"Colony")+" founded. Click it on the map to open this page again.";}else status=world.ColonyGround(u)?world.ColonyReason(u):world.FoundReason(u);if(enter)e.Use();}}
   if(Button("Back"))foundStage=1;
   GUILayout.EndHorizontal();
  }
  GUILayout.EndArea();
 }
 // Arrow keys: on staggered maps up and down are straight north and south (two rows), left and right the next column;
 // on diagonal maps they keep their grid steps.
 Tile ArrowTarget(Unit u,int dx,int dy){if(world.Hex)return dy==0?world.At(u.x+dx,u.y):world.Step(u.x,u.y,dy>0?(dx>0?0:-1):(dx<0?0:1),dy);if(!world.Staggered)return world.At(u.x+dx,u.y+dy);return dy!=0?world.At(u.x,u.y+2*dy):world.At(u.x+dx,u.y);}
 // City or unit: one button for the city and one per unit on the tile, beside the pointer.
 float pickerOpened;
 void OpenTilePicker(int x,int y){tilePicker=true;pickerX=x;pickerY=y;pickerAt=Event.current.mousePosition;pickerOpened=Time.realtimeSinceStartup;}
 void DrawTilePicker(){
  var c=world.cities.Find(a=>a.owner==0&&a.x==pickerX&&a.y==pickerY);var own=world.units.Where(u=>u.owner==0&&u.x==pickerX&&u.y==pickerY).ToList();
  var far=c==null?OwnColonyAt(pickerX,pickerY):null;if(c==null&&own.Count==0){tilePicker=false;return;}
  // Each kind with two or more here can be taken together as one stack (owner request).
  var kinds=own.Where(u=>!World.IsNaval(u.type)).GroupBy(u=>u.type).Where(g=>g.Count()>=2&&g.Count()<own.Count).Select(g=>g.First()).ToList();
  GUI.enabled=true;int rows=(c!=null||far!=null?1:0)+own.Count+kinds.Count;var box=new Rect(Mathf.Min(pickerAt.x+12,MapW-270),Mathf.Min(pickerAt.y+12,800-(rows*34+44)),258,rows*34+44);
  var e=Event.current;
  // The second click of a double click lands here, because the first opened this chooser: it opens the city (owner request).
  if(e.type==EventType.MouseDown&&e.button==0&&(c!=null||far!=null)&&(e.clickCount==2||Time.realtimeSinceStartup-pickerOpened<.6f)&&!box.Contains(e.mousePosition)){int tx,ty;if(MapTileAt(e.mousePosition,out tx,out ty)&&tx==pickerX&&ty==pickerY){tilePicker=false;e.Use();if(c!=null)OpenCity(c);else OpenColony(far);return;}}
  if(e.type==EventType.MouseDown&&!box.Contains(e.mousePosition)){tilePicker=false;e.Use();return;}
  GUI.Box(box,"");GUI.Label(new Rect(box.x+12,box.y+6,box.width-24,22),"Select",heading);float y=box.y+34;
  if(c!=null){if(GUI.Button(new Rect(box.x+10,y,box.width-20,30),"City: "+c.name,button)){cityId=c.id;selected=-1;tilePicker=false;}y+=34;}
  if(far!=null){if(GUI.Button(new Rect(box.x+10,y,box.width-20,30),"Settlement: "+far.name,button))OpenColony(far);y+=34;}
  foreach(var first in kinds){int count=own.Count(a=>a.type==first.type);if(GUI.Button(new Rect(box.x+10,y,box.width-20,30),"All "+count+" "+World.UnitNames[first.type]+" units together",button)){world.JoinType(first);selected=first.id;cityId=-1;tilePicker=false;status="All the "+World.UnitNames[first.type]+" units here now move together.";}y+=34;}
  foreach(var u in own){if(GUI.Button(new Rect(box.x+10,y,box.width-20,30),world.UnitName(u)+" — "+world.Activity(u),button)){selected=u.id;cityId=-1;tilePicker=false;}y+=34;}
 }
}
}
namespace ParadigmRealm {
// Classic view geometry. Diagonal-layout maps keep square tiles; staggered maps (shape 2) draw each row as half-height
// tiles with odd rows half a tile to the east, so the classic view shows the same geography as the pixel-art view.
public partial class RealmGame {
 UnityEngine.Rect ClassicRect(int x,int y){return world.Staggered?new UnityEngine.Rect((x+(y&1)*.5f)*tilePixels,y*tilePixels*.5f,tilePixels,tilePixels*.5f):new UnityEngine.Rect(x*tilePixels,y*tilePixels,tilePixels,tilePixels);}
 float ClassicHeight(){return world.Staggered?world.Height*tilePixels*.5f+tilePixels*.5f:world.Height*tilePixels;}
 float ClassicRowHeight(){return world.Staggered?tilePixels*.5f:tilePixels;}
 bool ClassicPick(float px,float py,out int x,out int y){
  if(!world.Staggered){x=UnityEngine.Mathf.FloorToInt(px/tilePixels);y=UnityEngine.Mathf.FloorToInt(py/tilePixels);}
  else{y=UnityEngine.Mathf.FloorToInt(py/(tilePixels*.5f));x=UnityEngine.Mathf.FloorToInt(px/tilePixels-(y&1)*.5f);}
  var t=world.At(x,y);if(t==null)return false;x=t.x;y=t.y;return true;}
}
}
namespace ParadigmRealm {
public partial class RealmGame {
 void OrderRoad(Unit u,int x,int y){if(roadHigh){var way=RoadCourseTo(u,x,y);roadMode=false;roadBends.Clear();status=PlaceHighway(u,x,y,way);return;}status=world.RoadRoute(u,x,y);}
 // R: the first press arms road mode (then right-drag to a destination builds a road all the way); a second press, or R
 // with no drag, builds a road on the worker's own tile.
void RoadKey(Unit u){
  if(u==null||u.type!=1){status="Select a worker to build roads.";return;}
  // In a town the order lays the road that joins the town (owner, 21 Dec 2026; CaravanRoads.cs); with none to lay, plot one by hand.
  if(!roadMode&&world.WorkerInCity(u)&&world.TownRoadReason(u)==""){status=world.OrderTownRoad(u);townRoadKey=-1;return;}
  if(!roadMode){string missing=world.JobTechMissing(u.owner,1);if(missing!=""){status=missing;return;}roadMode=true;roadHigh=false;roadBends.Clear();status="Plot the road: click where it should go. Shift-click adds a bend."+(world.HighwayTechMissing(u.owner)==""?" H makes it a highway.":"");return;}
  roadMode=false;roadBends.Clear();if(roadHigh){status=HighwayHereNow(u);return;}string reason=world.WorkerTeam(u).Select(m=>world.JobReason(m,1)).FirstOrDefault(s=>s!="")??"";world.EndConnectOrder(u);status=world.StartJob(u,1)?"Building a road here.":reason;
 }
}
}
