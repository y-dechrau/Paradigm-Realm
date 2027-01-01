using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Tutorial (owner request, 31 Oct 2026; rewritten as full lessons, owner request 2 Dec 2026): every basic operation and mechanic
// in 23 lessons. They were spoken by a guide character, Divus Maximus, with his picture; the owner had him removed from the game
// on 12 Dec 2026, so the lessons are now plain words from an unnamed adviser, with no picture and no voice of their own.
//  - Core lessons come in order. A lesson that asks for an action ("To do") finishes by itself when the player does it; the others
//    have a Next button, and an action lesson can be skipped.
//  - Once the first city stands, a lesson whose moment comes (the first beast or camp in sight, meeting a people, an empty
//    treasury, a city in disorder, faith near a pantheon, a gateway heard of) is brought forward and shown next.
//  - The lesson book (the panel's Lessons button, or Settings > Tutorial lessons) lists every lesson; any can be read again at any
//    time, with the tutorial on or off.
// Everything said here was checked against the game's code on 2 Dec 2026 (keys, button labels, numbers). Change the text when the
// rules change. Progress is kept on this computer (PlayerPrefs), not in the save. The panel is drawn on the map only, never over
// the city, research or other full screens, so lessons about a screen are read before it is opened.
public partial class RealmGame {
 const string AdviserName="Your adviser";
 sealed class Lesson{public string id,title,text,todo;public Func<RealmGame,bool> done,early;}
 static readonly Lesson[] Lessons={
  new Lesson{id="look",title="Look around",todo="Zoom or move the map.",
   text="First, the lay of the land. Roll the mouse wheel to zoom. To move the map, hold the middle button and drag, press the arrow keys (or W, A, S and D), or rest the pointer on the screen's edge. Click the small map in the corner to jump about. Hover over any tile and its card says what it is and what it yields; hold Alt for the whole story.",
   done=g=>g.LookedAround()},
  new Lesson{id="select",title="Your units",
   text="Left-click a unit to choose it. Its card along the bottom shows its health, its moves and its orders; More opens every order it has. You begin with a Settler, a Warrior and a Worker. Tab picks the next unit waiting for orders, and at the start of each turn the game picks them for you, one after another (Settings can stop that)."},
  new Lesson{id="found",title="Found your first city",todo="Found a city.",
   text="Choose the Settler and press Found, or B. The pulsing green outline marks the best spot nearby, and More has Go to the suggested site. Good ground has fresh water, food and a hill or two. The new city opens by itself: pick something for it to make, then Back to map.",
   done=g=>g.world.cities.Any(c=>c.owner==0)},
  new Lesson{id="city",title="Inside a city",todo="Open your city again: double-click it.",
   text="Double-click your city, or choose it and press Open city. On the left, the land its people work: click a tile to put a citizen there or take one off. In the middle, its food, shields, science, gold and faith (hover for where each comes from), its growth, its mood and its citizens. On the right, what it makes. Back to map, or Esc, brings you out.",
   done=g=>g.TutorialSaw("City")},
  new Lesson{id="build",title="What a city makes",todo="Give a city something to make.",
   text="A city has two lines, one for units and one for buildings, and they share its shields. Click a unit or building on the right to add it to its line; Buy finishes the one under way for gold. Cities train Settlers, Workers, Scouts and other helpers. Soldiers are raised by the whole nation on Military > Forces, which a later lesson shows. Buildings also take timber and stone as they go up.",
   done=g=>g.world.cities.Any(c=>c.owner==0&&(c.build>=0||c.buildingProject>=0||c.queue.Count>0||c.buildingQueue.Count>0))},
  new Lesson{id="research",title="Research",todo="Open Research.",
   text="Every discovery opens new units, buildings and ways to rule. Open Research on the left menu, or click the card at the top left. Click a technology to read about it, then Research to start it. Add to the research queue lines up more, and brings in whatever they need first.",
   done=g=>g.TutorialSaw("Research")},
  new Lesson{id="ages",title="The ages",
   text="Every age holds great technologies among many smaller ones. Know four of an age's great technologies and the age is complete: you choose an edict, and the next age opens. Science comes from your cities' trade and from scientists. Empire on the left sets how much of your trade goes to science, to the army and to gold."},
  new Lesson{id="move",title="Moving units",todo="Send a unit somewhere.",
   text="Choose your Warrior, then right-click a tile, or hold the right button, drag and let go. A line shows the way it will take, with the turns it needs. Explore sends a unit off on its own to find villages, ruins and neighbours. X cancels an order.",
   done=g=>g.world.units.Any(u=>u.owner==0&&(u.hasOrder||u.exploring))},
  new Lesson{id="turn",title="Ending the turn",todo="End the turn.",
   text="When everyone has orders, press END TURN, or Enter. Skip, or Space, lets a unit wait a turn, and Fortify digs a soldier in. Units without orders never stop the turn, so look before you end it. Between turns cities grow, research moves on and your rivals take their turns.",
   done=g=>g.world.turn>g.lessonTurn},
  new Lesson{id="workers",title="Workers",todo="Set a Worker to work.",
   text="Workers build roads, farms and mines on your own land. Farm or Mine on wooded ground clears the trees first; Clear only clears them. A greyed-out job needs a technology you lack. More > Auto develop lets the Worker choose for itself. R plans a road: click where it should end, Shift-click for a bend, right-click to cancel.",
   done=g=>g.world.units.Any(u=>u.owner==0&&u.type==1&&(u.job>0||u.autoWork||u.roadOrder))},
  new Lesson{id="land",title="Reading the land",
   text="Every tile gives food, shields and trade. Woods give timber and hills give stone when worked; hills also help defenders. A city by fresh water can grow larger. Resources show once you know the technology that reveals them, and a worked one gives extra; luxuries keep people content. Tribal villages may join you, and ruins hold something for whoever searches them first. Some keep more in their depths, which open as your people learn."},
  new Lesson{id="growth",title="Growth",
   text="A city grows when its food store fills. It stops at size 6, or 8 beside fresh water; an Aqueduct lifts that to 12, and developed food resources add more. On the city screen, drag citizens between Working, Entertainers, Scientists and Tax collectors. Focus says what the city prefers, and Auto-manage runs it for you."},
  new Lesson{id="order",title="Keeping order",
   text="Every citizen is content or unhappy. When the unhappy outnumber the content, the city falls into disorder: no production, no gold and no growth. Entertainers, a Temple, luxuries and a Golden Age all help. The Why? button on the city screen says what is wrong and what would mend it.",
   early=g=>g.world.cities.Any(c=>c.owner==0&&g.world.Disorder(c))},
  new Lesson{id="gold",title="Gold",
   text="Gold comes from trade and tax collectors. Once you know "+TechnologyCatalog.Called("wheel")+" or "+TechnologyCatalog.Called("sailing")+", join every town to your capital by road, river or sea: a town left cut off keeps only half its trade. Soldiers, buildings and cities cost upkeep every turn; roads are free, highways are not. Soldiers cost double outside your borders. Let the treasury run dry and your treasurer comes knocking: first fewer citizens are content and soldiers fight weaker, then soldiers desert, then buildings are sold.",
   early=g=>g.world.gold<=0||g.world.nations[0].arrears>0},
  new Lesson{id="materials",title="Timber and stone",
   text="Buildings, boats, catapults, bridges and forts need timber and stone as well as gold. Every city gathers a little of each; worked woods add timber and worked hills add stone. A building's gold is paid when it starts, its timber and stone as the work goes. Click either in the top bar to see what comes in and what is waiting."},
  new Lesson{id="forces",title="Raising soldiers",todo="Open Military.",
   text="Open Military on the left. Forces is where the nation raises its soldiers: choose the city they deploy at, then Raise. Arms output decides how fast orders are filled, and service capacity how many soldiers your people can keep. Mobilise in a war for more, at a cost to every city's shields.",
   done=g=>g.TutorialSaw("Military")},
  new Lesson{id="combat",title="Fighting",
   text="Attack by moving a soldier onto the enemy; you are shown how the fight should go first. Hills and forts help a defender, and a city defends three times as hard. A fortified soldier holds better and heals. G stacks the units on a tile so they move together, and soldiers then shield the civilians among them. Open ground holds three soldiers, a fort four, a town five. When a stack attacks a town, your other stacks beside it join in."},
  new Lesson{id="wild",title="Beasts and barbarians",
   text="Wild beasts roam outside every border and never set foot inside one. Barbarian camps send raiders to plunder towns and farms. A soldier attacks a beast, a raider or a camp by moving onto it, and burning a camp pays gold. Left-click a camp you have found to pay it off for a while, or hire its raiders against a rival.",
   early=g=>g.WildInSight()},
  new Lesson{id="expand",title="More cities",
   text="One city is not yet an empire. Cities train Settlers, and each takes a citizen and the city's food store. You may have two Settlers at a time, more as your cities grow, and two Workers per city. More cities bring more of everything, but each one beyond the fourth makes technology a little dearer."},
  new Lesson{id="faith",title="Faith",
   text="Faith gathers in your cities a little every turn, more with a Shrine and a Temple. When the bar on the Religion page is full you make a choice: first a faith, and later three teachings. That is four choices in a whole game. Faith then spreads by itself to cities nearby, along roads and trade.",
   early=g=>g.world.FaithReady(0)&&g.world.OwnFaith(0)<0},
  new Lesson{id="neighbours",title="Neighbours",
   text="When you meet another people, their leader's Court opens. Diplomacy on the left shows the Council of everyone you have met; double-click a leader to talk. Open borders, non-aggression, trade, research and defence pacts build trust; gifts and envoys warm a leader, and every leader has an agenda. War without a just cause frightens everyone.",
   early=g=>g.world.met.Skip(1).Any(m=>m)},
  new Lesson{id="gates",title="Strange places",
   text="Strange works of ancient stone stand here and there about the land, and travellers' tales point the way to some. Each one your explorers find is marked on your map and written in the Book of Legends (open Realms on the left). Keep a Scout, Medic or Priest on one for two turns and they may learn what it is; then its Examine order shows what can be done with it.",
   early=g=>g.world.gatesFound!=null&&g.world.gatesFound.Count>0||g.world.gateHints!=null&&g.world.gateHints.Count>0},
  new Lesson{id="victory",title="Winning, and saving",
   text="You win by holding every rival capital, by finishing Transcendence, or by spreading your faith across the world's people, unless you switched that one off when you began. Victory on the left shows the race and what each asks. Ctrl+S saves, Esc opens the game menu, and the game also saves itself as you go. That is everything: the realm is yours."},
 };
 const string WelcomeTitle="Welcome, ruler";
 const string WelcomeText="These lessons teach everything you need to rule, one at a time: finding your way round the map, founding cities, research, soldiers, faith, your neighbours and the ways to win. A lesson that asks you to do something waits until you have done it. You can hide them, skip one or end them at any moment, and read any again from the Lessons button.";
 // tutorialStep: -1 off, 0 the welcome card, 1 lessons running. tutorialLesson: the lesson on show (index in Lessons, -1 none).
 bool tutorialOn,tutorialMinimised,tutorialCitySeen,tutorialResearchSeen,lessonBook;int tutorialStep=-1,tutorialLesson=-1,tutorialReading=-1;
 readonly HashSet<string> lessonsDone=new HashSet<string>(),screensSince=new HashSet<string>();
 int lessonTurn;float lessonCamI,lessonCamJ,lessonZoom;float tutorialPanelH=126;
 // ---- What the lessons watch ----
 bool TutorialSaw(string screen){return screensSince.Contains(screen);}
 bool LookedAround(){return Mathf.Abs(camI-lessonCamI)+Mathf.Abs(camJ-lessonCamJ)>.5f||Mathf.Abs(isoWidth-lessonZoom)>.5f;}
 bool WildInSight(){return world.animals!=null&&world.animals.Any(a=>world.Visible(a.x,a.y))||world.camps!=null&&world.camps.Any(c=>c.seen)||world.raiders!=null&&world.raiders.Any(r=>world.Visible(r.x,r.y));}
 // Called every frame before the screens are drawn: which full screens have been open since the lesson began.
 void NoteTutorialScreens(){if(tutorialGame)return;if(tutorialStep<1&&tutorialReading<0)return;if(cityScreen){screensSince.Add("City");tutorialCitySeen=true;}if(researchScreen){screensSince.Add("Research");tutorialResearchSeen=true;}if(detailsScreen!="")screensSince.Add(detailsScreen);}
 // ---- Order ----
 int LessonIndex(string id){return Array.FindIndex(Lessons,l=>l.id==id);}
 bool LessonDone(int i){return lessonsDone.Contains(Lessons[i].id);}
 // The next lesson: one whose moment has come (once a city stands), else the first not yet done, in order.
 int NextLesson(){
  if(world!=null&&LessonDone(LessonIndex("found")))for(int i=0;i<Lessons.Length;i++)if(!LessonDone(i)&&Lessons[i].early!=null&&SafeTest(Lessons[i].early))return i;
  for(int i=0;i<Lessons.Length;i++)if(!LessonDone(i)&&!LessonIdle(i))return i;return -1;}
 // A lesson about something this game does not have: the strange places, in a game with no other world (19 Dec 2026).
 bool LessonIdle(int i){return Lessons[i].id=="gates"&&world!=null&&!world.HasRealms;}
 bool SafeTest(Func<RealmGame,bool> f){try{return f(this);}catch(Exception){return false;}}
 void BeginLesson(int i){tutorialLesson=i;screensSince.Clear();lessonTurn=world!=null?world.turn:0;lessonCamI=camI;lessonCamJ=camJ;lessonZoom=isoWidth;tutorialMinimised=false;}
 void FinishLesson(){if(tutorialLesson>=0)lessonsDone.Add(Lessons[tutorialLesson].id);int next=NextLesson();if(next<0){tutorialStep=-1;tutorialLesson=-1;}else BeginLesson(next);SaveTutorialProgress();}
 // ---- Settings and progress ----
 void LoadTutorialSettings(){tutorialOn=PlayerPrefs.GetInt("RealmTutorialOn",1)==1;tutorialStep=Mathf.Min(1,PlayerPrefs.GetInt("RealmTutorialStep",-1));lessonsDone.Clear();foreach(var id in PlayerPrefs.GetString("RealmTutorialLessons","").Split(','))if(id!="")lessonsDone.Add(id);}
 void SaveTutorialProgress(){PlayerPrefs.SetInt("RealmTutorialOn",tutorialOn?1:0);PlayerPrefs.SetInt("RealmTutorialStep",tutorialStep);PlayerPrefs.SetString("RealmTutorialLessons",string.Join(",",lessonsDone));PlayerPrefs.Save();}
 // A new game starts the lessons from the beginning when the tutorial is switched on.
 void StartTutorialForNewGame(){tutorialReading=-1;lessonBook=false;if(!tutorialOn){tutorialStep=-1;tutorialLesson=-1;return;}tutorialStep=0;tutorialLesson=-1;lessonsDone.Clear();tutorialMinimised=false;tutorialCitySeen=false;tutorialResearchSeen=false;SaveTutorialProgress();}
 void RestartTutorial(){tutorialOn=true;tutorialStep=1;lessonsDone.Clear();tutorialReading=-1;BeginLesson(0);SaveTutorialProgress();}
 // ---- Drawing ----
 GUIStyle lessonText;
 GUIStyle LessonText(){if(lessonText==null)lessonText=new GUIStyle(small){wordWrap=true,fontSize=13,clipping=TextClipping.Overflow};return lessonText;}
 const float PanelW=660,TextX=18;
 void DrawTutorial(){
  if(tutorialGame||world==null||world.result!="")return;/* the playable tutorial has its own panel (TutorialGameUI.cs) */
  bool was=GUI.enabled;GUI.enabled=true;
  if(lessonBook){DrawLessonBook();GUI.enabled=was;return;}
  // A lesson read from the book, whether or not the tutorial is on.
  if(tutorialReading>=0){DrawLessonPanel(tutorialReading,true);GUI.enabled=was;return;}
  if(!tutorialOn||tutorialStep<0){GUI.enabled=was;return;}
  if(tutorialStep==0){DrawWelcome();GUI.enabled=was;return;}
  if(tutorialLesson<0||tutorialLesson>=Lessons.Length){int next=NextLesson();if(next<0){tutorialStep=-1;SaveTutorialProgress();GUI.enabled=was;return;}BeginLesson(next);}
  var lesson=Lessons[tutorialLesson];
  if(lesson.done!=null&&SafeTest(lesson.done)&&Event.current.type==EventType.Layout){FinishLesson();GUI.enabled=was;return;}
  if(tutorialMinimised){/* hidden: a labelled button brings the lesson back (it was the guide's face until 12 Dec 2026) */if(FitButton(TutorialRect(),"Show lesson"))tutorialMinimised=false;GUI.enabled=was;return;}
  DrawLessonPanel(tutorialLesson,false);
  GUI.enabled=was;
 }
 void DrawWelcome(){
  Fill(FullCanvas,new Color(0,0,0,.55f));var card=new Rect(290,254,700,252);DrawGuideFrame(card);
  GUI.Label(new Rect(card.x+28,card.y+22,card.width-56,36),WelcomeTitle,title);
  GUI.Label(new Rect(card.x+28,card.y+70,card.width-56,110),WelcomeText,new GUIStyle(body){wordWrap=true});
  if(GUI.Button(new Rect(card.x+28,card.yMax-56,312,38),"Show me how to play",button)){tutorialStep=1;lessonsDone.Clear();BeginLesson(0);SaveTutorialProgress();}
  if(GUI.Button(new Rect(card.xMax-340,card.yMax-56,312,38),"I know how to play (skip)",button)){tutorialStep=-1;SaveTutorialProgress();}
 }
 // One lesson in the panel under the top bar, sized to its text so nothing is ever cut.
 void DrawLessonPanel(int i,bool reading){
  var lesson=Lessons[i];var style=LessonText();float tw=PanelW-TextX-14;
  float textH=style.CalcHeight(new GUIContent(lesson.text),tw);bool todo=!reading&&lesson.todo!=null;
  tutorialPanelH=Mathf.Max(104,34+textH+(todo?26:6)+36);
  var panel=TutorialRect();DrawGuideFrame(panel);
  // The lesson's name, shrunk if it would not fit beside its number.
  var countStyle=new GUIStyle(small){alignment=TextAnchor.MiddleRight};GUI.Label(new Rect(panel.xMax-92,panel.y+8,80,22),(i+1)+" / "+Lessons.Length,countStyle);
  var titleStyle=new GUIStyle(hudTitle);float room=panel.width-TextX-100;while(titleStyle.CalcSize(new GUIContent(lesson.title)).x>room&&titleStyle.fontSize>10)titleStyle.fontSize--;
  GUI.Label(new Rect(panel.x+TextX,panel.y+6,room,26),lesson.title,titleStyle);
  GUI.Label(new Rect(panel.x+TextX,panel.y+34,tw,textH),lesson.text,style);
  float y=panel.y+34+textH+4;
  if(todo){var gold=new GUIStyle(style){fontStyle=FontStyle.Bold};gold.normal.textColor=new Color(1f,.82f,.32f);GUI.Label(new Rect(panel.x+TextX,y,tw,22),"To do: "+lesson.todo+"  The lesson moves on when you have.",gold);}
  float by=panel.yMax-32;float bx=panel.x+TextX;
  if(reading){if(GUI.Button(new Rect(bx,by,110,26),"Close",button))tutorialReading=-1;if(GUI.Button(new Rect(bx+118,by,110,26),"Lessons",button)){lessonBook=true;tutorialReading=-1;}return;}
  if(lesson.done==null){if(GUI.Button(new Rect(bx,by,130,26),i==LessonIndex("victory")?"Finish":"Next",button))FinishLesson();}
  else if(GUI.Button(new Rect(bx,by,130,26),"Skip this step",button))FinishLesson();
  if(GUI.Button(new Rect(bx+138,by,110,26),"Lessons",button))lessonBook=true;
  if(GUI.Button(new Rect(panel.xMax-226,by,100,26),"Hide",button))tutorialMinimised=true;
  if(GUI.Button(new Rect(panel.xMax-118,by,110,26),"End tutorial",button)){tutorialStep=-1;tutorialLesson=-1;SaveTutorialProgress();}
 }
 // Every lesson, to read again (owner request, 2 Dec 2026).
 static readonly Rect BookRect=new Rect(260,90,760,620);
 void DrawLessonBook(){
  Fill(FullCanvas,new Color(0,0,0,.55f));var r=BookRect;DrawGuideFrame(r);
  GUI.Label(new Rect(r.x+24,r.y+14,r.width-48,30),"Lessons",heading);
  GUI.Label(new Rect(r.x+24,r.y+46,r.width-48,22),"Choose a lesson to read it again. Those you have finished say so.",small);
  int half=(Lessons.Length+1)/2;
  for(int i=0;i<Lessons.Length;i++){int col=i<half?0:1,row=i<half?i:i-half;var b=new Rect(r.x+24+col*362,r.y+78+row*41,350,34);
   if(GUI.Button(b,(i+1)+".  "+Lessons[i].title+(LessonDone(i)?"   (done)":""),button)){lessonBook=false;tutorialReading=i;}}
  if(GUI.Button(new Rect(r.x+24,r.yMax-46,200,32),"Close",button))lessonBook=false;
  if(world!=null&&GUI.Button(new Rect(r.xMax-264,r.yMax-46,240,32),"Start the lessons again",button)){lessonBook=false;RestartTutorial();}
 }
 bool TutorialShown(){if(tutorialGame)return TutPanelShown();return (lessonBook||tutorialReading>=0||tutorialOn&&tutorialStep>0)&&world!=null&&world.result==""&&!guide;}
 Rect TutorialRect(){if(tutorialGame)return TutPanelRect();if(lessonBook)return new Rect(-4000,-4000,9000,9000);return tutorialMinimised&&tutorialReading<0?new Rect(384,LessonTop-VShift,132,30):new Rect(384,LessonTop-VShift,PanelW,tutorialPanelH);}
 // Just below the research card (owner rule: no cut text; at y 44 the panel covered the end of the card on most displays).
 const float LessonTop=104;
 void DrawGuideFrame(Rect r){RealmFrame(r,.96f);}// the game's one border (RealmFrame.cs, owner request 4 Dec 2026)
 // For the checks: the lesson texts, ids and order.
 public static int LessonCount{get{return Lessons.Length;}}
 public static string LessonId(int i){return Lessons[i].id;}
 public static string LessonBody(int i){return Lessons[i].text;}
 public static bool LessonWaits(int i){return Lessons[i].done!=null;}
}
}
namespace ParadigmRealm {
// Which world the map shows (owner request, 31 Oct 2026): the home world (0) or a parallel world (1-5), switched on the Realms
// screen or by looking at a unit or tile in another world.
public partial class RealmGame {
 int viewRealm,atlasRealm;
 int ViewTop{get{return world.RealmTop(viewRealm);}}
 int ViewRows{get{return world.RealmBottom(viewRealm)-world.RealmTop(viewRealm);}}
}
}
