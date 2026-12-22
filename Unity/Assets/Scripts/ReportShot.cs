using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm { public partial class RealmGame {
 // Development aid (12 Dec 2026): "-hudShot <folder> -reportOnly" photographs and tests (PROBE lines) the owner's reports of that
 // day: End Turn with no key caption, the map moved by the arrow keys and the screen's edge, the end-of-game panel and playing on,
 // the sharp globe with no rotate buttons, the Book of Legends for a world only a rival has found, the Court's pact rows, the
 // defence advice on a finished-unit notice, Settings with its new line, the hidden lesson's button, and farms on six kinds of land.
 // With "-reportSave <file>" it instead loads that save (give it a copy: nothing is written back) and photographs what it opens
 // on, the globe and each world's page in the Book of Legends: the owner's own turn-87 game was the report.
 IEnumerator SaveReportShots(string folder,string save){
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;LoadFile(save);activeSavePath=null;mainMenu=false;nameSetup=false;hasSession=true;
  Probe("the save loads",world!=null);if(world==null){Application.Quit();yield break;}
  Debug.Log("PROBEINFO save turn "+world.turn+", result '"+world.result+"', outcome '"+world.outcome+"'");
  yield return Frames(40);bool decided=GameEnded();if(decided)Probe("a save of a decided game opens on the end-of-game panel",GameEndOpen());else Probe("the save opens as a game in play, with no end-of-game panel",!GameEndOpen()&&!world.PlayedOn);yield return Shot(folder,"save-1-opens.bmp",20);
  gameEndHidden=true;yield return Frames(20);yield return Shot(folder,"save-2-map.bmp",20);
  detailsScreen="Atlas";legendsOpen=false;viewRealm=0;yield return Frames(90);yield return Shot(folder,"save-3-globe.bmp",20);
  globeLon+=1.4f;globeLat=.3f;yield return Frames(60);yield return Shot(folder,"save-3-globe-turned.bmp",20);
  world.ForgetWorldsFound();for(int r=1;r<=world.RealmsHere;r++){if(!world.WorldKnownAtHome(r))continue;
   Debug.Log("PROBEINFO world "+r+" "+World.RealmNames[r]+": found by you "+world.WorldFoundByYou(r));
   legendsOpen=true;legendsWorld=r;legendsPeople=-1;yield return Frames(15);yield return Shot(folder,"save-4-legends-"+r+".bmp",10);}
  legendsOpen=false;detailsScreen="";gameEndHidden=false;
  {int at=world.turn;yield return Frames(5);if(decided){Probe("Keep playing reopens it",world.PlayOn()&&!GameEnded());yield return Frames(10);}
   RequestEndTurn();yield return Frames(4);if(endTurnList){endTurnList=false;EndTurn();}
   for(int f=0;f<4000&&(turnRunning||world.turn==at);f++)yield return null;
   Probe("and the next turn runs (turn "+at+" to "+world.turn+") with no victory ending it",world.turn==at+1&&world.result=="");yield return Frames(20);yield return Shot(folder,"save-5-next-turn.bmp",20);}
  detailsScreen="Victory";detailsScroll=Vector2.zero;yield return Frames(20);{float[] bars;var lines=world.VictoryText(out bars);Probe("the Victory screen has no Concord bar ("+lines.Length+" bars)",!lines.Any(l=>l.Contains("Concord")));}yield return Shot(folder,"save-6-victory.bmp",10);
  Application.Quit();
 }
 IEnumerator ReportShots(string folder){
  {var args=System.Environment.GetCommandLineArgs();int at=System.Array.IndexOf(args,"-reportSave");if(at>=0&&at+1<args.Length){yield return SaveReportShots(folder,args[at+1]);yield break;}}
  Directory.CreateDirectory(folder);tutorialOn=false;tutorialStep=-1;guide=false;
  string scenario=Path.Combine(Application.temporaryCachePath,"report-shot.json");File.WriteAllText(scenario,JsonUtility.ToJson(World.ValleyTalkScenario("plenty")));LoadFile(scenario);activeSavePath=null;mainMenu=false;nameSetup=false;viewRealm=0;
  world.valleyIssues.Clear();world.rivalCalls.Clear();ClosePrompts();var home=world.cities.First(c=>c.owner==0);selected=-1;cityId=-1;
  isoWidth=128;FocusTile(home.x,home.y);yield return Frames(30);yield return Shot(folder,"report-1-end-turn.bmp",20);
  // The map moves with the arrow keys and from the screen's edge; not while a full screen is open.
  float i0=camI,j0=camJ;driftKeys=new Vector2(1,0);yield return Frames(12);driftKeys=null;Probe("the right arrow moves the map east",camI!=i0||camJ!=j0);
  float i1=camI,j1=camJ;driftPointer=new Vector2(Screen.width/2f,1);yield return Frames(12);driftPointer=null;Probe("the pointer on the top edge moves the map",camI!=i1||camJ!=j1);
  float i2=camI,j2=camJ;driftPointer=new Vector2(Screen.width/2f,Screen.height/2f);yield return Frames(8);driftPointer=null;Probe("the pointer in the middle of the screen does not",camI==i2&&camJ==j2);
  Probe("the edge zone is the outer "+EdgeBand+" pixels",EdgePush(new Vector2(2,300),1920,1080,EdgeBand).x==-1&&EdgePush(new Vector2(1918,1078),1920,1080,EdgeBand)==new Vector2(1,1)&&EdgePush(new Vector2(40,300),1920,1080,EdgeBand)==Vector2.zero&&EdgePush(new Vector2(-5,300),1920,1080,EdgeBand)==Vector2.zero);
  detailsScreen="Victory";yield return Frames(4);float i3=camI,j3=camJ;driftKeys=new Vector2(0,1);yield return Frames(8);driftKeys=null;Probe("nothing moves the map behind a full screen",camI==i3&&camJ==j3);detailsScreen="";
  FocusTile(home.x,home.y);yield return Frames(10);
  // Farms on six kinds of land round the city, with the picture's lawn set into each.
  {int[] lands={0,16,3,20,8,11};int k=0;
   foreach(var t in world.KeepTiles(home.y*world.Width+home.x,2).OrderBy(t=>t.y*world.Width+t.x)){
    if(PixelArt.IsWater(t.terrain)||World.IsImpassable(t.terrain)||t.terrain==7||(t.x==home.x&&t.y==home.y))continue;
    t.seen=true;t.terrain=lands[k++%lands.Length];t.woods=0;t.resource=0;t.farm=true;t.mine=false;t.fort=false;t.road=false;}
   world.Reveal();ClearIso();}
  foreach(int zoom in new[]{192,96}){isoWidth=zoom;FocusTile(home.x,home.y);yield return Frames(90);yield return Shot(folder,"report-6-farms-"+zoom+".bmp",30);}
  Probe("farms are drawn as fields ("+fieldsPainted+" painted)",fieldsPainted>=6&&farmsSetInLand==0);
  farmAgeForShots=2;yield return Frames(90);yield return Shot(folder,"report-6-farms-medieval.bmp",30);farmAgeForShots=-1;isoWidth=128;FocusTile(home.x,home.y);
  // A finished unit with no soldier in the realm: the advice names Military > Forces, never a Scout.
  world.nationalForces=true;world.units.RemoveAll(u=>u.owner==0&&World.CanGuardCity(u.type));world.buildNotices.Clear();world.buildNotices.Add(new BuildNotice{city=home.id,building=false,text=home.name+" trained Worker."});
  yield return Frames(10);Probe("the defence advice points to Military > Forces",world.DefenceAdvice().Contains("Military > Forces"));yield return Shot(folder,"report-2-notice.bmp",10);world.buildNotices.Clear();
  // The Realms screen: a sharp globe, turned with the mouse only.
  detailsScreen="Atlas";legendsOpen=false;yield return Frames(90);yield return Shot(folder,"report-3-globe.bmp",20);int paints=globePaints;
  globeLon+=.9f;globeLat=.35f;yield return Frames(40);Probe("the globe repaints when turned ("+paints+" to "+globePaints+")",globePaints>paints);yield return Shot(folder,"report-3-globe-turned.bmp",20);
  // The Book of Legends for a world a rival alone has found: written there, but no agents.
  {foreach(var t in world.tiles)if(t.realm!=0)t.seen=false;var gate=world.tiles.FirstOrDefault(t=>t.realm==0&&t.gateLink>0&&!t.seen&&world.GateTwin(t)!=null);
   if(gate!=null){var twin=world.GateTwin(gate);int rival=Enumerable.Range(1,world.civCount-1).First(o=>!world.IsNativeNation(o));world.nations[rival].known[gate.y*world.Width+gate.x]=true;
    world.gateStudies.Add(new GateStudy{owner=rival,pair=Mathf.Min(gate.y*world.Width+gate.x,twin.y*world.Width+twin.x),known=true});world.turn++;world.ForgetWorldsFound();world.gold=900;world.nations[0].gold=900;
    int r=twin.realm;int people=Enumerable.Range(1,world.civCount-1).FirstOrDefault(o=>world.IsNativeNation(o)&&CivilisationCatalog.NativeRealm(world.nations[o].civ)==r);
    Probe("a world a rival alone found is in the book but not found by you",world.WorldKnownAtHome(r)&&!world.WorldFoundByYou(r));
    if(people>0)Probe("no agents can be sent there",world.SpyReason(people)==World.NoWayThere&&!world.SendAgents(people)&&world.gold==900);
    legendsOpen=true;legendsWorld=r;legendsPeople=-1;yield return Frames(20);yield return Shot(folder,"report-4-legends.bmp",10);world.turn--;}
   else Debug.Log("PROBEINFO no unseen home gateway for the legends shot");
   legendsOpen=false;}
  // The Court: a second proposal in one turn is put to them, and a waiting one is named beforehand.
  {world.met[1]=true;var p=world.Relation(0,1);p.lastA=world.turn;p.lastB=world.turn;world.offers.RemoveAll(o=>o.from==0&&o.to==1||o.from==1&&o.to==0);
   bool byTech=world.diplomacyByTech;world.diplomacyByTech=false;/* this is about the turn limit, not about what technology a pact waits for (21 Dec 2026) */var draft=new DiplomaticOffer{from=0,to=1,kind=TreatyKind.Access};Probe("you may propose again in the same turn",world.ProposalWait(draft)=="");
   var sent=world.Propose(draft);Probe("the proposal was laid before them",world.proposalPut);world.diplomacyByTech=byTech;
   detailsScreen="Diplomacy";diplomacyPartner=1;diplomacyChooser=false;ResetDiplomacyUI();ShowProposalAnswer(1,sent);yield return Frames(12);yield return Shot(folder,"report-5-court.bmp",10);
   world.offers.Add(new DiplomaticOffer{id=world.nextDiplomaticId++,from=1,to=0,kind=TreatyKind.NonAggression,status=0,created=world.turn,expires=world.turn+3});
   Probe("with their proposal waiting, the reason is given beforehand",world.ProposalWait(new DiplomaticOffer{from=0,to=1,kind=TreatyKind.Commercial}).Contains("waiting"));
   var again=world.Propose(new DiplomaticOffer{from=0,to=1,kind=TreatyKind.Access});Probe("a proposal that cannot be put is turned away with a plain reason",!world.proposalPut&&again.answer!="");
   ShowProposalAnswer(1,again);Probe("and the Court shows that reason, not a refusal in the leader's voice",dipReply==again.answer);yield return Frames(12);yield return Shot(folder,"report-5-court-waiting.bmp",10);
   world.offers.RemoveAll(o=>o.from==0&&o.to==1||o.from==1&&o.to==0);detailsScreen="";diplomacyPartner=-1;}
  // Settings with its new line, and the hidden lesson's button.
  settingsScreen=true;pauseMenu=true;yield return Frames(20);yield return Shot(folder,"report-7-settings.bmp",5);settingsScreen=false;pauseMenu=false;
  {int keepOn=PlayerPrefs.GetInt("RealmTutorialOn",1),keepStep=PlayerPrefs.GetInt("RealmTutorialStep",-1);string keepDone=PlayerPrefs.GetString("RealmTutorialLessons","");
   tutorialOn=true;tutorialStep=1;lessonsDone.Clear();BeginLesson(0);yield return Frames(10);yield return Shot(folder,"report-8-lesson.bmp",5);
   tutorialMinimised=true;yield return Frames(10);Probe("a hidden lesson leaves a labelled button",TutorialShown()&&TutorialRect().width>=120);yield return Shot(folder,"report-8-lesson-hidden.bmp",5);
   tutorialMinimised=false;tutorialStep=0;yield return Frames(10);yield return Shot(folder,"report-8-welcome.bmp",5);
   world.researchPrompts.Clear();tutorialOn=false;tutorialStep=-1;tutorialLesson=-1;
   PlayerPrefs.SetInt("RealmTutorialOn",keepOn);PlayerPrefs.SetInt("RealmTutorialStep",keepStep);PlayerPrefs.SetString("RealmTutorialLessons",keepDone);PlayerPrefs.Save();}
  // The end of the game: said on a panel, and it can be played on.
  world.result="Transcendence victory! Your civilisation has become something new.";yield return Frames(12);
  Probe("a decided game opens the end-of-game panel",GameEnded()&&GameEndOpen()&&PromptOpen());yield return Shot(folder,"report-9-game-end.bmp",10);
  gameEndHidden=true;yield return Frames(12);Probe("Look at the map hides it and leaves GAME DECIDED on the button",GameEnded()&&!GameEndOpen());yield return Shot(folder,"report-9-game-decided.bmp",10);
  gameEndHidden=false;yield return Frames(4);int turnAt=world.turn;Probe("Keep playing reopens the game",world.PlayOn()&&world.result==""&&world.PlayedOn&&!GameEnded());
  yield return Frames(10);RequestEndTurn();yield return Frames(4);if(endTurnList){endTurnList=false;EndTurn();}
  for(int f=0;f<1500&&(turnRunning||world.turn==turnAt);f++)yield return null;
  Probe("and End Turn works again (turn "+turnAt+" to "+world.turn+"), with no victory ending it",world.turn==turnAt+1&&world.result=="");
  detailsScreen="Victory";yield return Frames(12);yield return Shot(folder,"report-9-victory-played-on.bmp",10);detailsScreen="";
  Application.Quit();
 }
}}
