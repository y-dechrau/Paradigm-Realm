using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The playable tutorial's screens (TutorialGame.cs holds the chapters): the chapter page opened from the main menu, the panel with the
// step in hand, the strip that carries it below a full page, and the gold rings that show where to press. A game that was paused at
// the menu is kept whole behind the tutorial and is put back when the player leaves; the tutorial itself is never saved.
public partial class RealmGame {
 const string TutPrefs="RealmTutorialGame";int tutFinishedMask=-1;
 int TutFinished{get{if(tutFinishedMask<0){try{tutFinishedMask=PlayerPrefs.GetInt(TutPrefs,0)&((1<<World.TutorialChapters)-1);}catch{tutFinishedMask=0;}}return tutFinishedMask;}
  set{tutFinishedMask=value;if(!devRun){try{PlayerPrefs.SetInt(TutPrefs,value);PlayerPrefs.Save();}catch{}}}}
 bool TutChapterDone(int n){return (TutFinished&(1<<(n-1)))!=0;}
 int TutNextChapter(){for(int n=1;n<=TutChapters.Length;n++)if(!TutChapterDone(n))return n;return 1;}
 // ---------- beginning, leaving, keeping ----------
 void TutStart(int chapter){
  TutorialPlaces places;var made=World.TutorialWorld(chapter,out places);
  if(!tutorialGame)tutKept=new TutKept{world=world,selected=selected,cityId=cityId,viewRealm=viewRealm,isoWidth=isoWidth,camI=camI,camJ=camJ,path=activeSavePath,status=status,rename=renameText,session=hasSession,yields=TileYieldsOn,story=openingStory};
  tutorialGame=true;world=made;tutAt=places;tutChapter=chapter;TutScreensClear();hasSession=true;activeSavePath=null;renameText=world.civilisationName;status="";TileYieldsOn=false;
  tutUnits.Clear();foreach(var u in world.units.Where(u=>u.owner==0)){string who=u.type==0?"settler":u.type==1?"worker":u.type==3?"scout":u.type==World.SwordsmanUnit?"band"+tutUnits.Count(k=>k.Key.StartsWith("band")):"warrior";if(!tutUnits.ContainsKey(who))tutUnits[who]=u.id;}
  tutTech=chapter==4?TechnologyCatalog.Index(World.TutorialNext):-1;tutOver=false;tutHidden=false;tutAskKeep=false;isoWidth=96;TutFocus(places.home);TutBegin(0);}
 void TutScreensClear(){
  mainMenu=false;tutorialPage=false;nameSetup=false;loadScreen=false;pauseMenu=false;settingsScreen=false;saveAsScreen=false;guide=false;confirmNew=false;confirmQuit=false;openingStory=false;TutClosePages();ResetDiplomacyUI();TutAsksClear();
  selected=-1;cityId=-1;cityOrigin=-1;pendingUnit=-1;foundStage=0;tilePicker=false;endTurnList=false;moreActions=false;moveMode=false;roadMode=false;gateScene=null;gatePanel=null;campPanel=-1;sitePanel=-1;materialsPanel=false;miniResOpen=false;realmMenuOpen=false;lessonBook=false;tutorialReading=-1;viewRealm=0;atlasTexture=null;globeZoom=false;ResetMapGesture();}
 // A game started or loaded never inherits anything from the tutorial, whatever way led there.
 void TutDrop(){if(!tutorialGame)return;tileYieldsPref=tutKept!=null&&tutKept.yields;tutorialGame=false;tutorialPage=false;tutKept=null;tutWanted.Clear();tutUnits.Clear();TutAsksClear();}
 // Questions still waiting for a yes belong to the world they were asked in: none may be answered in another.
 void TutAsksClear(){oldRoadUnit=-1;forcesConfirm=null;forcesConfirmDo=null;forcesTownPick=0;forcesPick=-1;councilConfirm=null;councilConfirmDo=null;valleyTalk=-1;composeWith=-1;composePicking=false;debtAdviserOpen=false;pauseQuit=false;overwriteSave=false;legendsOpen=false;gameEndHidden=false;}
 void CloseCityPage(){cityScreen=false;moodPanel=false;resourcePanel=false;GUI.FocusControl(null);var origin=world.cities.Find(a=>a.owner==0&&a.id==cityOrigin);if(origin!=null)FocusTile(origin.x,origin.y);cityOrigin=-1;}
 void TutBegin(int step){
  tutStep=step;tutLook=12;tutFailed=false;tutDoneAt=-1;tutLost="";var s=TutNow;if(s==null){TutChapterOver();return;}
  tutTurn=world.turn;tutGold=world.gold;if(s.begin!=null)s.begin(this);tutCamI=camI;tutCamJ=camJ;tutZoom=isoWidth;TutWants();}
 void TutChapterOver(){tutOver=true;tutWanted.Clear();if(tutChapter==1)TutFocus(tutAt.home);TutFinished=TutFinished|(1<<(tutChapter-1));}
 // Back to the chapter page or the menu: whatever was paused there before is put back exactly as it was.
 void TutLeave(bool toPage){
  if(!tutorialGame)return;var k=tutKept;tutKept=null;tutWanted.Clear();tutUnits.Clear();TutScreensClear();
  if(k!=null){world=k.world;selected=k.selected;cityId=k.cityId;viewRealm=k.viewRealm;isoWidth=k.isoWidth;camI=k.camI;camJ=k.camJ;activeSavePath=k.path;status=k.status;renameText=k.rename;hasSession=k.session;openingStory=k.story;TileYieldsOn=k.yields;}
  tutorialGame=false;
  mainMenu=true;tutorialPage=toPage;}
 // At the very end the little country may be kept as an ordinary game.
 void TutKeep(){if(!tutorialGame)return;bool yields=tutKept!=null&&tutKept.yields;TileYieldsOn=yields;tutorialGame=false;tutKept=null;tutWanted.Clear();TutScreensClear();world.TutorialCalm(false);world.lifeways=true;activeSavePath=null;hasSession=true;var u=world.units.FirstOrDefault(a=>a.owner==0);selected=u==null?-1:u.id;Center();status="This land is yours now. Save it when you like.";}
 // ---------- each frame ----------
 void TutTick(){
  if(!tutorialGame||world==null||mainMenu||turnRunning)return;
  // A people that dies out in a lesson begins the chapter again; the end of a game is no part of the tutorial.
  if(world.result!=""){int again=tutChapter;TutStart(again);status="Your people were lost, so the chapter begins again.";return;}
  // Nothing opens by itself but what the step in hand is about.
  if(!TutAllows("research"))world.researchPrompts.Clear();world.buildPrompts.Clear();if(!TutAllows("contact"))world.newContacts.Clear();
  world.buildNotices.Clear();if(world.rivalCalls!=null)world.rivalCalls.Clear();if(world.faithEvents!=null)world.faithEvents.Clear();if(world.offers!=null)world.offers.RemoveAll(o=>o.to==0);
  if(tutOver)return;var s=TutNow;if(s==null)return;
  // A new step never begins with its place out of sight or behind a panel.
  if(tutLook>0&&--tutLook==0&&tutDoneAt<0){var t=TutTarget();if(t!=null&&!PromptOpen()&&!TutInSight(t)){TutShow();tutCamI=camI;tutCamJ=camJ;}}
  if(s.done!=null){
   bool done=tutDoneAt>=0;if(!done)try{done=s.done(this);}catch(Exception){done=false;}
   if(done){tutLost="";if(tutDoneAt<0)tutDoneAt=Time.realtimeSinceStartup;else if(Time.realtimeSinceStartup-tutDoneAt>TutDonePause){TutBegin(tutStep+1);return;}}
   else tutLost=s.who!=null&&TutUnit(s.who)==null?"The "+(s.who=="worker"?"Worker":s.who=="scout"?"Scout":s.who=="settler"?"Settler":"Warrior")+" this step needs is no longer here. Start the chapter again; it takes only a moment.":"";}
  TutWants();}
 const float TutDonePause=.7f;int tutLook;
 // The lesson does the step; it counts only if what the step asks has truly come about.
 void TutDoIt(){var s=TutNow;if(s==null||turnRunning||tutDoneAt>=0)return;bool done=false;try{if(s.act!=null)s.act(this);done=s.done==null||s.done(this);}catch(Exception e){Debug.LogWarning("Tutorial step "+s.id+": "+e.Message);}
  if(done){tutFailed=false;tutDoneAt=Time.realtimeSinceStartup;}else tutFailed=true;}
 bool tutFailed;
 // ---------- where to press ----------
 readonly HashSet<string> tutWanted=new HashSet<string>();readonly List<Rect> tutMarks=new List<Rect>();
 void TutWants(){tutWanted.Clear();var s=TutNow;if(tutOver||tutDoneAt>=0||s==null||s.rings==null)return;string keys=null;try{keys=s.rings(this);}catch(Exception){}if(keys!=null)foreach(var k in keys.Split(','))tutWanted.Add(k);}
 // Called where a button is drawn: remembers where on the display it stands, when the step in hand is about it.
 // Inside a scrolled list or an area, "from" is where its first point stands and "seen" the part of it that shows.
 void TutMark(string key,Rect r,Vector2 from=default(Vector2),Rect? seen=null){
  if(!tutorialGame||Event.current.type!=EventType.Repaint||!tutWanted.Contains(key))return;
  r.position+=from;if(seen.HasValue){var s=seen.Value;if(r.center.y<s.y+4||r.center.y>s.yMax-4||r.center.x<s.x||r.center.x>s.xMax)return;}
  var a=GUI.matrix.MultiplyPoint3x4(r.position);var b=GUI.matrix.MultiplyPoint3x4(r.position+r.size);tutMarks.Add(Rect.MinMaxRect(a.x,a.y,b.x,b.y));}
 Vector2 tutCardsFrom;Rect tutCardsSeen;// the research cards scroll
 bool FoundButton(string text,Rect box){bool hit=Button(text);if(tutorialGame&&Event.current.type==EventType.Repaint)TutMark("found:box",GUILayoutUtility.GetLastRect(),new Vector2(box.x+24,box.y+18));return hit;}
 Tile TutTile(string key){
  if(key=="city:home"){var c=TutHome();return c==null||cityScreen?null:world.At(c.x,c.y);}
  if(key.StartsWith("unit:")){var u=TutUnit(key.Substring(5));return u==null?null:world.At(u.x,u.y);}
  switch(key){case "tile:home":return tutAt.home;case "tile:far":return tutAt.far;case "tile:field":return tutAt.field;case "tile:hill":return tutAt.hill;case "tile:village":return tutAt.village;case "tile:ruin":return tutAt.ruin;case "tile:site":return tutAt.site;case "tile:band":return tutAt.band;case "tile:beast":return tutAt.beast;case "tile:camp":return tutAt.camp;case "tile:meet":return tutAt.meet;}return null;}
 bool TutOnMap(){return !cityScreen&&!researchScreen&&detailsScreen==""&&!pauseMenu&&!guide;}
 Tile TutTarget(){return TutOnMap()?tutWanted.Select(TutTile).FirstOrDefault(t=>t!=null):null;}
 bool TutInSight(Tile t){float sx,sy;IsoScreen(t.x,t.y,out sx,out sy);var p=new Vector2(sx+MapX,sy+MapY);return MapView.Contains(p)&&!OverHud(p);}
 void TutShow(){var t=TutTarget();if(t==null)return;var u=Selected();if(u!=null&&world.Distance(u.x,u.y,t.x,t.y)<=8)TutFocus(t,world.At(u.x,u.y));else TutFocus(t);if(!TutInSight(t))TutFocus(t);}
 // Places on the playing screen that never move are worked out here rather than marked where they are drawn.
 void TutHudMarks(){
  if(!TutOnMap())  {if(tutWanted.Contains("page:back")&&(detailsScreen=="Victory"||detailsScreen=="Chronicle"||detailsScreen=="Economy")){Centred();TutMark("page:back",new Rect(1040,115,190,34));}return;}
  if(PromptOpen())return;Wide();
  if(CardShown())TutMark("hud:card",UnitCard);TutMark("hud:end",EndTurnRect);TutMark("hud:mini",MiniMap);TutMark("hud:research",ResearchCard);if(!cardMarked)TutMark("hud:tile",TileCard);TutMark("hud:menu",new Rect(1236+RightShift,5,38,28));
  int notes=RecentNotes().Count;if(notes>0){var first=NoteRect(0);var last=NoteRect(notes-1);TutMark("hud:notes",Rect.MinMaxRect(first.x,first.y,last.xMax,last.yMax));}
  for(int i=0;i<RailScreens.Length;i++)TutMark("rail:"+RailScreens[i],new Rect(RailRect.x+5,RailRect.y+5+i*RailItem,RailRect.width-10,RailItem-3));}
 static readonly Color TutGold=new Color(1f,.82f,.32f);
 bool cardMarked{get{return tutMarks.Count>0;}}// the tile card marks itself when it has grown to hold more lines
 Texture2D tutRing,tutArrow;
 // A smooth flat ring for the ground and a smooth arrow above it, painted once.
 void TutArt(){
  if(tutRing==null){int w=256,h=136;tutRing=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};var px=new Color[w*h];
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){float dx=(x-(w-1)/2f)/(w/2f-6),dy=(y-(h-1)/2f)/(h/2f-6),d=(Mathf.Sqrt(dx*dx+dy*dy)-.9f)*(h/2f-6);float gold=Mathf.Clamp01(4.2f-Mathf.Abs(d)),dark=Mathf.Clamp01(6.4f-Mathf.Abs(d))*.75f;px[y*w+x]=gold>=dark?new Color(1,1,1,gold):Color.Lerp(new Color(0,0,0,dark),new Color(1,1,1,1),gold);}
   tutRing.SetPixels(px);tutRing.Apply();}
  if(tutArrow==null){int n=96;tutArrow=new Texture2D(n,n,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};var px=new Color[n*n];
   // Rows run upwards in a texture: the point is at the bottom.
   for(int y=0;y<n;y++)for(int x=0;x<n;x++){float cx=Mathf.Abs(x-(n-1)/2f),head=Mathf.Min((y-6)*.72f-cx,50-y),stem=Mathf.Min(11-cx,Mathf.Min(y-44,n-8-y)),d=Mathf.Max(head,stem);float gold=Mathf.Clamp01(d-2.5f),dark=Mathf.Clamp01(d+1);px[y*n+x]=Color.Lerp(new Color(0,0,0,dark*.8f),new Color(1,1,1,1),gold);}
   tutArrow.SetPixels(px);tutArrow.Apply();}}
 void TutRings(){
  if(Event.current.type!=EventType.Repaint)return;TutArt();float beat=.5f+.5f*Mathf.Sin(Time.realtimeSinceStartup*4.2f);var keep=GUI.color;
  var t=TutTarget();if(t!=null&&!PromptOpen()&&TutInSight(t)){Wide();float sx,sy;IsoScreen(t.x,t.y,out sx,out sy);sx+=MapX;sy+=MapY;float w=isoWidth*(1.02f+.1f*beat),h=w*tutRing.height/tutRing.width;GUI.color=new Color(TutGold.r,TutGold.g,TutGold.b,.75f+.25f*beat);GUI.DrawTexture(new Rect(sx-w/2,sy-h/2,w,h),tutRing,ScaleMode.StretchToFill,true);
   float a=Mathf.Clamp(isoWidth*.36f,26,46);GUI.color=TutGold;GUI.DrawTexture(new Rect(sx-a/2,sy-isoWidth*.62f-a-6*beat,a,a),tutArrow,ScaleMode.StretchToFill,true);}
  TutHudMarks();GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;float px=Mathf.Max(1f,Screen.height/800f);
  foreach(var m in tutMarks){float grow=(3+3*beat)*px;var r=new Rect(m.x-grow,m.y-grow,m.width+2*grow,m.height+2*grow);r=Rect.MinMaxRect(Mathf.Max(2,r.x),Mathf.Max(2,r.y),Mathf.Min(Screen.width-2,r.xMax),Mathf.Min(Screen.height-2,r.yMax));
   var wide=new Rect(r.x-px,r.y-px,r.width+2*px,r.height+2*px);GUI.DrawTexture(wide,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(0,0,0,.6f),5*px,9*px);GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,new Color(TutGold.r,TutGold.g,TutGold.b,.75f+.25f*beat),3*px,8*px);}
  tutMarksSeen.Clear();tutMarksSeen.AddRange(tutMarks);tutMarks.Clear();GUI.color=keep;}
 readonly List<Rect> tutMarksSeen=new List<Rect>();Rect tutNextButton;/* for the played test */
 // ---------- the step in hand ----------
 // Under a full page the page is drawn a little smaller and the step stands in a strip below it, so it never covers anything.
 const float TutPageShare=.855f;
 bool TutStrip(){return tutorialGame&&world!=null&&(cityScreen||researchScreen||detailsScreen!="")&&!pauseMenu&&!mainMenu&&!guide&&world.result=="";}
 bool TutPanelShown(){return tutorialGame&&world!=null&&!mainMenu&&!pauseMenu&&!guide&&world.result=="";}
 float tutPanelH=140;bool TutLow(){return foundStage<=0&&PromptOpen();}
 // In the centred frame, like the ordinary lessons' panel; low on the display while a question stands in the middle.
 Rect TutPanelRect(){if(tutHidden)return new Rect(384,LessonTop-VShift,150,30);return TutLow()?new Rect(190,800+VShift-tutPanelH-6,900,tutPanelH):new Rect(384,LessonTop-VShift,PanelW,tutPanelH);}
 string TutHeading(){return "Chapter "+tutChapter+" of "+TutChapters.Length+":  "+TutChapters[tutChapter-1].title;}
 void TutWords(out string text,out string todo){
  todo="";if(tutOver){text=tutChapter==TutChapters.Length?"You have finished the tutorial. You can begin a game of your own, or go on playing in this small land with its one neighbour.":"Chapter finished. The next one is \""+TutChapters[tutChapter].title+"\": "+TutChapters[tutChapter].about.Substring(0,1).ToLowerInvariant()+TutChapters[tutChapter].about.Substring(1);
   if(tutAskKeep)text="The game you had paused would be closed, and anything in it that you have not saved would be lost. Go on in this land all the same?";return;}
  var s=TutNow;text=s==null?"":tutLost!=""?tutLost:s.text;if(s!=null&&tutLost==""){string mend=tutDoneAt<0&&s.mend!=null?s.mend(this):"";todo=tutDoneAt>=0?"Done.":tutFailed?"That could not be done from here. End the turn and try again, or start the chapter again; it takes only a moment.":mend!=""?mend:s.todo??"";}}
 void DrawTutorialGame(){
  if(!TutPanelShown())return;bool was=GUI.enabled;GUI.enabled=true;TutRings();
  string text,todo;TutWords(out text,out todo);var words=LessonText();var gold=new GUIStyle(words){fontStyle=FontStyle.Bold,fontSize=14};gold.normal.textColor=TutGold;
  if(TutStrip()){
   // The strip has the display's own measure: 800 units tall with the page above it.
   float s=Mathf.Min(Screen.height/800f,Screen.width/1280f),top=Screen.height*TutPageShare/s,W=Screen.width/s,H=Screen.height/s-top;GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(s,s,1));
   var bar=new Rect(0,top,W,H);Fill(bar,UiBackground);DrawGuideFrame(new Rect(4,top+2,W-8,H-4));float bw=272,tw=W-bw-58;
   TutTitle(new Rect(24,top+9,tw,22));var body=new GUIStyle(words){fontSize=15};var strong=new GUIStyle(gold){fontSize=15};float room=H-40;Func<float> need=()=>body.CalcHeight(new GUIContent(text),tw)+(todo==""?0:strong.CalcHeight(new GUIContent(todo),tw)+2);
   while(need()>room&&body.fontSize>10){body.fontSize--;strong.fontSize--;}
   float th=body.CalcHeight(new GUIContent(text),tw);GUI.Label(new Rect(24,top+32,tw,th),text,body);if(todo!="")GUI.Label(new Rect(24,top+34+th,tw,strong.CalcHeight(new GUIContent(todo),tw)),todo,strong);
   TutButtons(new Rect(W-bw-20,top+(H-62)/2,bw,62),true);GUI.enabled=was;Centred();return;}
  Centred();
  if(tutHidden){if(FitButton(TutPanelRect(),"Show the lesson"))tutHidden=false;GUI.enabled=was;return;}
  float width=TutLow()?900:PanelW,inner=width-TextX-16;words.fontSize=13;var mine=new GUIStyle(words){fontSize=14};float textH=mine.CalcHeight(new GUIContent(text),inner),todoH=todo==""?0:gold.CalcHeight(new GUIContent(todo),inner)+4;
  tutPanelH=36+textH+4+todoH+40;var r=TutPanelRect();DrawGuideFrame(r);TutTitle(new Rect(r.x+TextX,r.y+8,inner,24));
  GUI.Label(new Rect(r.x+TextX,r.y+36,inner,textH),text,mine);if(todo!="")GUI.Label(new Rect(r.x+TextX,r.y+40+textH,inner,todoH),todo,gold);
  TutButtons(new Rect(r.x+TextX,r.yMax-36,inner,28),false);GUI.enabled=was;}
 void TutTitle(Rect r){
  string count=tutOver?"":"Step "+(tutStep+1)+" of "+TutChapters[tutChapter-1].steps.Length;var cs=new GUIStyle(small){alignment=TextAnchor.MiddleRight,wordWrap=false,clipping=TextClipping.Overflow};float cw=count==""?0:cs.CalcSize(new GUIContent(count)).x+8;
  FitLabel(new Rect(r.x,r.y,r.width-cw-8,r.height),TutHeading(),hudTitle,10);if(count!="")GUI.Label(new Rect(r.xMax-cw,r.y,cw,r.height),count,cs);}
 // The buttons, in one row under the text on the map and in two rows at the end of the strip.
 void TutButtons(Rect r,bool two){
  bool was=GUI.enabled;GUI.enabled=!turnRunning;var row=new List<KeyValuePair<string,Action>>();Action<string,Action> add=(n,a)=>row.Add(new KeyValuePair<string,Action>(n,a));
  bool last=tutChapter==TutChapters.Length;
  if(tutOver&&tutAskKeep){add("Yes, go on here",TutKeep);add("No",()=>tutAskKeep=false);}
  else if(tutOver&&last){add("Start a new game",()=>{TutLeave(false);if(hasSession)confirmNew=true;else nameSetup=true;});add("Go on in this land",()=>{if(tutKept!=null&&tutKept.session)tutAskKeep=true;else TutKeep();});add("Main menu",()=>TutLeave(false));}
  else if(tutOver){add("Next chapter",()=>TutStart(tutChapter+1));add("Play it again",()=>TutStart(tutChapter));add("Chapters",()=>TutLeave(true));}
  else{var s=TutNow;bool wait=tutDoneAt>=0;
   if(tutLost==""&&s!=null){if(s.done==null)add("Next",()=>TutBegin(tutStep+1));else add("Do it for me",wait?null:(Action)TutDoIt);}
   if(tutLost==""&&TutTarget()!=null)add("Show me",TutShow);add("Start chapter again",()=>TutStart(tutChapter));add("Chapters",()=>TutLeave(true));if(!two)add("Hide",()=>tutHidden=true);}
  int per=two?(row.Count+1)/2:row.Count;float gap=6,bh=two?28:r.height;Action chosen=null;bool pressed=false;
  // Each button is as wide as its words need; the row is then shared out.
  for(int line=0;line<(two?2:1);line++){var part=two?row.Skip(line*per).Take(per).ToList():row;if(part.Count==0)continue;var need=part.Select(b=>button.CalcSize(new GUIContent(b.Key)).x+18).ToList();float sum=need.Sum()+gap*(part.Count-1),spare=two?Mathf.Max(0,r.width-sum)/part.Count:0,x=r.x;float squeeze=sum>r.width?(r.width-gap*(part.Count-1))/need.Sum():1;
   for(int i=0;i<part.Count;i++){float w=need[i]*squeeze+spare;var b=new Rect(x,r.y+line*(bh+gap),w,bh);x+=w+gap;bool on=GUI.enabled;GUI.enabled=on&&part[i].Value!=null;
    if(line==0&&i==0&&Event.current.type==EventType.Repaint){var c0=GUI.matrix.MultiplyPoint3x4(b.position);var c1=GUI.matrix.MultiplyPoint3x4(b.position+b.size);tutNextButton=Rect.MinMaxRect(c0.x,c0.y,c1.x,c1.y);}
    if(FitButton(b,part[i].Key)){chosen=part[i].Value;pressed=true;}
    bool next=line==0&&i==0&&(tutOver||TutNow!=null&&TutNow.done==null);if(next&&Event.current.type==EventType.Repaint)GUI.DrawTexture(b,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,TutGold,1.6f,4);
    if(part[i].Key=="Show me"&&Event.current.type==EventType.Repaint&&!TutInSight(TutTarget()))GUI.DrawTexture(b,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,TutGold,1.6f,4);
    GUI.enabled=on;}}
  GUI.enabled=was;if(pressed&&chosen!=null){chosen();GUI.FocusControl(null);GUIUtility.ExitGUI();}}
 // ---------- the menu while the tutorial is played ----------
 void DrawTutorialPause(){
  GUI.Box(new Rect(440,220,400,330),"");GUILayout.BeginArea(new Rect(470,240,340,300));GUILayout.Label("Tutorial",heading);
  if(Button("Continue")){pauseMenu=false;GUI.FocusControl(null);}
  if(Button("Start this chapter again")){TutStart(tutChapter);GUIUtility.ExitGUI();}
  if(Button("Chapters")){TutLeave(true);GUIUtility.ExitGUI();}
  if(Button("Settings"))settingsScreen=true;
  if(Button("Leave the tutorial")){TutLeave(false);GUIUtility.ExitGUI();}
  if(Button("Quit"))pauseQuit=true;
  GUILayout.Label("The tutorial is never saved, but every chapter you finish is remembered."+(tutKept!=null&&tutKept.session?" Your paused game is waiting, just as you left it.":""),small);GUILayout.EndArea();}
 // ---------- the chapter page ----------
 static Rect TutRow(int i){return new Rect(52,120+i*73.5f,1000,66);}
 void DrawTutorialPage(){
  SetupStyles();Wide();Fill(FullCanvas,new Color(.035f,.06f,.12f));GUI.matrix=SetupMatrix();var frame=SetupTex("setup2-menu");if(frame!=null)GUI.DrawTexture(new Rect(0,0,SetupW,SetupH),frame,ScaleMode.StretchToFill,false);
  {var t=new GUIStyle(setCap){fontSize=46};var c=new GUIContent("TUTORIAL");var r=new Rect(165,15,t.CalcSize(c).x+6,t.CalcHeight(c,9999));t.normal.textColor=t.hover.textColor=new Color(0,0,0,.6f);GUI.Label(new Rect(r.x+1.2f,r.y+1.6f,r.width,r.height),c,t);t.normal.textColor=t.hover.textColor=new Color(.97f,.94f,.84f);GUI.Label(r,c,t);}
  MenuPanel(new Rect(32,100,1040,692));int play=0,next=TutNextChapter(),count=Enumerable.Range(1,TutChapters.Length).Count(TutChapterDone);
  for(int i=0;i<TutChapters.Length;i++){var r=TutRow(i);bool fin=TutChapterDone(i+1),here=i+1==next&&count<TutChapters.Length;Line(r,here?new Color(.1f,.16f,.27f,.95f):new Color(.05f,.085f,.16f,.9f));Line(new Rect(r.x,r.yMax-1,r.width,1),new Color(.55f,.43f,.24f,.6f));
   SetupWrite(new Rect(r.x+14,r.y+10,50,46),(i+1).ToString(),new GUIStyle(setCap){fontSize=32,alignment=TextAnchor.MiddleCenter},16);
   SetupWrite(new Rect(r.x+80,r.y+6,560,30),TutChapters[i].title,new GUIStyle(setBody){fontSize=23,wordWrap=false},14);SetupWrite(new Rect(r.x+80,r.y+36,640,25),TutChapters[i].about,new GUIStyle(setText){fontSize=18,wordWrap=false},12);
   if(fin){var d=new GUIStyle(setText){fontSize=18,alignment=TextAnchor.MiddleRight,wordWrap=false};d.normal.textColor=d.hover.textColor=new Color(.6f,.9f,.6f);SetupWrite(new Rect(r.x+716,r.y+17,96,32),"Finished",d,12);}
   if(SetupOption(new Rect(r.x+826,r.y+12,160,42),fin?"Play again":"Play",here))play=i+1;}
  MenuPanel(new Rect(1088,100,552,692));SetupHeading(1112,116,"Learn to play");Line(new Rect(1108,162,512,1.5f),new Color(.72f,.56f,.3f));Line(new Rect(1108,165,512,1),new Color(.55f,.43f,.24f,.7f));
  SetupWrite(new Rect(1114,184,500,330),"Nine short chapters teach the whole game, from moving the map to winning it. Each is played on a small land made ready for it, and takes a few minutes.\n\nA gold ring shows where to press. If you are stuck, the lesson can do the step for you.\n\nPlay them in order, or go straight to the one you want.",new GUIStyle(setBody){fontSize=21,wordWrap=true},14);
  SetupWrite(new Rect(1114,560,500,34),count==0?"":count==TutChapters.Length?"You have finished every chapter.":count+" of "+TutChapters.Length+" chapters finished.",new GUIStyle(setBody){fontSize=21,wordWrap=false},14);
  if(hasSession)SetupWrite(new Rect(1114,610,500,90),"Your paused game is kept, and will be waiting when you come back.",new GUIStyle(setText){fontSize=19,wordWrap=true},13);
  Line(new Rect(32,806,1608,1.5f),new Color(.72f,.56f,.3f));Line(new Rect(32,809,1608,1),new Color(.55f,.43f,.24f,.7f));
  bool go=MenuBig(new Rect(124,825,702,66),"setup2-big-on",count==0?"Start the tutorial":count==TutChapters.Length?"Start from the beginning":"Go on with chapter "+next,true),back=MenuBig(new Rect(850,825,701,66),"setup2-big","Back to the menu",true);
  if(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Escape){back=true;Event.current.Use();}Centred();
  if(go)play=next;if(play>0){TutStart(play);GUIUtility.ExitGUI();}if(back){tutorialPage=false;GUIUtility.ExitGUI();}}
}
}
