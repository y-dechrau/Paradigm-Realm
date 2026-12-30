using System;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// The mini-map's "Ruins & landmarks" view (owner request, 29 Dec 2026: "there should be another option here to find old world ruins,
// gates etc"). On dimmed land: the works of the old world and the relic sites of other worlds as squares, the gateways and strange
// landmarks as diamonds, and the ancient highways as pale lines. The marks lie over the cities, so none is hidden under one, and the
// pointer over a mark names it. Only what you have found: a place nobody of yours has seen is neither drawn nor counted, each is
// called what your people call it, the word gateway waits until one has been explained, and whether a place has been searched is told
// only while it is in sight, as on the tile card.
public class FoundPlace{public Tile tile;public int kind;public bool spent;/* a place in sight with nothing left to search */}
public partial class World {
 public const int PlaceOld=0,PlaceRelic=1,PlaceLandmark=2,PlaceOpenGate=3;
 // Everything of the kind the player has found in one world.
 public List<FoundPlace> FoundPlaces(int realm){
  var all=new List<FoundPlace>();
  for(int i=0;i<tiles.Length;i++){var t=tiles[i];if(t.realm!=realm)continue;
   if(t.gateLink>0){if(realm==0?gatesFound!=null&&gatesFound.Contains(i):t.seen)all.Add(new FoundPlace{tile=t,kind=GateOpen(t)?PlaceOpenGate:PlaceLandmark});}
   else if(!t.seen)continue;
   else if(OldWorld.Is(t.oldSite))all.Add(new FoundPlace{tile=t,kind=PlaceOld,spent=!t.ruin&&!t.oldDepths&&Visible(t.x,t.y)});
   else if(t.ruin)all.Add(new FoundPlace{tile=t,kind=PlaceRelic});}
  return all;}
 // What the player's people call it; the long form adds what is left to do there.
 public string PlaceTold(FoundPlace p,bool full){
  if(p.kind==PlaceOld)return OldSiteText(p.tile,full&&Visible(p.tile.x,p.tile.y));if(p.kind==PlaceRelic)return "Relic site";
  if(p.tile.realm!=0)return GateName(p.tile);return LandmarkTitle(0,p.tile);}
}
public partial class RealmGame {
 const int ResourcesLayer=6,PlacesLayer=7;List<FoundPlace> miniPlaces=new List<FoundPlace>();World placesWorld;int placesRealm=-1,placesTurn=-1;float placesBuilt=-99;bool placesWays;
 static readonly Color InkOld=new Color(.93f,.5f,.95f),InkOldSpent=new Color(.52f,.32f,.55f),InkRelic=new Color(1f,.6f,.3f),InkLandmark=new Color(1f,.82f,.25f),InkOpenGate=new Color(.5f,.9f,1f),InkOldWay=new Color(.86f,.86f,.8f);
 static Color PlaceInk(FoundPlace p){return p.kind==World.PlaceOpenGate?InkOpenGate:p.kind==World.PlaceLandmark?InkLandmark:p.kind==World.PlaceRelic?InkRelic:p.spent?InkOldSpent:InkOld;}
 void PlacesRefresh(){
  float now=Time.realtimeSinceStartup;if(placesWorld==world&&placesRealm==viewRealm&&placesTurn==world.turn&&now-placesBuilt<1f)return;
  placesWorld=world;placesRealm=viewRealm;placesTurn=world.turn;placesBuilt=now;miniPlaces=world.FoundPlaces(viewRealm);placesWays=false;foreach(var t in world.tiles)if(t.oldWay>0&&t.seen&&t.realm==viewRealm){placesWays=true;break;}}
 void DrawMiniPlaces(Rect drawn,Rect seen){
  PlacesRefresh();var dark=new Color(0,0,0,.9f);
  foreach(var p in miniPlaces){var at=MiniPoint(drawn,p.tile.x,p.tile.y);if(!seen.Contains(at))continue;bool gate=p.kind>=World.PlaceLandmark;string mark=gate?"diamond":"square";float size=gate?10:p.spent?6:7.5f;Mark(mark,at,size+3,dark);Mark(mark,at,size,PlaceInk(p));}}
 // The pointer over a mark: its name and what is left there, or the name alone where both do not fit.
 string MiniPlaceTip(string land,Rect drawn,Vector2 m,GUIStyle st){
  PlacesRefresh();float best=64;FoundPlace near=null;foreach(var p in miniPlaces){float d=(MiniPoint(drawn,p.tile.x,p.tile.y)-m).sqrMagnitude;if(d<best){best=d;near=p;}}
  if(near==null)return land;string full=world.PlaceTold(near,true);return st.CalcSize(new GUIContent(full)).x<=MiniMap.width-14?full:world.PlaceTold(near,false);}
 void PlaceKeyRows(List<KeyValuePair<Color,string>> rows){
  PlacesRefresh();var count=new int[4];int spent=0,told=0;foreach(var p in miniPlaces){count[p.kind]++;if(p.spent)spent++;if(p.kind==World.PlaceLandmark&&world.GateExplained(0,p.tile))told++;}
  Action<int,Color,string> row=(n,ink,what)=>{if(n>0)rows.Add(new KeyValuePair<Color,string>(ink,what+" ("+n+")"));};
  row(count[World.PlaceOld]-spent,InkOld,"Places of the old world");row(spent,InkOldSpent,"The same, with nothing left to search");row(count[World.PlaceRelic],InkRelic,"Relic sites");
  row(told,InkLandmark,"Gateways, shut");row(count[World.PlaceLandmark]-told,InkLandmark,"Strange landmarks");row(count[World.PlaceOpenGate],InkOpenGate,"Open gateways");
  if(placesWays)rows.Add(new KeyValuePair<Color,string>(InkOldWay,"Ancient highways: +"+World.OldRoadBonus+" movement"));if(rows.Count==0)rows.Add(new KeyValuePair<Color,string>(MiniUnknown,"Nothing found yet: send out a Scout"));}
}
}
