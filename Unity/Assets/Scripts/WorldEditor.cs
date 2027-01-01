using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The world editor (owner order, 21 Dec 2026), after Civilization IV's WorldBuilder: a development tool for the owner. Ctrl+W on
// the map opens and closes it. While it is open the game stands still (no End Turn, no orders, no meetings or discoveries), the
// whole map of every world is shown with every people's towns and units, and five tabs look at or change what is there:
// Look (everything about a tile), Land (terrain, resources, improvements), Units (place and remove), Towns (found, size, owner)
// and Peoples (treasury, technologies, jump to a capital). Closing puts the player's own knowledge of the map back as it was,
// unless "Keep the map uncovered" is ticked. It is not part of the rules: nothing reads it during a turn.
public partial class World {
 // True only while the editor is open: the player's screen sees every tile. Never saved, never set during a turn.
 [NonSerialized] public bool seeAll;
}
public partial class RealmGame {
 bool editorOn,edKeep,edChanged,edErase;int edTab,edTerrain,edResource,edLand,edUnit=2,edOwner,edTile=-1,edLast=-1;bool[] edSeen;Vector2 edScrollA,edScrollB;string edSay="";
 static readonly string[] EdTabs={"Look","Land","Units","Towns","Peoples"},EdLand={"Terrain","Resource","Road","Farm","Mine","Fort"};
 Rect EdPanel{get{return new Rect(8,8,372,MapH-16);}}
 bool EditorBlocks(Vector2 p){return editorOn&&EdPanel.Contains(p);}
 void ToggleEditor(){if(editorOn)CloseEditor();else OpenEditor();}
 void OpenEditor(){
  if(world==null||turnRunning||editorOn)return;editorOn=true;edChanged=false;edTile=-1;edLast=-1;edSay="";selected=-1;moveMode=false;tilePicker=false;
  edSeen=new bool[world.tiles.Length];for(int i=0;i<edSeen.Length;i++){edSeen[i]=world.tiles[i].seen;world.tiles[i].seen=true;}
  world.seeAll=true;world.EndVisibilityCache();ClearIso();status="World editor open: the game stands still. Ctrl+W closes it.";}
 void CloseEditor(){
  if(!editorOn)return;editorOn=false;world.seeAll=false;
  if(!edKeep&&edSeen!=null&&edSeen.Length==world.tiles.Length)for(int i=0;i<edSeen.Length;i++)world.tiles[i].seen=edSeen[i];
  edSeen=null;
  if(edChanged){world.RebuildTerritory();world.UpdatePortLinks();world.ResetNetworksForChecks();}
  if(edKeep)world.MarkGatesKnownForEditor();
  world.EndVisibilityCache();world.Reveal();ClearIso();
  string bad=world.Valid()?"":world.WhyInvalid();status=bad==""?(edChanged?"World editor closed. The world was changed.":"World editor closed."):"World editor closed. This world can no longer be saved: "+bad;}
 // The map's own input asks this first: true when the editor has taken the event.
 bool EditorMapInput(Event e){
  if(!editorOn)return false;if(EdPanel.Contains(e.mousePosition)||OnRealmBanner(e.mousePosition))return true;/* the strip to another world keeps its own presses here too (27 Dec 2026) */
  bool press=e.type==EventType.MouseDown&&e.button==0,drag=e.type==EventType.MouseDrag&&e.button==0&&edTab==1;
  if(e.type==EventType.MouseUp&&e.button==0){edLast=-1;return false;}
  if(!press&&!drag)return false;
  int x,y;if(!MapView.Contains(e.mousePosition)||!MapTileAt(e.mousePosition,out x,out y))return false;var t=world.At(x,y);if(t==null)return false;
  int cell=t.y*world.Width+t.x;if(drag&&cell==edLast){e.Use();return true;}edLast=cell;
  EditorClick(t,cell);e.Use();return true;}
 void EditorClick(Tile t,int cell){
  edTile=cell;
  if(edTab==1&&t.oldSite>0&&!edErase&&edLand>=1){edSay=World.OldSiteBlocks;return;}
  if(edTab==1){
   if(edLand==0){t.terrain=edTerrain;t.woods=0;if(World.WetForChecks(edTerrain)){t.road=t.farm=t.mine=t.fort=false;t.oldWay=0;}if(t.oldSite>0&&World.WetForChecks(edTerrain)!=(t.oldSite==OldWorld.Sunken)){t.ruin=t.oldDepths=false;t.oldSite=0;}}
   else if(edLand==1){if(!edErase&&t.oldWay!=0){edSay="An ancient highway lies here: no resource can stand on it.";return;}t.resource=edErase?0:edResource;}
   else if(edLand==2){if(!edErase&&world.OldRoadHere(t)){edSay=world.OldRoadTaken(0);return;}t.road=!edErase;t.highway=0;}else if(edLand==3){t.farm=!edErase;if(t.farm)t.mine=false;}else if(edLand==4){t.mine=!edErase;if(t.mine)t.farm=false;}else t.fort=!edErase;
   edChanged=true;world.EndVisibilityCache();ClearIso();}
  else if(edTab==2){
   if(edErase){int n=world.units.RemoveAll(u=>u.x==t.x&&u.y==t.y);edSay=n==0?"No unit stands there.":n+" unit"+(n==1?"":"s")+" removed.";if(n>0)edChanged=true;}
   else{var city=world.cities.Find(c=>c.x==t.x&&c.y==t.y);var other=world.units.Find(u=>u.x==t.x&&u.y==t.y&&u.owner!=edOwner);
    if(city!=null&&city.owner!=edOwner||other!=null)edSay="Another people holds that tile.";
    else if(World.IsNaval(edUnit)!=World.WetForChecks(t.terrain)&&city==null)edSay=World.IsNaval(edUnit)?"Ships are set on water.":"Land units are set on land.";
    else{var u=world.Add(edOwner,edUnit,t.x,t.y);u.homeCity=world.cities.Where(c=>c.owner==edOwner).OrderBy(c=>world.Distance(c.x,c.y,t.x,t.y)).Select(c=>c.id).DefaultIfEmpty(-1).First();edSay=World.UnitNames[edUnit]+" set down for "+world.NationName(edOwner)+".";edChanged=true;}}}
  }
 void DrawEditor(){
  KitStyles();var p=EdPanel;RealmFrame(p);float x=p.x+16,w=p.width-32,y=p.y+12;
  KitText(new Rect(x,y,w-70,26),"World editor",kitHead,KitGold);if(KitPrimary(new Rect(p.xMax-86,y,70,24),"Close"))CloseEditor();y+=30;
  KitText(new Rect(x,y,w,18),"The game stands still. Every world is uncovered.",kitSmall,KitMuted);y+=22;
  float tw=w/EdTabs.Length;for(int i=0;i<EdTabs.Length;i++){var r=new Rect(x+i*tw,y,tw-3,24);KitBox(r,edTab==i?KitActive:KitSurface,edTab==i?KitActiveEdge:KitEdge);KitText(r,EdTabs[i],kitButton,KitIvory);if(KitClick(r)){edTab=i;edSay="";edScrollA=edScrollB=Vector2.zero;}}y+=32;
  float foot=p.yMax-74;
  if(edTab==0)EdLook(x,y,w,foot);else if(edTab==1)EdLandTab(x,y,w,foot);else if(edTab==2)EdUnits(x,y,w,foot);else if(edTab==3)EdTowns(x,y,w,foot);else EdPeoples(x,y,w,foot);
  // Foot: the last answer, the world on view, keeping the map uncovered.
  if(edSay!="")KitText(new Rect(x,foot+2,w,18),edSay,kitSmall,KitWarn);
  int here=world.RealmsHere;if(here>0){if(KitPrimary(new Rect(x,foot+24,26,22),"<"))EdWorld(-1);KitText(new Rect(x+30,foot+24,w-60,22),World.RealmNames[Mathf.Clamp(viewRealm,0,World.RealmNames.Length-1)],kitButton,KitIvory);if(KitPrimary(new Rect(x+w-26,foot+24,26,22),">"))EdWorld(1);}
  var tick=new Rect(x,foot+50,16,16);KitBox(tick,KitSurface,KitEdgeLit);if(edKeep)KitTick(new Rect(tick.x+1,tick.y+1,14,14),KitGood);KitText(new Rect(x+22,foot+48,w-22,20),"Keep the map uncovered when I close",kitSmall,KitIvory);if(KitClick(new Rect(x,foot+48,w,20)))edKeep=!edKeep;
  DrawMiniMap();}
 void EdWorld(int step){int n=world.RealmsHere+1,r=viewRealm;for(int k=0;k<n;k++){r=(r+step+n)%n;if(world.WorldMade(r))break;}ShowRealm(r);}
 float EdLine(float x,float y,float w,string text,Color c){float h=KitHeight(text,kitSmall,w);KitText(new Rect(x,y,w,h+1),text,kitSmall,c);return y+h+3;}
 // A scrolled list of names; returns the one pressed or the current choice.
 int EdList(Rect r,ref Vector2 scroll,List<int> ids,Func<int,string> name,int chosen){
  KitBox(r,KitNavy,KitEdge);float rowH=20;var view=new Rect(0,0,r.width-18,ids.Count*rowH);scroll=GUI.BeginScrollView(r,scroll,view);
  int first=Mathf.Max(0,(int)(scroll.y/rowH)),last=Mathf.Min(ids.Count-1,first+(int)(r.height/rowH)+1);
  for(int i=first;i<=last;i++){var row=new Rect(0,i*rowH,view.width,rowH);if(ids[i]==chosen)Fill(row,KitActive);KitText(new Rect(6,row.y,row.width-8,rowH),name(ids[i]),kitSmall,KitIvory);if(KitClick(row))chosen=ids[i];}
  GUI.EndScrollView();return chosen;}
 void EdOwnerRow(float x,ref float y,float w){
  if(KitPrimary(new Rect(x,y,26,22),"<"))edOwner=(edOwner-1+world.civCount)%world.civCount;KitText(new Rect(x+30,y,w-60,22),edOwner+": "+world.NationName(edOwner),kitButton,KitIvory);if(KitPrimary(new Rect(x+w-26,y,26,22),">"))edOwner=(edOwner+1)%world.civCount;y+=28;}
 void EdEraseRow(float x,ref float y,float w,string put,string take){
  var a=new Rect(x,y,w/2-3,24);var b=new Rect(x+w/2+3,y,w/2-3,24);KitBox(a,!edErase?KitActive:KitSurface,!edErase?KitActiveEdge:KitEdge);KitText(a,put,kitButton,KitIvory);if(KitClick(a))edErase=false;
  KitBox(b,edErase?KitActive:KitSurface,edErase?KitActiveEdge:KitEdge);KitText(b,take,kitButton,KitIvory);if(KitClick(b))edErase=true;y+=30;}
 void EdLook(float x,float y,float w,float foot){
  if(edTile<0||edTile>=world.tiles.Length){EdLine(x,y,w,"Click any tile to read everything on it: land, owner, town, and every unit of every people.",KitIvory);return;}
  foreach(var line in world.EditorTileLines(edTile)){if(y>foot-18)break;y=EdLine(x,y,w,line,line.StartsWith("  ")?KitMuted:KitIvory);}}
 void EdLandTab(float x,float y,float w,float foot){
  float bw=w/3;for(int i=0;i<EdLand.Length;i++){var r=new Rect(x+(i%3)*bw,y+(i/3)*26,bw-3,23);KitBox(r,edLand==i?KitActive:KitSurface,edLand==i?KitActiveEdge:KitEdge);KitText(r,EdLand[i],kitButton,KitIvory);if(KitClick(r)){edLand=i;edErase=false;}}y+=58;
  if(edLand==0){y=EdLine(x,y,w,"Click or drag on the map to lay "+World.TerrainNames[edTerrain]+".",KitMuted);edTerrain=EdList(new Rect(x,y,w,foot-y-6),ref edScrollA,Enumerable.Range(0,World.TerrainNames.Length).ToList(),i=>i+"  "+World.TerrainNames[i],edTerrain);}
  else if(edLand==1){EdEraseRow(x,ref y,w,"Place","Remove");if(!edErase){y=EdLine(x,y,w,"Click to place "+World.ResourceNames[edResource]+". It is placed as it is: no check of land or climate.",KitMuted);edResource=EdList(new Rect(x,y,w,foot-y-6),ref edScrollB,Enumerable.Range(1,World.ResourceNames.Length-1).Where(i=>!string.IsNullOrEmpty(World.ResourceNames[i])).ToList(),i=>i+"  "+World.ResourceNames[i],edResource<1?1:edResource);}else EdLine(x,y,w,"Click a tile to take its resource away.",KitMuted);}
  else{EdEraseRow(x,ref y,w,"Build","Remove");EdLine(x,y,w,"Click or drag on the map to "+(edErase?"remove":"build")+" a "+EdLand[edLand].ToLower()+". No worker, cost or technology is asked.",KitMuted);}}
 void EdUnits(float x,float y,float w,float foot){
  EdEraseRow(x,ref y,w,"Set down","Remove");
  if(edErase){EdLine(x,y,w,"Click a tile to remove every unit on it.",KitMuted);return;}
  EdOwnerRow(x,ref y,w);y=EdLine(x,y,w,"Click a tile to set down a "+World.UnitNames[edUnit]+". No cost, service or technology is asked.",KitMuted);
  edUnit=EdList(new Rect(x,y,w,foot-y-6),ref edScrollA,Enumerable.Range(0,World.UnitNames.Length).ToList(),i=>i+"  "+World.UnitNames[i]+"   "+World.Attack[i]+"/"+World.Defence[i]+"/"+World.Moves[i],edUnit);}
 void EdTowns(float x,float y,float w,float foot){
  var t=edTile>=0&&edTile<world.tiles.Length?world.tiles[edTile]:null;var c=t==null?null:world.cities.Find(k=>k.x==t.x&&k.y==t.y);
  if(t==null){EdLine(x,y,w,"Click a town to change it, or an empty tile to found one there.",KitIvory);return;}
  if(c==null){EdOwnerRow(x,ref y,w);y=EdLine(x,y,w,"No town stands on the chosen tile.",KitMuted);
   if(KitPrimary(new Rect(x,y,w,26),"Found a town here for "+world.NationName(edOwner))){var s=world.Add(edOwner,0,t.x,t.y);string why=world.FoundReason(s);var made=why==""?world.Found(s):null;if(made==null){world.units.Remove(s);edSay=why==""?"A town cannot be founded there.":why;}else{edSay=made.name+" founded.";edChanged=true;world.EndVisibilityCache();ClearIso();}}
   return;}
  y=EdLine(x,y,w,c.name+" of "+world.NationName(c.owner)+", size "+c.pop,KitIvory);
  if(KitPrimary(new Rect(x,y,w/2-3,26),"Size +1")){c.pop=Math.Min(World.MaxCitySize,c.pop+1);edChanged=true;}if(KitPrimary(new Rect(x+w/2+3,y,w/2-3,26),"Size -1")){c.pop=Math.Max(1,c.pop-1);c.entertainers=Math.Min(c.entertainers,c.pop);edChanged=true;}y+=32;
  if(KitPrimary(new Rect(x,y,w/2-3,26),c.walls?"Take walls down":"Give walls")){c.walls=!c.walls;edChanged=true;ClearIso();}if(KitPrimary(new Rect(x+w/2+3,y,w/2-3,26),"Go to it"))FocusTile(c.x,c.y);y+=34;
  y=EdLine(x,y,w,"Buildings: click one to give it or take it away. Nothing is paid and no requirement is asked.",KitMuted);
  var ids=World.BuildingIds.ToList();int pick=EdList(new Rect(x,y,w,foot-y-6),ref edScrollB,ids,b=>(c.buildings.Contains(b)?"[x] ":"[  ] ")+World.BuildingNames[Array.IndexOf(World.BuildingIds,b)],-1);
  if(pick>=0){if(!c.buildings.Remove(pick))c.buildings.Add(pick);edChanged=true;ClearIso();}}
 void EdPeoples(float x,float y,float w,float foot){
  EdOwnerRow(x,ref y,w);var n=world.nations[edOwner];int towns=world.cities.Count(c=>c.owner==edOwner),men=world.units.Count(u=>u.owner==edOwner);
  int gold=edOwner==0?world.gold:n.gold;
  y=EdLine(x,y,w,TechnologyCatalog.EraNames[Mathf.Clamp(world.Era(edOwner),0,TechnologyCatalog.EraNames.Length-1)]+" · "+towns+" town"+(towns==1?"":"s")+" · "+men+" unit"+(men==1?"":"s")+" · "+n.tech.Count(k=>k)+" technologies"+(edOwner>0?(world.met!=null&&edOwner<world.met.Length&&world.met[edOwner]?" · met":" · not met")+(world.AtWar(0,edOwner)?" · at war with you":""):""),KitIvory);
  KitText(new Rect(x,y,w-200,24),"Treasury "+gold,kitButton,KitIvory);
  if(KitPrimary(new Rect(x+w-196,y,62,24),"-100"))EdGold(-100);if(KitPrimary(new Rect(x+w-130,y,62,24),"+100"))EdGold(100);if(KitPrimary(new Rect(x+w-64,y,64,24),"+1000"))EdGold(1000);y+=30;
  var cap=world.CapitalCity(edOwner);if(KitPrimary(new Rect(x,y,w,24),cap!=null?"Go to its capital, "+cap.name:"It has no capital",cap!=null))FocusTile(cap.x,cap.y);y+=32;
  y=EdLine(x,y,w,"Technologies: click one to teach it or take it away. Requirements are not asked.",KitMuted);
  var ids=Enumerable.Range(0,TechnologyCatalog.Count).Where(k=>TechnologyCatalog.Active[k]).ToList();
  int pick=EdList(new Rect(x,y,w,foot-y-6),ref edScrollA,ids,k=>(n.tech[k]?"[x] ":"[  ] ")+TechnologyCatalog.Names[k],-1);
  if(pick>=0){n.tech[pick]=!n.tech[pick];if(edOwner==0&&world.tech!=null&&pick<world.tech.Length)world.tech[pick]=n.tech[pick];edChanged=true;world.EndVisibilityCache();ClearIso();}}
 void EdGold(int by){var n=world.nations[edOwner];if(edOwner==0){world.gold=Math.Max(0,world.gold+by);n.gold=world.gold;}else n.gold=Math.Max(0,n.gold+by);edChanged=true;}
}
public partial class World {
 internal void MarkGatesKnownForEditor(){MarkKnownGates();}
 // Everything on one tile, for the editor's Look tab: nothing is hidden, so it is never to be shown in play.
 public List<string> EditorTileLines(int cell){
  var lines=new List<string>();if(cell<0||cell>=tiles.Length)return lines;var t=tiles[cell];
  lines.Add(LandName(t.terrain,t.x,t.y)+" at "+t.x+", "+t.y+(HasRealms?" · "+RealmNames[Math.Max(0,Math.Min(RealmNames.Length-1,t.realm))]:""));
  lines.Add("  terrain "+t.terrain+(t.woods>0?" · wooded":"")+(t.cleared?" · cleared":""));
  if(t.resource>0&&t.resource<ResourceNames.Length)lines.Add("Resource: "+ResourceNames[t.resource]+" ("+t.resource+")");
  var made=new List<string>();if(t.road)made.Add("road");if(t.farm)made.Add("farm");if(t.mine)made.Add("mine");if(t.fort)made.Add("fort");if(t.village)made.Add("tribal village");if(t.oldSite>0)made.Add(OldWorld.Names[t.oldSite]+(t.oldDepths?" (depths closed)":t.ruin?" (not searched)":" (searched)"));else if(t.ruin)made.Add("relic site");if(t.oldWay>0)made.Add("ancient highway");if(t.gateLink>0)made.Add("gateway");
  if(made.Count>0)lines.Add("On it: "+string.Join(", ",made.ToArray()));
  lines.Add(t.owner>=0&&t.owner<civCount?"Land of "+NationName(t.owner)+" ("+t.owner+")":"Nobody's land");
  var c=cities.Find(k=>k.x==t.x&&k.y==t.y);
  if(c!=null){lines.Add("Town: "+c.name+", size "+c.pop+(c.walls?", walled":"")+(nations[c.owner].capital==c.id?", capital":""));
   lines.Add("  building: "+(c.buildingProject>=0?BuildNameFor(c,c.buildingProject):"nothing")+" · food "+c.food+" · shields "+c.production);
   if(c.buildings.Count>0)lines.Add("  has: "+string.Join(", ",c.buildings.Select(b=>{int i=Array.IndexOf(BuildingIds,b);return i>=0?BuildingNames[i]:"#"+b;}).ToArray()));}
  var here=units.Where(u=>u.x==t.x&&u.y==t.y).ToList();
  if(here.Count==0)lines.Add("No units.");
  foreach(var u in here){lines.Add(UnitNames[u.type]+" of "+NationName(u.owner)+" · health "+u.hp+"/10 · moves "+u.moves);
   var more=new List<string>();if(u.fortified)more.Add("fortified");if(u.hasOrder)more.Add("going to "+u.destinationX+", "+u.destinationY);if(u.exploring)more.Add("exploring");if(u.job>0)more.Add("at work, "+u.jobTurns+" turns left");if(u.refitting)more.Add("refitting");if(u.promotion>0)more.Add(RankNames[Math.Min(RankNames.Length-1,u.promotion)]);if(u.victories>0)more.Add(u.victories+" victories");
   more.Add("attack "+Strength(u,null,false)+", defence "+Strength(u,null,true));lines.Add("  "+string.Join(" · ",more.ToArray()));}
  foreach(var a in animals)if(a.x==t.x&&a.y==t.y)lines.Add("Wild animal, health "+a.hp);
  return lines;}
}
}
