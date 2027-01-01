using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The mini-map, redrawn after Stellaris's galaxy map (owner request, 25 Nov 2026: "needs to be clearer"). Dark, quiet ground; each
// civilisation's land one flat field of its colour with a bright, rounded border and a thin dark line outside it; unexplored land near
// black; coasts a fine pale line. Cities are crisp dots drawn over the picture at their own size on screen, capitals stars, gateways
// you have found gold diamonds, and a gateway you have only heard of a gold arrow from your capital pointing the way. The other layers
// use the same shapes with their own colours. Each tile is a point on the map's real rows, and every pixel belongs to the group of
// tiles that outweighs the others round it, which is what rounds the borders. The atlas texture (one pixel a tile) is still used by
// the globe and the atlas screen.
public partial class RealmGame {
 internal static readonly Color MiniUnknown=new Color(.016f,.024f,.043f),MiniSea=new Color(.045f,.075f,.14f),MiniLand=new Color(.2f,.225f,.25f),MiniCoast=new Color(.36f,.44f,.54f);
 // Rows as tall as they are on the map: the share of a tile's width.
 float MiniRowShare(){return world.Hex?PixelArt.HR/(float)PixelArt.HW:world.Staggered?.25f:1f;}
 float MiniShift(int y){return world.Rows&&(y&1)!=0?.5f:0f;}
 // How it is painted, and when: MiniMapPaint.cs.
 // On the Diplomacy, Religion and other layers the border keeps the colour the layer gives that people.
 Color BorderInk(int owner){return MiniLayer==4?DiplomacyInk(owner):NationInk(owner);}
 Color MiniTileColour(int cell,Tile t,bool water){
  Color c;int shown=world.ShownTerrain(world.tiles[cell],t.terrain);
  if(MiniLayer==0){c=water?Color.Lerp(AtlasColour(shown),MiniSea,.45f):Color.Lerp(LandInk(t),Color.black,.06f);if(t.owner>=0)c=Color.Lerp(c,NationInk(t.owner),.3f);c.a=1;return c;}
  if(MiniLayer==1){if(t.owner>=0){c=Color.Lerp(MiniUnknown,NationInk(t.owner),.66f);c.a=1;return c;}if(water)return MiniSea;
   // Unclaimed land is one quiet field; only polar ice stands out a little.
   c=t.terrain==14||t.terrain==15?Color.Lerp(MiniLand,new Color(.5f,.62f,.72f),.3f):t.blight>0?Color.Lerp(MiniLand,LandInk(t),.35f):MiniLand;c.a=1;return c;}
  return MiniLayerColour(cell,t,LandInk(t));
 }
 // ---------- marks drawn over the picture, at their own size on screen ----------
 readonly Dictionary<string,Texture2D> miniMarks=new Dictionary<string,Texture2D>();
 // Small white shapes, tinted when drawn: dot, ring, star, diamond, arrow0 to arrow7 (north, then clockwise by eighths).
 Texture2D MiniMark(string kind){
  Texture2D t;if(miniMarks.TryGetValue(kind,out t)&&t!=null)return t;const int n=32;t=new Texture2D(n,n,TextureFormat.RGBA32,true){filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};var px=new Color32[n*n];
  for(int y=0;y<n;y++)for(int x=0;x<n;x++){float cover=0;for(int s=0;s<4;s++){float fx=(x+.25f+.5f*(s&1)-n/2f)/(n/2f),fy=(y+.25f+.5f*(s>>1)-n/2f)/(n/2f);if(kind.StartsWith("arrow")){float turn=(kind[5]-'0')*Mathf.PI/4,lx=fx*Mathf.Cos(turn)-fy*Mathf.Sin(turn),ly=fx*Mathf.Sin(turn)+fy*Mathf.Cos(turn);fx=lx;fy=ly;}float d=Mathf.Sqrt(fx*fx+fy*fy);bool on=false;
    switch(kind.StartsWith("arrow")?"arrow":kind){case "dot":on=d<=.95f;break;case "square":on=Mathf.Abs(fx)<=.86f&&Mathf.Abs(fy)<=.86f;break;case "ring":on=d<=.95f&&d>=.68f;break;case "diamond":on=Mathf.Abs(fx)+Mathf.Abs(fy)<=.95f;break;
     case "star":{float a=Mathf.Atan2(fx,fy);float w=Mathf.Abs(Mathf.Cos(a*2.5f));on=d<=Mathf.Lerp(.42f,.98f,w*w*w);break;}
     case "arrow":on=fy<=.95f&&fy>=-.1f&&Mathf.Abs(fx)<=(.95f-fy)*.75f||fy<-.1f&&fy>=-.95f&&Mathf.Abs(fx)<=.2f;break;}
    if(on)cover+=.25f;}
   px[y*n+x]=new Color32(255,255,255,(byte)(cover*255));}
  t.SetPixels32(px);t.Apply(true);themeTextures.Add(t);miniMarks[kind]=t;return t;}
 void Mark(string kind,Vector2 at,float size,Color ink){var old=GUI.color;GUI.color=ink;GUI.DrawTexture(new Rect(at.x-size/2,at.y-size/2,size,size),MiniMark(kind),ScaleMode.StretchToFill,true);GUI.color=old;}
 Vector2 MiniPoint(Rect drawn,int x,int y){float sx=drawn.width/world.Width,sy=drawn.height/ViewRows;return new Vector2(drawn.x+(x+.5f+MiniShift(y))*sx,drawn.y+(y-ViewTop+.5f)*sy);}
 // drawn: the whole world in the current group; seen: the part of the group that shows.
 void DrawMiniMarks(Rect drawn,Rect seen){DrawMiniMarksUnder(drawn,seen);/* a chosen resource lies over the cities, so one under a town is found */if(Event.current.type==EventType.Repaint&&MiniLayer==ResourcesLayer&&miniResFilter!=0)DrawMiniResources(drawn,seen);if(Event.current.type==EventType.Repaint&&MiniLayer==PlacesLayer)DrawMiniPlaces(drawn,seen);}
 void DrawMiniMarksUnder(Rect drawn,Rect seen){
  if(Event.current.type!=EventType.Repaint)return;
  var dark=new Color(0,0,0,.85f);
  // The Resources view: each known resource a dot at screen size, so it reads at any zoom (one pixel per tile does not).
  // Which of them is chosen on the bar above the tab (MiniMapResources.cs).
  if(MiniLayer==ResourcesLayer&&miniResFilter==0)DrawMiniResources(drawn,seen);
  foreach(var c in world.cities){var t=world.At(c.x,c.y);if(t==null||t.realm!=viewRealm||!(c.owner==0||t.seen))continue;var at=MiniPoint(drawn,c.x,c.y);bool capital=world.nations[c.owner].capital==c.id&&(c.owner==0||world.met[c.owner]);var ink=c.owner==0?Color.white:Color.Lerp(NationInk(c.owner),Color.white,.55f);
   if(capital){Mark("star",at,c.owner==0?14.5f:11.5f,dark);Mark("star",at,c.owner==0?11.5f:9f,c.owner==0?new Color(1f,.9f,.5f):ink);}
   else{Mark("dot",at,c.owner==0?6.5f:5.5f,dark);Mark("dot",at,c.owner==0?4.4f:3.5f,ink);}}
  if(viewRealm==0&&world.gatesFound!=null)foreach(int cell in world.gatesFound){var g=world.tiles[cell];var at=MiniPoint(drawn,g.x,g.y);Mark("diamond",at,10,dark);Mark("diamond",at,7.5f,world.GateOpen(g)?new Color(.5f,.9f,1f):new Color(1f,.82f,.25f));}
  // Where to look for a gateway you have only heard of: the way, not the place.
  if(viewRealm==0){var home=world.CapitalCity(0);if(home!=null&&world.At(home.x,home.y).realm==0){var from=MiniPoint(drawn,home.x,home.y);if(seen.Contains(from)){var told=new HashSet<int>();
    foreach(var h in world.OpenHints()){if(!told.Add(h.direction))continue;float a=h.direction*Mathf.PI/4;var way=new Vector2(Mathf.Sin(a),-Mathf.Cos(a));float pulse=.65f+.35f*Mathf.Sin(Time.realtimeSinceStartup*2.5f);var at=from+way*17;
     if(!seen.Contains(at))at=new Vector2(Mathf.Clamp(at.x,seen.x+5,seen.xMax-5),Mathf.Clamp(at.y,seen.y+5,seen.yMax-5));
     string arrow="arrow"+(h.direction&7);Mark(arrow,at,16,dark);Mark(arrow,at,12.5f,new Color(1f,.82f,.25f,pulse));}}}}
 }
 // Whose land the pointer is over, beside it.
 void DrawMiniTip(Rect drawn){
  var m=Event.current.mousePosition;if(!drawn.Contains(m)||!MiniInner.Contains(m)||miniLayerOpen)return;int row=Mathf.Clamp((int)((m.y-drawn.y)/(drawn.height/ViewRows)),0,ViewRows-1),y=ViewTop+row;int x=Mathf.FloorToInt((m.x-drawn.x)/(drawn.width/world.Width)-MiniShift(y));if(x<0||x>=world.Width)return;
  var t=world.KnownTile(world.tiles[y*world.Width+x]);string s=!t.seen?"Unexplored":t.owner<0?world.LandName(t.terrain,t.x,t.y):t.owner==0||world.met[t.owner]?world.NationName(t.owner):"An unknown people";
  var city=t.seen?world.cities.Find(c=>(c.owner==0||world.At(c.x,c.y).seen)&&world.At(c.x,c.y).realm==viewRealm&&(MiniPoint(drawn,c.x,c.y)-m).sqrMagnitude<30):null;if(city!=null)s=city.name+" • "+(city.owner==0||world.met[city.owner]?world.NationName(city.owner):"An unknown people");
  var st=new GUIStyle(hudSmall){fontSize=12,wordWrap=false,alignment=TextAnchor.MiddleLeft};if(MiniLayer==ResourcesLayer)s=MiniResTip(s,drawn,m,st);if(MiniLayer==PlacesLayer)s=MiniPlaceTip(s,drawn,m,st);var size=st.CalcSize(new GUIContent(s));var r=new Rect(Mathf.Min(m.x-size.x/2-6,MiniMap.xMax-size.x-12),MiniMap.yMax-23,size.x+12,20);r.x=Mathf.Max(MiniMap.x,r.x);
  Fill(r,new Color(.03f,.05f,.1f,.92f));GUI.Label(new Rect(r.x+6,r.y,size.x+4,r.height),s,st);
 }
 // The gold hover lists where the money goes (owner request, 9 Nov 2026: road upkeep must be visible).
 string goldTip="";float goldTipAt=-9;
 string GoldTooltipDetail(){if(Time.realtimeSinceStartup-goldTipAt<.5f)return goldTip;goldTipAt=Time.realtimeSinceStartup;var b=world.BudgetDetail(0);return goldTip=" (income "+b.Income+"; units "+(b.army+b.civilians)+", buildings "+(b.cityUpkeep+b.buildingUpkeep)+(b.roads>0?", highways "+b.roads+" for "+world.HighwayTiles(0)+" tiles":"")+")";}
 static float Hash01(int x,int y){unchecked{int h=x*374761393+y*668265263;h=(h^(h>>13))*1274126177;return ((h^(h>>16))&1023)/1023f;}}
}
}
namespace ParadigmRealm {
public partial class RealmGame {
 // The minimap is repainted only when something it shows can have changed (owner report, 21 Nov 2026: a 154 ms repaint every
 // three seconds on a large map was a steady stutter): a new turn, a city founded or lost, or one of your units moving (which
 // explores and changes what you see). The Military layer also follows other units, which only move during a turn.
 long MiniSignature(){unchecked{long h=world.turn*1000003L+world.cities.Count*7919L+viewRealm*131L+world.mapsLearned*15485863L;foreach(var u in world.units)if(u.owner==0)h=h*31+u.x*977+u.y*13+u.id;return h;}}
}
}
