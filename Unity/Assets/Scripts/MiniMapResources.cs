using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Choosing what the mini-map's Resources view shows (owner request, 18 Dec 2026: "the player should be able to filter out and choose
// what resource they are looking for"). On that view a second bar, "Show:", sits above the "Map:" tab. It opens a list: all resources,
// the four kinds, and every resource you know of that you have found in the world on view, each with its picture and how many. One
// choice at a time; the others are hidden and the chosen ones are ringed in white and drawn over the cities, so one under a town is
// found too. The pointer over a dot names it. The choice lasts for the session and goes back to all when the world on view has none.
// Only what you know: a tile you have not seen, or a resource whose technology you lack, is neither drawn, listed nor counted, and a
// tile out of sight is shown as you last saw it.
public partial class RealmGame {
 int miniResFilter;bool miniResOpen;int miniResScroll;// 0 all, -1..-4 a kind, above 0 one resource
 struct ResDot{public int x,y,r;public bool developed;}
 readonly List<ResDot> resDots=new List<ResDot>();readonly Dictionary<int,int> resCount=new Dictionary<int,int>();readonly List<int> resFound=new List<int>();
 World resWorld;int resRealm=-1,resTurn=-1;float resBuilt=-99;readonly Tile resScratch=new Tile();
 static readonly string[] ResKindNames={"","Food","Strategic","Luxuries","Sea resources"};
 static int ResKind(int r){return ResourceRegistry.Sea[r]?4:ResourceRegistry.Kind[r]==ResourceRegistry.Luxury?3:ResourceRegistry.Kind[r]==ResourceRegistry.Strategic?2:1;}
 static Color ResKindInk(int kind){return kind==4?InkSea:kind==3?InkLuxury:kind==2?InkStrategic:InkFood;}
 string MiniResName(int id){return id==0?"All resources":id<0?ResKindNames[-id]:ResourceRegistry.Names[id];}
 int MiniResCount(int id){int n;return resCount.TryGetValue(id,out n)?n:0;}
 bool MiniResMatch(int r){return miniResFilter==0||miniResFilter==r||miniResFilter==-ResKind(r);}
 // What you know of, gathered at most once a second: the dots, and how many of each.
 void MiniResRefresh(){
  float now=Time.realtimeSinceStartup;if(resWorld==world&&resRealm==viewRealm&&resTurn==world.turn&&now-resBuilt<1f)return;
  resWorld=world;resRealm=viewRealm;resTurn=world.turn;resBuilt=now;resDots.Clear();resCount.Clear();resFound.Clear();
  foreach(var t in world.tiles){if(t.realm!=viewRealm||!t.seen)continue;var k=world.KnownTileInto(t,resScratch);int r=k.resource;if(r<=0||r>=ResourceRegistry.Count||!world.ResourceSeen(0,r))continue;
   resDots.Add(new ResDot{x=t.x,y=t.y,r=r,developed=k.farm||k.mine||ResourceRegistry.Sea[r]&&k.owner>=0});
   foreach(int id in new[]{0,-ResKind(r),r}){int n;resCount.TryGetValue(id,out n);resCount[id]=n+1;}}
  resFound.AddRange(resCount.Keys.Where(id=>id>0).OrderBy(id=>ResKind(id)).ThenBy(id=>ResourceRegistry.Names[id]));
  if(miniResFilter!=0&&!resCount.ContainsKey(miniResFilter))miniResFilter=0;miniResLaidOut=-1;
 }
 void DrawMiniResources(Rect drawn,Rect seen){
  MiniResRefresh();bool one=miniResFilter>0;/* a single resource is ringed; a whole kind has too many for that */float size=Mathf.Clamp(seen.width/world.Width*1.6f,4f,9f)+(one?1.5f:0);var dark=new Color(0,0,0,.85f);
  foreach(var d in resDots){if(!MiniResMatch(d.r))continue;var at=MiniPoint(drawn,d.x,d.y);if(!seen.Contains(at))continue;var ink=ResKindInk(ResKind(d.r));
   if(one)Mark("dot",at,size+5,new Color(1,1,1,.95f));Mark("dot",at,size+2,dark);Mark("dot",at,size,d.developed?ink:Dim(ink,.72f));}
 }
 // The pointer over a dot: its name first, then whose land it is if both fit.
 string MiniResTip(string land,Rect drawn,Vector2 m,GUIStyle st){
  MiniResRefresh();float best=49;int at=-1;for(int i=0;i<resDots.Count;i++){if(!MiniResMatch(resDots[i].r))continue;float d=(MiniPoint(drawn,resDots[i].x,resDots[i].y)-m).sqrMagnitude;if(d<best){best=d;at=i;}}
  if(at<0)return land;string name=ResourceRegistry.Names[resDots[at].r]+(resDots[at].developed?"":" (not developed)"),both=name+" • "+land;
  return st.CalcSize(new GUIContent(both)).x<=MiniMap.width-14?both:name;
 }
 // ---------- the bar and its list ----------
 static Rect MiniResBar{get{return new Rect(MiniMap.x,MiniMap.y-52,MiniMap.width,24);}}
 const float ResRow=22;const int ResRowsShown=12;
 Rect miniResListRect;float miniResCol;int miniResLaidOut=-1,miniResRows,miniResTopRows;readonly List<int> miniResTop=new List<int>();
 readonly List<KeyValuePair<int,Rect>> miniResEntries=new List<KeyValuePair<int,Rect>>();
 GUIStyle MiniResStyle(){return new GUIStyle(hudSmall){fontSize=12,alignment=TextAnchor.MiddleLeft,wordWrap=false,clipping=TextClipping.Overflow};}
 // Where the list and each of its entries lie this frame. Columns are as wide as the longest name and count need, so nothing is cut;
 // the list grows to the left of the mini-map when that is wider than it.
 Rect MiniResLayout(){
  if(world==null||hudSmall==null)return new Rect(0,0,0,0);MiniResRefresh();if(miniResLaidOut==Time.frameCount)return miniResListRect;miniResLaidOut=Time.frameCount;
  miniResTop.Clear();miniResTop.Add(0);for(int k=1;k<=4;k++)if(resCount.ContainsKey(-k))miniResTop.Add(-k);
  var st=MiniResStyle();float widest=0;foreach(int id in miniResTop.Concat(resFound))widest=Mathf.Max(widest,st.CalcSize(new GUIContent(MiniResName(id))).x+st.CalcSize(new GUIContent(MiniResCount(id).ToString())).x);
  miniResCol=Mathf.Max((MiniMap.width-14)/2,Mathf.Ceil(widest)+26+14+10);miniResTopRows=(miniResTop.Count+1)/2;miniResRows=(resFound.Count+1)/2;int shown=Mathf.Min(miniResRows,ResRowsShown);
  miniResScroll=Mathf.Clamp(miniResScroll,0,Mathf.Max(0,miniResRows-shown));
  float w=miniResCol*2+14,h=5+miniResTopRows*ResRow+(shown>0?7:0)+shown*ResRow+5;miniResListRect=new Rect(MiniMap.xMax-w,MiniResBar.y-h-2,w,h);
  miniResEntries.Clear();float x=miniResListRect.x+4,y=miniResListRect.y+5;
  for(int i=0;i<miniResTop.Count;i++)miniResEntries.Add(new KeyValuePair<int,Rect>(miniResTop[i],new Rect(x+(i%2)*miniResCol,y+(i/2)*ResRow,miniResCol-2,ResRow-1)));
  y+=miniResTopRows*ResRow+7;
  for(int i=miniResScroll*2;i<resFound.Count&&i<(miniResScroll+shown)*2;i++)miniResEntries.Add(new KeyValuePair<int,Rect>(resFound[i],new Rect(x+(i%2)*miniResCol,y+(i/2-miniResScroll)*ResRow,miniResCol-2,ResRow-1)));
  return miniResListRect;
 }
 bool MiniResIdle(){return !guide&&!confirmNew&&pendingUnit==-1&&!PromptOpen()&&!turnRunning;}
 // Before the map and the mini-map take their input: the wheel over the open list scrolls it and nothing else; Escape closes it.
 bool MiniResBlocks(Event e){
  if(!miniResOpen)return false;
  if(e.type==EventType.KeyDown&&e.keyCode==KeyCode.Escape){miniResOpen=false;e.Use();return true;}
  if(e.type==EventType.ScrollWheel&&MiniResLayout().Contains(e.mousePosition)){miniResScroll+=e.delta.y>0?1:-1;miniResLaidOut=-1;e.Use();return true;}
  return false;
 }
 // Drawn with the mini-map's tab, before the tab's own list (which lies over this bar when it is open).
 void DrawMiniResControls(){
  if(MiniLayer!=ResourcesLayer){miniResOpen=false;return;}if(miniLayerOpen)miniResOpen=false;
  var e=Event.current;var bar=MiniResBar;MiniResRefresh();var st=MiniResStyle();st.fontSize=13;st.normal.textColor=hudSmall.normal.textColor;
  // A press on the list is first taken from everything under it (UnderFrontPanel), so it is read here from the raw event.
  bool press=e.rawType==EventType.MouseDown&&e.button==0&&MiniResIdle()&&(GUI.enabled||hudCovered);
  Fill(bar,new Color(.05f,.08f,.15f,.95f));Fill(new Rect(bar.x,bar.y,bar.width,1),UiGold);
  if(miniResFilter!=0){var ink=miniResFilter<0?ResKindInk(-miniResFilter):ResKindInk(ResKind(miniResFilter));Mark("dot",new Vector2(bar.xMax-34,bar.center.y),9,ink);}
  FitLabel(new Rect(bar.x+8,bar.y,bar.width-(miniResFilter!=0?52:30),bar.height),"Show: "+MiniResName(miniResFilter)+" ("+MiniResCount(miniResFilter)+")",st,9);
  {float cx=bar.xMax-14,cy=bar.center.y;for(int i=0;i<4;i++){float row=miniResOpen?cy+1-i:cy-2+i;Fill(new Rect(cx-(miniResOpen?i:3-i)-.5f,row,2*(miniResOpen?i:3-i)+1,1),UiGold);}}
  if(miniLayerOpen)return;
  if(press&&bar.Contains(e.mousePosition)){miniResOpen=!miniResOpen;miniResScroll=0;miniResLaidOut=-1;e.Use();return;}
  if(!miniResOpen)return;
  var list=MiniResLayout();Fill(new Rect(list.x-1,list.y-1,list.width+2,list.height+2),new Color(UiGold.r,UiGold.g,UiGold.b,.8f));Fill(list,new Color(.04f,.06f,.12f,.98f));
  var name=MiniResStyle();name.normal.textColor=UiText;var count=MiniResStyle();count.alignment=TextAnchor.MiddleRight;
  if(miniResRows>0)Fill(new Rect(list.x+6,list.y+5+miniResTopRows*ResRow+3,list.width-12,1),new Color(UiGold.r,UiGold.g,UiGold.b,.45f));
  foreach(var entry in miniResEntries){int id=entry.Key;var row=entry.Value;bool hover=row.Contains(e.mousePosition);
   if(id==miniResFilter||hover)Fill(row,id==miniResFilter?new Color(UiGold.r,UiGold.g,UiGold.b,.25f):new Color(1,1,1,.08f));
   var spot=new Vector2(row.x+13,row.center.y);Texture2D art=id>0?SpriteSlot("res-"+id.ToString("00")):null;
   if(art!=null)GUI.DrawTexture(new Rect(spot.x-9,spot.y-9,18,18),art,ScaleMode.ScaleToFit,true);
   else if(id==0){Mark("dot",spot,10,UiGold);Mark("dot",spot,6,new Color(.04f,.06f,.12f));}
   else Mark("dot",spot,10,ResKindInk(id<0?-id:ResKind(id)));
   GUI.Label(new Rect(row.x+26,row.y,row.width-30,row.height),MiniResName(id),name);GUI.Label(new Rect(row.x+26,row.y,row.width-32,row.height),MiniResCount(id).ToString(),count);
   if(press&&hover){miniResFilter=id;miniResOpen=false;e.Use();return;}}
  // More than fits: a thumb at the side shows where you are in it.
  int shown=Mathf.Min(miniResRows,ResRowsShown);if(miniResRows>shown){float top=list.y+5+miniResTopRows*ResRow+7,all=shown*ResRow;Fill(new Rect(list.xMax-7,top,3,all),new Color(1,1,1,.08f));Fill(new Rect(list.xMax-7,top+all*miniResScroll/miniResRows,3,all*shown/miniResRows),UiGold);}
  if(e.rawType==EventType.MouseDown&&!list.Contains(e.mousePosition)&&!bar.Contains(e.mousePosition))miniResOpen=false;
 }
}
}
