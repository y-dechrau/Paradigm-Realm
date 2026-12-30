using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The Religion page (owner order, 30 Dec 2026: "one page, four choices"; Design/Religion-Simple-2026-12-30/new-religion-page.png).
// Everything about faith is here: no tabs and no pages behind it. Rules: SimpleFaith.cs. Every text is fitted to its place, never cut.
public partial class RealmGame {
 bool faithShowAll;Vector2 faithListScroll,faithCityScroll,faithWorldScroll;
 // A colour for each faith: your own is always gold, others spread round the colour wheel.
 Color FaithColour(int r){if(r<0)return new Color(.55f,.55f,.58f);if(r==world.StateReligion(0))return new Color(.93f,.68f,.18f);float h=(r*0.381966f+.58f)%1f;if(Mathf.Abs(h-.11f)<.06f)h+=.12f;return Color.HSVToRGB(h%1f,r%3==0?.8f:r%3==1?.55f:.35f,r%3==0?.75f:r%3==1?.88f:.97f);}
 string FaithShareText(City c){var d=world.CityShares(c);int none=d[d.Length-1];var faiths=Enumerable.Range(0,d.Length-1).Where(r=>d[r]>0).OrderByDescending(r=>d[r]).Take(2).Select(r=>world.FaithName(r)+" "+d[r]+"%").ToList();return (faiths.Count==0?"No faith yet":string.Join(", ",faiths.ToArray()))+(none>0&&faiths.Count>0?", none "+none+"%":"");}
 static string Capital(string s){return s==""?s:char.ToUpperInvariant(s[0])+s.Substring(1);}
 // Text made smaller until it fits its place, wrapped; never cut.
 void FaithWords(Rect r,string text,GUIStyle style,int size,Color? ink=null,TextAnchor anchor=TextAnchor.UpperLeft){var s=new GUIStyle(style){fontSize=size,wordWrap=true,alignment=anchor,clipping=TextClipping.Overflow};if(ink.HasValue)s.normal.textColor=ink.Value;while(s.fontSize>9&&s.CalcHeight(new GUIContent(text),r.width)>r.height)s.fontSize--;GUI.Label(r,text,s);}
 // The same on one line.
 void FaithLine(Rect r,string text,int size,Color ink,TextAnchor anchor=TextAnchor.MiddleLeft,bool italic=false){FitLabel(r,text,new GUIStyle(italic?courtItalic:courtText){fontSize=size,alignment=anchor,normal={textColor=ink}},9);}
 void FaithName(Rect r,string text,Color ink){var s=new GUIStyle(courtText){fontSize=18,alignment=TextAnchor.MiddleLeft,normal={textColor=ink}};if(displayFont!=null)s.font=displayFont;FitLabel(r,text,s,10);}
 void FaithCard(Rect r,Color fill,Color edge,int width=1){Fill(r,fill);Fill(new Rect(r.x,r.y,r.width,width),edge);Fill(new Rect(r.x,r.yMax-width,r.width,width),edge);Fill(new Rect(r.x,r.y,width,r.height),edge);Fill(new Rect(r.xMax-width,r.y,width,r.height),edge);}
 void FaithBar(Rect r,float share,Color ink){FaithCard(r,new Color(.06f,.08f,.16f),new Color(CourtGold.r,CourtGold.g,CourtGold.b,.45f));share=Mathf.Clamp01(share);if(share>0)Fill(new Rect(r.x+1,r.y+1,Mathf.Max(1,(r.width-2)*share),r.height-2),ink);}
 // One that cannot be pressed yet is a plain card with its words still readable.
 bool FaithButton(Rect r,string text,bool on=false,bool open=true){if(!open){FaithCard(r,FaithCardFill,new Color(.35f,.32f,.26f,.7f));var s=new GUIStyle(courtText){fontSize=16,alignment=TextAnchor.MiddleCenter,normal={textColor=FaithDim}};if(displayFont!=null)s.font=displayFont;FitLabel(new Rect(r.x+8,r.y,r.width-16,r.height),text,s,10);return false;}return CourtButton(r,"",text,on?CourtGoldFace:CourtNavy);}
 static readonly Color FaithCardFill=new Color(.05f,.07f,.14f,.95f),FaithRowFill=new Color(.06f,.09f,.17f,.9f),FaithDim=new Color(.55f,.52f,.46f);
 static Color FaithEdge{get{return new Color(CourtGold.r,CourtGold.g,CourtGold.b,.45f);}}
 void DrawFaithPage(){
  DiplomacyStyles();CourtStyles();if(CourtChrome("Religion","")){detailsScreen="";GUIUtility.ExitGUI();}
  DrawFaithOwn(new Rect(8,72,776,438));DrawFaithCities(new Rect(8,516,776,228));DrawFaithWorld(new Rect(790,72,482,346));DrawFaithSwitch(new Rect(790,424,482,320));
  CourtFooter(new Rect(4,746,1272,52));FaithLine(new Rect(40,756,900,32),"Faith spreads by itself, along roads and trade. Temples make it stronger.",15,CourtCream,TextAnchor.MiddleLeft,true);
  if(CourtButton(new Rect(1030,755,206,34),"","Return to Map",CourtNavy)){detailsScreen="";GUIUtility.ExitGUI();}
 }
 // Your faith: the bar, the four choices, and the choice to be made now.
 void DrawFaithOwn(Rect p){
  GoldFrame(p);float x=p.x+36,w=p.width-72,y=p.y+22;var n=world.nations[0];int own=world.OwnFaith(0),done=world.FaithChoices(0),cost=world.FaithCost(0),per=world.FaithPerTurn(0);string wait=world.FaithWait(0);bool ready=wait=="";
  CourtHeading(new Rect(x,y,w,22),own>=0?Capital(world.TheFaith(own)):"Your people have no faith yet");y+=30;
  FaithWords(new Rect(x,y,w,38),own>=0?world.FaithStory(own):"Faith gathers in your cities a little every turn. When the bar is full your people choose what they believe, and what it gives them.",courtItalic,14,CourtCream);y+=42;
  bool all=done>=Teachings.Choices;
  FaithLine(new Rect(x,y,w*.45f,20),all?"Faith  +"+per+" a turn":"Faith  "+n.faith+" of "+cost+"  (+"+per+" a turn)",15,CourtCream);
  FaithLine(new Rect(x+w*.45f,y,w*.55f,20),all?"All four choices are made; your faith now spreads "+world.SpreadBonus(0)+"% faster":ready?(own<0?"Your people are ready to choose":"A new teaching is ready"):wait,15,ready?CourtGold:CourtCream,TextAnchor.MiddleRight);y+=24;
  FaithBar(new Rect(x,y,w,13),all?1f:cost<=0?0f:n.faith/(float)cost,FaithColour(world.StateReligion(0)>=0?world.StateReligion(0):-1));y+=22;
  // The whole list of faiths takes the place of the four cards, which say nothing yet.
  float gap=10,cw=(w-3*gap)/4,high=own<0?70:100;
  if(own<0&&faithShowAll){DrawFaithPick(new Rect(x,y+4,w,p.yMax-20-y-4),ready);return;}
  for(int k=0;k<4;k++){
   var card=new Rect(x+k*(cw+gap),y,cw,high);bool made=k<done,now=k==done;var ink=made?CourtCream:now?CourtCream:FaithDim;FaithCard(card,now&&ready?new Color(.12f,.15f,.3f,.95f):FaithCardFill,now&&ready?new Color(.93f,.68f,.18f):made?FaithEdge:new Color(.35f,.32f,.26f,.5f),now&&ready?2:1);
   FaithLine(new Rect(card.x+10,card.y+6,cw-20,16),(k+1)+" · "+(k==0?"Your faith":"Teaching"),12,made||now?CourtGold:FaithDim);
   string name,text="";if(made&&k==0){int t=world.FaithTenet(own);name=world.OlderFaith(own)||World.IsBranchSlot(own)?world.FaithName(own):ReligionCatalog.TenetName(own);text=ReligionCatalog.GiftTexts[t];}
   else if(made){int o=world.Teaching(0,k-1);name=Teachings.Names[k-1][o];text=Teachings.Texts[k-1][o];}else name=now&&ready?"Choose below":now?"Next":"Not yet";
   FaithName(new Rect(card.x+10,card.y+22,cw-20,22),name,ink);if(text!="")FaithWords(new Rect(card.x+10,card.y+45,cw-20,high-48),text,courtText,12,ink);}
  y+=high+10;float bottom=p.yMax-20;
  if(all){FaithWords(new Rect(x,y,w,bottom-y),"There is nothing more to choose. Build Shrines and Temples and join your cities by road, and "+world.TheFaith(own)+" will go on spreading"+(world.nations[0].founded>=0?". See how near your faith is to winning on the right.":"."),courtText,15,CourtCream);return;}
  if(own<0){DrawFaithPick(new Rect(x,y,w,bottom-y),ready);return;}
  FaithLine(new Rect(x,y,w,20),ready?"What shall your people teach next?":"The next teaching will be one of these:",15,CourtCream);y+=24;
  int step=done-1;float tw=(w-2*gap)/3,th=bottom-y;
  for(int o=0;o<3;o++){var card=new Rect(x+o*(tw+gap),y,tw,th);FaithCard(card,FaithCardFill,FaithEdge);FaithName(new Rect(card.x+10,card.y+6,tw-20,24),Teachings.Names[step][o],CourtCream);
   FaithWords(new Rect(card.x+10,card.y+31,tw-20,th-31-(ready?42:8)),Teachings.Texts[step][o],courtText,13,CourtCream);
   if(ready&&FaithButton(new Rect(card.x+10,card.yMax-38,tw-20,30),"Teach this",false,world.result=="")){world.Teach(0,o);status="Your people now teach "+Teachings.Names[step][o]+".";GUIUtility.ExitGUI();}}
 }
 // The first choice: three faiths the land suggests, any that already lives in your cities, and the whole list for who wants it.
 void DrawFaithPick(Rect r,bool ready){
  // Asked once a turn and after a change, not on every drawing.
  int key=FaithPageKey()*2+(ready?1:0);if(faithPickKey!=key||faithPickWorld!=world){faithPickKey=key;faithPickWorld=world;faithPicks=world.SuggestedFaiths(0);faithJoins=Enumerable.Range(0,ReligionCatalog.Count).Where(f=>{string why=world.JoinReason(0,f);return why==""||why==world.FaithWait(0);}).ToList();}
  FaithLine(new Rect(r.x,r.y,r.width-190,22),faithShowAll?"Every faith your people could choose:":ready?"What shall your people believe? Your land suggests these:":"Your land suggests these:",15,CourtCream);
  if(FaithButton(new Rect(r.xMax-180,r.y-3,180,26),faithShowAll?"Show the first three":"Show all faiths")){faithShowAll=!faithShowAll;faithListScroll=Vector2.zero;GUIUtility.ExitGUI();}
  float y=r.y+28,h=r.yMax-y;
  if(!faithShowAll){
   var show=faithPicks.Select(f=>new KeyValuePair<int,bool>(f,false)).ToList();if(faithJoins.Count>0){while(show.Count>2)show.RemoveAt(show.Count-1);show.Add(new KeyValuePair<int,bool>(faithJoins.OrderByDescending(f=>world.cities.Where(c=>c.owner==0).Sum(c=>world.ShareOf(c,f))).First(),true));}
   if(show.Count==0){FaithWords(new Rect(r.x,y,r.width,h),"No faith is left to found, and none lives in your cities yet.",courtText,15,CourtCream);return;}
   float gap=10,cw=(r.width-2*gap)/3;for(int k=0;k<show.Count;k++){int f=show[k].Key;bool join=show[k].Value;var card=new Rect(r.x+k*(cw+gap),y,cw,h);FaithCard(card,FaithCardFill,FaithEdge);Fill(new Rect(card.x+1,card.y+1,3,h-2),FaithColour(f));FaithName(new Rect(card.x+12,card.y+4,cw-20,22),world.FaithName(f),CourtCream);
    float gh=join?46:32;FaithWords(new Rect(card.x+12,card.y+27,cw-22,h-27-(ready?46:8)-gh),join&&FaithLivesHere(f)?"Already lives in your cities. "+world.FaithStory(f):world.FaithStory(f),courtItalic,12,CourtCream);
    FaithWords(new Rect(card.x+12,card.yMax-(ready?42:4)-gh,cw-22,gh),world.FaithGift(f)+(join?" Only its founders can win by it.":""),courtText,12,CourtGold,TextAnchor.LowerLeft);
    if(ready&&k==0)TutMark("faith:choose",new Rect(card.x+12,card.yMax-34,cw-22,28));
    if(ready&&FaithButton(new Rect(card.x+12,card.yMax-34,cw-22,28),join?"Join this faith":"Found this faith",false,world.result==""))ChooseFaith(f,join);}
   return;}
  var rows=faithJoins.Select(f=>new KeyValuePair<int,bool>(f,true)).Concat(Enumerable.Range(0,ReligionCatalog.FoundableCount).Where(f=>!world.ReligionTaken(f)&&world.FaithFits(f)).Select(f=>new KeyValuePair<int,bool>(f,false))).ToList();
  // Whole rows only: none is cut at the edge.
  float row=Mathf.Ceil(h/Mathf.Max(1,Mathf.Floor(h/52))),lw=rows.Count*row>h?r.width-18:r.width;faithListScroll=GUI.BeginScrollView(new Rect(r.x,y,r.width,h),faithListScroll,new Rect(0,0,lw,Mathf.Max(h,rows.Count*row)));
  for(int k=0;k<rows.Count;k++){int f=rows[k].Key;bool join=rows[k].Value;var line=new Rect(0,k*row,lw,row-4);Fill(line,FaithRowFill);Fill(new Rect(0,line.y,3,line.height),FaithColour(f));FaithName(new Rect(12,line.y+1,170,22),world.FaithName(f),CourtCream);
   FaithWords(new Rect(12,line.y+23,170,line.height-24),world.FaithGift(f),courtText,11,CourtGold);FaithWords(new Rect(190,line.y+3,lw-190-(ready?106:8),line.height-6),(join?(FaithLivesHere(f)?"Lives in your cities. ":"")+"Only its founders can win by it. ":"")+world.FaithStory(f),courtItalic,12,CourtCream,TextAnchor.MiddleLeft);
   if(ready&&FaithButton(new Rect(lw-98,line.y+(line.height-28)/2,92,28),join?"Join":"Found",false,world.result==""))ChooseFaith(f,join);}
  GUI.EndScrollView();
 }
 // Changes with the turn, with a faith founded and with a city founded, taken or lost.
 int FaithPageKey(){int k=world.turn*31+world.faithRecords.Count;foreach(var c in world.cities)k=unchecked(k*31+c.id*17+c.owner+c.religion*5);return k;}
 bool FaithLivesHere(int f){return world.cities.Any(c=>c.owner==0&&world.ShareOf(c,f)>0);}
 int faithPickKey=-1;World faithPickWorld;List<int> faithPicks=new List<int>(),faithJoins=new List<int>();
 void ChooseFaith(int f,bool join){bool ok=join?world.JoinFaith(0,f):world.FoundReligion(0,f);status=ok?"Your people now follow "+world.TheFaith(f)+".":join?world.JoinReason(0,f):world.FoundingReason(0,f);faithShowAll=false;faithPickKey=-1;GUIUtility.ExitGUI();}
 void DrawFaithCities(Rect p){
  GoldFrame(p);float x=p.x+36,w=p.width-72,y=p.y+22;CourtHeading(new Rect(x,y,w,22),"Your cities");y+=30;
  var mine=world.cities.Where(c=>c.owner==0).ToList();float h=p.yMax-20-y,row=h/Mathf.Max(1,Mathf.Floor(h/30)),lw=mine.Count*row>h?w-18:w;
  if(mine.Count==0){FaithLine(new Rect(x,y,w,24),"No cities yet.",14,CourtCream,TextAnchor.MiddleLeft,true);return;}
  faithCityScroll=GUI.BeginScrollView(new Rect(x,y,w,h),faithCityScroll,new Rect(0,0,lw,Mathf.Max(h,mine.Count*row)));
  for(int k=0;k<mine.Count;k++){var c=mine[k];var line=new Rect(0,k*row,lw,row-4);Fill(line,FaithRowFill);Fill(new Rect(10,line.center.y-5,10,10),FaithColour(c.religion));FaithLine(new Rect(28,line.y,lw*.24f-28,line.height),c.name,14,CourtCream);
   FaithLine(new Rect(lw*.25f,line.y,lw*.37f,line.height),(c.religion>=0?world.FaithName(c.religion):"No main faith")+(world.HasBuilding(c,World.ShrineBuilding)?" · Shrine":"")+(world.HasBuilding(c,36)?" · Temple":""),14,CourtCream);
   FaithLine(new Rect(lw*.63f,line.y,lw*.37f-10,line.height),world.FaithStanding(c),14,CourtCream,TextAnchor.MiddleRight);}
  GUI.EndScrollView();
 }
 void DrawFaithWorld(Rect p){
  GoldFrame(p);float x=p.x+36,w=p.width-72,y=p.y+22;CourtHeading(new Rect(x,y,w,22),"Faiths of the world");y+=30;
  string line;world.ReligiousProgress(0,out line);string win=world.religiousVictory==World.FaithOff?"No faith can win this game: victory by faith was switched off when it began.":world.nations[0].founded<0&&world.OwnFaith(0)<0?"Found a faith and it can win the game for you, once "+World.ReligiousPercentFor(world.religiousVictory)+"% of the world's people and enough rival capitals follow it.":world.nations[0].founded<0?line:"Victory by faith. "+line;
  float foot=74,h=p.yMax-20-foot-y;
  int now=FaithPageKey();if(faithWorldTurn!=now||faithWorldOf!=world){faithWorldTurn=now;faithWorldOf=world;faithWorldList=Enumerable.Range(0,ReligionCatalog.Count).Where(r=>world.ReligionTaken(r)&&world.FaithKnown(r)).Select(r=>new KeyValuePair<int,int>(r,world.WorldShare(r))).OrderByDescending(a=>a.Value).ToList();}
  if(faithWorldList.Count==0)FaithWords(new Rect(x,y,w,h),"You know of no faith in the world yet.",courtText,14,CourtCream);
  else{float row=h/Mathf.Max(1,Mathf.Floor(h/42)),lw=faithWorldList.Count*row>h?w-18:w;faithWorldScroll=GUI.BeginScrollView(new Rect(x,y,w,h),faithWorldScroll,new Rect(0,0,lw,Mathf.Max(h,faithWorldList.Count*row)));
   for(int k=0;k<faithWorldList.Count;k++){int r=faithWorldList[k].Key,share=faithWorldList[k].Value,founder=world.FounderOf(r);float ry=k*row;Fill(new Rect(0,ry+6,10,10),FaithColour(r));
    string whose=r==world.OwnFaith(0)?founder==0?"yours":"yours, founded by "+(founder<0?"a people now gone":world.met[founder]?world.NationName(founder):"a people you have not met"):founder<0?"its founders are gone":world.met[founder]?world.NationName(founder):"a people you have not met";
    FaithLine(new Rect(18,ry,lw-74,22),Capital(world.TheFaith(r))+" · "+whose,14,CourtCream);FaithLine(new Rect(lw-54,ry,54,22),share>0&&share<10?"under 1%":share/10+"%",14,CourtCream,TextAnchor.MiddleRight);FaithBar(new Rect(0,ry+24,lw,10),share/1000f,FaithColour(r));}
   GUI.EndScrollView();}
  FaithWords(new Rect(x,p.yMax-20-foot+6,w,foot-6),win,courtItalic,13,CourtCream);
 }
 int faithWorldTurn=-1;World faithWorldOf;List<KeyValuePair<int,int>> faithWorldList=new List<KeyValuePair<int,int>>();
 void DrawFaithSwitch(Rect p){
  GoldFrame(p);float x=p.x+36,w=p.width-72,y=p.y+22;CourtHeading(new Rect(x,y,w,22),"Other faiths in your cities");y+=34;string why=world.OpennessReason(0);bool open=why==""&&world.result=="",keep=world.nations[0].keepOwn;
  if(FaithButton(new Rect(x,y,w,34),"Welcome them",open&&!keep,open)&&keep)world.SetKeepOwn(0,false);y+=40;FaithWords(new Rect(x+4,y,w-8,40),"+1 content in your cities of another faith. The founders of those faiths think better of you (+5).",courtItalic,14,CourtCream);y+=52;
  if(FaithButton(new Rect(x,y,w,34),"Keep to our own",open&&keep,open)&&!keep)world.SetKeepOwn(0,true);y+=40;FaithWords(new Rect(x+4,y,w-8,40),"Your faith spreads half again as fast in your own cities. Rulers of other faiths think worse of you (-5).",courtItalic,14,CourtCream);y+=52;
  FaithLine(new Rect(x,y,w,24),why==""?"You can change this at any time.":"This opens once your people have a faith.",14,CourtCream);
 }
}
}
