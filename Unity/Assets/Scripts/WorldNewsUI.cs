using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace ParadigmRealm {
// The World news panel under the notes (right side of the map) and the rings on the map where this turn's news happened
// (WorldNews.cs). A click on an item takes the map there, if you have seen that place; the cross hides the panel until there is
// news again. Items never overlap the mini-map: those that do not fit above it wait in the Chronicle's world history.
public partial class RealmGame {
 const float NewsW=234,NewsBottom=540;
 int newsHiddenAt=-1;float newsSince=-1;int newsSinceTurn=-1;
 List<NewsItem> newsMemo;List<Rect> newsRects;Rect newsHeader;int newsFrame=-1;
 bool NewsShown(){return world!=null&&world.result==""&&world.news!=null&&world.news.Count>0&&world.news[0].turn>=world.turn-1&&newsHiddenAt!=world.news[0].turn*100000+world.news.Count;}
 // The items and their boxes, worked out once a frame.
 void LayOutNews(){
  if(newsFrame==Time.frameCount)return;newsFrame=Time.frameCount;newsMemo=new List<NewsItem>();newsRects=new List<Rect>();
  if(!NewsShown())return;
  var notes=RecentNotes();float y=notes.Count>0?NoteRect(notes.Count-1).yMax+8:MetRivals().Count>0?150:46;float x=1040+RightShift;
  newsHeader=new Rect(x,y,NewsW,24);y+=26;
  foreach(var n in world.news){if(n.turn<world.turn-1)break;float h=Mathf.Max(34,Mathf.Ceil(hudSmall.CalcHeight(new GUIContent(n.text),NewsW-22))+10);
   if(y+h>NewsBottom)break;newsMemo.Add(n);newsRects.Add(new Rect(x,y,NewsW,h));y+=h+4;}
  if(newsMemo.Count==0)newsHeader=new Rect(0,0,0,0);
 }
 void AddNewsRects(List<Rect> into){LayOutNews();if(newsMemo==null||newsMemo.Count==0)return;into.Add(newsHeader);into.AddRange(newsRects);}
 void DrawWorldNews(){
  LayOutNews();if(newsMemo==null||newsMemo.Count==0)return;
  var h=newsHeader;Fill(h,new Color(.03f,.05f,.1f,.92f));Fill(new Rect(h.x,h.yMax-2,h.width,2),GlowGold);
  GUI.Label(new Rect(h.x+8,h.y+1,h.width-40,h.height),"WORLD NEWS",hudCaption);
  if(GUI.Button(new Rect(h.xMax-26,h.y+2,22,20),"×",button)){newsHiddenAt=world.news[0].turn*100000+world.news.Count;GUIUtility.ExitGUI();}
  for(int i=0;i<newsMemo.Count;i++){var n=newsMemo[i];var r=newsRects[i];bool fresh=n.turn==world.turn;var t=n.x>=0?world.At(n.x,n.y):null;bool place=t!=null&&t.seen;
   if(GUI.Button(r,"")){if(place){if(t.realm!=viewRealm)ShowRealm(t.realm);FocusTile(n.x,n.y);}else status=n.x>=0?"That place is beyond your maps.":"No one could say exactly where.";GUIUtility.ExitGUI();}
   Fill(new Rect(r.x+6,r.y+r.height/2-3,6,6),fresh?GlowGold:new Color(.5f,.5f,.55f));
   var keep=GUI.color;if(!fresh)GUI.color=new Color(1,1,1,.7f);GUI.Label(new Rect(r.x+16,r.y+5,r.width-22,r.height-8),n.text,hudSmall);GUI.color=keep;}
 }
 // A ring breathing on each place this turn's news happened, for a few seconds after the turn begins.
 void DrawNewsPings(float s){
  if(Event.current.type!=EventType.Repaint||world==null||world.news==null||!world.NewsThisTurn())return;
  if(newsSinceTurn!=world.turn){newsSinceTurn=world.turn;newsSince=Time.realtimeSinceStartup;}
  float age=Time.realtimeSinceStartup-newsSince;if(age>12f)return;float fade=Mathf.Clamp01((12f-age)/3f);
  foreach(var n in world.news){if(n.turn!=world.turn)break;if(n.x<0)continue;var t=world.At(n.x,n.y);if(t==null||!t.seen||t.realm!=viewRealm)continue;
   float sx,sy;IsoScreen(n.x,n.y,out sx,out sy);sy-=Lift(n.x,n.y,s);float pulse=(age*.8f)%1f;
   var at=new Vector2(sx,sy);float size=64*s*(0.9f+pulse*.9f);
   Mark("ring",at,size+4,new Color(0,0,0,.45f*(1-pulse)*fade));Mark("ring",at,size,new Color(GlowGold.r,GlowGold.g,GlowGold.b,.9f*(1-pulse)*fade));}
 }
}
}
