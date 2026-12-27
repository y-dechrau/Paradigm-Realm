using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace ParadigmRealm {
// Parallel worlds in the interface (owner request, 31 Oct 2026): the Realms screen switches the map between the home world
// and each parallel world you have found; a banner on the map names the world you are looking at and returns you home.
public partial class RealmGame {
 void ShowRealm(int r){
  if(r!=0)globeZoom=false;
  if(r!=0&&!world.RealmDiscovered(0,r))return;
  // Look at one of your units there, else your capital or a gateway you know, else the middle of that world.
  var mine=world.units.FirstOrDefault(u=>u.owner==0&&world.RealmOf(u.x,u.y)==r);var city=world.cities.Where(c=>c.owner==0&&world.RealmOf(c.x,c.y)==r).OrderBy(c=>c.id).FirstOrDefault();
  var gate=world.tiles.FirstOrDefault(t=>t.realm==r&&t.gateLink>0&&t.seen);
  int x,y;if(city!=null){x=city.x;y=city.y;}else if(mine!=null){x=mine.x;y=mine.y;}else if(gate!=null){x=gate.x;y=gate.y;}else{x=world.Width/2;y=(world.RealmTop(r)+world.RealmBottom(r))/2;}
  // The home world is left and found again where the player was looking (the camera's place is kept).
  if(viewRealm==0&&r!=0){homeCamera=new Vector2(camI,camJ);homeCameraSaved=true;}
  if(r==0&&viewRealm!=0&&homeCameraSaved){viewRealm=0;atlasTexture=null;camI=homeCamera.x;camJ=homeCamera.y;ClampCamera();return;}
  viewRealm=r;atlasTexture=null;FocusTile(x,y);
 }
 // The Book of Legends: the strange places your people have found, and the worlds beyond them with their histories and peoples.
 // legendsWorld 0 is the Places page. Only what the home world's civilisations have discovered shows here (owner request, 6 Nov
 // 2026); a found gateway is a landmark with a quiet status, and its world joins the book only once explained (6 Dec 2026).
 bool legendsOpen;int legendsWorld=0,legendsPeople=-1;Vector2 legendsScroll;
 void DrawLegends(){
  var panel=new Rect(60,60,1160,690);Fill(FullCanvas,UiDim);GUI.Box(panel,"");
  if(legendsPeople>=0){var who=world.NationOfPeople(legendsPeople);if(who<0||world.PeopleDetail(who)<1)legendsPeople=-1;else{DrawCivilisationLore(legendsPeople,world.PeopleDetail(who));return;}}
  GUI.Label(new Rect(84,74,800,34),"Book of Legends",title);
  if(GUI.Button(new Rect(1020,76,176,32),"Close",button)){legendsOpen=false;GUIUtility.ExitGUI();}
  var knownWorlds=Enumerable.Range(1,World.RealmCount).Where(world.WorldKnownAtHome).ToList();
  if(legendsWorld!=0&&!knownWorlds.Contains(legendsWorld))legendsWorld=0;
  var pages=new System.Collections.Generic.List<int>{0};pages.AddRange(knownWorlds);
  for(int k=0;k<pages.Count;k++){int r=pages[k];var tab=new Rect(84+k*141,118,136,32);if(r==legendsWorld)Fill(new Rect(tab.x-2,tab.y-2,tab.width+4,tab.height+4),UiAccent);if(GUI.Button(tab,r==0?"Places":World.RealmNames[r],button)){legendsWorld=r;legendsScroll=Vector2.zero;GUIUtility.ExitGUI();}}
  if(legendsWorld==0){DrawLegendPlaces();return;}
  var peoples=CivilisationCatalog.PeoplesOf(legendsWorld).Where(c=>world.NationOfPeople(c)>=0).ToList();bool told=peoples.Any(c=>world.PeopleDetail(world.NationOfPeople(c))>=2),yours=world.WorldFoundByYou(legendsWorld);
  GUILayout.BeginArea(new Rect(84,162,560,570));legendsScroll=GUILayout.BeginScrollView(legendsScroll);
  if(!yours){GUILayout.Label("Known only from travellers' tales. Your own people have found no way to this world, so no agents can be sent there.",new GUIStyle(body){normal={textColor=new Color(1f,.84f,.42f)},wordWrap=true});GUILayout.Space(8);}
  GUILayout.Label(World.RealmTexts[legendsWorld],body);GUILayout.Space(8);GUILayout.Label("History",heading);GUILayout.Label(told?world.WorldHistory(legendsWorld):"Its history is unknown. Learn the customs of one of its peoples, and the story of the world comes with it.",body);
  GUILayout.EndScrollView();GUILayout.EndArea();
  float y=162,step=peoples.Count==0?57:Mathf.Min(57,570f/peoples.Count);
  foreach(int civ in peoples){int o=world.NationOfPeople(civ),detail=world.PeopleDetail(o);var row=new Rect(664,y,532,step-5);bool canOpen=detail>=1;
   if(canOpen&&GUI.Button(new Rect(row.x,row.y,row.width-132,row.height),"",button)){legendsPeople=civ;civLoreScroll=Vector2.zero;GUIUtility.ExitGUI();}else if(!canOpen)GUI.Box(new Rect(row.x,row.y,row.width-132,row.height),"");
   float faceH=row.height-8;var face=canOpen?Portrait(CivilisationCatalog.Portraits[civ]):null;var at=new Rect(row.x+6,row.y+4,faceH*.75f,faceH);if(face!=null)DrawPortrait(at,face);else Fill(at,new Color(.02f,.02f,.04f));var e=CivLore.Of(civ);
   GUI.Label(new Rect(row.x+48,row.y+3,350,22),canOpen?CivilisationCatalog.Names[civ]:"An unknown people",hudLabel);GUI.Label(new Rect(row.x+48,row.y+24,350,20),detail>=2&&e!=null?e.Epithet:detail==1?"Little is known of them.":"Only rumour.",small);
   if(detail<3&&yours){string reason=world.SpyReason(o);bool was=GUI.enabled;GUI.enabled=was&&reason=="";if(GUI.Button(new Rect(row.xMax-126,row.y,126,row.height),"Send agents\n"+world.SpyPrice(o)+" gold",button)){status=world.SendAgents(o)?"Your agents have returned.":world.SpyReason(o);GUI.enabled=was;GUIUtility.ExitGUI();}GUI.enabled=was;}
   else if(detail<3)GUI.Label(new Rect(row.xMax-126,row.y,126,row.height),"No way there\nis known",new GUIStyle(small){alignment=TextAnchor.MiddleCenter,wordWrap=true});
   y+=step;}
 }
 // The Places page: every landmark your people have found, with where it is, what is known of it, and what the scouts saw.
 void DrawLegendPlaces(){
  var places=world.FoundLandmarks();
  GUILayout.BeginArea(new Rect(84,166,1112,566));legendsScroll=GUILayout.BeginScrollView(legendsScroll);
  if(places.Count==0)GUILayout.Label("Nothing has been recorded yet. Strange places your explorers find are written here.",body);
  foreach(var g in places){
   var near=world.cities.Where(c=>c.owner==0&&world.At(c.x,c.y)!=null&&world.At(c.x,c.y).realm==0).OrderBy(c=>world.Distance(c.x,c.y,g.x,g.y)).FirstOrDefault();
   string where=near==null?"Far from any city of yours":"Near "+near.name;bool known=world.GateExplained(0,g);var twin=world.GateTwin(g);
   GUILayout.Label(world.LandmarkTitle(0,g),heading);
   GUILayout.Label(where+"   ·   "+world.LandmarkStatus(0,g)+(known&&twin!=null?"   ·   It leads to the "+World.RealmNames[twin.realm]+".":""),small);
   string seen=world.LandmarkDiscovery(g);int cut=seen.IndexOf("\n\n");GUILayout.Label(cut>0?seen.Substring(0,cut):seen,body);GUILayout.Space(14);
  }
  GUILayout.EndScrollView();GUILayout.EndArea();
 }
 // Which worlds you know, how many are hidden and how many gateways you have explained, worked out at most once every two
 // seconds (owner report, 20 Dec 2026: the Realms screen was slow; these scans of the whole map ran on every event).
 sealed class WorldsKnown{public World world;public int turn;public float at;public HashSet<int> known=new HashSet<int>();public int hidden,gates;public bool hint;}
 WorldsKnown worldsKnown;GUIStyle worldsWrap;
 WorldsKnown WorldsNow(){float now=Time.realtimeSinceStartup;var k=worldsKnown;if(k!=null&&k.world==world&&k.turn==world.turn&&now>=k.at&&now-k.at<2f)return k;
  k=new WorldsKnown{world=world,turn=world.turn,at=now};for(int r=0;r<=World.RealmCount;r++)if(world.RealmDiscovered(0,r))k.known.Add(r);
  k.hidden=Enumerable.Range(1,world.RealmsHere).Count(r=>world.WorldMade(r)&&!k.known.Contains(r));k.hint=k.hidden>0&&Enumerable.Range(1,world.RealmsHere).Any(r=>world.WorldKnownAtHome(r)||k.known.Contains(r));
  k.gates=world.tiles.Count(t=>t.realm==0&&t.gateLink>0&&t.seen&&world.GateExplained(0,t));worldsKnown=k;return k;}
 void DrawWorldSwitcher(){
  if(!world.HasRealms)return;
  var sum=WorldsNow();if(worldsWrap==null)worldsWrap=new GUIStyle(small){wordWrap=true};
  var panel=new Rect(800,0,350,500);GUI.Box(panel,"");float y=10;
  GUI.Label(new Rect(panel.x+14,y,panel.width-28,28),"Worlds",heading);y+=32;
  for(int r=0;r<=World.RealmCount;r++){
   if(!sum.known.Contains(r))continue;
   var row=new Rect(panel.x+12,y,panel.width-24,30);if(r==viewRealm)Fill(new Rect(row.x-4,row.y-2,row.width+8,row.height+4),UiAccent);
   if(GUI.Button(row,(r==viewRealm?"▸ ":"")+World.RealmNames[r]+(r==viewRealm?" (on the map)":""),button)){ShowRealm(r);GUIUtility.ExitGUI();}
   y+=36;
  }
  // What the world on the map is like.
  y+=4;GUI.Label(new Rect(panel.x+14,y,panel.width-28,22),World.RealmNames[viewRealm],hudTitle);y+=24;GUI.Label(new Rect(panel.x+14,y,panel.width-28,70),World.RealmTexts[viewRealm],worldsWrap);y+=74;
  int hidden=sum.hidden;
  if(sum.hint){GUI.Label(new Rect(panel.x+14,y,panel.width-28,54),hidden+" parallel world"+(hidden==1?" is":"s are")+(world.gatesLocked?" sealed behind the ancient gateways.":" still unknown. Find an ancient gateway and move a land unit onto it to cross over."),worldsWrap);y+=58;}
  int gates=sum.gates;if(gates>0){GUI.Label(new Rect(panel.x+14,y,panel.width-28,22),"Gateways known: "+gates,small);y+=28;}
  if(GUI.Button(new Rect(panel.x+12,y,panel.width-24,34),"Book of Legends",button)){legendsOpen=true;world.ForgetWorldsFound();legendsScroll=Vector2.zero;GUIUtility.ExitGUI();}
 }
 // The strip's own place on the screen, for drawing it and for keeping presses on it from the map beneath (BuildHudRects). Owner report,
 // 27 Dec 2026: at home it was not kept from the map, which took every press, so the button led nowhere. It rises with the tile card,
 // but holds still while the pointer is on it.
 float bannerLift;
 Rect RealmBannerRect{get{return new Rect(472+MidShift,708+BottomShift-bannerLift,336,30);}}
 bool RealmBannerShown(){return world!=null&&(viewRealm>0||!globeZoom&&QuickRealm()>0);}
 bool OnRealmBanner(Vector2 p){return RealmBannerShown()&&RealmBannerRect.Contains(p);}
 // A banner on the map while you look at a parallel world.
  void DrawRealmBanner(){
  if(!RealmBannerShown())return;if(!OnRealmBanner(Event.current.mousePosition))bannerLift=tileCardGrow;
  // At home, the same button in the same place leads back to the world last looked at (owner, 21 Dec 2026: "this needs to be
  // applied both ways"), so the pointer need not move to go there and back. It shows once another world is known.
  if(viewRealm==0){int to=QuickRealm();var h=RealmBannerRect;
   Fill(h,new Color(.06f,.1f,.2f,.92f));Fill(new Rect(h.x,h.y,h.width,2),UiAccent);GUI.Label(new Rect(h.x+8,h.y+4,140,22),"In the home world",hudLabel);
   if(FitButton(new Rect(h.xMax-178,h.y+3,172,24),World.RealmNames[to]))ShowRealm(to);return;}
  lastOtherRealm=viewRealm;var r=RealmBannerRect;
  Fill(r,new Color(.18f,.06f,.2f,.92f));Fill(new Rect(r.x,r.y,r.width,2),UiAccent);
  GUI.Label(new Rect(r.x+8,r.y+4,200,22),"In the "+World.RealmNames[viewRealm],hudLabel);
  if(GUI.Button(new Rect(r.xMax-118,r.y+3,112,24),"Home world",button)){ShowRealm(0);}
 }
 // When one of your units comes through a gateway the map follows it into the other world.
 void FollowGateArrival(){
  if(world==null||world.lastGateArrival<0)return;int r=world.lastGateArrival;world.lastGateArrival=-1;
  var u=Selected();if(u!=null&&world.RealmOf(u.x,u.y)==r)FocusTile(u.x,u.y);else ShowRealm(r);
 }
}
}
