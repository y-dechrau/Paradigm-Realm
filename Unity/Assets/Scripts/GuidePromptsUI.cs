using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// Prompts after a discovery (owner request, 6 Nov 2026): first what to research next, then, one at a time, each idle city that
// can now build something new. They were spoken by the guide character with his picture and toast; the owner had him removed
// on 12 Dec 2026, so they are plain words from an unnamed adviser.
public partial class RealmGame {
 bool PantheonDue(){if(!TutAllows("pantheon"))return false;var n=world.nations[0];return n.pantheon<0&&n.faith>=World.PantheonCost&&world.PantheonReason(0)=="";}
 bool GuidePromptOpen(){return (TutAllows("research")||TutAllows("pantheon"))&&world!=null&&!turnRunning&&world.result==""&&!guide&&!confirmNew&&pendingUnit==-1&&((world.researchPrompts!=null&&world.researchPrompts.Count>0)||PantheonDue()||world.NextBuildPrompt()!=null);}
 // The End Turn button runs the turn a little at a time, so the map keeps moving and never freezes.
 // The turn runs in slices with a frame drawn between them. The interface is locked meanwhile, so a slice grows with how long a
 // frame takes (owner report, 26 Nov 2026: with many animals and barbarians in view the frames between slices made turns long):
 // about three times the last frame, from 12 to 45 ms, so drawing is at most about a quarter of the wait.
 bool turnRunning;int turnStep;const long TurnSliceMs=12,TurnSliceMaxMs=45;
 static long TurnSlice(double frameMs){return Math.Max(TurnSliceMs,Math.Min(TurnSliceMaxMs,(long)(frameMs*3)));}string autoSaveFolder;
 // Development aid: when set (by -frameProbe), how long each step of the turn took.
 List<KeyValuePair<string,double>> turnStepLog;
 System.Collections.IEnumerator RunTurn(){
  var clock=System.Diagnostics.Stopwatch.StartNew();var steps=world.TurnSteps().GetEnumerator();turnStep=0;long slice=TurnSliceMs;StillTurnBegan();
  while(true){
   long stepStart=clock.ElapsedTicks;
   bool more;try{more=steps.MoveNext();}catch(Exception e){Debug.LogException(e);status="The turn could not finish: "+e.Message;more=false;}
   int stepNow=more?steps.Current%10000:0,stepPart=more?steps.Current/10000:0;if(more)FreezeWatch.Step("after "+stepNow+" part "+stepPart+" (turn "+world.turn+")");else FreezeWatch.Step("");
   if(turnStepLog!=null)turnStepLog.Add(new KeyValuePair<string,double>((more?"step after "+stepNow+" part "+stepPart+" ("+(stepNow<world.civCount?world.NationName(stepNow):"world")+")":"final"),(clock.ElapsedTicks-stepStart)*1000.0/System.Diagnostics.Stopwatch.Frequency));
   if(!more)break;turnStep=stepNow;if(clock.ElapsedMilliseconds>=slice){var frame=System.Diagnostics.Stopwatch.StartNew();
    // A picture of the screen stands in for it while a long turn runs (TurnStill.cs); then a frame costs next to nothing and slices stay long.
    if(StillWanted()){yield return new WaitForEndOfFrame();TakeStill();}else yield return null;slice=stillReady?StillSliceMs:TurnSlice(frame.Elapsed.TotalMilliseconds);clock.Reset();clock.Start();}
  }
  steps.Dispose();turnStep=world.civCount;
  if(!tutorialGame&&AutoSaveDue()){string path=System.IO.Path.Combine(autoSaveFolder??Application.persistentDataPath,"earth-auto-"+(world.turn%3)+".json");var job=System.Threading.Tasks.Task.Run(()=>AtomicSave(path));while(!job.IsCompleted)yield return null;if(job.Exception!=null)world.Note("Autosave failed: "+job.Exception.GetBaseException().Message);}
  status=world.result!=""?world.result:"Turn "+world.turn+". Choose your orders.";turnRunning=false;IdleTurnBegan();CheckTreasurer();
 }
 internal float GuideFirstRow;// where the first choice stands, for the tests
 Rect GuidePanel(string line,float height,out float y,float textHeight=62){
  var box=new Rect(370,Mathf.Max(60,170-Mathf.Max(0,height-430)/2),540,height);Fill(FullCanvas,new Color(0,0,0,.35f));DrawGuideFrame(box);
  float tx=box.x+20,tw=box.width-40;GUI.Label(new Rect(tx,box.y+10,tw,24),AdviserName,hudTitle);
  GUI.Label(new Rect(tx,box.y+36,tw,textHeight),line,new GUIStyle(body){wordWrap=true});y=box.y+44+textHeight;GuideFirstRow=y+16;return box;
 }
 void DrawGuidePrompt(){
  GUI.enabled=true;
  if(world.researchPrompts!=null&&world.researchPrompts.Count>0){DrawResearchPrompt();return;}
  if(PantheonDue()){DrawPantheonPrompt();return;}
  var p=world.NextBuildPrompt();if(p!=null)DrawBuildPrompt(p);
 }
 // Enough faith has gathered: the player must name a god (owner request, 6 Nov 2026). There is no putting it off.
 const string PantheonPlea="Your people are leaving offerings at every shrine, but each village prays to a different power and they quarrel over whose feast comes first, so their devotion is wasted. Choose one god as patron of your whole civilisation: its priests put your cities on one calendar of rites, and its blessing reaches every one of them. The choice is for good, so choose what your people most need.";
 void DrawPantheonPrompt(){
  float y;var names=ReligionCatalog.PantheonNames;var box=GuidePanel(PantheonPlea,44+156+names.Length*40+14+26,out y,156);
  var text=new GUIStyle(hudSmall){wordWrap=true,alignment=TextAnchor.MiddleLeft};text.normal.textColor=UiText;
  for(int p=0;p<names.Length;p++){if(GUI.Button(new Rect(box.x+14,y,box.width-28,36),"",button)){world.ChoosePantheon(0,p);status="Your people now follow the "+names[p]+": "+World.PantheonCost+" faith was offered up to adopt them.";GUIUtility.ExitGUI();}GUI.Label(new Rect(box.x+24,y,150,36),names[p],new GUIStyle(hudCaption){alignment=TextAnchor.MiddleLeft});GUI.Label(new Rect(box.x+176,y,box.width-200,36),ReligionCatalog.PantheonText[p],text);y+=40;}
  // The pantheon is bought with the faith gathered so far (owner report, 21 Nov 2026: the drop to nothing was a surprise).
  GUI.Label(new Rect(box.x+24,y+2,box.width-48,22),"Adopting a pantheon offers up "+World.PantheonCost+" of your "+world.nations[0].faith+" faith; its blessing begins next turn.",text);
 }
 void DrawResearchPrompt(){
  int found=world.researchPrompts[0];var choices=world.AvailableTech(0).OrderBy(t=>world.ResearchCost(t,0)).ToList();
  if(choices.Count==0){world.researchPrompts.RemoveAt(0);return;}
  // The cheapest few, always including the one research has already moved on to.
  var shown=choices.Take(6).ToList();if(world.research>=0&&!shown.Contains(world.research)){shown[shown.Count-1]=world.research;}
  float y;var box=GuidePanel("Your scholars have discovered "+World.TechNames[found]+". What should they study next?",106+shown.Count*34+50,out y);
  foreach(int t in shown){
   int turns=world.ResearchTurns(t,0);
   string[] gains=World.ActiveTechBenefits(t);string gain=gains.Length>0?"  —  "+gains[0]:"";
   if(GUI.Button(new Rect(box.x+14,y,box.width-28,30),"",button)){world.ChooseNextResearch(t);status="Researching "+World.TechNames[t]+".";world.researchPrompts.RemoveAt(0);GUIUtility.ExitGUI();}
   var was=new GUIStyle(hudSmall){wordWrap=false,alignment=TextAnchor.MiddleLeft};was.normal.textColor=t==world.research?UiGold:UiText;
   FitLabel(new Rect(box.x+24,y,box.width-196,30),World.TechNames[t]+gain,was,9);
   GUI.Label(new Rect(box.xMax-172,y,148,30),world.ResearchCost(t,0)+" Science  ·  "+(turns<0?"no science":turns+(turns==1?" turn":" turns")),hudNumber);
   y+=34;
  }
  y+=6;
  if(GUI.Button(new Rect(box.x+14,y,252,32),"See every technology",button)){world.researchPrompts.RemoveAt(0);researchScreen=true;detailsScreen="";ResetMapGesture();GUI.FocusControl(null);GUIUtility.ExitGUI();}
  if(world.research>=0&&GUI.Button(new Rect(box.x+274,y,252,32),"Carry on with "+World.TechNames[world.research],button)){world.researchPrompts.RemoveAt(0);GUIUtility.ExitGUI();}
 }
 void DrawBuildPrompt(BuildPrompt p){
  var c=world.cities.Find(a=>a.id==p.city);var shown=p.options.Take(5).ToList();int more=world.buildPrompts.Count-1;
  float y;var box=GuidePanel(World.TechNames[p.tech]+" lets "+c.name+" build something new, and "+c.name+" has nothing under way. What should it build?"+(more>0?"  ("+more+" more "+(more==1?"city":"cities")+" after this)":""),106+shown.Count*34+50,out y);
  int output=Math.Max(1,world.Yield(c)[1]);
  foreach(int b in shown){
   int turns=Math.Max(1,(world.CostFor(c,b)+output-1)/output);
   if(GUI.Button(new Rect(box.x+14,y,box.width-28,30),"",button)){world.ChooseProject(c,b,false);status=c.name+" will build "+world.BuildNameFor(0,b)+".";world.buildPrompts.RemoveAt(0);GUIUtility.ExitGUI();}
   var line=new GUIStyle(hudSmall){wordWrap=false,alignment=TextAnchor.MiddleLeft};line.normal.textColor=UiText;
   FitLabel(new Rect(box.x+24,y,box.width-120,30),world.BuildNameFor(0,b)+"  —  "+World.BuildingEffect(b),line,9);
   GUI.Label(new Rect(box.xMax-96,y,72,30),turns+(turns==1?" turn":" turns"),hudNumber);
   y+=34;
  }
  y+=6;
  if(GUI.Button(new Rect(box.x+14,y,252,32),"Open "+c.name,button)){world.buildPrompts.RemoveAt(0);OpenCity(c);GUIUtility.ExitGUI();}
  if(GUI.Button(new Rect(box.x+274,y,252,32),"Not now",button)){world.buildPrompts.RemoveAt(0);GUIUtility.ExitGUI();}
 }
 // ---------- the empire's priorities (Empire screen) ----------
 static readonly string[] PriorityNames={"Science","Military","Finance"};
 void DrawEmpireBalance(){
  var n=world.nations[0];int[] rates={n.scienceRate,n.militaryRate,world.FinanceRate(0)};
  var own=world.cities.Where(c=>c.owner==0).ToList();int trade=own.Sum(c=>world.Trade(c));
  bool training=own.Any(c=>world.MilitaryShareOn(c));
  int[] flow={own.Sum(c=>world.ScienceShare(c)),own.Where(c=>world.MilitaryShareOn(c)).Sum(c=>world.ArmyBudget(c)),own.Sum(c=>world.GoldShare(c))};
  string[] unit={" science"," shields"," gold"};
  GUILayout.Label("Empire priorities",heading);
  for(int axis=0;axis<3;axis++){
   GUILayout.BeginHorizontal();GUILayout.Label(PriorityNames[axis]+"  "+rates[axis]+"%",body,GUILayout.Width(150));
   int moved=Mathf.RoundToInt(GUILayout.HorizontalSlider(rates[axis],0,100,GUILayout.Width(620),GUILayout.Height(22))/10f)*10;
   GUILayout.Space(16);GUILayout.Label("+"+flow[axis]+unit[axis]+" a turn from Trade",body,GUILayout.Width(300));GUILayout.EndHorizontal();
   if(moved!=rates[axis]){world.SetPriority(0,axis,moved);rates=new[]{n.scienceRate,n.militaryRate,world.FinanceRate(0)};}
  }
  GUILayout.Label("Your cities' Trade is shared between these three, always totalling 100%. Military adds shields to any combat unit a city is training"+(n.militaryRate>0&&!training?" (none is training one now, so that share stays in the treasury as gold)":"; a city not training one keeps that share as gold")+". Science stops at "+world.ScienceCap(0)+"%. Finance of 40% or less counts as low tax (+1 content citizen per city); 70% or more is high tax (-1). Each city supports 3 units free; government adds more.",body);
 }
 // ---------- the Chronicle's lettering ----------
 GUIStyle chronicleText,chronicleHeading,chronicleTitle;
 void ChronicleStyles(){
  if(chronicleText!=null)return;
  // A calligraphic face that comes with Windows. It is not shipped with the game, so other systems fall back to the next name.
  Font hand=null;try{hand=Font.CreateDynamicFontFromOSFont(new[]{"Gabriola","Lucida Calligraphy","Monotype Corsiva","Palatino Linotype"},26);}catch(Exception){}
  var ink=new Color(.96f,.9f,.76f);
  chronicleText=new GUIStyle(body){fontSize=25,wordWrap=true,richText=false,padding=new RectOffset(4,4,0,0),margin=new RectOffset(0,0,0,2)};chronicleText.normal.textColor=ink;
  chronicleHeading=new GUIStyle(chronicleText){fontSize=33};chronicleHeading.normal.textColor=UiGold;
  chronicleTitle=new GUIStyle(title){fontSize=44,fontStyle=FontStyle.Normal};chronicleTitle.normal.textColor=UiGold;
  if(hand!=null){chronicleText.font=hand;chronicleHeading.font=hand;chronicleTitle.font=hand;}
 }
}
}
