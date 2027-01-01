using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The way a unit would go and what it would cost, shown before the order is given (owner brief, 6 Dec 2026). Nothing here is a new
// rule: the path is World.Route, the one orders follow; each step's cost is World.StepCost, the one Move charges; and a step the
// unit cannot afford this turn waits for the next, exactly as Move refuses it. A tile the player has not discovered is counted as
// open ground (as Route itself counts it) and marked unknown, so the preview tells nothing the map does not.
public sealed class RouteLeg{public Tile tile;public int cost,turn,left,kind;public bool unknown;}// turn: 0 this turn, 1 the next...
public sealed class RoutePlanResult{public List<RouteLeg> legs=new List<RouteLeg>();public string problem="",note="";public bool unknown;
 public int Turns{get{return legs.Count==0?0:legs[legs.Count-1].turn;}} public int Left{get{return legs.Count==0?0:legs[legs.Count-1].left;}} public int Cost{get{int s=0;foreach(var l in legs)s+=l.cost;return s;}}}
public partial class World {
 public const int LegRoad=0,LegOpen=1,LegRough=2,LegIce=3,LegSea=4,LegUnknown=5,LegFord=6,LegTrail=7;
 public static string LegText(int kind,int cost){switch(kind){case LegRoad:return "road "+cost;case LegOpen:return "open ground "+cost;case LegRough:return "rough ground "+cost;case LegIce:return "ice "+cost;case LegSea:return "open water "+cost;case LegUnknown:return "unexplored, counted as "+cost;case LegFord:return "river ford "+cost+" (no road speed without bridges)";default:return "woodland trail "+cost+" (no road speed for soldiers)";}}
 public RoutePlanResult RoutePlan(Unit u,int x,int y){
  var plan=new RoutePlanResult();var goal=At(x,y);if(u==null||goal==null||!units.Contains(u)){plan.problem="That is beyond the edge of the world.";return plan;}
  if(u.x==goal.x&&u.y==goal.y)return plan;
  var known=nations[u.owner].known;var path=Route(u,goal.x,goal.y);
  if(path.Count==0){
   path=Route(u,goal.x,goal.y,true);
   if(path.Count==0){bool seen=known[goal.y*Width+goal.x];plan.problem=seen&&!Passable(u,goal,KnownTerrain(goal))?"A "+UnitNames[u.type]+" cannot cross "+LandName(KnownTerrain(goal),goal.x,goal.y)+".":"No way there is known.";return plan;}
   plan.note="Other units stand in the way for now.";}
  int max=MaxMoves(u),left=u.unfed?0:u.moves,turn=0,cx=u.x,cy=u.y;
  if(u.unfed)plan.note="No food: it cannot move until there is more.";
  foreach(var t in path){
   bool hidden=!known[t.y*Width+t.x];int cost=hidden?2:StepCost(u,cx,cy,t);
   if(cost>max){plan.legs.Clear();plan.problem="A "+UnitNames[u.type]+" has too little movement to cross "+LandName(t.terrain,t.x,t.y)+".";return plan;}
   if(left<cost){turn++;left=max;}
   left-=cost;var from=At(cx,cy);
   int kind=hidden?LegUnknown:IsNaval(u.type)?LegSea:t.terrain==14||t.terrain==15?LegIce:cost==1?LegRoad:from.road&&t.road&&FordsRiver(u.owner,from,t)?LegFord:from.road&&t.road?LegTrail:cost>2?LegRough:LegOpen;
   if(hidden)plan.unknown=true;
   plan.legs.Add(new RouteLeg{tile=t,cost=cost,turn=turn,left=left,kind=kind,unknown=hidden});cx=t.x;cy=t.y;}
  {string health=HushRouteText(u,plan.legs);if(health!="")plan.note=plan.note==""?health:plan.note+" "+health;}
  return plan;}
}
public partial class RealmGame {
 int previewX=-1,previewY=-1;RoutePlanResult previewPlan;long previewKey=-1;
 // Called from the map's input with the tile under the pointer, or -1.
 bool previewPinned;// screenshots hold the target still
 void SetRoutePreviewTarget(int x,int y){if(previewPinned)return;previewX=x;previewY=y;}
 bool RoutePreviewOn(Unit u){return u!=null&&previewX>=0&&(moveMode||dragging&&dragUnit==u.id)&&!roadMode&&!(u.x==previewX&&u.y==previewY)&&world.result==""&&!turnRunning&&!PromptOpen();}
 RoutePlanResult RoutePreviewPlan(Unit u){
  unchecked{long key=world.turn;key=key*31+u.id;key=key*31+u.x;key=key*31+u.y;key=key*31+previewX;key=key*31+previewY;key=key*31+u.moves;key=key*31+world.units.Count;if(key!=previewKey||previewPlan==null){previewKey=key;previewPlan=world.RoutePlan(u,previewX,previewY);}}
  return previewPlan;}
 static string TurnsText(int turns){return turns==0?"this turn":turns==1?"next turn":"in "+turns+" turns";}
 // The words on the plate beside the destination; also used by checks and screenshots.
 internal static string[] RoutePlateText(RoutePlanResult p,int maxMoves){
  if(p.problem!="")return new[]{"Cannot go there",p.problem};
  if(p.legs.Count==0)return new string[0];
  string first=p.unknown?(p.Turns==0?"Probably this turn":p.Turns==1?"Probably next turn":"About "+p.Turns+" turns"):"Arrives "+TurnsText(p.Turns);
  string second=p.unknown?"Part unexplored: an estimate.":p.Cost+" movement  ·  "+p.Left+" of "+maxMoves+" left";
  // Owner report, 7 Dec 2026: two short lines; each step's cost is already written on its tile.
  return p.note!=""?new[]{first,second,p.note}:new[]{first,second};}
 GUIStyle previewSmall,previewHead,previewNumber;
 void DrawRoutePreview(Unit u,float s)
 {
  if(!RoutePreviewOn(u))return;var plan=RoutePreviewPlan(u);
  if(previewSmall==null){previewSmall=new GUIStyle(small){wordWrap=true,fontSize=12,clipping=TextClipping.Overflow};previewSmall.normal.textColor=new Color(.95f,.9f,.78f);previewHead=new GUIStyle(previewSmall){fontSize=14,fontStyle=FontStyle.Bold,wordWrap=false};previewHead.normal.textColor=new Color(1f,.86f,.45f);previewNumber=new GUIStyle(small){fontSize=11,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,clipping=TextClipping.Overflow};previewNumber.normal.textColor=Color.white;}
  float ax,ay;float wide=(world.Hex?2:4)*(diamondView?isoWidth:tilePixels),step=Mathf.Max(5,6*s);
  var now=new Color(1f,.84f,.3f,.98f);var later=new Color(.72f,.86f,1f,.9f);var edge=new Color(.05f,.04f,.02f,.6f);
  if(plan.problem==""){
   // The line: gold for what can be walked this turn, pale blue for later turns, over a dark edge.
   for(int pass=0;pass<2;pass++){
    RouteAnchor(u.x,u.y,out ax,out ay);var at=new Vector2(ax,ay);float half=pass==0?4:2.5f;
    foreach(var l in plan.legs){
     RouteAnchor(l.tile.x,l.tile.y,out ax,out ay);var to=new Vector2(ax,ay);float length=(to-at).magnitude;var ink=pass==0?edge:l.turn==0?now:later;
     if(length<=wide&&length>0)for(float d=step/2;d<length;d+=step){var p=at+(to-at)*(d/length);Fill(new Rect(p.x-half,p.y-half,half*2,half*2),ink);}
     at=to;}}
   // Each step's cost on its tile (short journeys, and not when zoomed far out), and a numbered marker where each turn ends.
   bool costs=plan.legs.Count<=16&&wide>=60;
   for(int i=0;i<plan.legs.Count;i++){var l=plan.legs[i];bool last=i==plan.legs.Count-1,turnEnds=!last&&plan.legs[i+1].turn>l.turn;
    RouteAnchor(l.tile.x,l.tile.y,out ax,out ay);
    // The marker where each turn's walking ends says how many turns from now the unit stands there: "now", then +1, +2...
    if(turnEnds||last){string mark=l.turn==0?"now":"+"+l.turn;float mw=l.turn==0?34:l.turn>9?32:26;var disc=new Rect(ax-mw/2,ay-11,mw,22);Fill(disc,edge);Fill(new Rect(disc.x+2,disc.y+2,mw-4,18),l.turn==0?new Color(.62f,.42f,.08f,1f):new Color(.2f,.36f,.56f,1f));GUI.Label(disc,mark,previewNumber);}
    else if(costs){var tag=new Rect(ax-8,ay-8,16,16);Fill(tag,edge);GUI.Label(tag,l.unknown?"?":l.cost.ToString(),previewNumber);}}}
  else{RouteAnchor(previewX,previewY,out ax,out ay);var cross=new Rect(ax-11,ay-11,22,22);Fill(cross,edge);Fill(new Rect(cross.x+2,cross.y+2,18,18),new Color(.62f,.1f,.08f,1f));GUI.Label(cross,"X",previewNumber);}
  // The plate beside the destination.
  var lines=RoutePlateText(plan,world.MaxMoves(u));if(lines.Length==0)return;
  RouteAnchor(previewX,previewY,out ax,out ay);float w=plan.problem!=""||plan.note!=""?300:230,h=10;var heights=new float[lines.Length];
  for(int i=0;i<lines.Length;i++){heights[i]=i==0?20:Mathf.Ceil(previewSmall.CalcHeight(new GUIContent(lines[i]),w-20));h+=heights[i]+2;}
  var plate=new Rect(ax+18,ay-h-14,w,h+4);
  if(diamondView){if(plate.xMax>MapW-6)plate.x=ax-18-w;if(plate.x<6)plate.x=6;if(plate.y<50)plate.y=ay+18;if(plate.yMax>MapH-6)plate.y=MapH-6-plate.height;}
  Fill(plate,new Color(.07f,.055f,.035f,.94f));Fill(new Rect(plate.x,plate.y,plate.width,2),plan.problem!=""?new Color(.8f,.2f,.15f):new Color(.78f,.6f,.3f));
  float y=plate.y+6;for(int i=0;i<lines.Length;i++){GUI.Label(new Rect(plate.x+10,y,w-20,heights[i]),lines[i],i==0?previewHead:previewSmall);y+=heights[i]+2;}
 }
}
}
