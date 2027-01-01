using System;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The message on the map when a city finishes something, and the glowing technology borders.
public partial class RealmGame {
 // Taller by a line when the notice also says where soldiers come from (NoticeDefence).
 Rect NoticeRect{get{return new Rect(452+MidShift,46,380,NoticeDefence()!=""?152:118);}}
 // A unit was finished, that line is idle, and the realm is short of soldiers that no city can train: the advice to give ("" none).
 string NoticeDefence(){if(!NoticeShown())return "";var n=world.buildNotices[0];if(n.building)return "";var c=world.cities.Find(a=>a.id==n.city&&a.owner==0);if(c==null||c.build>=0)return "";return world.DefenceAdvice();}
 bool NoticeShown(){return !tutorialGame&&world!=null&&world.buildNotices!=null&&world.buildNotices.Count>0&&world.result=="";}
 void DrawBuildNotice(){
  if(!NoticeShown())return;var n=world.buildNotices[0];var c=world.cities.Find(a=>a.id==n.city&&a.owner==0);if(c==null){world.buildNotices.RemoveAt(0);return;}
  var r=NoticeRect;GUI.Box(r,"");Fill(new Rect(r.x,r.y,r.width,2),UiAccent);var wrap=new GUIStyle(small){wordWrap=true};
  string more=world.buildNotices.Count>1?"  (+"+(world.buildNotices.Count-1)+" more)":"";GUI.Label(new Rect(r.x+12,r.y+6,r.width-24,24),n.text+more,hudCaption);
  int current=n.building?c.buildingProject:c.build;string why;int next=current>=0?-1:world.SuggestNext(c,n.building,out why);why="";if(current<0)world.SuggestNext(c,n.building,out why);
  int other=n.building?c.build:c.buildingProject;
  // Nothing a city can make would defend it: say where soldiers come from, with the way there (12 Dec 2026).
  // It is said whatever else is suggested (a Worker may be the next thing to make and the realm still be undefended).
  string defend=NoticeDefence();
  string line=current>=0?"Now making "+world.BuildNameFor(0,current)+". Open the city to change it.":next>=0?"Next: "+world.BuildNameFor(0,next)+"? "+why:defend!=""?"":other>=0?"Still making "+world.BuildNameFor(0,other)+". Open the city to add more.":"Nothing is queued on this line. Open the city to choose.";
  if(line!="")GUI.Label(new Rect(r.x+12,r.y+32,r.width-24,40),line,wrap);
  if(defend!=""){var warn=new GUIStyle(wrap);warn.normal.textColor=UiGold;GUI.Label(new Rect(r.x+12,r.y+(line!=""?70:36),r.width-24,40),defend,warn);}
  float y=r.yMax-36;
  // The buttons share the panel width and the first one's text shrinks to fit (owner report, 21 Nov 2026: it wrapped and was cut).
  bool both=defend!=""&&next>=0;float okW=both?56:80,openW=both?92:104,forcesW=both?104:0,makeW=r.width-20-okW-openW-12-(both?forcesW+6:0);
  if(defend!=""&&FitButton(both?new Rect(r.x+10+makeW+6,y,forcesW,28):new Rect(r.x+10,y,makeW,28),"Open Forces")){world.buildNotices.RemoveAt(0);militaryTab=0;OpenRailScreen("Military");GUIUtility.ExitGUI();}
  if(next>=0&&FitButton(new Rect(r.x+10,y,makeW,28),"Make "+world.BuildNameFor(0,next))){world.ChooseProject(c,next,false);world.SettleBuilding(c);status=c.name+" will make "+world.BuildNameFor(0,next)+".";world.buildNotices.RemoveAt(0);GUIUtility.ExitGUI();}
  if(FitButton(new Rect(r.xMax-10-okW-6-openW,y,openW,28),"Open city")){world.buildNotices.RemoveAt(0);OpenCity(c);GUIUtility.ExitGUI();}
  if(FitButton(new Rect(r.xMax-10-okW,y,okW,28),"OK")){world.buildNotices.RemoveAt(0);GUIUtility.ExitGUI();}
 }
 // Another leader calling: the portrait, what they want, and the way to answer.
 // The box grows with what is said, up to five lines, before the letters shrink (29 Dec 2026: leaders give their reasons).
 float callMore;Rect CallRect{get{return new Rect(432+MidShift,170,420,98+callMore);}}
 string CallWords(RivalCall call){var n=world.nations[call.from];return (string.IsNullOrEmpty(n.leader)?"Their leader":n.leader)+" "+call.text;}
 bool CallShown(){return !tutorialGame&&world!=null&&world.result==""&&world.NextRivalCall()!=null;}
 void DrawRivalCall(){
  var call=world.NextRivalCall();if(call==null||world.result!="")return;if(Event.current.type==EventType.Layout)callMore=Mathf.Clamp(new GUIStyle(small){wordWrap=true}.CalcHeight(new GUIContent(CallWords(call)),420-72)+2-36,0,64);var r=CallRect;GUI.Box(r,"");Fill(new Rect(r.x,r.y,r.width,2),GlowGold);
  var n=world.nations[call.from];var face=n.portrait>=0?Portrait(n.portrait,world.Era(call.from)):null;if(face!=null)DrawPortrait(new Rect(r.x+8,r.y+8,48,64),face);
  int more=world.rivalCalls.Count-1;GUI.Label(new Rect(r.x+64,r.y+6,r.width-72,22),world.NationName(call.from)+(more>0?"  (+"+more+" more)":""),hudCaption);
  // The whole sentence, on up to two lines, shrinking rather than cut (owner report, 27 Nov 2026).
  {string said=CallWords(call);var st=new GUIStyle(small){wordWrap=true,clipping=TextClipping.Overflow};var tr=new Rect(r.x+64,r.y+27,r.width-72,36+callMore);while(st.fontSize>9&&st.CalcHeight(new GUIContent(said),tr.width)>tr.height)st.fontSize--;GUI.Label(tr,said,st);}
  bool talk=world.OpenIssue(call.from)!=null;// a leader who wants to talk about land opens the talk itself (ValleyTalksUI.cs)
  // A plain pact with nothing asked or given beside it can be answered here (owner request, 27 Nov 2026).
  var offer=call.offer>0?world.offers.Find(o=>o.id==call.offer&&o.to==0&&o.status==0):null;bool plain=offer!=null&&World.PlainPact(offer);
  float by=r.y+66+callMore,bx=r.x+64,bw=(r.width-72-18)/4;
  // A demand (LeaderMind.cs): pay, refuse, or look at them first.
  if(call.demand>0){var d=world.demands.Find(x=>x.id==call.demand);if(d==null)return;string why=world.DemandReason(d);float w3=(r.width-72-12)/3;bool was=GUI.enabled;
   GUI.enabled=was&&why=="";if(GUI.Button(new Rect(bx,by,w3,24),"Pay "+d.gold+" gold",button)){world.rivalCalls.Remove(call);status=world.AnswerDemand(d.id,true)?world.NationName(d.from)+" takes the gold and stands down for "+World.DemandPeace+" turns.":world.DemandReason(d);GUIUtility.ExitGUI();}GUI.enabled=was;
   if(GUI.Button(new Rect(bx+w3+6,by,w3,24),"Refuse",button)){world.rivalCalls.Remove(call);world.AnswerDemand(d.id,false);status="Refused. Expect their soldiers: man the towns nearest "+world.NationName(d.from)+".";GUIUtility.ExitGUI();}
   if(GUI.Button(new Rect(bx+2*(w3+6),by,w3,24),"Later",button)){world.rivalCalls.Remove(call);GUIUtility.ExitGUI();}
   return;}
  if(plain){
   if(GUI.Button(new Rect(bx,by,bw,24),"Accept",button)){world.rivalCalls.Remove(call);status=world.RespondToOffer(offer.id,true)?"Agreed: "+World.OfferName(offer.kind).ToLowerInvariant()+" with "+world.NationName(call.from)+".":"That offer has lapsed.";GUIUtility.ExitGUI();}
   if(GUI.Button(new Rect(bx+bw+6,by,bw,24),"Decline",button)){world.rivalCalls.Remove(call);if(world.RespondToOffer(offer.id,false))status="Declined. "+world.NationName(call.from)+" thinks a little less of you.";GUIUtility.ExitGUI();}
   if(GUI.Button(new Rect(bx+2*(bw+6),by,bw,24),"Details",button)){world.rivalCalls.Remove(call);diplomacyPartner=call.from;diplomacyChooser=false;diplomacyDiscuss=false;detailsScreen="Diplomacy";researchScreen=false;detailsScroll=Vector2.zero;ResetMapGesture();GUIUtility.ExitGUI();}
   if(GUI.Button(new Rect(bx+3*(bw+6),by,bw,24),"Later",button)){world.rivalCalls.Remove(call);GUIUtility.ExitGUI();}
   return;}
  float bw2=(r.width-72-6)/2;
  if(GUI.Button(new Rect(bx,by,bw2,24),call.offer>0||talk?"Answer":"Open Diplomacy",button)){world.rivalCalls.Remove(call);if(talk){OpenValleyTalk(call.from);GUIUtility.ExitGUI();}diplomacyPartner=call.from;diplomacyChooser=false;diplomacyDiscuss=offer!=null&&offer.askPassage;/* where the way is marked */detailsScreen="Diplomacy";researchScreen=false;detailsScroll=Vector2.zero;ResetMapGesture();GUIUtility.ExitGUI();}
  if(GUI.Button(new Rect(bx+bw2+6,by,bw2,24),"Later",button)){world.rivalCalls.Remove(call);GUIUtility.ExitGUI();}
 }
 // A glowing outline: gold on a technology you know, silver on the one you are researching. It breathes slowly.
 static readonly Color GlowGold=new Color(1f,.82f,.32f),GlowSilver=new Color(.84f,.88f,.96f);
 void GlowBorder(Rect r,Color ink){
  float pulse=.78f+.22f*Mathf.Sin(Time.realtimeSinceStartup*2.4f);
  for(int k=4;k>=0;k--){
   float grow=k*1.5f,a=(k==0?1f:.62f/(k*.8f))*pulse;var g=new Rect(r.x-grow,r.y-grow,r.width+2*grow,r.height+2*grow);var c=new Color(ink.r,ink.g,ink.b,a);float t=k==0?2f:1.5f;
   Fill(new Rect(g.x,g.y,g.width,t),c);Fill(new Rect(g.x,g.yMax-t,g.width,t),c);Fill(new Rect(g.x,g.y+t,t,g.height-2*t),c);Fill(new Rect(g.xMax-t,g.y+t,t,g.height-2*t),c);
  }
 }
}
}
namespace ParadigmRealm {
public partial class RealmGame {
 // A button whose label is never cut (owner request, 21 Nov 2026: all text must be visible): the font shrinks, down to 10, until
 // the label fits on one line; only then does it wrap onto two smaller lines.
 readonly System.Collections.Generic.Dictionary<string,GUIStyle> fitButtonStyles=new System.Collections.Generic.Dictionary<string,GUIStyle>();
 bool FitButton(Rect r,string text,GUIStyle style=null){
  style=style??button;string key=style.GetHashCode()+"|"+(int)r.width+"|"+(int)r.height+"|"+text;GUIStyle s;
  if(!fitButtonStyles.TryGetValue(key,out s)){s=new GUIStyle(style){wordWrap=false,clipping=TextClipping.Overflow};var content=new GUIContent(text);
   while(s.fontSize==0?false:s.fontSize>10&&s.CalcSize(content).x>r.width-12)s.fontSize--;
   if(s.fontSize==0){s.fontSize=style.font!=null?style.font.fontSize:14;while(s.fontSize>10&&s.CalcSize(content).x>r.width-12)s.fontSize--;}
   if(s.CalcSize(content).x>r.width-12){s.wordWrap=true;while(s.fontSize>9&&s.CalcHeight(content,r.width-12)>r.height-2)s.fontSize--;}
   if(fitButtonStyles.Count>400)fitButtonStyles.Clear();fitButtonStyles[key]=s;}
  return GUI.Button(r,text,s);
 }
}
}
namespace ParadigmRealm {
public partial class World {internal void NoticeForShot(City c,int b){AddBuildNotice(c,b,true,"built");}}
}
